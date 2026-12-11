using Xunit;

namespace PandoraOverlay.Tests;

/// <summary>
/// The minimap's centered zoom: its top follows the map picture's pixels
/// (MinimapWindow.MaxZoom, Dec 11 2026), and its text never outgrows Settings'
/// value slot. No test counts on the bundled picture's size.
/// </summary>
public class MinimapZoomTests
{
    [Theory]
    [InlineData(1000, 6)]   // the site's picture: the 6× the minimap always had
    [InlineData(2000, 12)]  // twice the pixels: twice the zoom, just as sharp
    public void TheTopZoomIsAsSharpOnAnyPicture(int picturePixels, double expected)
    {
        double unitsPerPicturePixel = 6 * MinimapWindow.MapSize / 1000; // MinimapWindow's own rule

        Assert.Equal(expected, MapViewport.ZoomForDensity(MinimapWindow.MapSize, picturePixels, unitsPerPicturePixel), 9);
    }

    [Theory]
    [InlineData(5, 2)]       // "5×"
    [InlineData(1.25, 5)]    // "1.25×"
    [InlineData(5.75, 5)]
    [InlineData(9.99, 5)]
    [InlineData(11.75, 5)]   // one decimal from 10× up: never longer than "5.75×"
    [InlineData(12, 3)]
    public void AZoomIsNeverLongerThanFiveCharacters(double zoom, int length)
    {
        Assert.Equal(length, MinimapWindow.ZoomText(zoom).Length);
    }
}
