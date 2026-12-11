using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Xunit;

namespace PandoraOverlay.Tests;

/// <summary>
/// The heat lifted out of a heatmap picture (HeatmapLift, HeatmapPicture).
/// Every picture here is made up: grey ground and fully saturated colours laid
/// over it at known strengths, as the site draws; none counts on the island
/// (`.claude/rules/maps.md`).
/// </summary>
public class HeatmapLiftTests
{
    private const int Side = 100; // 10,000 pixels a picture

    /// <summary>A picture of grey <paramref name="ground"/>, straight BGRA, opaque.</summary>
    private static byte[] Ground(byte ground) => Fill(ground, ground, ground, 255);

    private static byte[] Fill(byte r, byte g, byte b, byte a)
    {
        var px = new byte[Side * Side * 4];
        for (int i = 0; i < px.Length; i += 4) { px[i] = b; px[i + 1] = g; px[i + 2] = r; px[i + 3] = a; }
        return px;
    }

    /// <summary>Lays a colour over a picture's first <paramref name="count"/> pixels at <paramref name="strength"/>, rounded as a canvas would.</summary>
    private static void Lay(byte[] px, int count, (int R, int G, int B) colour, double strength)
    {
        for (int p = 0; p < count; p++)
        {
            int i = p * 4;
            px[i] = Mix(colour.B, px[i], strength);
            px[i + 1] = Mix(colour.G, px[i + 1], strength);
            px[i + 2] = Mix(colour.R, px[i + 2], strength);
        }
    }

    private static byte Mix(int over, int under, double strength) => (byte)Math.Round(strength * over + (1 - strength) * under);

