# Cleans the open sea of the island map picture: Assets/map.png.
#
# WHY. The site's map picture is the game's own map, whose water texture ends in a
# ragged line, padded out twice with flat colour: a band a shade lighter than the
# texture's (#002554 on the bundled map) and, round that, a straight frame of another
# (#002452; 48 px on the left, 15 at the top). Zoomed in on the map, both seams show:
# the ragged end of the texture and the frame's straight edge (the owner's screenshot,
# Nov 29 2026, after the map's fill beyond the picture had been matched to the frame;
# MapBrushes.Sea). This tool makes the padded sea one colour, the textured sea's own
# average, and fades the texture into it over a wide soft band, so the grain dies out
# gradually instead of stopping at a line and no lighter or darker strip is left. Land,
# coasts and the shallows are not touched. The corner then holds that colour, and the
# maps' fill beyond the picture (MapBrushes.Sea) reads it there.
#
# HOW. The picture is the only input; nothing here knows this island (`.claude/rules/
# maps.md`: everything about a map is input):
#   * the top-left corner, 3 px in, must be open sea, as for the area generator (the
#     one thing asked of a map picture);
#   * a PADDING is a region of ONE exact colour of open sea (SeaLike), at least MinRegion
#     of the picture, that touches the border or lies within Seam of a padding that does;
#     the pixel or two of seam between two paddings joins them. (A tolerance instead of
#     the exact colour was tried first, Nov 29 2026: the smooth texture of the north-west
#     sea passed it and was flattened whole. A texture is never one exact colour.)
#   * the target colour is the average of the textured open sea beyond the fade and
#     clear of the coasts (fading to the padding's own, lighter colour left a soft
#     light strip along the right side, where the texture met the frame head on);
#   * every sea-like pixel within Feather of the padding is blended towards it, fully
#     at the padding, not at all at Feather's distance (a smoothstep);
#   * a pixel counts as open sea only if it is dark and blue (SeaLike); the shallows
#     round a coast are lighter and stay as they are, and so does all land;
#   * within CoastGuard of land the fade eases off to nothing at the shore, so the dark
#     drop shadow round every coast stays (without it, coasts near the padding lost
#     theirs: the first run lifted it by up to 43 shades).
# MinRegion, Seam, the SeaLike limits, Feather and CoastGuard are numbers about the picture's STYLE,
# named as such, like the generator's SeaTolerance; Feather is a share of the width.
#
# RUN IT ON THE SITE'S ORIGINAL PICTURE, NEVER ON ITS OWN OUTPUT: on a cleaned picture
# the faded band is flat too, so a second run would fade further in. The bundled original
# is in git (the map has been Assets/map.png since 40e9a25, Sep 12 2026; cleaned Nov 29
# 2026). In Git Bash, which keeps the bytes as they are:
#     git show 40e9a25:Assets/map.png > /c/somewhere/map-original.png
# A NEW map picture from the site: save it somewhere, run this with it as -Source.
# The script refuses to read and write the same file. After a run: look at the map in
# game, then the golden renders (the minimap's island views show the sea's edges).
#
# Usage (Windows PowerShell 5.1):
#   .\clean-sea.ps1 -Source C:\somewhere\map-original.png [-Out ..\..\Assets\map.png] [-Preview C:\somewhere\sea.png]
# -Preview writes the result with the sea's contrast stretched (dark sea to white), to
# see what was flattened and where the fade runs; it changes nothing else.
param(
    [Parameter(Mandatory = $true)][string]$Source,
    [string]$Out = "$PSScriptRoot\..\..\Assets\map.png",
    [string]$Preview = ''
)
$ErrorActionPreference = 'Stop'

$sourcePath = (Resolve-Path $Source).Path
$outPath = [System.IO.Path]::GetFullPath($Out)
if ($sourcePath -eq $outPath) { Write-Error 'Source and Out are the same file: run this on the site''s original picture, never on its own output.'; exit 2 }

