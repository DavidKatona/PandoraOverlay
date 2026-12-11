namespace PandoraOverlay;

/// <summary>What the lift made of one picture: the heat alone (Pbgra32), or null when the picture can't be separated; and the two shares it was judged by, for the log.</summary>
internal readonly record struct HeatmapLiftResult(byte[]? Pixels, double GreyShare, double OffGradientShare)
{
    public bool Separable => Pixels is not null;
}

/// <summary>
/// Lifts the heat out of the site's heatmap picture (the heatmap plan, part 1,
/// Nov 24 2026: Desktop\Pandora Overlay Files\pandora-heatmap\PLAN.md).
/// <para>
/// The site's `heatmap-live.png` is opaque: a GREY copy of the island map, the
/// heat drawn over it in a blue → cyan → green → yellow → red gradient, and a
/// white caption. Laid over our map whole (every release up to 1.45), it greyed
/// the map out wherever the layer was on. Every colour of the gradient is fully
/// saturated (one channel 255, one 0), so a pixel is a·H + (1 − a)·g for a
/// heat colour H at strength a over a grey g. Adding grey adds the same to R, G
/// and B, which leaves max − min untouched: a = (max − min) / 255, and the
/// premultiplied heat a·H is simply the pixel minus its min. Exact, to the
/// rounding of one step in 255, with no threshold: a chroma of 0 is no heat
/// (every faintly coloured pixel of the measured sample lay beside a blob), and
/// the white caption is grey, so it goes with the map (the owner dropped it,
/// Nov 24 2026; its age and player count may come back as a pill of our own).
/// </para>
/// <para>
/// It holds only while the site draws that way, so each picture is judged
/// first (<see cref="Lift(byte[])"/>): at least half its pixels exactly grey,
/// and its strong colours on the gradient's side of the wheel (red through blue,
/// no purple or pink). A picture that fails is NOT drawn: the layer is hidden
/// (the owner, Nov 24 2026: no fallback to the old grey blend). Both rules name
/// properties of the picture, never of the island (`.claude/rules/maps.md`).
/// A picture with transparency of its own (a heat-only picture, should the site
/// ever offer one) passes through: its alpha scales the result.
/// </para>
/// <para>
/// The heat alone lost its weak end on our map (the owner's look, Nov 24 2026):
/// the site's gradient starts in blue, cyan and green, the map's own forest and
/// river colours, so a mildly busy spot faded into the forest. The site's grey
/// map is what makes that end readable, so <see cref="Compose"/> puts a grey,
/// slightly darker copy of OUR map back, only under the heat and a soft edge
/// round it (its footprint), and lays the heat over that at the site's 55%. Under
/// a blob the map reads as on the site; everywhere else it keeps its colours.
/// </para>
/// Pure: BGRA bytes in, bytes out; the decode and the drawing are
/// <see cref="HeatmapPicture"/>'s and MapCanvas's.
/// </summary>
internal static class HeatmapLift
{
    /// <summary>How strongly the heat is laid over the map: the 55% the site's live-map page uses (the owner, Nov 24 2026).</summary>
    internal const double HeatStrength = 0.55;

    /// <summary>The footprint's soft edge: a box blur of this radius, as a share of the picture's width, run twice (6 px on the site's 1000 px picture). A first draft, to be tuned in game.</summary>
    internal const double FootprintRadius = 0.006;

    /// <summary>The footprint turns fully grey where the heat's own strength reaches a third: the faint blue end (about 0.2) is already mostly grey under it. A first draft.</summary>
    internal const double FootprintReach = 3.0;

    /// <summary>The grey under the heat is the map's luminance times this: a touch darker than the map, so the bright gradient stands out. A first draft.</summary>
    internal const double BackingDarken = 0.8;
    /// <summary>A picture is separable only if at least this share of its pixels is exactly grey (or transparent): the measured sample had 94% with 45 players; even a full server's blobs cover nowhere near half the picture.</summary>
    internal const double MinGreyShare = 0.5;

    /// <summary>A colour counts for the gradient check only from this chroma up: fainter ones round to stray hues (the sample's faint blue edge reached 245°).</summary>
    internal const int StrongChroma = 16;

    /// <summary>The hues the gradient never uses (purple, magenta, pink). Its blue end stays under 235° and its red end at 0°; the band keeps clear of both.</summary>
    internal const double OffGradientFromHue = 255, OffGradientToHue = 345;

    /// <summary>More than this share of the strong colours off the gradient: not the site's gradient over grey (a tinted or coloured map, or another palette).</summary>
    internal const double MaxOffGradientShare = 0.01;

    /// <summary>Lifts one picture: <paramref name="bgra"/> is straight (not premultiplied) BGRA, 4 bytes a pixel; the result's pixels are premultiplied BGRA of the same size.</summary>
    public static HeatmapLiftResult Lift(byte[] bgra)
    {
        int pixels = bgra.Length / 4;
        if (pixels == 0) return new HeatmapLiftResult(null, 0, 0);

        var output = new byte[pixels * 4];
        int grey = 0, strong = 0, offGradient = 0;
        for (int i = 0; i < pixels * 4; i += 4)
        {
            int b = bgra[i], g = bgra[i + 1], r = bgra[i + 2], alpha = bgra[i + 3];
            int max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            int chroma = max - min;
            if (chroma == 0 || alpha == 0)
            {
                grey++;
                continue; // no heat: transparent (the output is already zero)
            }
            if (chroma >= StrongChroma)
            {
                strong++;
                double hue = Hue(r, g, b, max, chroma);
                if (hue > OffGradientFromHue && hue < OffGradientToHue) offGradient++;
            }
            output[i] = Scale(b - min, alpha);
            output[i + 1] = Scale(g - min, alpha);
            output[i + 2] = Scale(r - min, alpha);
            output[i + 3] = Scale(chroma, alpha);
        }

        double greyShare = (double)grey / pixels;
        double offShare = strong == 0 ? 0 : (double)offGradient / strong;
        bool separable = greyShare >= MinGreyShare && offShare <= MaxOffGradientShare;
        return new HeatmapLiftResult(separable ? output : null, greyShare, offShare);
    }

