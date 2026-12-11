# Makes the island map picture, Assets/map.png, from a community map picture: VulnonaMAP's.
#
# WHY. The site's own map picture (bundled Sep 12 2026) was older than the game's island,
# and since the heatmap is lifted out of the site's picture (Nov 24 2026, HeatmapLift) the
# map under it can be any picture of the island. VulnonaMAP (vulnona.com, community-made,
# the source of the waypoint packs and the zones) keeps a picture per game version. The
# owner's call, Dec 11 2026: use it ("a community tool, so we can use it"); credited in
# the CHANGELOG, the README and this folder.
#
# HOW. The overlay's markers keep the SITE's calibration (Assets/calibration.json): the
# arrow, the waypoints, the friends, the heatmap and the area map all sit in its frame, a
# square of world space whose fraction 0..1 is the picture's width and height. So the
# community picture is redrawn INTO that frame, through world coordinates:
#   our pixel -> map fraction -> world cm (MapCalibration.ToWorld)
#             -> Vulnona's game units (world cm / CmPerUnit) -> Vulnona's pixel
#                (its own page's formula: (unit - Min) x Scale, Long across, Lat down).
# Each output pixel averages 4 x 4 samples (bilinear), so a downscale doesn't alias. Where
# our frame runs past the community picture (it is cropped tighter: about a fifth of the
# frame on the bundled pair), the picture's own sea fills in: the colour of its top-left
# corner, 3 px in (the maps already require open sea there; MapBrushes.Sea reads the
# result's corner for the fill beyond the picture). Placed by both sites' formulas, the
# land of the two pictures overlapped 92.3% on Dec 11 2026, best at a shift of about 62 m
# east and 25 m south (94.2%): -ShiftEast / -ShiftSouth (metres) move the community
# picture under the markers, should a check in game ask for it. 0 is the default.
#
# INPUT, never fetched here: the overlay and this tool never contact vulnona.com. Download
# the picture by hand (the URL is in the input file; base/3 is 3900 px, base/4 7800 px) and
# copy its placement from the map page's script into the input file
# (vulnona-gateway.json: $map.dat.now.cfg and $map.calc.game2map; see its Note). A new game
# patch: a new picture and, if the page's numbers moved, a new input file; then a run, a
# look in game, the golden renders, a release. Nothing here knows this island.
#
# The result's size is -Size pixels square (2000 by default, twice the site's picture, so
# the map stays sharp further in: the map's zoom limit follows the picture's pixels,
# MapCanvas.PicturePixels). Assets/areas.png keeps its own 1000 px; the area map is read by
# fraction, so their sizes need not match.
#
# tools/map-sea/clean-sea.ps1 was for the SITE's picture (its padded sea); a community
# picture made here needs none.
#
# Usage (Windows PowerShell 5.1):
#   .\make-base-map.ps1 -Picture C:\somewhere\3.webp [-Placement .\vulnona-gateway.json] [-Size 2000]
#                       [-ShiftEast 0] [-ShiftSouth 0] [-Out ..\..\Assets\map.png]
param(
    [Parameter(Mandatory = $true)][string]$Picture,
    [string]$Placement = "$PSScriptRoot\vulnona-gateway.json",
    [string]$Calibration = "$PSScriptRoot\..\..\Assets\calibration.json",
    [int]$Size = 2000,
    [double]$ShiftEast = 0,
    [double]$ShiftSouth = 0,
    [string]$Out = "$PSScriptRoot\..\..\Assets\map.png"
)
$ErrorActionPreference = 'Stop'

$place = (Get-Content -Raw -Encoding UTF8 $Placement | ConvertFrom-Json).Placement
$cal = Get-Content -Raw -Encoding UTF8 $Calibration | ConvertFrom-Json
foreach ($name in 'MinLong', 'MinLat', 'Scale', 'DrawWidth', 'DrawHeight', 'CmPerUnit') {
    if ($null -eq $place.$name) { Write-Error "The input file's Placement has no $name."; exit 2 }
}
if ($Size -lt 256) { Write-Error 'Size must be at least 256.'; exit 2 }

