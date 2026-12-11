using System.Windows;

namespace PandoraOverlay;

/// <summary>
/// MinimapWindow, area part (v1.29): the top-right pill that names the area
/// you are in, and the optional border layer. The area itself is
/// MainWindow's (AreaJournal — it also feeds the Activity lines, so it must
/// not depend on this window being shown); it arrives through SetArea. In
/// edit mode the pill follows the CURSOR instead and names the area under
/// it, in the edit colour, so the borders can be looked over without
/// walking the island. Same class as MinimapWindow.xaml.cs, split for
/// reading; see CLAUDE.md.
/// The pill sits top-right because that was the one free corner (owner's
/// choice): the heatmap's caption owned the top-left (until Nov 24 2026, when
/// the heat was lifted out without it, HeatmapLift), the scale bar and the
/// speed pill the bottom.
/// </summary>
public partial class MinimapWindow
{
    /// <summary>
    /// What the pill says where there is no named area (owner's word, Oct 2
    /// 2026: neutral on purpose — it must not claim water, a future map
    /// could leave land unnamed). Shown dimmer than a real name, so it
    /// reads as "nothing is named here" and not as an area called that.
    /// The owner asked for a word both mystical and neutral; "Uncharted
    /// waters" was turned down for claiming water. Never reaches the
    /// Activity feed: open sea is never announced there (AreaJournal).
    /// </summary>
    private const string Uncharted = "Uncharted";
    private const double UnchartedOpacity = 0.6;
    private static readonly TimeSpan AreaPulse = TimeSpan.FromSeconds(3); // three blinks; the growth readout gets ten seconds, but a crossing is far more frequent than a stage

    private string? _area;                       // where you are, settled (null = no named area / not in game / unknown)
    private (double Fx, double Fy)? _hoverSpot;  // edit mode: the map point under the cursor

    /// <summary>The bundled map for the hover lookup, decoded on first use — never, with the pill switched off.</summary>
    private AreaMap? Areas => _config.MinimapAreaEnabled ? AreaMapAsset.Shared : null;

    /// <summary>
    /// MainWindow's word on where you are, per poll and when this window is
    /// created. A CROSSING blinks the pill briefly (the growth readout's
    /// blink), so it is noticed without reading the feed — not the pill's
    /// first appearance after a spawn (no position yet when the word
    /// arrives), and not while the pill is showing the cursor's area.
    /// </summary>
    public void SetArea(string? name)
    {
        if (name == _area) return;
        var crossing = _lastFix is not null;
        _area = name;
        UpdateAreaPill();
        if (crossing && AreaPanel.Visibility == Visibility.Visible && !(EditMode && _hoverSpot is not null))
        {
            PulseBriefly(AreaPanel, AreaPulse);
        }
    }

    private void SetHoverSpot((double Fx, double Fy)? spot)
    {
        if (spot == _hoverSpot) return;
        _hoverSpot = spot;
        UpdateAreaPill();
    }

    /// <summary>
    /// Your area — or, while the cursor is over the map in edit mode, the
    /// area under it and only that (falling back to yours there would read
    /// as "this spot is in my area"). Where no area is named — open sea,
    /// off the map's edge — it says "Uncharted", dimmed. Hidden only when
    /// there is nothing to place: not in game, no map, or switched off.
    /// </summary>
    private void UpdateAreaPill()
    {
        UpdateAreaOutlines(force: false); // everything that can change the pill can change the two outlines
        var hovering = EditMode && _hoverSpot is not null;
        if (Areas is not { } map || (!hovering && _lastFix is null))
        {
            AreaPanel.Visibility = Visibility.Collapsed;
            AreaPanel.BeginAnimation(OpacityProperty, null); // a blink in progress ends with the pill, so it can't reappear mid-blink
            return;
        }
        var name = hovering && _hoverSpot is { } spot ? map.NameAt(spot.Fx, spot.Fy) : _area;
        AreaText.Text = name ?? Uncharted;
        AreaText.Opacity = name is null ? UnchartedOpacity : 1;
        // The theme's two colours, as the two outlines on the map wear them: the
        // edit-mode accent for the cursor's area, your own area's soft light.
        AreaText.Foreground = (hovering ? Theme.Current.Map.Hover : Theme.Current.Map.OwnArea).ToBrush();
        AreaPanel.Visibility = Visibility.Visible;
    }

    /// <summary>The control panel's Areas button: flips the border layer (persisted with the next Save).</summary>
    public void ToggleAreaBorders()
    {
        _config.MinimapAreaBordersEnabled = !_config.MinimapAreaBordersEnabled;
        UpdateAreaBorders();
    }

    /// <summary>
    /// The border layer: a dark outline round every area, over the map (and
    /// the heatmap) and panning with it — vector lines a screen pixel wide at
    /// any zoom and MinimapScale (MapCanvas.ShowBorders has the why). (A first
    /// build drew a picture of the borders, stretched with the map; at 5–6×
    /// its pixels showed.) Follows the view, the zoom and the scale
    /// (ApplyViewMode).
    /// DARK NAVY at 70% (MapCanvas's AreaBordersPath), not the area colours —
    /// those are picked to be told apart, would bury the terrain and turn to
    /// mud under the heatmap (owner agreed, Oct 2 2026) — and not light
    /// lines: the first build's were a white net over the island with
    /// scalloped rings round the coast, and the owner chose "darker,
    /// fainter" over outlining only your own area, a muted tint, names on
    /// the map, or hiding the layer under the heatmap. Don't bring the light
    /// lines back; the one soft light outline of YOUR area below is not that
    /// net. Every line, no land mask: see AreaBorders.
    /// </summary>
    private void UpdateAreaBorders()
    {
        Map.ShowBorders(_config.MinimapAreaBordersEnabled, AppearanceScale(_config));
        UpdateAreaOutlines(force: true); // same scale, same widget scale
    }

    /// <summary>
    /// Two highlights on the border layer, mirroring the pill's two colours:
    /// YOUR area's outline in a soft light line (where you are and how far
    /// it reaches — the owner picked it from renders over a bolder navy,
    /// which vanished on forest, and over orange), and in edit mode the
    /// outline of the area under the CURSOR in the edit orange (the owner's
    /// idea). Pointing at your own area, orange wins. Each is the very
    /// lines of the border layer that have that area on a side
    /// (AreaMapAsset.OutlineOf), so it sits exactly on them. Only with the
    /// Areas layer on: the button keeps one meaning. Nothing at open sea.
    /// </summary>
    private void UpdateAreaOutlines(bool force)
    {
        var map = _config.MinimapAreaBordersEnabled ? AreaMapAsset.Shared : null;
        var hover = map is not null && EditMode && _hoverSpot is { } spot ? map.IndexAt(spot.Fx, spot.Fy) : AreaMap.None;
        var own = map is not null && _lastFix is not null ? map.IndexOf(_area) : AreaMap.None;
        if (own == hover) own = AreaMap.None;
        Map.ShowOutlines(own, hover, AppearanceScale(_config), force);
    }
}