    [Theory]
    [InlineData(255, 0, 0, 0.9, 30)]     // red on the sea's dark grey
    [InlineData(255, 255, 0, 0.6, 200)]  // yellow on a light land grey
    [InlineData(0, 255, 0, 0.5, 120)]    // green
    [InlineData(0, 255, 255, 0.3, 90)]   // cyan
    [InlineData(0, 0, 255, 0.2, 160)]    // the faint blue end
    [InlineData(255, 128, 0, 0.4, 120)]  // between two stops
    public void GivesBackTheHeatAndItsStrength(int r, int g, int b, double strength, byte ground)
    {
        var px = Ground(ground);
        Lay(px, 1, (r, g, b), strength);

        var lifted = HeatmapLift.Lift(px);

        Assert.True(lifted.Separable);
        var o = lifted.Pixels!;
        Assert.InRange(o[3], strength * 255 - 1, strength * 255 + 1);           // the strength, as alpha
        Assert.InRange(o[2], strength * r - 1, strength * r + 1);               // premultiplied: strength × colour
        Assert.InRange(o[1], strength * g - 1, strength * g + 1);
        Assert.InRange(o[0], strength * b - 1, strength * b + 1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    [InlineData(255)] // the white caption
    public void GreyLeavesNothing(byte ground)
    {
        var lifted = HeatmapLift.Lift(Ground(ground));

        Assert.True(lifted.Separable);
        Assert.All(lifted.Pixels!, value => Assert.Equal(0, value));
        Assert.Equal(1.0, lifted.GreyShare);
    }

    [Fact]
    public void APictureWithItsOwnTransparencyPassesThrough()
    {
        // A heat-only picture: transparent ground, a red pixel at half alpha.
        var px = Fill(0, 0, 0, 0);
        px[0] = 0; px[1] = 0; px[2] = 255; px[3] = 128;

        var lifted = HeatmapLift.Lift(px);

        Assert.True(lifted.Separable);
        Assert.InRange(lifted.Pixels![3], 127, 129);
        Assert.InRange(lifted.Pixels[2], 127, 129);
        Assert.Equal(0, lifted.Pixels[4 + 3]); // the transparent ground stays transparent
    }

    [Fact]
    public void ABusyPictureIsStillSeparable()
    {
        var px = Ground(60);
        Lay(px, Side * Side * 4 / 10, (255, 255, 0), 0.7); // 40% of the picture under heat

        Assert.True(HeatmapLift.Lift(px).Separable);
    }

    [Fact]
    public void ATintedMapIsNotSeparable()
    {
        var px = Fill(120, 110, 90, 255); // a sepia ground: no pixel is grey

        var lifted = HeatmapLift.Lift(px);

        Assert.False(lifted.Separable);
        Assert.Null(lifted.Pixels);
        Assert.Equal(0.0, lifted.GreyShare);
    }

    [Fact]
    public void ColoursOffTheGradientAreNotSeparable()
    {
        var px = Ground(60);
        Lay(px, 200, (160, 0, 255), 0.8); // purple: no colour of the site's gradient

        var lifted = HeatmapLift.Lift(px);

        Assert.False(lifted.Separable);
        Assert.True(lifted.OffGradientShare > HeatmapLift.MaxOffGradientShare);
    }

    [Theory]
    [InlineData(255, 0, 0, 0)]
    [InlineData(255, 255, 0, 60)]
    [InlineData(0, 255, 0, 120)]
    [InlineData(0, 255, 255, 180)]
    [InlineData(0, 0, 255, 240)]
    [InlineData(255, 0, 255, 300)]
    public void HueFollowsTheWheel(int r, int g, int b, double expected)
    {
        int max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
        Assert.Equal(expected, HeatmapLift.Hue(r, g, b, max, max - min), 3);
    }

    // ---- The grey backing under the heat (Compose) --------------------------

    /// <summary>A lifted picture (premultiplied) with one heat colour at one strength over a square of it, nothing elsewhere.</summary>
    private static byte[] LiftedSquare(int side, int from, int to, (int R, int G, int B) colour, double strength)
    {
        var px = new byte[side * side * 4];
        for (int y = from; y < to; y++)
            for (int x = from; x < to; x++)
            {
                int i = (y * side + x) * 4;
                px[i] = (byte)Math.Round(colour.B * strength);
                px[i + 1] = (byte)Math.Round(colour.G * strength);
                px[i + 2] = (byte)Math.Round(colour.R * strength);
                px[i + 3] = (byte)Math.Round(255 * strength);
            }
        return px;
    }

    private static byte[] Flat(int side, byte grey) => Enumerable.Repeat(grey, side * side).ToArray();

    /// <summary>The layer drawn over a map pixel, as WPF composes premultiplied colour: what the player sees, one channel.</summary>
    private static double Over(byte[] layer, int pixel, int channel, double map) =>
        layer[pixel * 4 + channel] + map * (1 - layer[pixel * 4 + 3] / 255.0);

    [Fact]
    public void WithoutHeatTheLayerIsEmpty()
    {
        var layer = HeatmapLift.Compose(new byte[50 * 50 * 4], Flat(50, 120), 50, 50);

        Assert.All(layer, value => Assert.Equal(0, value));
    }

    [Fact]
    public void UnderStrongHeatTheMapTurnsGreyAndTheHeatLiesOverItAtTheSitesStrength()
    {
        const int side = 60;
        var lifted = LiftedSquare(side, 0, side, (255, 128, 0), 1.0); // heat everywhere: the footprint is full
        var layer = HeatmapLift.Compose(lifted, Flat(side, 100), side, side);

        int middle = side * side / 2 + side / 2;
        double h = HeatmapLift.HeatStrength;
        // Whatever the map's colour, the player sees the heat at 55% over the grey.
        foreach (double map in new[] { 0.0, 90.0, 255.0 })
        {
            Assert.InRange(Over(layer, middle, 2, map), 255 * h + 100 * (1 - h) - 1, 255 * h + 100 * (1 - h) + 1);
            Assert.InRange(Over(layer, middle, 1, map), 128 * h + 100 * (1 - h) - 1, 128 * h + 100 * (1 - h) + 1);
            Assert.InRange(Over(layer, middle, 0, map), 100 * (1 - h) - 1, 100 * (1 - h) + 1);
        }
    }

    [Fact]
    public void TheGreyReachesALittlePastTheHeatAndNoFurther()
    {
        const int side = 1000; // the site's own size: a 6 px radius, twice
        var lifted = LiftedSquare(side, 480, 520, (0, 255, 0), 0.6);
        var layer = HeatmapLift.Compose(lifted, Flat(side, 100), side, side);

        int Alpha(int x, int y) => layer[(y * side + x) * 4 + 3];
        Assert.True(Alpha(523, 500) > 0);            // 4 px outside the heat: grey, the soft edge
        Assert.Equal(layer[(500 * side + 523) * 4], layer[(500 * side + 523) * 4 + 2]); // and only grey there (B = R)
        Assert.Equal(0, Alpha(540, 500));            // 20 px outside: the map untouched
        Assert.Equal(0, Alpha(10, 10));
    }

    [Fact]
    public void FaintHeatIsAlreadyMostlyGreyUnderneath()
    {
        const int side = 60;
        var lifted = LiftedSquare(side, 0, side, (0, 0, 255), 0.2); // the gradient's faint blue end, everywhere
        var layer = HeatmapLift.Compose(lifted, Flat(side, 100), side, side);

        double heat = 0.2 * HeatmapLift.HeatStrength;
        double under = Math.Min(1, 0.2 * HeatmapLift.FootprintReach);
        Assert.InRange(layer[(side * side / 2) * 4 + 3], (heat + under * (1 - heat)) * 255 - 1, (heat + under * (1 - heat)) * 255 + 1);
        Assert.True(under >= 0.5);
    }

    [Fact]
    public void TheBackingIsTheMapsLuminanceALittleDarker()
    {
        var map = new byte[] { 255, 255, 255, 255, /* white */ 0, 0, 255, 255 /* red */ };

        var grey = HeatmapLift.Backing(map);

        Assert.Equal(Math.Round(255 * HeatmapLift.BackingDarken), grey[0]);
        Assert.Equal(Math.Round(0.299 * 255 * HeatmapLift.BackingDarken), grey[1]);
    }

    /// <summary>
    /// The grey backing reads the bundled map by its pack:// address, which
    /// resolves only once WPF's Application type has registered the scheme: in
    /// the app always, in the tests only if some test touched it first. Touched
    /// here, so these tests pass alone as in the full run.
    /// </summary>
    private static void PackAddressesResolve() => _ = System.Windows.Application.Current;

    [Fact]
    public void ThePictureIsDecodedOnceAndSharedByEveryMap()
    {
        PackAddressesResolve();
        var px = Ground(90);
        Lay(px, 50, (255, 0, 0), 0.8);
        var png = Png(px);

        var first = HeatmapPicture.For(png);
        var again = HeatmapPicture.For(png);

        Assert.NotNull(first);
        Assert.Same(first, again);
        Assert.True(first!.IsFrozen);
        Assert.Equal(PixelFormats.Pbgra32, first.Format);
        Assert.Equal(Side, first.PixelWidth);
    }

    [Fact]
    public void NothingIsDrawnForAPictureThatCantBeSeparatedOrDecoded()
    {
        PackAddressesResolve();
        Assert.Null(HeatmapPicture.For(Png(Fill(120, 110, 90, 255))));
        Assert.Null(HeatmapPicture.For(new byte[] { 1, 2, 3, 4 }));
    }

    /// <summary>Straight BGRA pixels as a PNG, as the site sends them.</summary>
    private static byte[] Png(byte[] bgra)
    {
        var bitmap = BitmapSource.Create(Side, Side, 96, 96, PixelFormats.Bgra32, null, bgra, Side * 4);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }
}
