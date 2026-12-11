# Pandora Overlay

A small always-on-top overlay for The Isle: Evrima on the Isla Pandora server. While you play it shows your dino's health, stamina, hunger, thirst, growth and fractures, a minimap with your live position, your waypoints, your route and your friends, a map of the whole island with its zones on a key press, your Prime status, a feed of what just happened, and the server rules, and it lets you apply your Patreon skins and look after your stored dinos without alt-tabbing.

It is **fully external**: everything it does goes through the same logged-in HTTPS requests the islapandora.eu website makes in your browser. It never reads game memory, never touches game files, and never interacts with the game process in any way.

[![Build](https://github.com/DavidKatona/PandoraOverlay/actions/workflows/release.yml/badge.svg)](https://github.com/DavidKatona/PandoraOverlay/actions)
[![Latest release](https://img.shields.io/github/v/release/DavidKatona/PandoraOverlay)](https://github.com/DavidKatona/PandoraOverlay/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/DavidKatona/PandoraOverlay/total)](https://github.com/DavidKatona/PandoraOverlay/releases)
[![License: MIT](https://img.shields.io/github/license/DavidKatona/PandoraOverlay)](LICENSE)

![The overlay in-game in the Pandora theme (orange on near-black glass, Rajdhani text with Orbitron titles, a lit orange edge along the top of every frame) over a Deinosuchus on a pale beach at dusk, with the new Games window open in the middle of the screen: Hatchling's Run page, a hex island of forest, plains, water and rocks with a Pachycephalosaurus hidden in the forest and three predators near it, its health, food and water, the moves Walk, Sneak and Sprint, the turn order, and the speaker, − and + with the volume pips on the header. Around it the Prime tracker and the Activity feed top-left, the minimap, the stats panel and the Pack top-right, and the control panel at the bottom. A caption box in the same look under the Activity feed names version 1.45.0 and what is new: Games, and Hatchling, a roguelite paid by your growth; its own sounds, click sounds and a new app icon](docs/screenshot.png)


## Contents

- **Getting started:** [Get it](#get-it) · [Requirements](#requirements) · [Build](#build) · [First-run setup](#first-run-setup)
- **[Usage](#usage)**
  - [Basics](#basics) — edit mode, snapping, hotkeys, hiding
  - [Tray icon & settings](#tray-icon--settings)
  - Widgets: [Stats panel](#stats-panel) · [Minimap](#minimap) · [Prime tracker](#prime-tracker) · [Activity feed](#activity-feed) · [Pack](#pack)
  - Features: [Map](#map) · [Waypoints](#waypoints) · [Route](#route) · [Friends](#friends) · [Patreon skins](#patreon-skins) · [Dino storage](#dino-storage) · [Server rules](#server-rules) · [Games](#games)
- **Help:** [FAQ](#faq) — can't see the overlay, how to close it, updating, and more · [Troubleshooting](#troubleshooting)
- **Reference:** [Configuration (config.json)](#configuration-configjson) · [Fair-play notes](#fair-play-notes) · [Roadmap](#roadmap) · [License](#license)

## Get it

Every release on the [Releases page](../../releases) comes in two forms; pick one:

- **`PandoraOverlay-vX.Y.Z-Setup.exe`** installs the overlay for your Windows user (no admin rights) with Start menu and Desktop shortcuts, and fetches the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) and the WebView2 Runtime if either is missing. New versions then install with **one click** from the tray menu.
- **`PandoraOverlay-vX.Y.Z-win-x64.zip`** is for people who prefer a folder of their own: unzip it anywhere, or over an older copy. It updates itself with one click too. Start it with `Pandora Overlay.exe` at the top of the folder; an old `PandoraOverlay.exe` left from before 1.30 can be deleted.

Or build from source as described below. Your settings, waypoints and cookie live in `%AppData%\PandoraOverlay`, whichever form you use — see [Installing and updating](#installing-and-updating).

Windows will likely warn about an **unknown publisher** the first time you run a freshly downloaded installer or zip — the releases aren't code-signed. One-click updates don't trigger that warning again. See [Troubleshooting](#troubleshooting) for the quick fix.

## Requirements

- Windows 10/11, x64
- The [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) to run a release (the installer fetches it when it is missing; the zips don't)
- Microsoft's [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) for the sign-in window — part of Windows 11 and installed with Edge on Windows 10, so it is almost always there already (the installer fetches it too when it is missing)
- .NET 8 SDK (`winget install Microsoft.DotNet.SDK.8`) — only needed when building from source
- An Isla Pandora account, logged in via Discord on islapandora.eu
- The Isle running in **borderless windowed** mode (overlays cannot draw over exclusive fullscreen)

## Build

```
cd PandoraOverlay
dotnet build -c Release
dotnet test   # optional — runs the unit tests
```

The exe lands in `bin\Release\net8.0-windows\PandoraOverlay.exe`.

A build of your own runs, but it can't get your stats, location, friends or Prime check. Since October 2026 the website's protection lets only the released overlay through to those, with an access key the website team gave it. That key is kept out of this repository. Everything else works.

## First-run setup

1. Run `PandoraOverlay.exe` — the settings window opens on its Account page.

   ![The Settings dialog on first launch, Account page: the amber "Not signed in" line, the blue "Sign in with Discord" button with three lines underneath on what happens, and "Changes apply as you make them" beside the Close button at the bottom](docs/setup-settings.png)

2. Click **Sign in with Discord**. A small window opens with the website's own Discord login: log in there the way you always do — password, or scan the QR code with the Discord app. The window's address line is read-only and always shows where you are (`discord.com` while you type), and your password goes to Discord, never to the overlay. Only islapandora.eu and discord.com can open in that window; any other link opens in your normal browser.
3. When Discord sends you back to islapandora.eu, the overlay takes the website session, checks it once and closes the window — "Signed in as …". That's it: the overlay connects immediately, no restart needed. Close the settings window when you're done (✕, **Close** or Esc): everything in it applies as you change it, so there's nothing to save.

   ![The sign-in window's final screen: a green tick, "Signed in as Dave94Punk", "Steam account linked ✓ · the overlay is connected", three lines on what is kept and what is not, and "This window closes in 10 s…"](docs/setup-signed-in.png)

   If your Steam account isn't linked to your website account yet, the same screen says so and shows your LinkID: type it in the game's local chat once, and the overlay finds your dino on its next update. No new sign-in needed.

You can reopen settings any time: right-click the tray icon → **Settings…**, or press the edit-mode hotkey (**Ctrl+F1** by default) and use the control panel's Settings button. The Account page then shows who is signed in, with **Sign in again** (another account, or after a long break) and **Sign out** (which also logs you out on the website).

What is kept is only the website session, encrypted with **Windows DPAPI** (scoped to your Windows user account) and stored in `config.json` as an opaque blob — it never sits readable on disk, and copying the file to another machine yields nothing usable. Your Discord login is not kept at all: the sign-in window browses in private and forgets it when it closes. The session rolls forward automatically: every response renews it, and the overlay re-encrypts and saves the refreshed value on exit, so this is a one-time setup unless you sign out or stay away for about a month — then the stats panel says "Session ended" and the tray menu offers **Sign in again…**.

## Usage

### Basics

- The overlay starts **locked**: click-through, no focus stealing, invisible to Alt-Tab.
- On a fresh install the panels come up in **two columns**, starting just under the game's own top HUD readouts: the Prime tracker at the top-left with the Activity feed under it, the minimap at the top-right with the stats panel under it. The minimap and Prime tracker are the same size, as are the stats panel and Activity feed, so the columns match. Drag anything anywhere afterwards; **Reset positions** in Settings → General puts them all back (sizes stay as you set them).
- The edit-mode hotkey (**Ctrl+F1** by default; **Ctrl+F7** on a copy updated from 1.37 or older) toggles **edit mode** — the panel borders turn orange, you can drag them anywhere, and a **control panel** appears (bottom-center by default, draggable like everything else) with its buttons in one row, grouped by widget: **Settings**, then **Stats** (Show/hide, View), **Minimap** (Show/hide, and **Layers**, a menu for the map view, the heatmap and the area borders), **Prime** (Show/hide, Check), **Activity** (Show/hide) and **Pack** (Show/hide), and finally **Lock** and **Exit** at the right end. The hotkey (or Lock) locks everything back, and so do Esc and a click on the game outside the panels. Positions are remembered, and the panels never change size or move between modes.

  ![The edit-mode control panel in the Pandora theme: Settings, then the Stats, Minimap (Show/hide and Layers), Prime, Activity and Pack button groups under small captions, Lock and Exit at the right end, and the hint line underneath](docs/control-panel.png)

- While dragging, panels **snap** to the screen edges, a small inset from them, and to each other — **guide lines** light up along whatever you snapped to (orange = screen, blue = the other panel). Hold **Alt** while dragging for pixel-perfect free placement.
- You can't lose a panel off-screen: locking edit mode (or restarting the app) pulls every panel fully back into view — dragging itself stays free, so moving panels to another monitor still works.
- **Ctrl+F4** hides/shows the whole overlay without quitting — for screenshots and cutscenes; polling continues, and the app always starts visible. Optionally the overlay also **hides itself while you aren't spawned in** (Settings → "Hide the overlay while not in-game"): after about 30 seconds of the spawn menu, a server restart or the game being closed, every widget disappears, and it's back on the first update that sees you in-game (that can trail your spawn by a few seconds). Ctrl+F4, the tray, edit mode or Check Prime bring it back sooner, for another 30 seconds or so (edit mode itself never hides); the tray tooltip reads "hidden until you spawn" meanwhile. Off by default — it's meant for people who start the overlay with Windows. **Ctrl+F5** flips the stats panel between its Survival and Combat views, **Ctrl+F6** flips the minimap view, **Ctrl+F7** flips the minimap's heatmap layer, **Ctrl+F8** runs a Prime check, **Ctrl+F9** applies your favourite skin (see [Patreon skins](#patreon-skins)) and **Ctrl+M** opens the map of the whole island, all without entering edit mode.
- **The default keys follow the F-row's blocks:** F1–F4 the overlay itself (edit mode, hide/show), F5–F8 the widgets in the control panel's order, F9 the website, and M the map. The gaps are the game's and Steam's (F2 recording, F10 hide HUD, F11 windowed/fullscreen, F12 Steam's screenshot): the game sees the F-key even with Ctrl held. All eight are rebindable in Settings → Hotkeys. Updating from 1.37 or older keeps the keys you had (edit mode Ctrl+F7, minimap view Ctrl+F5, heatmap Ctrl+F6, stats view Ctrl+F9, and the skin key on Ctrl+F1); **Use the default keys** on that page switches to these.
- Only one copy runs at a time — launching a second shows a notice and exits.

### Tray icon & settings

- A **tray icon** in the notification area is always available: right-click for Edit mode, Hide/show overlay, Settings, Server rules, and **Exit** (double-click toggles edit mode). The menu is kept short on purpose: it holds what must work while the overlay is locked or hidden; showing or hiding individual widgets is done from the control panel, and mid-game actions such as Check Prime have a hotkey instead. Alerts appear at its top when there is one: an update, a hotkey another program holds, or **Sign in again…** once the website session has ended. Since the overlay has no taskbar presence, the tray menu is the easiest way to quit. Hovering the icon shows your live stats (dino · health · growth) at a glance.
- **Settings** (tray → Settings…, or the control panel in edit mode) gathers everything configurable, as pages picked from a list on the left: Account (the sign-in), General (start with Windows, hide while not in-game, the look — background opacity, the attention fade, Reset positions — the click sounds and the optional chimes), Themes, Hotkeys, Widgets (the stats panel, the Prime tracker, the Activity feed, the control panel and the Games window, each with its own Scale slider, 75–150%, so you can size each one independently), Maps (the minimap with its own Scale slider, and the trail both maps share), Waypoints, Route and Friends (which also holds the Pack widget's options: its Scale slider, who it shows, its frame and its rows); then the website's pages, Skins, Dino storage and Server rules; and About (the version, updates, where your settings live, the log, links). Every change applies as you make it: there is no Save button. ✕, **Close** or Esc closes it, and so does a click on the game, so it is never in your way in a fight.
- **Themes** (Settings → Themes) choose how the overlay looks. **Default** is the look the overlay has always had. **Isle** is the game's own look: the Montserrat font, dark glass and cyan accents, square frames with lit corners, and hexagons, with every bar cyan until health, hunger or thirst drops under 25% and turns red. **Pandora** is the islapandora.eu website's own look: its fonts (Rajdhani, with Orbitron for titles), near-black glass and the website's orange, with an orange line along the top of every frame, every bar orange until health, hunger or thirst drops under 25% and turns red, and "Prime Elder" in gold. **Nightshade** is a moody violet and black look: Cinzel titles over the rounded Nunito font, soft frames with a pink light on two corners, round controls, every bar violet until health, hunger or thirst drops under 25% and turns red, and "Prime Elder" in pink; its text is drawn 3% smaller than in the other themes, so it fits the widgets, which never change size. **Herbivore** is a calm forest look: moss green and cream on dark glass, the rounded Nunito font throughout, soft frames that glow only in edit mode, round controls, every bar moss green until health, hunger or thirst drops under 25% and turns red, and "Prime Elder" in honey amber; like Nightshade's, its text is drawn 3% smaller. **Carnivore** is blood and bone: a deep crimson on near-black glass with bone-white text, the Rajdhani font throughout, cut corners and hexagons with a crimson light on two corners of every frame, every bar crimson until health, hunger or thirst drops under 25% and turns bone-white, and "Prime Elder" in old gold. A theme applies the moment you click it, to every widget and to Settings itself, and changes no size, position or wording: where a theme's font runs wider and out of room, the line ends in "…".
- On launch the overlay checks GitHub once for a **newer release**. If there is one, a card in the middle of the screen shows what's new with an **Install and restart** button, and the tray menu offers it too. Nothing installs without your click, and offline it stays silent. See [How do I update?](#installing-and-updating)

### Stats panel

![The stats panel in edit mode: a male Deinosuchus at 62% growth with "~47m to Adult" in the header, the four stat bars — health 92%, stamina 64% with "~64s", hunger 30% with "~50m", thirst 88% with "~58m" — the three dim fracture badges, and the live status line](docs/stats-panel.png)

- The stats panel can be **hidden** entirely (control panel → Stats → Show/hide) — the app keeps running from the tray, and hotkeys and the minimap stay live. Its size is adjustable with the Scale slider in Settings → Widgets.

- The health, hunger and thirst bars **pulse** when they drop below 25% (stamina doesn't — it drains by design every sprint). The three **fracture badges** (HEAD, BODY, LEGS) are always on the panel, dim until that part is actually fractured.
- Every widget is one of **two sizes**: the minimap and the Prime tracker share one, the stats panel and the Activity feed the other, all the same width, and the Pack takes either, your choice; nothing on them can change their size while you play. That is what keeps docked layouts docked.
- After about five minutes of play, the growth readout gains an **estimated time to your next growth stage** ("64% · ~1h 20m to Adult"; juvenile from 25%, subadult from 50%, adult from 75%, elder at 100%), measured from your current growth speed — it's in-game time, and it adapts to server growth events and buffs. A fully grown dino reads "Elder". If growth stalls while you're spawned, the readout turns amber and shows "paused".
- The hunger and thirst bars show an **estimated time left** ("~40m") at the tip of the bar's fill once a stat has under about an hour to go, measured from how fast it is draining right now; it's back right after you eat or drink. It needs about three minutes of play first. Don't want it? Untick "Show time left on the hunger, thirst and stamina bars" in Settings → Widgets.
- The stamina bar has a **timer** of its own, and it reads both ways: while stamina is draining (a sprint, a swim) it shows how long until it's empty ("~25s"), and while it's recovering it shows how long until it's full ("full ~40s"). It appears about six seconds into a steady run of either and disappears the moment stamina holds still, so it's never a stale number. The same Settings checkbox as the hunger and thirst labels turns it off.
- The health bar has a **timer** too, both ways: while your health climbs it shows how long until it's full ("full ~14m"), and while it falls steadily, by similar small amounts poll after poll, how long until it's empty ("~3m"). The climb shows about six seconds in; a fall needs about twelve seconds of steady drops and no sudden drop in the last 30 seconds, so a fight's hits never put a number on the bar. Like the hunger and thirst labels it shows only under an hour to go, in both views, and the same Settings checkbox turns it off.
- **Two views, Survival and Combat:** press **Ctrl+F5** (or **View** in the control panel's Stats group) to flip between them. Survival is everything above. Combat keeps health, stamina and the fracture badges and swaps hunger and thirst for two fight readouts: **Damage**, the health you have lost in this fight as a red bar that grows with every hit (bleeding counts, healing doesn't take it back, and it clears 30 seconds after the last hit), and **Speed**, your current speed in km/h. The top-right corner, where Survival shows growth, reads **Wounded** once your health is under 50% (the game's own term) and "Healthy" otherwise. The rows keep their size and place, so nothing moves when you flip, and the panel's footer names the view you are in. Settings → Widgets picks which view it starts in. Readings arrive once per poll (every 3 seconds by default), so treat them as a readout, not a hit counter.

  ![The stats panel in its Combat view: "Healthy" in the top-right corner, health 86%, stamina 100%, a short red Damage bar at 10%, Speed 0 km/h, the three dim fracture badges, and "combat view" at the right end of the status line](docs/stats-combat.png)

- The growth readout **blinks for a few seconds when you reach a stage** — 25% juvenile, 50% subadult, 75% adult, 100% elder. Two optional **chimes** (Settings → General → Sounds, both off by default) play the Windows "Exclamation" sound: one when hunger or thirst drops under 20% (repeated every five minutes while it stays there, re-armed once you've eaten or drunk), one at those growth stages. Made for AFK growing, where a slow stat is easy to miss while alt-tabbed.
- Optional **attention fade** (Settings → General → "Fade idle panels to …", off by default): while all is well the stats panel, the Prime tracker, the Activity feed and the Pack sit at a faded opacity you choose (20–80%), and come back to full when something is worth a look. For the stats panel that is a stat under 50%, a fracture, damage taken, hunger or thirst with under 15 minutes left (in the Combat view instead: health or stamina under 75%, a fracture, or a fight still showing on the Damage row; flipping the view always lights the panel for a few seconds); for the Prime tracker a check in flight, a fresh result, the cooldown ending, or the "as a different dino" cue appearing (each lit for about half a minute); for the Activity feed a new line (also about half a minute); for the Pack a watched friend in trouble (see [Pack](#pack)). The minimap never fades, and edit mode always shows everything in full. The fade works on top of the background opacity slider, so it can only make a panel fainter than your usual look.
- Status-line states you'll see:
  - `Not in-game` — you're logged in but not spawned on the server (or the server is restarting). While you aren't spawned the overlay checks less often — every 15 seconds, and once a minute after ten minutes (the status line says so) — so a fresh spawn can take that long to show up. Entering edit mode, un-hiding the overlay or pressing Check Prime makes it look right away.
  - `Disconnected · retrying (…)` — a network or site problem; it keeps retrying (less often once the failures pile up). The brackets say which: `no connection`, `no answer`, `blocked by the website`, `website error 502` and so on (see [Troubleshooting](#troubleshooting)).
  - `Session ended · sign in again from the tray` — the website no longer accepts the session (you signed out there, or it expired after about a month away); the tray menu has a **Sign in again…** entry, and polling waits for it.
  - `Not signed in` — nothing stored yet; open Settings (tray icon → Settings…) and sign in.

### Minimap

![The minimap in edit mode: the player-centered view of a lake with the orange player arrow and a tracked waypoint's ringed diamond, the scale bar and the heading and speed pill in the corners, and the footer showing "centered · 6× · ◆ North Lake · 257 m"](docs/minimap.png)

- The **minimap** is a separate window sharing the same edit mode: drag it independently, show or hide it from the control panel. Your arrow glides between updates and rotates with your facing. It adds zero extra requests — both windows feed off the same poll.
- Two views, toggled from the control panel's **Layers** menu (Island view or Centered view; or **Ctrl+F6** any time): the whole island (default), or **player-centered** (north-up, the map pans under a fixed arrow). In the centered view the mouse wheel zooms (1.25–6×) while in edit mode. Both the view and zoom are remembered (and also editable in Settings), and the footer under the map always shows the active view (and zoom).
- A **breadcrumb trail** draws the path you walked over the last 30 minutes (Off / 10 / 30 / 60 min in Settings → Maps, for the minimap and the map alike), fading with age — handy for finding your way back to water, a nest or a body. It's drawn from the positions the overlay already receives, and the last hour of it is kept whatever the setting, so switching it on or making it longer shows where you've already been. It lives only for the session, and starts over when you die or switch dino; a relog on the same spot keeps it.
- A **scale bar** in the bottom-left corner shows a round real-world distance ("500 m", "2 km") for the current view and zoom. Untick "Show scale bar" in Settings to remove it.
- **Waypoints** are drawn on the map as small dots in their colours; the one you're **tracking** is a ringed diamond, and in the centered view it sticks to the panel edge pointing the way when off-screen. The footer follows it by name with the distance and, while you're actually heading for it, an ETA at your current pace ("◆ Nest 1.2 km · ~6 min"); with nothing tracked it follows the nearest one. A thin dashed line in the waypoint's colour runs from your arrow to it (in the centered view, to the edge marker when it is off-screen), and a friend you track gets one in their colour too; untrack and the line goes. See **Waypoints** below.
- A **heading and speed** pill in the bottom-right corner shows your compass heading and km/h, measured from your last few positions. Untick "Show heading and speed" in Settings to remove it.
- An **area name** in the top-right corner tells you which part of the island you are in ("Highland", "Delta", "Swamps"), worked out from your own position on a map of 27 areas that ships with the overlay — no extra requests. The names are the community's, from [VulnonaMAP](https://vulnona.com/game/map/)'s labels; the borders between them are the overlay's own estimate, because nobody publishes official ones, so near an edge take the name as a rough guide ([see the area map](docs/area-map.jpg)). The name only changes once you are about 25 m inside the next area, so it doesn't flicker while you walk along a border, and the pill blinks briefly when it does. In edit mode, move the cursor over the map and the pill names the area under it instead, in orange. Where no area is named, out at open sea, it reads "Uncharted", dimmed; while you are not in game it is hidden. Untick "Show the area you are in" in Settings to remove it.
- **Area borders** (optional, off by default): **Areas** in the control panel's **Layers** menu draws thin dark lines around every area, over the map in both views, and over the heatmap too. Lines only, so the terrain stays readable, and every area is a closed shape: the lines also run through the water, where an area's coastal strip or a bay ends. The area you are in gets a soft light outline on top, so you can see how far it reaches, and in edit mode the area under the cursor is outlined in orange. Handy in the island view for learning where the areas are.
- **Friends** who are in game and sharing their location appear as smaller arrows in their own colours, turning with their heading. See **Friends** below.
- **Activity heatmap** (optional, off by default): press **Ctrl+F7** any time, or **Heatmap** in the control panel's **Layers** menu, to overlay the server's live heatmap — the same activity spots the website shows, at the website's own 55% strength, in both views. Only the coloured heat is taken from the website's picture: the map keeps its colours and turns grey just under the busy spots, so even a quiet one stands out from the forest. It refreshes once a minute while a map shows it, never more often, whatever you press; the image is public, so your login cookie is never sent for it. If the server disables the heatmap, or the website starts drawing its picture so that the heat can't be taken out of it, the layer quietly disappears until it can show again.

### Map

![The map zoomed in on the island's south-west with every zone shown: large green migration zones, one with a dashed edge, red patrol-zone circles and pink sanctuaries over the terrain; the Layers menu open at the top right with Areas, Names, Migrations, Patrol zones and Sanctuaries ticked and "From VulnonaMAP · game 0.21.720-0.21.772" at its foot; the cursor in South Plains, outlined, with the readout "South Plains · Migration zone · 4.3 km from you"](docs/map.jpg)

- Press **Ctrl+M** and a **map of the whole island** opens large in the middle of the screen, over the dimmed game; the widgets step aside while it is open and come back as they were. It opens on the minimap's monitor, fitted to the land.
- It takes the mouse while it is open, so your dino stands still (the game itself doesn't pause): **scroll** to zoom around the cursor, **drag** to move the map, **Space** centres it on you. **Ctrl+M** again, **M**, **Esc**, a click on the dimmed area or switching to another window closes it, and the game has the mouse back.
- The **Layers** menu at the top right picks what it shows: **Areas** (the borders, with your own area outlined), **Waypoints** (every waypoint ticked Show, plus the tracked one), **Friends**, **Trail**, then a tick for each kind of name: **Area names** (they show without the borders too), **Waypoint names** and **Friend names**, the first two spaced so they don't run into each other; then **Heatmap** and the three kinds of **zone**. A tick acts at once and the menu stays open until you click elsewhere or press Esc. The ticks are the map's own, apart from the minimap's, and remembered. Heatmap and the zones are off until you turn them on (Ctrl+F7 flips the heatmap while the map is open); the others start on.
- **Zones:** where the game's **migration zones**, **patrol zones** and **sanctuaries** can be, each kind with its own tick and colour (green, red and pink, as on the website's map); mass migrations have a dashed edge. The game decides which zone is active for you and nothing outside the game can see that, so the map shows every zone, never just the active one. The shapes come from the community-made [VulnonaMAP](https://vulnona.com/game/map/) (the menu names the game versions they were mapped for) and ship with the overlay; the minimap doesn't show them.
- **The island picture** under the map and the minimap is the community-made [VulnonaMAP](https://vulnona.com/game/map/)'s Gateway map for game 0.22, redrawn to line up with the positions the website sends. It ships with the overlay, which never contacts VulnonaMAP, and is refreshed when the island changes. Thanks to its makers.
- The header says which area you are in. Point at a spot and a small readout names the waypoint, friend or area under the cursor, the zones there, and how far it is from you.
- **Right-click** gives the minimap's waypoint menu: Waypoint here, Track, Copy this spot, Copy my position, Paste waypoint, and the [route](#route)'s entries. Waypoints, the route, tracking and the trail are shared with the minimap, so whatever you do on one shows on the other: the waypoint and the friend you track get the same dashed line from your arrow here too.
- The map adds no new kind of request: the heatmap and the friends list are fetched for it only while its Heatmap or Friends tick is on, at the same pace as for the minimap, and the zones need none. The key is rebindable in Settings → Hotkeys (the "Map" box).

### Waypoints

- A **library of up to 256 named places**, each with one of twelve colours, kept in `waypoints.json` in your settings folder. Sanctuaries, patrol zones, nests, water, "lots of AI around here": whatever you want to find again.
- **Adding one:** right-click the minimap in edit mode and pick **Waypoint here**. It's named after the area it's in ("Delta", then "Delta 2" for the next one there; "Waypoint 7" out at sea) and tracked straight away; rename and recolour it in Settings → Waypoints. Right-clicking on an existing marker offers **Track / Copy / Remove** for that one. In edit mode, hovering a marker shows its name in the footer.
- **Managing them:** Settings → Waypoints lists every waypoint: click the dot to cycle its colour, edit the name, tick **Show** to draw it or not, pick **Track** (click the tracked one again to untrack), ✕ to delete. Changes apply at once; "Delete all" and a pack's ✕ ask twice.
- **Keeping the map readable:** Settings → Maps → Waypoints chooses what the minimap draws — all visible ones, only the tracked one, or the nearest ten. The tracked one is always drawn.
- **Share a spot** from the map menu: "Copy this spot" puts the point you right-clicked on the clipboard as a short code like `pandora:62,-3168`, "Copy my position" does the same for where you are, and "Copy Nest" on a marker includes its name (`pandora:62,-3168 Nest`). "Paste waypoint" turns a code someone sent you into a new, tracked waypoint, named from the code if it carries a name, else after the area it lands in. The code is a snapshot of a position, nothing is tracked live and nothing goes to the site.
- **Sharing a library:** Settings → Waypoints → **Export…** writes your waypoints to a small JSON file (a "pack", named after the file), which you can post on Discord. **Import…** reads one in: waypoints you already have, by id or by the same name within 20 m, are skipped, and the rest arrive **hidden** under their own heading, whose Show checkbox shows or hides the whole pack and whose ✕ deletes it, so a 200-entry pack can't bury your map. Packs are for places that stay put: sanctuaries, patrol zones, migration zones, landmarks, "lots of AI around here".
- **Ready-made packs:** the [`packs`](packs/) folder has five packs to import: the island's place names (26 areas, 27 lakes, ponds and rivers, 27 landmarks and human sites), 18 mud pools and 24 salt rocks. Its [readme](packs/README.md) shows the import step by step. The names and positions come from the community-made [VulnonaMAP](https://vulnona.com/game/map/).
- Your waypoints from earlier versions are carried over as Blue, Green and Purple.

### Route

- A **route** is an ordered list of your waypoints, walked like stops on a GPS: up to 64 stops, and the same waypoint can be on it more than once (water, mud, water). There is one route, kept in `route.json` in your settings folder. It survives closing the overlay, leaving the game and a new life.
- **Building one:** right-click a map (the minimap in edit mode) and pick **Add to route** or **Add as next stop** on a waypoint, or **Add stop here** on empty ground, which makes a normal waypoint named after its area. Or click the **+** beside a waypoint on Settings → Waypoints. It starts with its first stop: nothing to press.
- **On the maps:** the next stop is simply the tracked waypoint, so it has its ring, its dashed line from your arrow, and the footer's distance and ETA, and the footer adds which stop of how many (`Mud flats · 3/5 · 1.2 km · ~3 min`). The later legs are dashed too, a little fainter, each in its stop's colour, and the map numbers the stops. Upcoming stops are drawn even if you have hidden their waypoints. The lines are straight: the overlay knows nothing about the terrain, so it never works out a path or an order for you.
- **Walking it:** get within about 50 m of the next stop and it is marked passed and the following one takes over, with a word in the footer and a line in the Activity feed, plus a chime if you tick it on Settings → General. A fast dino can't run past a stop between updates. Reach the stop after next instead and the one you skipped is passed along with it; a stop further on does nothing. A respawn or a teleport never passes anything along the way. At the end the tracking stops and the list stays.
- **Waiting:** track something else or untrack the stop and the route waits, its lines still drawn. **Resume route** brings it back. A waypoint you mark along the way joins your library without taking the line. Tracking a friend has its own line and doesn't touch the route.
- **Settings → Route** lists the stops, passed ones dimmed. **Drag** a stop to move it: the list shows the order you'd get as you carry it, and Esc calls it off. **Click** a stop to go there next, which also undoes a wrong pass. ✕ takes a stop off the route, never the waypoint off your library. **Restart** walks it again, **Clear** asks first. **Skip** is on the map's right-click menu; here, click the stop after it.
- **Sharing one:** **Copy** on the page, or **Copy route** in the map menu, puts one spot code per line on the clipboard, passed stops included, so a route can go in a chat and be read and edited there:

  ```
  pandora:62,-3168 Nest
  pandora:1800,400 Delta Pond
  pandora:-900,1200 Old Ford
  ```

  **Paste** replaces your route, after asking if you have one, and starts at its first stop. A waypoint you already have, by the same name within 20 m, is used as it is; the rest arrive **hidden** under their own **Shared route** heading on Settings → Waypoints, whose ✕ deletes them all, and take your library's next colours, since the code carries none. If your library can't hold them, nothing changes. It all happens on your PC: a route never goes to the site.

### Prime tracker

![The Prime tracker: "Prime Elder" status, the ten conditions as a ✓/✗ list, and the footer showing "Checked 16:01 · Deinosuchus" and "check available"](docs/prime-tracker.png)

- The **Prime tracker** is a third widget (top-left by default, draggable like the others) showing your Prime status and the server's ten Prime conditions as a ✓/✗ list — the same result as the website's "Prime Check" box. 5 of 10 are needed for Prime.
- It never checks by itself. Press **Ctrl+F8** any time (rebindable in Settings), or **Check** in the control panel's Prime group. The server enforces a cooldown between checks — 5 minutes normally, shorter with some supporter ranks — so after each check the overlay asks the server for *your* cooldown, counts it down in the widget, and remembers it across restarts. A click during the cooldown sends nothing. You need to be spawned in for a check to work.
- The last result stays on screen with the time it was taken and the dino it was taken as, and it survives restarts. If you have switched dino since, that line turns amber as a reminder that the list is about your previous one. After a check, conditions that changed since the previous result stand out — a newly met one in bright text, a lost one in amber — until the next check. When the cooldown runs out, the footer blinks briefly.
- Hide or show the widget with **Show/hide** in the control panel's Prime group. Its size has its own Scale slider in Settings → Widgets (75–150%).

### Activity feed

![The Activity feed: "1 of 3 friends in game" in the header, then "In game: Zoro" and the lines "Thirst under 20%" and "Hunger under 20%" with orange dots](docs/activity-feed.png)

- The **Activity widget** (a fourth panel, docked under the Prime tracker by default) is a feed of the last ten minutes: each line reports something that just happened, newest at the top, fading as it ages. Every other cue on the overlay is momentary — the growth readout blinks, a chime plays once — so this is the one you can read after a fight or when you come back to the keyboard. With friends' events included, its header also says how many friends you have and how many are in game.
- **Your friends' events** (on by default): a friend spawned in ("spawned as Deinosuchus 42%"), left the game, started a fresh dino of the same species, switched dino, reached a growth stage, took a fracture, came within 200 m of you, or joined or left your list. Several friends leaving at once (a server restart) become one line, and "left the game" is worded neutrally on purpose — from outside, a logout, a restart and a death look the same.
- **Your own events**, always: you spawned in or started a fresh dino, reached a growth stage, dropped under 20% hunger or thirst (with the time left), took a fracture, and each Prime check as what *changed* — "Prime · now met: Visit 2 Migration zones" — or a one-line summary when nothing did. "Entered Highland" appears when you clearly cross into another named area of the island (at most one such line per half minute), and a spawn line says where it happened ("You spawned as Deinosuchus 42% · Delta"; a friend's too, if they share their location). Untick "Name the island's areas" in Settings → Widgets to stop both. An optional line for damage taken (a drop of 5% or more, at most one per half minute) is off by default, since a long fight would fill the feed. Friends' events are the extra: "Include friends' events" in Settings → Widgets is on by default; untick it and the widget is your own log alone, and no friends list is fetched for it.
- Your lines carry an orange dot (your arrow's colour), a friend's their own colour. When nothing recent happened the first line names who is in game. The widget shows six lines and keeps one size; its Scale slider is in Settings → Widgets.

### Pack

- The **Pack** shows your friends playing the same dino as you: a row each, with their **health, stamina, hunger and thirst**. **It starts off:** to turn it on, press **Ctrl+F1** for edit mode and click **Show/hide** in the control panel's **Pack** group. It then appears under the stats panel, and is dragged, snapped, scaled and faded like the other widgets.
- It follows the website's own Friends stats panel: a friend gets a row while they are in game, share their location and play exactly your dino. Friends on another species, or hiding their location, aren't listed. While you aren't spawned in it reads "You're not in game".
- **Who:** all your friends on your dino, with nothing to set up. Or pick them: choose **Only ticked** on Settings → Friends and tick **Watch** beside the ones you want, as many as you like (or right-click a friend's arrow on a map and pick **Watch**, and **Unwatch** later).
- When more friends are on your dino than the widget holds, the **nearest** ones fill it and the last line says "+3 more". A friend on screen keeps their row until another is about 100 m nearer, so nobody flickers in and out at the edge, and the rows are listed by name, so they don't swap places while your pack moves. A friend who leaves keeps their row as "Not in game" for five minutes, so the rows under it don't jump mid-fight; back within it, the row goes live where it was. The widget never scrolls and never changes size.
- **Full** rows show the name line with the health percent, then the four stats as thin bars with their names over them; **Compact** rows are one line, health only, with the fracture badges (H, B, L) and the percent. The **Small** frame (the Activity feed's size) holds 2 full rows or 5 compact ones, the **Large** frame (the minimap's) 5 or 11. Who it shows, its frame, its rows and its own Scale slider are on Settings → Friends, under the list.
- With the attention fade on, it lights up while a shown friend's health is under half or they have a fracture, and for a few seconds after their health drops into a lower quarter. No chime.
- Turn it on or off with the control panel's **Pack** group; when it shows only ticked friends and none is ticked, there is no Pack at all and that button is greyed. Ticking Watch never turns it on by itself. While it is off it costs nothing; on, it adds no request of its own: it shows the friends list the overlay already fetches (see [Friends](#friends)), and uses positions only to pick the nearest, never shown.

### Friends

- On the **minimap**, friends who are in game appear as smaller arrows in their own colours. Right-click one in edit mode to **Track** them (a ring on their arrow, and the footer shows their name, distance and ETA — the same way it follows a tracked waypoint) or to drop a **Waypoint at** their position. In edit mode, hovering a friend's arrow names them in the footer.
- An optional **chime** (Settings → General → Sounds, off by default) plays the Windows "Exclamation" sound when a friend spawns in, whether or not the Activity widget is on screen.
- **Settings → Friends** lists everyone on your friends list, in-game friends first: click the colour to change it (each friend gets a stable default colour), type a **nickname** that only you see, untick **Map** to keep a friend off the minimap or **Feed** to mute their lines, tick **Watch** to pick them for the [Pack](#pack) (when it shows only ticked friends), and pick **Track**. The "Last seen" column shows when the overlay last saw them in game and, on hover, as what. Your choices live in `friends.json` in your settings folder; adding, removing or blocking friends, and hiding your own location, are done on the website ("Manage on islapandora.eu" opens the page).
- Privacy works the way the website's does: a friend who turned on "hide my location" is counted as in game but never drawn, and you appear to your friends exactly as you do on their live map. The overlay only ever reads the friends list; it never sends friend requests or changes any setting there.
- Cost: while the Activity widget includes friends' events, the minimap draws friends or the Pack is turned on, the friends list is fetched every second update while you play (every 6 seconds at the default pace) and once per idle check while you aren't spawned — less often than the website's own live map does. Untick "Include friends' events" and "Show friends on the minimap", and leave the Pack off (it starts off), to send no friends requests at all. The Pack adds no request of its own: it shows the same list.

### Patreon skins

- **Settings → Skins** shows the Patreon skins of your islapandora.eu account as tiles, the way the website's [Patreon page](https://islapandora.eu/patreon) lists them: a picture, the name, the tier that unlocks it and its seven colours. Skins your tier doesn't include are dimmed and marked locked; choose **All** to see them, **Available** to hide them, or type in the search box.
- **Applying one:** click **Apply** on a tile and it turns into six buttons, **A** to **F**: the pattern. Clicking a letter applies the skin to the dino you are playing, and it shows in game after 5–10 seconds. You have to be spawned in. Hover a picture for a larger preview.
- **Apply acts at once.** It presses the same button as the website does. It is the only thing in the overlay that changes anything in the game, and it only ever happens for your click, or your press of the skin hotkey.
- **The cooldown is the server's** (about 15 minutes between skins). The page tells you how long ago you last applied one; if you are too early, the server's own answer is shown. What your tier unlocks is decided by the server too.
- **Your favourite, per species:** the ☆ in a tile's picture corner makes that skin your favourite for the dino you are playing. It opens the tile's A–F row in gold: pick the pattern, and nothing is sent, so it costs no apply. The favourite's tile shows ★ and its letter (click it to clear), and the top of the page offers **Apply your favourite**. Each species keeps its own. (This replaced "Apply again", the skin you last applied, in 1.38.)
- **Ctrl+F9 applies your favourite without opening Settings** (Ctrl+F1 on a copy updated from 1.37), the moment you spawn as that species: one key, with the same rules (spawned in, a few seconds between applies, the server's cooldown). What happened shows on the stats panel's status line until the next update. With no favourite for this dino, nothing is sent. Rebind it in Settings → Hotkeys.
- A successful apply is noted in the [Activity feed](#activity-feed).
- Cost: the list is fetched when you open the page and reused for ten minutes (Refresh asks again). The website's pictures are large, several MB each, so a picture is only downloaded once its tile is on screen, and a small copy is then kept in the `cache\skins` folder of your settings folder for 30 days: reopening the page downloads nothing you have already seen. **Reload pictures** discards those saved copies, for the rare case that the website replaced a picture: each one is then downloaded again when its tile is next on screen, and the picture you already see stays until the new one arrives. Nothing is fetched while the page is closed, and deleting the `cache` folder is harmless.

### Dino storage

![The Settings dialog on the Dino storage page: "3 of 6 slots used", a Deinosuchus named "Old Grumpy" opened in place with its Prime, Elder ×1 and 5 mutations badges, its vitals as bars, its mutations, and on the right the island map with a blue diamond where it was stored, "Delta · 2.9 km away", and the Waypoint here, Rename… and Delete… buttons](docs/dino-storage.png)

- **Settings → Dino storage** shows the dinos stored on your islapandora.eu account, the way the website's [Extras page](https://islapandora.eu/extras) lists them: species, sex, the name you gave it, when it was stored, its growth and stage, and the website's badges (Prime, elder stacks, mutations, compensated). The title row says how many of your storage slots are used.
- **Click a dino** to open it in place: its vitals, its mutations (regular, parent and elder), and where it was stored, on the island map with the area's name and, while you are in game, how far it is from you. One dino is open at a time; click it again to close it.
- **Waypoint here** adds a waypoint named after the dino where it was stored and tracks it on the minimap. It is added at once and shows up on the Waypoints page too.
- **Rename…** changes its name and description; **Delete…** asks once more ("Can't be undone.") before it removes the dino. Both act at once: they send the same requests as the website's own buttons, and only for your click.
- Storing and retrieving a dino aren't on the website, so they aren't in the overlay either.
- Cost: the list is fetched every time you open the page, just as the website fetches it every time you open its Extras page, and again when you press **Refresh**. Nothing is fetched while the page is closed.

### Server rules

![The Settings dialog on the Server rules page: the pack-limits card with Herbivore, Carnivore and Omnivore columns and "Deinosuchus 2" highlighted in orange, the start of the numbered rules below, the "copied 2026-09-29" stamp, and buttons to islapandora.eu/rules and the Discord](docs/server-rules.png)

- **Settings → Server rules** (or the tray's **Server rules…**, which opens straight there) shows Isla Pandora's pack limits per species, with your current dino's limit highlighted, and the numbered server rules — so "can we run five Ceratos?" is answered without alt-tabbing.
- It's a dated copy of the website's rules page, kept with the app; the page says when it was copied and links to the site and the Discord. As the website itself notes, the rules on the Discord have priority. The site has no rules API yet, so the copy is updated with the app; if one appears, the overlay will fetch it instead.

### Games

![The Games window in the Pandora theme, Hatchling's Run page: a hex island of forest, plains, water and rocks with a Pachycephalosaurus hiding in the forest and three predators near it, and on the right its health, food and water bars, the moves Walk, Sneak and Sprint, Eat, Drink and Rest, the turn order, and Leave this run; the header holds "‹ Games", the speaker, − and + with the volume pips, and ✕](docs/games.png)

- Something to do while your dino grows. **Ctrl+J** opens the **Games** window over The Isle, with a grid of games. **Esc**, **J**, ✕ or a click on the game closes it, and it opens again where you left off. Its size has its own slider on Settings → Widgets.
- **Hatchling**, the first game, is a turn-based roguelite: raise a hatchling to Adult on a hex island while predators hunt it, as any species you have unlocked. Lineage traits carry over between runs, there are five danger levels and 24 achievements, and the **Guide** tab explains every rule and term.
- **Growing pays.** Growth the overlay sees on your real dino earns amber in Hatchling and unlocks that species there, and a species you haven't grown in a while earns more. There is nothing to buy, ever, and nothing counts down or asks you to come back.
- The games see only your dino's species, gender and growth from the overlay's usual update, and make **no request** of their own. If your real dino's health drops while Games is open, the game pauses and the window warns you.
- Hatchling has its own **sounds**, with a mute and five volume steps on the window's header. Progress is saved in `%AppData%\PandoraOverlay\games`, per Windows user.
- **Click sounds**: a soft click when you click a button, a check or a tab, in Games and everywhere else on the overlay; never for keys or hotkeys. They are on by default: Settings → General → Sounds turns them down or off. In the Games window they also follow its mute and volume.

## FAQ

### Seeing and closing it

**I can't see the overlay. Why?** Go down this list:

1. **Is it running?** Look for its icon in the notification area next to the clock (it may be tucked under the **^** arrow). No icon means it isn't running: start `PandoraOverlay.exe`.
2. **Is it hidden?** **Ctrl+F4** hides and shows the whole overlay, so press it once. The tray icon's **Hide/show overlay** does the same.
3. **Are you spawned in?** With "Hide the overlay while not in-game" ticked (Settings → General), it stays hidden until you spawn; the tray icon's tooltip then reads "hidden until you spawn".
4. **Is the game in exclusive fullscreen?** Nothing can draw over that. Switch the game to **borderless windowed**.
5. **Is that one widget switched off?** Press **Ctrl+F1** and use **Show/hide** in that widget's group on the control panel.
6. **Is it just very faint?** The attention fade (Settings → General → "Fade idle panels to") dims idle panels down to as little as 20%. Raise the slider or untick it.
7. **Did it end up somewhere odd?** Press Ctrl+F1 twice: locking edit mode pulls every panel back onto the screen. **Reset positions** in Settings → General restores the default layout.

**How do I close the overlay?** Right-click its tray icon and pick **Exit**, or press **Ctrl+F1** and click **Exit** on the control panel. It has no taskbar button on purpose, so there is no window to close.

**Why can't I click on it?** That is deliberate: the panels let every click through to the game, so they can never eat one. Press **Ctrl+F1** for edit mode, where you can drag them and use the control panel, then press it again to lock.

**How do I open Settings?** Right-click the tray icon → **Settings…**, or press Ctrl+F1 and click **Settings…** on the control panel. Everything in it applies as you change it; ✕, **Close**, Esc or a click on the game closes it.

**How do I move or resize the panels?** Move: press Ctrl+F1 and drag. Resize: every widget, and the control panel, has its own Scale slider in Settings → Widgets (the minimap's is on Settings → Maps), 75–150%. See [Basics](#basics).

### The numbers

**It says "Not in-game", but I'm playing.** The overlay shows what the website's [live map](https://islapandora.eu/live-map) shows, so check that the page shows your dino: you have to be spawned in on Isla Pandora, not in the spawn menu. If you only just spawned, give it a moment. While you aren't spawned the overlay checks only every 15 seconds, and once a minute after ten minutes; pressing Ctrl+F1 makes it check right away.

**It says "Disconnected · retrying".** It retries by itself, so a short network or site hiccup clears up alone. If the website has stopped accepting your session instead, the line changes to "Session ended" and the tray menu offers **Sign in again…** — one click, log in, and you are back.

**Why are the numbers a few seconds behind the game?** The overlay gets fresh numbers every 3 seconds and deliberately asks no more often than that, out of courtesy to the site. So a hit or a sprint shows up a moment later.

### Is it safe, is it allowed

**Is this allowed?** Yes. It never touches the game: it is a separate program that reads what the website already shows you when you're logged in. The Isla Pandora team has okayed it. See [Fair-play notes](#fair-play-notes).

**Can it see other players?** No. It shows your own dino, and the friends from your islapandora.eu friends list who share their location, exactly as the website's live map does.

**Is my login safe?** The overlay never sees your Discord password: you type it on Discord's own page, in a window that can only show discord.com and islapandora.eu — or you scan the QR code and type nothing at all. What the overlay keeps is the website session: on your PC, encrypted with Windows' own protection for your user account, and only ever sent to islapandora.eu, where your browser sends it too. Your Discord login itself is not kept. The source is open, so anyone can read the sign-in code.

**Will it lower my FPS?** It shouldn't. It is a small separate program that draws a few panels and makes one small web request every few seconds; it doesn't hook into the game or its rendering.

**Does it work on other servers?** No. Everything it shows comes from islapandora.eu, so it only works while you play on Isla Pandora.

**Does it work on Linux, Mac or the Steam Deck?** No, it is a Windows program (Windows 10 or 11).

### Installing and updating

**Do I have to sign in again after a restart or an update?** No. The session is saved and renews itself while you use the overlay. Normally you only sign in again if you sign out, or stay away for about a month — the tray tells you when.

**How do I update?** The tray icon tells you when a new version is out (a single check at launch; Settings → About can switch it off or run it on demand). Since 1.32 that launch check also shows a card in the middle of the screen, once per new version, with what's new and an **Install and restart** button; **Later**, or a click anywhere else, leaves the update in the tray menu. Click **Install and restart** and the overlay downloads the update, closes and comes back on the new version a few seconds later, and a card confirms it once, with what changed. Nothing ever updates by itself. Settings → About's **What's new** shows the notes of the version you are running. (The plain zip without an updater was dropped in 1.32; if you still have one, download the installer or the zip once and it updates itself from then on.)

**Where are my settings?** Since 1.30 in `%AppData%\PandoraOverlay` (paste that into Explorer's address bar): `config.json` with the encrypted cookie, `waypoints.json`, `friends.json` and the skin-picture cache. Before 1.30 they sat next to the app; the first start of a newer version copies them over from there. If yours didn't come over (a fresh install somewhere else), close the overlay and copy those three files and the `cache` folder from the old folder into `%AppData%PandoraOverlay` yourself; Settings → About's **Open folder** opens it. Nothing deletes the old folder: remove it yourself once everything is there.

**Windows warns about an unknown publisher, or blocks it.** Expected when you run a downloaded installer or zip for the first time; one-click updates don't trigger it. See the last two entries under [Troubleshooting](#troubleshooting).

**How do I uninstall it?** Installed: Windows Settings → Apps → Installed apps → Pandora Overlay → Uninstall. From a zip: exit it and delete its folder; if "Start with Windows" is ticked (Settings → General), untick it first. Either way your settings stay in `%AppData%\PandoraOverlay` — delete that folder too if you want them gone.

### More

**How do I get place names, mud pools or salt rocks on the minimap?** Import the ready-made waypoint packs from the [`packs`](packs/) folder: areas, water, landmarks, mud and salt rocks. Its [readme](packs/README.md) shows the steps.

**How do I add or remove friends?** On the website. The overlay only reads your friends list; friends who are in game and share their location then appear on the minimap. See [Friends](#friends).

**A hotkey does nothing, or clashes with another program.** Every hotkey can be changed under Settings → Hotkeys. The box tells you while you press whether a combination is free.

**Where do I ask for help, report a bug or suggest something?** Open an [issue](../../issues/new/choose) here on GitHub; a free account is all it takes (Settings → About → **Report a problem** opens the same page). For a bug, pick **Something isn't working**: the form asks for your version, what happened and the newest log file (see the next question). For anything else, a blank issue is fine. Add a screenshot if you can, never one that shows your cookie.

**Is there a log?** Yes. The overlay keeps a short record of what it did on your PC: connecting, joining and leaving the game, a request that failed, a crash. Settings → About → **Open log folder** shows it (`%LocalAppData%\PandoraOverlay\Logs`). `PandoraOverlay.log` is the current run, and the `-backup-` files are earlier ones. At most ten files of 2 MB are kept, none older than two weeks. It never holds your cookie, names or positions, and the overlay never sends it anywhere; it leaves your PC only if you attach it to a report. **Detailed log**, beside the button, writes more lines, for when you're asked for one.

## Troubleshooting

- **`Session ended · sign in again from the tray`** → the website no longer accepts the session. Right-click the tray icon → **Sign in again…**.
- **`Disconnected · retrying (no connection)` or `(no answer)`** → your internet, or the website, is down or slow. The overlay retries by itself and picks up again when the connection is back. `(secure connection failed)` is the same kind of problem, often a VPN, a proxy or security software that inspects web traffic.
- **`Disconnected · retrying (blocked by the website)`** → the website's protection turned the overlay away. Make sure you have the newest version: the update card offers it when the overlay starts, and the tray menu has it too. If it keeps happening on the newest, report it on [GitHub issues](https://github.com/DavidKatona/PandoraOverlay/issues/new/choose) with your log (Settings → About → Open log folder).
- **`Disconnected · retrying (website error 502)`, `(rate-limited)` or `(website answered …)`** → trouble on the website's side; the overlay retries by itself. If it lasts, a report with your log helps.
- **Stuck on `Disconnected · retrying (HttpRequestException)`, with nothing updating** → you're on a version older than 1.36, which names every connection problem this way. Since October 12, 2026 the website turns away overlays older than 1.35.0, so update: the update card offers it when the overlay starts, and the tray menu has it too.
- **The sign-in window says it needs the WebView2 Runtime** → it is part of Windows 11 and comes with Edge on Windows 10, so this is rare; the window's **Get WebView2** button opens Microsoft's free download. The installer fetches it by itself; the zip relies on the one already on the PC.
- **Overlay not visible over the game** → make sure the game is borderless windowed, not fullscreen. The [FAQ](#faq) has the full checklist.
- **The hotkey does nothing** → another app grabbed it; pick a different combination in Settings (tray icon → Settings…) — the capture box checks availability as you press.
- **Bars frozen** → check the timestamp in the status line; it updates on every successful poll.
- **Windows blocks the app / "unknown publisher"** → expected the first time you run a downloaded installer or zip: the releases aren't code-signed, and Windows checks files a browser downloaded. One-click updates aren't browser downloads, so they don't bring the warning back. Either click **More info → Run anyway** on the SmartScreen warning, or cleaner for a zip: right-click the downloaded **zip** → Properties → tick **Unblock** → OK *before* extracting, which clears every file inside. If the message mentions **Smart App Control** and has no "Run anyway" button, see the next entry.
- **"Smart App Control blocked an app that may be unsafe"** → Windows 11's **Smart App Control** blocks every app that isn't code-signed, machine-wide, with no per-app exception: the message may name the installer, `Pandora Overlay.exe` or `PandoraOverlay.dll`, there is no "Run anyway", and the Unblock trick above doesn't apply (the zip is blocked the same way). The releases aren't signed, so the only way to run the overlay on such a PC is to switch Smart App Control off. That is a whole-PC decision, not a per-app one: it stops *every* unknown app from running, not just this one — Defender and SmartScreen stay on, which is what every Windows 10 PC and most Windows 11 PCs run with, but weigh it yourself.
  1. Open **Windows Security** (Start → type "Windows Security", or Settings → Privacy & security → Windows Security) and go to **App & browser control**.
  2. Click **Smart App Control settings**.
  3. Pick **Off** and confirm. You may be asked for an administrator's permission.
  4. Run the installer or the overlay again. SmartScreen may now show its one-time warning instead — **More info → Run anyway**, as in the previous entry.

  If that page shows **Evaluation** rather than On, Windows is still deciding whether to turn Smart App Control on for you; pick Off there too, or it may switch itself on later and block the overlay then. Microsoft's [Smart App Control FAQ](https://support.microsoft.com/en-us/topic/what-is-smart-app-control-285ea03d-fa88-4d56-882e-6698afdb7003) says recent Windows updates let it be turned back on later without a clean install (it used to be one-way). None of our testers had it switched on, so this entry follows Microsoft's documentation rather than our own test — if it blocks you, a note on [GitHub issues](https://github.com/DavidKatona/PandoraOverlay/issues) helps.

## Configuration (`config.json`)

The file lives in `%AppData%\PandoraOverlay` (since 1.30; next to the app before, from where the first start copies it). Everything in it is set from the Settings dialog; this table is for the curious and for hand edits.

| Field | Meaning |
|---|---|
| `Cookie` | Emergency route only: a full cookie header pasted here is encrypted into `CookieProtected` and blanked on the next launch. The normal way is Settings → Account → Sign in with Discord. |
| `CookieProtected` | DPAPI-encrypted session cookie (base64). Managed by the app — don't edit, and it's useless off this machine/account. |
| `UserAgent` | Sent with every request; set from the sign-in window's own browser when you sign in. |
| `AccountName` / `SignedInUtc` | Who the session was signed in as, and when — for the Account page only. Managed by the app. |
| `PollIntervalSeconds` | Default 3. Don't go below 2 — the API is rate-limited (300/window), and the website's own live map polls every 5 s. This is the in-game pace; while you aren't spawned (or the connection keeps failing) the overlay slows itself to 15 s, then 60 s. |
| `WindowX` / `WindowY` | Saved stats panel position (empty until first placed: under the minimap in the default layout). |
| `Hotkey` / `HotkeyHideAll` / `HotkeyMinimapView` / `HotkeyHeatmap` / `HotkeyPrimeCheck` / `HotkeyStatsView` / `HotkeyBigMap` / `HotkeySkin` / `HotkeyGames` | The nine global hotkeys; modifiers + one key, all rebindable in Settings. A fresh install gets edit mode `Ctrl+F1`, hide/show overlay `Ctrl+F4`, stats view toggle `Ctrl+F5`, minimap view toggle `Ctrl+F6`, heatmap toggle `Ctrl+F7`, Check Prime `Ctrl+F8`, apply my skin `Ctrl+F9`, the map `Ctrl+M` (since 1.38; an update keeps the keys you had), Games `Ctrl+J` (since 1.45, for every copy). |
| `StatsView` | Which view the stats panel shows: `survival` (health, stamina, hunger, thirst and growth) or `combat` (health, stamina, damage taken in this fight, speed). Radio in Settings → Widgets; Ctrl+F5 or the control panel's View button flips it. Default `survival`. |
| `StatsEnabled` | Show the stats panel (toggled from the control panel). |
| `HideWhenNotInGame` | Hide every widget after ~30 s of not being spawned in, and show them again on the first in-game update. Checkbox in Settings. Default `false`. |
| `UpdateCheckEnabled` | One check of GitHub's releases at launch, to tell you of a newer version; `false` = no request to GitHub at all. Installing is always your click. Checkbox in Settings → About. Default `true`. |
| `DetailedLog` | Write more lines to the log (every category at Verbose), for a problem report. Checkbox in Settings → About. Default `false`. |
| `LogLevels` | File-only: a level per log category, as Unreal Engine names them, e.g. `{"LogNet": "VeryVerbose", "global": "Warning"}` (`Fatal`, `Error`, `Warning`, `Display`, `Log`, `Verbose`, `VeryVerbose`, `All`, `None`). The category's own entry beats `global`, which beats `DetailedLog`. Default `null`: every category at its usual level. |
| `MinimapEnabled` | Show the minimap window (toggled from the control panel). |
| `MinimapX` / `MinimapY` | Minimap position (empty until first placed: top-right corner in the default layout). |
| `MinimapScale` | Minimap scale, 0.75–1.5 (default 1 = a 284 px map). Slider in Settings → Maps. The pixel `MinimapSize` of versions before 1.25 is ignored. |
| `MinimapMode` | `island` (whole map, arrow moves) or `centered` (map pans under a fixed arrow). Map view button / Ctrl+F6 toggles it. |
| `MinimapZoom` | Centered-view magnification, clamped to 1.25–12 (default 5). Mouse wheel in edit mode adjusts it. |
| `MinimapYawOffsetDegrees` | Rotation added to the raw yaw for the arrow. Default 90 matches the current map. |
| `MinimapTrailMinutes` | Minutes of recent path drawn on the minimap and the map as a breadcrumb trail; `0` = off. Default 30; Settings → Maps offers Off / 10 / 30 / 60. The last hour (or this many minutes, if more) is kept whatever it says, so a longer trail shows at once. |
| `MinimapScaleBarEnabled` | Show the scale bar in the minimap's bottom-left corner. Checkbox in Settings. Default `true`. |
| `MinimapSpeedEnabled` | Show the heading + speed pill in the minimap's bottom-right corner. Checkbox in Settings. Default `true`. |
| `MinimapAreaEnabled` | Show the name of the area you are in, in the minimap's top-right corner. Checkbox in Settings. Default `true`. |
| `MinimapAreaBordersEnabled` | Draw the borders between the named areas over the minimap. Flipped with the control panel's Areas button. Default `false`. |
| `HeatmapEnabled` | Overlay the server's live activity heatmap on the minimap (refreshed every minute; public image, no cookie sent). Toggled with the heatmap hotkey or the control panel's Heatmap button. Default `false`. |
| `BigMapAreas` / `BigMapWaypoints` / `BigMapFriends` / `BigMapTrail` / `BigMapHeatmap` | The map's layer ticks (Ctrl+M, its Layers menu), remembered between openings and apart from the minimap's. All default `true` except `BigMapHeatmap` (`false`: the heatmap and the friends list are only fetched for the map while its tick is on). |
| `BigMapNames` / `BigMapWaypointNames` / `BigMapFriendNames` | The map's three name ticks: area names, waypoint names and friends' names. Default `true`. Up to 1.40 `BigMapNames` was one tick for every name; a file from then has only that key, and the other two start with its value. |
| `BigMapMigrations` / `BigMapPatrolZones` / `BigMapSanctuaries` | The map's three zone ticks: where migration zones, patrol zones and sanctuaries can be, from data that ships with the overlay (no request). Default `false`. |
| `PrimeEnabled` / `PrimeX` / `PrimeY` | Show the Prime tracker widget, and its position (empty until first placed: top-left corner in the default layout). |
| `Prime` / `PrimeCooldownUntilUtc` | The last Prime check result (status, ten condition flags, time, dino) and when the server will accept the next check, kept so the widget is right after a restart. Managed by the app. |
| `ActivityEnabled` / `ActivityX` / `ActivityY` | Show the Activity widget, and its position (empty until first placed: under the Prime tracker in the default layout). |
| `ActivityScale` | Activity widget scale, 0.75–1.5 (default 1). Slider in Settings → Widgets. |
| `ActivityIncludeFriends` | Post your friends' events to the feed beside your own (which are always on), and fetch the friends list for it while the widget is shown. Checkbox in Settings → Widgets. Default `true`. |
| `ActivityDamageLines` | Also post a line when you take damage (5% or more, at most one per half minute). Checkbox in Settings → Widgets. Default `false`. |
| `ActivityAreaLines` | Name the island's areas in the feed: "Entered Highland" when you clearly cross into another named area (at most one per half minute), and the area in spawn lines. Checkbox in Settings → Widgets. Default `true`. |
| `FriendsOnMinimap` | Draw in-game friends on the minimap. Checkbox in Settings → Friends. Default `true`. |
| `FriendsChimeEnabled` | Play the Windows "Exclamation" sound when a friend spawns in. Checkbox in Settings → General → Sounds. Default `false`. |
| `TrackedFriendSteamId` | The friend the minimap follows (ring, edge indicator, footer); empty = none. Set from the map menu or Settings → Friends. |
| `PackEnabled` / `PackX` / `PackY` | Show the Pack widget (default `false`: the control panel's Pack button turns it on), and its position (empty until first placed: under the stats panel in the default layout). |
| `PackScale` | Pack widget scale, 0.75–1.5 (default 1). Slider in Settings → Friends. |
| `PackFrame` / `PackRows` | The Pack's frame, `"small"` (default) or `"large"`, and its rows, `"full"` (default) or `"compact"`. Settings → Friends. Who is watched lives in `friends.json`. |
| `PackShows` | Who the Pack shows: `"all"` (every friend on your dino, default) or `"ticked"` (only the friends ticked Watch, any number). Settings → Friends. |
| `SkinFavourites` / `SkinLastAppliedUtc` | Your favourite Patreon skin and pattern per species (the ☆ on Settings → Skins; the skin hotkey applies it), and when you last applied one. Before 1.38, `SkinChoices` held the skin last applied per species instead; it is ignored now. |
| `Calibration` | Cached world→map constants from the site, refreshed once per launch. Managed by the app. |
| `TrackedWaypointId` | The library waypoint the footer follows and the ring marks; `null` = follow the nearest visible one. Set from the map menu or Settings → Waypoints. |
| `WaypointVisibility` | Which waypoints the minimap draws: `all` (default), `tracked` or `nearest` (the ten closest). Radio buttons in Settings → Maps. |
| `Waypoints` | Legacy: the 1.20 colour slots. Moved into `waypoints.json` on first launch and left empty. |
| `UiScale` | Stats panel scale, 0.75–1.5 (default 1). Slider in Settings → Widgets. |
| `ControlPanelScale` | Control panel scale, 0.75–1.5 (default 1). Slider in Settings → Widgets. Before 1.37 the control panel followed `UiScale`. |
| `PrimeScale` | Prime tracker scale, 0.75–1.5 (default 1). Slider in Settings → Widgets. |
| `BackgroundOpacity` | Panel-glass opacity, 0.3–1 (default 0.8) — text stays crisp. Slider in Settings. |
| `StatTimeLeftEnabled` | Show the estimated time left on the hunger and thirst bars, and the stamina and health timers (time until empty while draining or falling steadily, time until full while recovering). Checkbox in Settings. Default `true`. |
| `Theme` | How the overlay looks: `default` (the look it has always had), `isle` (the game's own look), `pandora` (the website's look), `nightshade` (violet and black), `herbivore` (moss green and cream) or `carnivore` (blood and bone). Radio buttons in Settings → Themes. Default `default`; a missing or unknown value reads as Default. |
| `LowStatChimeEnabled` / `GrowthChimeEnabled` | Play the Windows "Exclamation" sound when hunger or thirst drops under 20%, and at the 25/50/75/100% growth stages. Checkboxes in Settings → General → Sounds. Both default `false`. |
| `ClickSoundEnabled` / `ClickSoundVolume` | The click sounds for your mouse clicks on the overlay's buttons, and their level, 1–5. Settings → General → Sounds. Default `true` at `3`. |
| `GamesScale` | Games window scale, 0.75–1.5 (default 1), held to the screen. Slider in Settings → Widgets. |
| `GamesSoundVolume` / `GamesSoundMuted` | The games' sound level, 1–5 (default `3`), and its mute (default `false`): the speaker, `−` and `+` on the Games window's header. In the Games window they also set the clicks. |
| `GamesView` / `GamesLastPlayed` | Where the Games window reopens. Managed by the app. |
| `FadeEnabled` / `FadeIdleOpacity` | Attention fade for the stats panel, the Prime tracker, the Activity feed and the Pack, and the opacity they rest at while nothing needs attention (0.2–0.8, default 0.4). Checkbox + slider in Settings. Default off. |

Most of these are editable from the Settings window; `PollIntervalSeconds` and `MinimapYawOffsetDegrees` are file-only on purpose (and `UserAgent` is set by the sign-in). "Start with Windows" lives in the registry (HKCU Run entry), not in this file. The waypoint library itself lives in `waypoints.json` beside `config.json` (a `Waypoints` array of `{Id, Name, X, Y, Colour, Visible, Pack}`): user content, kept apart from settings and the cookie, and the file that is exported and imported. Your side of the friends list lives in `friends.json` the same way (a `Friends` array of `{SteamId, Name, Nickname, Colour, ShowOnMap, Notify, LastDino, LastGrowth, LastSeenUtc}`); the list itself comes from the website on every fetch, this file only holds your names, colours and choices for each friend plus when they were last seen.

## Fair-play notes

- The overlay shows **your own** dino and, since the friends update, the friends the website already shows you on its live map — the same data Isla Pandora displays to you in a browser tab, nothing else. It cannot see other players, and a friend who hides their location on the site is never drawn. Adding, removing and blocking friends stays on the website; the overlay only reads the list.
- While you play it asks for your position every 3 seconds (the website's live map does every 5), slows right down while you aren't spawned in, and respects their rate limit.
- It changes only your own things, and only when you click. From the Patreon skins page, your dino's skin: the same request the website's Apply button sends, and only for skins the server says your tier includes. From the Dino storage page, a stored dino's name and description, or the stored dino itself: the same requests as the website's Rename and Delete buttons.
- The Games window adds no request: the games are fed from the position update the overlay already makes, and see only your dino's species, gender and growth.
- It uses Isla Pandora's login-gated website data with the server team's okay. If you build your own tool on that data, ask them too.

## Roadmap

The zones, the last item here, arrived in 1.35: see [Map](#map). Nothing new is announced yet; ideas and requests are welcome on [GitHub issues](../../issues).

## License

MIT — see [LICENSE](LICENSE).

The themes' fonts ship with the overlay under the SIL Open Font Licence 1.1, each with its licence text, `OFL.txt`, in `Assets\Fonts\<family>\` beside the program: the Isle theme's [Montserrat](https://github.com/JulietaUla/Montserrat) (The Montserrat Project Authors), the Pandora and Carnivore themes' [Rajdhani](https://fonts.google.com/specimen/Rajdhani) (Indian Type Foundry) and [Orbitron](https://github.com/theleagueof/orbitron) (The Orbitron Project Authors), the Nightshade and Herbivore themes' [Nunito](https://github.com/googlefonts/nunito) (The Nunito Project Authors), and the Nightshade theme's [Cinzel](https://github.com/NDISCOVER/Cinzel) (The Cinzel Project Authors).