    /// <summary>The grey backing of a map picture: one byte a pixel, its luminance times <see cref="BackingDarken"/>. <paramref name="mapBgra"/> is BGRA, 4 bytes a pixel, the heat picture's size. Made once per map, not per fetch.</summary>
    public static byte[] Backing(byte[] mapBgra)
    {
        var grey = new byte[mapBgra.Length / 4];
        for (int p = 0, i = 0; p < grey.Length; p++, i += 4)
            grey[p] = (byte)Math.Round((0.114 * mapBgra[i] + 0.587 * mapBgra[i + 1] + 0.299 * mapBgra[i + 2]) * BackingDarken);
        return grey;
    }

    /// <summary>
    /// The layer every map draws over its own map at full opacity (premultiplied
    /// BGRA): the grey backing under the heat's footprint, the heat over it at
    /// <see cref="HeatStrength"/>. Where there is no heat near, it is transparent.
    /// </summary>
    /// <param name="lifted">The heat from <see cref="Lift(byte[])"/>, premultiplied.</param>
    /// <param name="backing">The map's grey from <see cref="Backing(byte[])"/>, the same size.</param>
    public static byte[] Compose(byte[] lifted, byte[] backing, int width, int height)
    {
        int pixels = width * height;
        // Whole numbers throughout, 0 to 255 standing for 0 to 1: this runs on
        // the UI thread once per fetch, and doubles cost 30 ms of it (measured,
        // Release, Nov 24 2026); rounding moves a channel by 1 at most.
        var strength = new int[pixels];
        for (int p = 0; p < pixels; p++) strength[p] = lifted[p * 4 + 3];
        int radius = Math.Max(1, (int)Math.Round(width * FootprintRadius));
        var footprint = BoxBlur(BoxBlur(strength, width, height, radius), width, height, radius);
        int heatScale = (int)Math.Round(HeatStrength * 255); // the heat's alpha as drawn = its own × this / 255
        int reach = (int)Math.Round(FootprintReach * 256);   // the grey's alpha = footprint × this / 256, at most 255

        var layer = new byte[pixels * 4];
        for (int p = 0, i = 0; p < pixels; p++, i += 4)
        {
            int under = Math.Min(255, (footprint[p] * reach + 128) >> 8);
            int a = lifted[i + 3];
            if (under == 0 && a == 0) continue;
            // Heat over grey, premultiplied: H·h + G·u·(1 − h), alpha h + u·(1 − h).
            int heat = Times(a, heatScale);
            int greyAlpha = Times(under, 255 - heat);
            int greyPart = Times(backing[p], greyAlpha);
            layer[i] = (byte)Math.Min(255, Times(lifted[i], heatScale) + greyPart);
            layer[i + 1] = (byte)Math.Min(255, Times(lifted[i + 1], heatScale) + greyPart);
            layer[i + 2] = (byte)Math.Min(255, Times(lifted[i + 2], heatScale) + greyPart);
            layer[i + 3] = (byte)(heat + greyAlpha);
        }
        return layer;
    }

    /// <summary>Two values of 0 to 255 multiplied as fractions: a × b / 255, rounded.</summary>
    private static int Times(int a, int b) => (a * b + 127) / 255;

    /// <summary>
    /// A box blur of the given radius over values of 0 to 255, across then down
    /// (the downward pass a row at a time, with a running sum per column, so it
    /// reads memory in order); the edges average what lies inside the picture.
    /// </summary>
    internal static int[] BoxBlur(int[] source, int width, int height, int radius)
    {
        var across = new int[source.Length];
        for (int y = 0; y < height; y++)
        {
            int row = y * width, sum = 0, count = 0;
            for (int x = -radius; x < width; x++)
            {
                if (x + radius < width) { sum += source[row + x + radius]; count++; }
                if (x - radius - 1 >= 0) { sum -= source[row + x - radius - 1]; count--; }
                if (x >= 0) across[row + x] = (sum + count / 2) / count;
            }
        }
        var result = new int[source.Length];
        var columns = new int[width];
        int rows = 0;
        for (int y = -radius; y < height; y++)
        {
            if (y + radius < height)
            {
                int add = (y + radius) * width;
                for (int x = 0; x < width; x++) columns[x] += across[add + x];
                rows++;
            }
            if (y - radius - 1 >= 0)
            {
                int drop = (y - radius - 1) * width;
                for (int x = 0; x < width; x++) columns[x] -= across[drop + x];
                rows--;
            }
            if (y >= 0)
            {
                int row = y * width, half = rows / 2;
                for (int x = 0; x < width; x++) result[row + x] = (columns[x] + half) / rows;
            }
        }
        return result;
    }

    /// <summary>A value times the pixel's own alpha (255 = the opaque site picture, unchanged).</summary>
    private static byte Scale(int value, int alpha) => alpha == 255 ? (byte)value : (byte)((value * alpha + 127) / 255);

    /// <summary>The hue in degrees, 0 to 360 (red 0, green 120, blue 240), of a pixel with a chroma above 0.</summary>
    internal static double Hue(int r, int g, int b, int max, int chroma)
    {
        double hue = max == r ? (double)(g - b) / chroma
                   : max == g ? (double)(b - r) / chroma + 2
                   : (double)(r - g) / chroma + 4;
        hue *= 60;
        return hue < 0 ? hue + 360 : hue;
    }
}