$code = @'
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public static class BaseMap
{
    public static string Make(string picture, string output, int size,
        double offX, double offY, double scX, double scY, double mapSize, double pinX, double pinY,
        double minLong, double minLat, double scale, double drawW, double drawH, double cmPerUnit,
        double shiftEastM, double shiftSouthM)
    {
        var dec = BitmapDecoder.Create(new Uri(Path.GetFullPath(picture)), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        var src = new FormatConvertedBitmap(dec.Frames[0], PixelFormats.Bgra32, null, 0);
        int vw = src.PixelWidth, vh = src.PixelHeight;
        var v = new byte[vw * vh * 4];
        src.CopyPixels(v, vw * 4, 0);

        // The community picture's own sea, at its top-left corner, 3 px in.
        int c0 = (3 * vw + 3) * 4;
        byte seaB = v[c0], seaG = v[c0 + 1], seaR = v[c0 + 2];
        if (!(seaB > seaR + 30 && seaB > seaG + 10)) throw new InvalidOperationException("The picture's top-left corner is not open sea.");

        double kx = vw / drawW, ky = vh / drawH; // picture pixels per draw pixel (each size of the picture covers the same area)
        double shiftX = shiftEastM * 100 / cmPerUnit, shiftY = shiftSouthM * 100 / cmPerUnit; // metres -> units: moving the picture east = sampling further west
        const int S = 4;
        var o = new byte[size * size * 4];
        int outside = 0;
        for (int py = 0; py < size; py++)
            for (int px = 0; px < size; px++)
            {
                double sb = 0, sg = 0, sr = 0; int miss = 0;
                for (int j = 0; j < S; j++)
                    for (int i = 0; i < S; i++)
                    {
                        double fx = (px + (i + 0.5) / S) / size, fy = (py + (j + 0.5) / S) / size;
                        // MapCalibration.ToWorld
                        double wx = (fx * mapSize - offX - pinX) / scX;
                        double wy = ((1 - fy) * mapSize - offY - pinY) / scY;
                        double lon = wx / cmPerUnit - shiftX, lat = wy / cmPerUnit - shiftY;
                        double sx = (lon - minLong) * scale * kx - 0.5, sy = (lat - minLat) * scale * ky - 0.5;
                        if (sx < 0 || sy < 0 || sx > vw - 1 || sy > vh - 1) { sb += seaB; sg += seaG; sr += seaR; miss++; continue; }
                        int x0 = (int)sx, y0 = (int)sy, x1 = Math.Min(x0 + 1, vw - 1), y1 = Math.Min(y0 + 1, vh - 1);
                        double ax = sx - x0, ay = sy - y0;
                        int a = (y0 * vw + x0) * 4, b = (y0 * vw + x1) * 4, c = (y1 * vw + x0) * 4, d = (y1 * vw + x1) * 4;
                        double w00 = (1 - ax) * (1 - ay), w10 = ax * (1 - ay), w01 = (1 - ax) * ay, w11 = ax * ay;
                        sb += v[a] * w00 + v[b] * w10 + v[c] * w01 + v[d] * w11;
                        sg += v[a + 1] * w00 + v[b + 1] * w10 + v[c + 1] * w01 + v[d + 1] * w11;
                        sr += v[a + 2] * w00 + v[b + 2] * w10 + v[c + 2] * w01 + v[d + 2] * w11;
                    }
                if (miss == S * S) outside++;
                int k = (py * size + px) * 4;
                o[k] = (byte)Math.Round(sb / (S * S)); o[k + 1] = (byte)Math.Round(sg / (S * S)); o[k + 2] = (byte)Math.Round(sr / (S * S)); o[k + 3] = 255;
            }

        var bmp = BitmapSource.Create(size, size, 96, 96, PixelFormats.Bgra32, null, o, size * 4);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
        using (var s = File.Create(output)) enc.Save(s);
        return String.Format("{0} x {1} from a {2} x {3} picture; sea #{4:X2}{5:X2}{6:X2} from its corner; {7:P1} of the frame past the picture; shift {8} m east, {9} m south; {10:0.0} MB",
            size, size, vw, vh, seaR, seaG, seaB, (double)outside / ((double)size * size), shiftEastM, shiftSouthM, new FileInfo(output).Length / 1048576.0);
    }
}
'@
Add-Type -TypeDefinition $code -ReferencedAssemblies PresentationCore, WindowsBase, System.Xaml
$outPath = [System.IO.Path]::GetFullPath($Out)
[BaseMap]::Make($Picture, $outPath, $Size,
    [double]$cal.offsetX, [double]$cal.offsetY, [double]$cal.scaleX, [double]$cal.scaleY, [double]$cal.mapSize,
    [double]$cal.pinOffset.x, [double]$cal.pinOffset.y,
    [double]$place.MinLong, [double]$place.MinLat, [double]$place.Scale, [double]$place.DrawWidth, [double]$place.DrawHeight, [double]$place.CmPerUnit,
    $ShiftEast, $ShiftSouth)