$code = @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class SeaCleaner
{
    // The picture's STYLE, not the island's.
    const double MinRegion = 0.005;     // a padding is one exact colour over at least this share of the picture (5,000 px at 1000 x 1000)
    const int Seam = 4;                 // a padding within this many pixels of another joins it; the seam between them is closed over this width
    const int SeaMinBlueOverGreen = 25; // open sea is blue: B at least this above G (#002452: 82 against 36)
    const int SeaMaxRed = 12;           // and has next to no red
    const int SeaFullLuminance = 34;    // dark: fully sea up to this luminance (the textured sea runs 20 to 33)
    const int SeaNoLuminance = 40;      // and not sea from this one up (the shallows are lighter)
    const double Feather = 0.12;        // the fade's width, as a share of the picture's width (120 px at 1000; 70 left a strip on the right)
    const double CoastGuard = 0.025;    // the sea this close to land keeps its own look, shadow included (25 px at 1000)

    public static string Clean(string source, string output, string preview)
    {
        Bitmap bmp;
        using (var loaded = new Bitmap(source)) bmp = new Bitmap(loaded); // detached from the file, so Out may be overwritten
        int w = bmp.Width, h = bmp.Height;
        var data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var px = new byte[w * h * 4];
        Marshal.Copy(data.Scan0, px, 0, px.Length);
        bmp.UnlockBits(data);
        bmp.Dispose();

        var sea = new double[w * h];
        for (int p = 0; p < w * h; p++) sea[p] = SeaLike(px[p * 4 + 2], px[p * 4 + 1], px[p * 4]);
        if (sea[3 * w + 3] < 1) throw new InvalidOperationException("The picture's top-left corner is not open sea: give a map picture with open sea there.");

        // A padding is ONE exact colour over a large region: a texture, however
        // smooth, never is (a first try with a tolerance of 2 ran deep into the
        // smooth north-west sea and flattened it). So: regions of one exact sea
        // colour, 4-connected, at least MinRegion of the picture, starting with
        // those that touch the border and then any that lie within Seam of the
        // padding found so far (the next padding in); the seam between two
        // paddings, a pixel or two of neither, closes when the padding is
        // widened by Seam over open sea.
        var region = new int[w * h];
        for (int p = 0; p < w * h; p++) region[p] = -1;
        var sizes = new List<int>();
        var touchesBorder = new List<bool>();
        var queue = new Queue<int>();
        for (int start = 0; start < w * h; start++)
        {
            if (region[start] >= 0 || sea[start] < 1) continue;
            int id = sizes.Count, count = 0; bool border = false;
            region[start] = id; queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int p = queue.Dequeue(), x = p % w, y = p / w; count++;
                if (x == 0 || y == 0 || x == w - 1 || y == h - 1) border = true;
                if (x > 0) Join(p, p - 1, px, sea, region, id, queue);
                if (x < w - 1) Join(p, p + 1, px, sea, region, id, queue);
                if (y > 0) Join(p, p - w, px, sea, region, id, queue);
                if (y < h - 1) Join(p, p + w, px, sea, region, id, queue);
            }
            sizes.Add(count); touchesBorder.Add(border);
        }
        int minRegion = (int)(MinRegion * w * h);
        var isPadding = new bool[sizes.Count];
        for (int id = 0; id < sizes.Count; id++) isPadding[id] = touchesBorder[id] && sizes[id] >= minRegion;
        var padded = new bool[w * h];
        double[] dist = null;
        int paddings = 0;
        while (true)
        {
            for (int p = 0; p < w * h; p++) padded[p] = region[p] >= 0 && isPadding[region[p]];
            dist = Distance(padded, w, h);
            bool more = false;
            var nearest = new double[sizes.Count];
            for (int id = 0; id < sizes.Count; id++) nearest[id] = 1e9;
            for (int p = 0; p < w * h; p++) if (region[p] >= 0 && dist[p] < nearest[region[p]]) nearest[region[p]] = dist[p];
            for (int id = 0; id < sizes.Count; id++)
                if (!isPadding[id] && sizes[id] >= minRegion && nearest[id] <= Seam) { isPadding[id] = true; more = true; }
            if (!more) break;
        }
        for (int id = 0; id < sizes.Count; id++) if (isPadding[id]) paddings++;
        if (paddings == 0) throw new InvalidOperationException("No padding found: the picture's sea has no large flat border to clean.");
        var exact = (bool[])padded.Clone(); // the paddings' own colours, before the seams join them
        for (int p = 0; p < w * h; p++) if (!padded[p] && dist[p] <= Seam && sea[p] >= 1) padded[p] = true; // the seams
        dist = Distance(padded, w, h);

        // The coast keeps its own sea: the dark drop shadow round the land is
        // open sea by colour, and where a coast came near the padding the fade
        // lifted it (by up to 43 shades, Nov 29 2026). Within CoastGuard of land
        // the fade eases off to nothing at the shore.
        var land = new bool[w * h];
        for (int p = 0; p < w * h; p++) land[p] = sea[p] <= 0;
        var toLand = Distance(land, w, h);
        double guard = CoastGuard * w;

        double feather = Feather * w;

        // The one colour the padding becomes, and the fade's target: the average
        // of the textured open sea that stays as it is (beyond the fade and clear
        // of the coasts), so the fade takes out only the texture's grain, never
        // its brightness. Fading to the padding's own lighter colour drew a soft
        // light strip along the picture's right side, where the darker texture
        // ran straight into the frame (the owner, Nov 29 2026).
        double sumB = 0, sumG = 0, sumR = 0; long kept = 0;
        for (int p = 0; p < w * h; p++)
        {
            if (sea[p] < 1 || padded[p] || dist[p] < feather || toLand[p] < guard) continue;
            sumB += px[p * 4]; sumG += px[p * 4 + 1]; sumR += px[p * 4 + 2]; kept++;
        }
        if (kept == 0) throw new InvalidOperationException("No textured open sea left to take the colour from.");
        byte tb = (byte)Math.Round(sumB / kept), tg = (byte)Math.Round(sumG / kept), tr = (byte)Math.Round(sumR / kept);
        int paddedCount = 0, faded = 0;
        var outPx = (byte[])px.Clone();
        for (int p = 0; p < w * h; p++)
        {
            double t = dist[p] / feather;
            double fade = t >= 1 ? 0 : 1 - t * t * (3 - 2 * t); // 1 at the padding, 0 at Feather
            double g = Math.Min(1.0, toLand[p] / guard);
            double coast = exact[p] ? 1 : g * g * (3 - 2 * g); // 0 at the shore, 1 from CoastGuard out; a padding's own pixels always go
            double weight = fade * sea[p] * coast;
            if (padded[p]) paddedCount++;
            if (weight <= 0) continue;
            faded++;
            int i = p * 4;
            outPx[i] = Mix(px[i], tb, weight);
            outPx[i + 1] = Mix(px[i + 1], tg, weight);
            outPx[i + 2] = Mix(px[i + 2], tr, weight);
        }

        Save(outPx, w, h, output);
        if (preview.Length > 0)
        {
            var stretched = new byte[outPx.Length];
            for (int i = 0; i < outPx.Length; i += 4)
            {
                int lum = (outPx[i + 2] * 299 + outPx[i + 1] * 587 + outPx[i] * 114) / 1000;
                int v = Math.Max(0, Math.Min(255, (lum - 24) * 255 / 14));
                stretched[i] = stretched[i + 1] = stretched[i + 2] = (byte)v; stretched[i + 3] = 255;
            }
            Save(stretched, w, h, preview);
        }
        return String.Format("{0} x {1}; sea #{2:X2}{3:X2}{4:X2}, the textured sea's average; {8} padding colour(s), {5:P1} of the picture; {6:P1} changed in all; fade {7:0} px",
            w, h, tr, tg, tb, (double)paddedCount / (w * h), (double)faded / (w * h), feather, paddings);
    }

    /// Two neighbours join one region when both are open sea of exactly the same colour.
    static void Join(int p, int q, byte[] px, double[] sea, int[] region, int id, Queue<int> queue)
    {
        if (region[q] >= 0 || sea[q] < 1) return;
        int i = p * 4, j = q * 4;
        if (px[i] != px[j] || px[i + 1] != px[j + 1] || px[i + 2] != px[j + 2]) return;
        region[q] = id;
        queue.Enqueue(q);
    }

    /// Distance to the nearest marked pixel, in pixels (a chamfer, two passes).
    static double[] Distance(bool[] marked, int w, int h)
    {
        var dist = new double[w * h];
        for (int p = 0; p < w * h; p++) dist[p] = marked[p] ? 0 : 1e9;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int p = y * w + x; double d = dist[p];
                if (x > 0) d = Math.Min(d, dist[p - 1] + 1);
                if (y > 0) d = Math.Min(d, dist[p - w] + 1);
                if (x > 0 && y > 0) d = Math.Min(d, dist[p - w - 1] + 1.4142);
                if (x < w - 1 && y > 0) d = Math.Min(d, dist[p - w + 1] + 1.4142);
                dist[p] = d;
            }
        for (int y = h - 1; y >= 0; y--)
            for (int x = w - 1; x >= 0; x--)
            {
                int p = y * w + x; double d = dist[p];
                if (x < w - 1) d = Math.Min(d, dist[p + 1] + 1);
                if (y < h - 1) d = Math.Min(d, dist[p + w] + 1);
                if (x < w - 1 && y < h - 1) d = Math.Min(d, dist[p + w + 1] + 1.4142);
                if (x > 0 && y < h - 1) d = Math.Min(d, dist[p + w - 1] + 1.4142);
                dist[p] = d;
            }
        return dist;
    }

    static double SeaLike(int r, int g, int b)
    {
        if (b - g < SeaMinBlueOverGreen || r > SeaMaxRed) return 0;
        int lum = (r * 299 + g * 587 + b * 114) / 1000;
        if (lum <= SeaFullLuminance) return 1;
        if (lum >= SeaNoLuminance) return 0;
        return (SeaNoLuminance - lum) / (double)(SeaNoLuminance - SeaFullLuminance);
    }

    static byte Mix(byte from, byte to, double weight) { return (byte)Math.Round(from + (to - from) * weight); }

    static void Save(byte[] px, int w, int h, string path)
    {
        using (var b = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        {
            var d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(px, 0, d.Scan0, px.Length);
            b.UnlockBits(d);
            b.Save(path, ImageFormat.Png);
        }
    }
}
'@
Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing
$previewPath = if ($Preview) { [System.IO.Path]::GetFullPath($Preview) } else { '' }
[SeaCleaner]::Clean($sourcePath, $outPath, $previewPath)
