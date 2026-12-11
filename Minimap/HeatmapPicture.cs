using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PandoraOverlay;

/// <summary>
/// The heat layer every map draws, made from the site's picture once per
/// fetch: decoded, lifted, laid over the grey of our own map under its
/// footprint (<see cref="HeatmapLift"/>) and frozen. The minimap
/// and the open map are handed the same bytes (PollService.Heatmap), so the one
/// kept result serves both, and a map opening or a layer switched on again
/// reuses it instead of lifting the picture anew. The UI thread's only.
/// <para>
/// Null means draw nothing: undecodable bytes, or a picture the lift can't
/// separate. The latter is logged once when it starts and once when it ends
/// (the owner, Nov 24 2026: the layer hides until a separable picture comes),
/// so a site that changed its drawing shows up in a player's log, not as a
/// line a minute. No request is added or skipped: the pace is PollService's.
/// </para>
/// </summary>
internal static class HeatmapPicture
{
    private static byte[]? _lastPng;
    private static BitmapSource? _lastLayer;
    private static bool _separable = true; // what the last decoded picture was; a change is logged

    /// <summary>The heat alone for these bytes, or null to draw nothing.</summary>
    public static BitmapSource? For(byte[] png)
    {
        if (ReferenceEquals(png, _lastPng)) return _lastLayer;
        _lastPng = png;
        _lastLayer = Make(png);
        return _lastLayer;
    }

    private static BitmapSource? Make(byte[] png)
    {
        BitmapSource straight;
        try
        {
            using var stream = new MemoryStream(png);
            var decoded = BitmapFrame.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
            straight = decoded.Format == PixelFormats.Bgra32 ? decoded : new FormatConvertedBitmap(decoded, PixelFormats.Bgra32, null, 0);
        }
        catch (Exception ex) when (ex is NotSupportedException or FileFormatException or ArgumentException or IOException)
        {
            return null; // undecodable image: keep the map usable
        }

        int width = straight.PixelWidth, height = straight.PixelHeight, stride = width * 4;
        var pixels = new byte[stride * height];
        straight.CopyPixels(pixels, stride, 0);

        var lifted = HeatmapLift.Lift(pixels);
        if (lifted.Separable != _separable)
        {
            _separable = lifted.Separable;
            if (lifted.Separable)
                AppLog.Maps.Log("Heatmap picture separable again: the layer shows");
            else
                AppLog.Maps.Warning($"Heatmap picture can't be separated from its map (grey {lifted.GreyShare:P0}, off the gradient {lifted.OffGradientShare:P1}): the layer is hidden");
        }
        if (lifted.Pixels is null) return null;

        var composed = HeatmapLift.Compose(lifted.Pixels, BackingFor(width, height), width, height);
        var layer = BitmapSource.Create(width, height, straight.DpiX, straight.DpiY, PixelFormats.Pbgra32, null, composed, stride);
        layer.Freeze();
        return layer;
    }

    private static byte[]? _backing;
    private static int _backingWidth, _backingHeight;

    /// <summary>
    /// The grey of our own map at the heat picture's size (HeatmapLift.Backing),
    /// made once and kept: the map picture never changes while the overlay
    /// runs. The site's picture and Assets/map.png cover the same frame (the
    /// calibration's fractions), so a picture of another size only needs the
    /// map scaled to it.
    /// </summary>
    private static byte[] BackingFor(int width, int height)
    {
        if (_backing is not null && _backingWidth == width && _backingHeight == height) return _backing;
        BitmapSource map = MapCanvas.IslandPicture;
        if (map.PixelWidth != width || map.PixelHeight != height)
            map = new TransformedBitmap(map, new ScaleTransform((double)width / map.PixelWidth, (double)height / map.PixelHeight));
        var straight = new FormatConvertedBitmap(map, PixelFormats.Bgra32, null, 0);
        var pixels = new byte[width * height * 4];
        straight.CopyPixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
        _backing = HeatmapLift.Backing(pixels);
        (_backingWidth, _backingHeight) = (width, height);
        return _backing;
    }
}
