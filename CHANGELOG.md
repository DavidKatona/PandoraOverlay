# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.46.0] - 2026-12-11

### Changed

- **A newer, sharper island map.** The map and the minimap now show the
  community-made VulnonaMAP's picture of Gateway for game 0.22, twice as
  detailed as before, with the island as it is now (two islets south of Delta
  Bay are gone, for one). It is lined up with the positions the website sends,
  so your arrow, waypoints and friends sit where they did. The map also zooms
  in further before it gets blurry, and the minimap's centered view now goes up
  to 12× (6× before), in edit mode with the wheel or in Settings › Maps.
  Thanks to VulnonaMAP's makers.

- **The heatmap no longer greys out the map.** The website's heatmap picture
  comes with a grey copy of the island and a caption baked in; the overlay now
  takes only the coloured heat from it and lays that over its own map, on the
  minimap and the map, at the website's own strength. The map turns grey only
  under the heat, so even quiet spots stand out from the forest, and keeps its
  colours everywhere else. The caption (server, players, time) is gone. If the
  website ever changes how it draws the picture so the heat can't be taken out,
  the heatmap layer stays empty until it can.

### Fixed

- **No more edge round the map picture.** Zoomed out or panned to a corner, the
  sea beyond the map picture was a darker navy than the picture's own, so its
  border showed. It is one sea now.
- **Area borders are closed at the edge of the map picture.** Where an area's
  water ran off the picture (east of Port), its outline stopped open; it now runs
  along the edge.

## [1.45.0] - 2026-11-16

### Added

- **Games.** Something to do while your dino grows: Ctrl+J opens a Games
  window over The Isle, with a grid of games. Esc, J, ✕ or a click on the
  game closes it, and it opens again where you left off. Its size has its own
  slider on Settings › Widgets.
- **Hatchling**, the first game: a turn-based roguelite. Raise a hatchling to
  Adult on a hex island while predators hunt it, as any of the server's
  species you have unlocked. Lineage traits to earn between runs, five danger
  levels, 24 achievements, and a Guide tab that explains every rule and term.
- **Growing pays.** Growth the overlay sees on your real dino earns amber in
  Hatchling and unlocks that species there, and a species you haven't grown in
  a while earns more. Nothing to buy, ever, and nothing counts down.
- **Games stay out of the way of the real game.** They see only your dino's
  species, gender and growth from the overlay's usual update: no new request
  to the website. If your real dino's health drops while Games is open, the
  game pauses and the window warns you.
- **Sounds for Hatchling**, made for its turns and pages, with a mute and five
  volume steps on the Games window's header.
- **Click sounds.** A soft click when you click the overlay's buttons, checks
  and tabs, never for keys or hotkeys. They are **on** by default:
  Settings › General › Sounds turns them down or off. In the Games window they
  also follow its mute and volume.

### Changed

- **A new app icon**: the map arrow in Pandora orange, sharp at every size,
  from the tray to the installer.

### Fixed

- Holding Ctrl+M a moment too long, then letting go of Ctrl first, could close
  the map again right after it opened.
- The hotkeys no longer work behind the "Sign in again…" window, as they
  already didn't behind Settings.

## [1.44.0] - 2026-11-10

### Added

- **The Pack widget.** See the health, stamina, hunger and thirst of your
  friends playing the same dino as you, in a widget under the stats panel.
  It starts off: to turn it on, enter edit mode (Ctrl+F1) and press the
  control panel's Pack button. It shows all of them, the nearest first when
  there are more than fit; or only the friends you pick (tick Watch on
  Settings → Friends, or right-click a friend's arrow on a map). Small or
  large, full or compact rows, with its own size slider.

### Changed

- The control panel's Map view, Heatmap and Areas buttons are one Layers
  menu, to make room for the Pack's group. Ctrl+F6 and Ctrl+F7 work as
  before.

## [1.43.1] - 2026-11-09

### Changed

- A skin's colour dots on Settings › Skins show only when the website sends
  the skin's colours. Its new list has none, so the tiles are a little
  shorter instead of showing seven grey dots.

### Fixed

- Settings › Skins shows the skins again. The website moved its list of
  Patreon skins, and the old address now answers with an empty list, so the
  page had nothing to show. The overlay now asks where the website's own
  page does.

## [1.43.0] - 2026-11-07

### Added

- **Routes.** Put your waypoints in order and walk them like stops on a GPS.
  The minimap and the map join the stops with dashed lines, the leg you are
  walking as before and the later ones a little fainter, each in its stop's
  colour, and the map numbers them. The lines are straight: the overlay knows
  nothing about the terrain, so the way there is yours to find.
- Get within about 50 m of the next stop and the route moves on to the one
  after, with a word in the minimap's footer and a line in the Activity feed.
  A fast dino can't run past a stop between updates. Reach the stop after next
  instead and the one you skipped is passed along with it.
- Add stops by right-clicking a map (**Add to route**, **Add as next stop**,
  **Add stop here**) or with the **+** beside each waypoint on Settings ›
  Waypoints. The same waypoint can be on a route more than once, up to 64 stops.
- A new **Settings › Route** page lists the stops: drag a stop to move it, click
  one to go there next (which also undoes a wrong pass), ✕ to take it off the
  route. The waypoints themselves stay. Restart walks a finished route again.
- Track something else and the route waits for you, with its lines still drawn:
  **Resume route** brings it back. A waypoint you mark along the way doesn't take
  the line from the route, and a route survives closing the overlay and a new life.
- **Share a route:** Copy on the Route page, or **Copy route** on a map, gives one
  spot code per line, so it can go in a chat and be read and edited there. Paste
  replaces your route, after asking, and starts at its first stop. New stops arrive
  hidden under their own **Shared route** heading on Settings › Waypoints, and a
  waypoint you already have, by name within 20 m, is used instead of a twin.
- A chime when you reach a stop, off until you tick it on Settings › General.

## [1.42.1] - 2026-11-06

### Changed

- The log now notes the reference number of a request the website refuses,
  so a report can be traced. The number also shows which data centre
  answered, which hints at your region. The log still stays on your PC
  unless you attach it to a report.

### Fixed

- The heatmap no longer vanishes from the minimap and the map for minutes
  when the website misses an update: the last picture stays until a new
  one arrives, for up to ten minutes.
- If the website blocks the overlay just after you log in, the sign-in window
  now says "blocked by the website" instead of an error code, and no longer
  sends you to your browser, which can't help.
- Settings › Account, Skins, Dino storage and the Prime tracker now name what
  went wrong when a request fails ("no connection", "blocked by the website"),
  as the status line does, instead of an error code.

## [1.42.0] - 2026-11-03

### Added

- A dashed line on the minimap and the map from your arrow to the waypoint
  you track, and another to the friend you track, each in its colour. It
  shows while something is tracked and goes when you untrack.
- Time on the health bar, both ways, like the stamina bar: "full ~14m"
  while your health climbs, and "~3m" while it falls steadily. It follows
  the same "time left" tick as the other bars and stays out of the way
  during a fight's sudden hits.
- A fifth theme, **Herbivore**: a calm forest look. Moss green and cream
  on dark glass, the rounded Nunito font throughout, soft frames that
  glow only in edit mode, and round controls. Every bar is moss green,
  and health, hunger and thirst turn red under 25%; "Prime Elder" is
  honey amber. As in Nightshade, its text is drawn 3% smaller, so it fits
  the widgets, which never change size. Pick it on Settings › Themes.
- A sixth theme, **Carnivore**: blood and bone. A deep crimson on
  near-black glass with bone-white text, in the Rajdhani font throughout,
  with cut corners, hexagons and a crimson light on two corners of every
  frame. Every bar is crimson, and health, hunger and thirst turn
  bone-white under 25%, so trouble stands out by its brightness; "Prime
  Elder" is old gold. Pick it on Settings › Themes.

### Changed

- Settings › Waypoints and Settings › Friends show more rows at once: each
  list now runs to the bottom of the window, about three more waypoints
  and four more friends than before.
- The stats panel's header now counts to your next growth stage:
  "64% · ~1h 20m to Adult" instead of the time to full growth. The
  percent lost its decimal.
- A fully grown dino is an elder: "Elder" in the header, "You are now an
  elder" in the Activity feed, "100% · elder" on Dino storage.

### Fixed

- On the minimap with "nearest" waypoints, the dots no longer slide in
  from the top-left corner when the set of ten changes as you move.

## [1.41.0] - 2026-10-30

### Added

- A fourth theme, **Nightshade**: a moody violet and black look. Classical
  Cinzel titles over the rounded Nunito font, soft frames with a pink light
  on two corners, and round controls. Every bar is violet, and health,
  hunger and thirst turn red under 25%; "Prime Elder" is pink. Its text is
  drawn 3% smaller than in the other themes, so it fits the widgets, which
  never change size. Pick it on Settings › Themes.

### Changed

- The map's Layers menu has a tick for each kind of name: **Area names**,
  **Waypoint names** and **Friend names**. Your friends' names can show
  without the area names now, or the other way round; one Names tick did
  all three before. Each starts as your Names tick was.
- Settings › About names every theme's font: Montserrat, Rajdhani,
  Orbitron, Nunito and Cinzel, under the SIL Open Font Licence, whose text
  comes with the program (an OFL.txt for each).

### Fixed

- On the map, the waypoint dots no longer shift by a pixel when names
  are switched on or off.

## [1.40.1] - 2026-10-29

### Fixed

- The sign-in window shows Discord's QR code: scan it with the Discord app
  on your phone, and no password is typed into the overlay. The window
  was too narrow, so Discord's login left the code out and signing in
  took your email and password, which Discord could follow with a check
  by email. The window is wider now.

## [1.40.0] - 2026-10-29

### Added

- A third theme, **Pandora**: the islapandora.eu website's own look. The
  website's fonts (Rajdhani, with Orbitron for titles), near-black glass,
  the website's orange, and an orange line along the top of every frame.
  Every bar is orange, and health, hunger and thirst turn red under 25%;
  "Prime Elder" is gold. Pick it on Settings › Themes.

### Changed

- Settings › About names every theme's font and their licence: Montserrat,
  Rajdhani and Orbitron, under the SIL Open Font Licence, whose text comes
  with the program (an OFL.txt for each).

## [1.39.0] - 2026-10-26

### Added

- Themes: a page of its own in Settings, after General, to choose how the
  overlay looks. **Default** is the look you have. **Isle** is the game's
  own look: the Montserrat font, dark glass, cyan accents, square frames
  with lit corners, and hexagons. In Isle every bar is cyan, and health,
  hunger and thirst turn red under 25%.
- A theme applies the moment you click it, to every widget and to
  Settings itself, and the map opens in it. It changes how things look and
  nothing else: no widget changes size or moves, and every word stays the
  same. Where Isle's font runs a little wider, a long line ends in "…".

### Changed

- The control panel is a little more compact, in every theme: each button
  has a fixed size and slightly smaller text. It stays where you put it.
- The Settings dialog keeps the same size whichever theme is on.
- Settings › About names the font Isle uses and its licence: Montserrat,
  under the SIL Open Font Licence, whose text comes with the program as
  OFL.txt.

### Fixed

- The sign-in window's Done and ✕ buttons light up in their own colours
  when you point at them; they turned grey before.

## [1.38.0] - 2026-10-24

### Added

- A favourite skin for each dino: the ☆ in a skin's picture on Settings ›
  Skins makes it, with the pattern you pick, your favourite for the dino
  you are playing. Choosing one sends nothing, so it doesn't cost you an
  apply. It replaces Apply again: the top of the page now offers Apply your
  favourite.
- A hotkey applies your favourite without opening Settings, as soon as
  you spawn. It is Ctrl+F1 if you are updating, Ctrl+F9 on a new install.
  The same rules hold: you have to be spawned in, there are a few seconds
  between applies, and the server keeps its cooldown. The stats panel's
  status line says what happened. Rebind it in Settings › Hotkeys.
- Esc locks edit mode, as its hotkey does.
- Settings › Hotkeys has "Use the default keys", for the new layout below.

### Changed

- New installs get tidier default hotkeys, following the keyboard's blocks
  of four: Ctrl+F1 edit mode and Ctrl+F4 hide/show for the overlay itself;
  Ctrl+F5 to F8 for the widgets in the control panel's order (stats view,
  minimap view, heatmap, Check Prime); Ctrl+F9 for your skin; Ctrl+M the
  map. Updating keeps the keys you have. "Use the default keys" in
  Settings › Hotkeys switches to the new ones.
- Settings applies every change the moment you make it, like Windows' own
  Settings: there is no Save or Cancel any more. Close it with ✕, Close or
  Esc.
- A click on the game closes Settings, so it is never in your way when
  something attacks you. A file picker, the sign-in window and What's new
  keep it open while you use them.
- A click on the game also locks edit mode, as its hotkey does.
- The update card closes when you click elsewhere, as Later does: the
  update stays in the tray menu. While the update downloads, the card
  stays. What's new closes the same way.
- Your waypoints and your friends' names, colours and ticks apply at once
  too. Delete all, a waypoint pack's ✕ and Reset positions now ask for a
  second click, since there is no Cancel to undo them.
- The trail keeps the last hour whatever its setting and draws the length
  you pick. Switching it off no longer forgets it, and switching it on, or
  making it longer, shows where you have already been.

### Fixed

- Closing the map with Esc no longer opens the game's own menu right after.
- Shutting down, restarting or signing out of Windows with the overlay
  running now saves first, as Exit does: the minimap view or heatmap you
  flipped with a hotkey, your friends' last-seen times and the like were
  lost before. The log says so too, instead of just stopping.
- Check Prime and a skin apply right after signing out, or once the website
  has ended your session, now say you are not signed in, instead of asking
  the website without a session.

### Removed

- Apply again on Settings › Skins (the skin you last applied as this
  dino): your favourite takes its place, chosen once instead of changing
  with every try.
- Settings › About's "Import from an older copy…". Copies older than 1.30
  can't connect to the website since October anyway, and the first start of
  a new copy still brings an older copy's files over by itself. To do it by
  hand, see "Where are my settings?" in the README.

## [1.37.0] - 2026-10-23

### Added

- New waypoints are named after the area you put them in: "Delta", then
  "Delta 2" for the next one there. Out at sea they are still "Waypoint 7".
- A pasted code without a name is named the same way, after where it
  lands. A code that carries a name keeps it.
- The control panel has a size of its own: Settings › Widgets › Control
  panel. It used to follow the stats panel's size, so if you had made the
  stats panel bigger or smaller, the control panel starts out at 100%.

### Changed

- Settings is tidier. The list on the left is grouped: the overlay's own
  pages first, then the website's (Skins, Dino storage, Server rules),
  then About.
- The stats panel, the Prime tracker and the Activity feed share one page,
  Widgets, each with its own size slider as before.
- The Minimap page is now Maps. The trail's length sits under "Both
  maps", since the map draws the same trail.
- The three chimes (low hunger or thirst, growth stages, a friend spawning
  in) are together under General › Sounds.
- Controls is now Hotkeys, with the keys in a clearer order.
- Apart from the control panel's size, your settings keep their values;
  only their places changed.

## [1.36.0] - 2026-10-21

### Added

- A log for problem reports. The overlay keeps a short record on your PC of
  what it did: connecting, joining and leaving the game, a request that
  failed, a crash. When something goes wrong, there is now something to go
  on.
- Settings › About › Open log folder shows it. Attach the newest file when
  you report a problem. The log never holds your cookie, names or positions,
  and the overlay never sends it anywhere.
- Settings › About › Detailed log writes more lines, for when you are asked
  for one.
- Settings › About › Report a problem opens a short form on GitHub that asks
  for your version, what happened and the log.

### Changed

- When the overlay can't reach the website, the status line now says why:
  "no connection", "no answer", "blocked by the website", "website error
  502" and so on, instead of a technical name such as
  HttpRequestException.

### Fixed

- Hiding the minimap or the Activity widget, or unticking the map's Friends
  layer, no longer asks the website for your friends list. Showing one still
  does.

## [1.35.0] - 2026-10-19

### Added

- Zones on the map: where the game's migration zones, patrol zones and
  sanctuaries can be. Each kind has its own tick in the map's Layers
  menu, and all three start off. Mass migrations have a dashed edge.
- The game decides which zone is active for you, and nothing outside the
  game can see that, so the map shows every zone, never just the active
  one.
- Point at a spot on the map and the readout also names the zones there.
- The zones come from the community-made VulnonaMAP, for game versions
  0.21.720 to 0.21.772. They ship with the overlay: nothing is downloaded
  for them.

### Changed

- The map's six layer buttons are now one Layers menu at the top right.
  It stays open while you tick, and Esc closes it.
- While the overlay is hidden (hide-all, or hidden because you are not
  in game), the minimap's heatmap is no longer downloaded. It comes back
  with the overlay.

### Fixed

- The overlay connects to the website again. Since October 12 the
  website's new protection turned it away, so it was stuck on
  "Disconnected · retrying (HttpRequestException)" and your stats,
  location, friends and Prime check stayed empty. It now gets through,
  with the website team's okay. Update and it reconnects by itself.
- Two rare cases where the overlay asked the website for the same thing
  twice within a second: showing a widget just before a scheduled friends
  update, and signing in while the overlay was running. It now always
  keeps its normal pace.
- The minimap now comes back where you left it when you move it in edit
  mode and then hide it with the control panel's Show/hide button.
- The sign-in window's note about Microsoft's WebView2 Runtime no longer
  mentions the plain zip, which was dropped in 1.32.

## [1.34.0] - 2026-10-09

### Added

- A map of the whole island: press Ctrl+M and it opens large in the
  middle of the screen, over the dimmed game. Scroll to zoom, drag to
  move it, Space centres it on you. M, Esc or a click outside closes it.
- It shows what the minimap shows at a size where names fit: area names,
  waypoint names, your friends with their names, your trail, the area
  borders and the heatmap. Each has its own button in the map's header,
  and the map remembers them.
- Point at a spot to see which area it is and how far it is from you.
  Right-click gives the same waypoint menu as the minimap.
- Settings › Controls has a box for the map's key.

### Changed

- Closing the minimap no longer clears your trail. The minimap and the
  map draw the same trail.

## [1.33.0] - 2026-10-08

### Added

- Settings › Dino storage shows the dinos stored on your islapandora.eu
  account, like the website's Extras page: species, sex, name, growth,
  Prime, elder stacks and mutations, and how many of your slots are used.
- Click a stored dino to see its vitals, its mutations and where it was
  stored on the island map, with the area's name and how far away it is.
- Rename a stored dino, change its description or delete it, right from
  the page. Both act at once, like the website's own buttons, and Delete
  asks once more first.
- "Waypoint here" on a stored dino adds a waypoint named after it where
  it was stored, tracked on the minimap.

## [1.32.0] - 2026-10-08

### Added

- When a new version is out, the overlay tells you once when you start it:
  a card in the middle of the screen with what's new and an "Install and
  restart" button. "Later" or ✕ hides it for that version; the update
  stays in the tray menu as before.
- After an update, the overlay confirms the new version once, with what
  changed in it.
- Settings › About has a "What's new" button for the version you are
  running.

### Changed

- The notes on the GitHub release page are now the same list you see in
  the overlay.
- The plain zip without the updater is gone, since nearly nobody used it.
  Take the installer (Setup.exe), or the zip, which updates itself with
  one click too.

## [1.31.2] - 2026-10-08

### Fixed

- The minimap could stay on "waiting for map calibration…" for a whole
  session on a fresh install. The map's position data was asked for once
  at launch, and if that one request failed (Start with Windows before the
  network was up, a short blip), it was never asked again until a restart.
  Now a failed attempt is retried after the next successful update (at most
  once a minute), and a fresh install no longer waits at all: the overlay
  ships a copy of that data and uses it until the website's own answer
  arrives.

## [1.31.1] - 2026-10-08

### Added

- Your Discord avatar on the Account page, in the circle that showed your
  initial. It is downloaded once, from Discord's image server, without
  your website session or anything else of yours, and kept as a small copy
  so later visits ask nothing. It is only fetched when you open the
  Account page, and Sign out deletes the copy. No avatar, or no
  connection: the initial stays.

## [1.31.0] - 2026-10-07

### Added

- Sign in with Discord, inside the overlay. Settings → Account has one
  button now: it opens the website's own Discord login in a small window
  (log in there, or scan the QR code with the Discord app), and when
  Discord sends you back the overlay takes the website session itself.
  No more DevTools, no more copying a cookie. The window browses in
  private, so your Discord login is never kept — only the website session,
  encrypted for your Windows user as before. The window stops before any
  website page loads, so nothing of the site runs in the background.
  Signed in, the page shows who you are, whether your Steam account is
  linked and when you signed in, with "Sign in again" and "Sign out" (which
  logs you out on the website too). If no Steam account is linked yet, the
  overlay says so right after signing in and shows your LinkID to type in
  game chat.
- When the website session ends, the stats panel says "Session ended ·
  sign in again from the tray" and the tray menu gets a "Sign in again…"
  entry, instead of "Disconnected · retrying" for good. Polling stops
  until you sign in again.

### Changed

- The cookie paste box is gone from Settings. (For emergencies, the
  `Cookie` field in config.json still works as it always did.)
- From the first sign-in on, the overlay sends the sign-in window's own
  browser identity as its User-Agent.
- The installer also fetches Microsoft's WebView2 Runtime where it is
  missing (it is part of Windows 11 and on nearly every Windows 10 PC).

## [1.30.0] - 2026-10-06

### Added

- One-click updates. Each release now comes as an installer
  (`PandoraOverlay-vX.Y.Z-Setup.exe`: no admin rights, Start menu and Desktop shortcuts,
  fetches .NET 8 if missing), a zip that updates itself
  (`PandoraOverlay-vX.Y.Z-win-x64.zip`, unpack it over your old folder as
  always and start `Pandora Overlay.exe`; the old `PandoraOverlay.exe` can go) and the plain zip without an updater
  (`PandoraOverlay-vX.Y.Z-win-x64-plain.zip`). With the first two, the tray's
  "Update to vX.Y.Z and restart" entry downloads the update, closes the
  overlay and brings it back on the new version a few seconds later. Nothing
  ever updates by itself. The plain zip keeps the old notice that opens the
  download page. Settings gets an About page: the version and how this copy
  was installed, "Check for updates at launch" (off = no request to GitHub
  at all) and a "Check for updates now" button, where your settings live
  with an "Open folder" button, and links to the releases, the issues and
  the Discord.
- Settings moved to `%AppData%\PandoraOverlay`: config.json with the
  encrypted cookie, waypoints.json, friends.json and the skin-picture
  cache, outside the app folder that an update replaces. The first start
  copies them over from the old place (next to the exe, or the folder you
  unpacked the new zip over); nothing is moved or deleted. Settings →
  About has "Import from an older copy…" for a fresh install elsewhere
  (its Account page points there until a cookie is stored),
  and a "Start with Windows" entry left by an older copy is pointed at the
  copy you actually run.

### Fixed

- A fresh install started the minimap at 81% while every other widget
  started at 100%: the one-time conversion of the old pixel map size, meant
  for settings files from before 1.25, was applied to the default as well.
  All four size sliders now simply default to 100%. Existing settings keep
  their saved sizes.

## [1.29.0] - 2026-10-05

### Added

- Area name on the minimap: a pill in the top-right corner names the part
  of the island you are in (Highland, Delta, Swamps and 24 more), worked
  out from your own position on an area map that ships with the overlay,
  with no extra requests. The names are VulnonaMAP's Gateway labels; the
  borders are the overlay's own estimate, since nobody publishes official
  ones (see `docs/area-map.jpg`). The name changes only once you are about
  25 m inside the next area, so it doesn't flicker along a border, and the
  pill blinks briefly when it does. Where no area is named, out at open
  sea, it reads "Uncharted". In edit mode the pill names the area under
  the cursor instead. Settings → Minimap → "Show the area you are in"
  turns it off.
- Area lines in the Activity feed: "Entered Highland" when you clearly
  cross into another area. At most one such line per half minute and
  nothing for stepping over a border and straight back. Like every new
  line, they light a faded Activity panel. They work with the minimap
  hidden.
  Spawn lines say where: "You spawned as Deinosuchus 42% · Delta", and
  the same for a friend who shares their location. Settings → Activity →
  "Name the island's areas" turns both off.
- Area borders on the minimap: the control panel's new Areas button (in
  the Minimap group) draws a thin dark outline around every area, its
  coastal water and the bays included, in both views and over the
  heatmap. The area you are in is outlined in a soft light line on top,
  and in edit mode the area under the cursor in orange. Off by default.

## [1.28.0] - 2026-10-02

### Added

- Patreon skins: a new Settings → Skins page shows the skins of your
  islapandora.eu account as tiles (picture, name, tier, the seven colours,
  locked ones dimmed) with search and an Available / All filter. Apply
  turns into the pattern buttons A to F; a click applies the skin to the
  dino you are playing, like the website's Patreon page. It acts at once,
  not on Save, and only for your click. The server keeps its own cooldown
  and decides what your tier unlocks. The skin and pattern you last
  applied are remembered per species and offered as "Apply again", and a
  successful apply shows up in the Activity feed. The website's pictures
  are several MB each, so a picture is downloaded only once its tile is on
  screen and a small copy is kept next to the app for 30 days. Refresh
  asks for the list again; Reload pictures discards the saved copies so
  each picture is downloaded afresh when you next look at it.

### Changed

- Settings opens faster with a large waypoint library: each page builds
  its list the first time you look at it, and long lists arrive in
  batches. If that ever takes long enough to notice, the count in the
  page's corner says "building… 48 of 122" until the list is complete.
- Waypoints page: a pack's Show all / Hide all and the delete buttons now
  change the list where it stands. It used to be rebuilt each time, which
  threw the view back to the top.

## [1.27.0] - 2026-09-30

### Added

- Stamina timer on the stamina bar, both ways: how long until it's empty
  while it drains ("~25s"), how long until it's full while it recovers
  ("full ~40s"). It shows a few seconds into a steady sprint or rest and
  disappears when stamina holds still. The existing time-left checkbox in
  Settings → Stats panel covers it.
- Two views for the stats panel, Survival and Combat. Survival is the
  panel as it was (health, stamina, hunger, thirst, growth). Combat keeps
  health and stamina and swaps the other two rows for what matters in a
  fight: Damage, the health you have lost in this fight as a red bar that
  grows (it clears 30 seconds after the last hit), and Speed, your
  current speed in km/h. Its top-right corner says "Wounded" once your
  health is under 50% (the game's own term) and "Healthy" otherwise.
  Same panel size, same rows, so nothing moves. Flip with Ctrl+F9
  (rebindable) or the control panel's new View button; Settings → Stats
  panel chooses the view it starts in, and the panel's footer names the
  view you are in.
- The attention fade follows the view. In Combat the stats panel lights
  up for health or stamina under 75%, a fracture, and for as long as the
  Damage row shows a fight; hunger and thirst, which that view doesn't
  show, no longer wake it. Survival wakes exactly as before. Flipping
  the view always lights the panel for a few seconds.

The stamina timer and the combat view were requested by players in the
Discord channel.

## [1.26.0] - 2026-09-29

### Added

- Server rules: a new Settings page (also the tray's "Server rules…",
  which opens straight there) with Isla Pandora's pack limits per
  species, your current dino's limit highlighted, and the numbered server
  rules. A dated copy of the website's rules page shipped with the app —
  the site has no rules API — with links to the page and the Discord,
  whose rules have priority.

## [1.25.0] - 2026-09-29

### Added

- A default layout for fresh installs: the Prime tracker at the top-left
  with the Activity feed under it, the minimap at the top-right with the
  stats panel under it, all starting under the game's own top HUD
  readouts. Existing layouts are untouched.
- Settings → General → **Reset positions** puts every panel back in that
  layout (applied on Save). Sizes are not changed.

### Changed

- Every widget now sits on one of two fixed frames, all the same width:
  the minimap and the Prime tracker share the large one, the stats panel
  and the Activity feed the small one. Content lays out inside the frame,
  so nothing can change a widget's size while you play — the stats
  panel's fracture badges are now always shown (dim until a part is
  fractured) instead of appearing as a new row.
- The minimap is scaled in percent like every other widget (Settings →
  Minimap → Scale, 75–150%) instead of a pixel size. Your old size is
  converted once: 230 px, the previous default, becomes 81% of the new
  284 px map.
- The Activity feed shows six lines; the 3 / 5 / 8 choice is gone.
- **This update resizes every widget once.** The Prime tracker grows to
  match the minimap, the Activity feed grows to the shared width, the
  stats panel grows by its fracture row, and the minimap moves to the
  nearest percent of its old size. Widgets keep their top-left corner, so
  they grow right and down; anything pushed off-screen is pulled back at
  startup, and a stats panel snapped tight under the minimap will overlap
  it by a few pixels until you move it. This will not happen again.

## [1.24.0] - 2026-09-28

### Added

- Friends, with the site dev's approval: friends who are in game and
  sharing their location appear on the minimap as smaller arrows in their
  own colours, turning with their heading. Right-click one in edit mode to
  track them (ring, edge indicator in the centered view, name · distance ·
  ETA in the footer, like a tracked waypoint) or to drop a waypoint where
  they stand.
- The Activity widget, a fourth panel docked under the Prime tracker: a
  feed of the last ten minutes, newest at the top, fading with age. Your
  own events — spawned in or started a fresh dino, reached a growth stage,
  hunger or thirst under 20% (with the time left), a fracture, and each
  Prime check as what changed — and, included by default, your friends':
  spawned in, left the game, started a fresh dino, switched dino, reached
  a growth stage, took a fracture, came within 200 m, joined or left your
  list. Damage taken is an optional extra line (off by default). With
  friends included the header shows how many friends you have and how
  many are in game, and with nothing recent the first line names who is
  on. Fixed at 3, 5 or 8 lines (Settings → Activity), so it never changes
  size.
- Settings → Friends: every friend on your list with a stable colour you
  can change, a nickname only you see, Map and Feed switches per friend,
  Track, and when the overlay last saw them in game. Kept in
  `friends.json` next to the app. Adding, removing and blocking friends
  stay on the website, which the page links to. An optional chime when a
  friend spawns in (off by default).
- The friends list is fetched every second update while you play and
  once per idle check otherwise, only while the widget is shown or the
  minimap draws friends. The overlay only reads the list; it never
  changes anything on the site.

## [1.23.0] - 2026-09-26

### Added

- Waypoint packs: Settings → Waypoints → Export… writes your library to a
  JSON file named after the file you choose; Import… merges one in.
  Waypoints you already have (same id, or the same name within 20 m) are
  skipped, the rest arrive hidden under the pack's own heading, whose Show
  checkbox shows or hides the whole pack and whose ✕ deletes it, and
  nothing persists until you Save. Made
  for sharing landmarks, sanctuaries, patrol and migration zones or AI
  spots between players.

### Changed

- Settings polish: every control in the dialog now has its own dark look —
  checkboxes, radios, text boxes, scrollbars and the remaining buttons
  (Cancel and the close button no longer go bright on hover). The
  Waypoints list draws each group as a card with a caption band and
  striped rows, every column has a header (Colour, Name, Show, Track,
  Delete), the group checkbox follows the rows live, and the list keeps
  one width whether or not it scrolls.
- Source files are grouped into feature folders (Core, Shell, Stats,
  Minimap, Waypoints, Prime, Settings) and the largest windows are split
  into partial-class files by concern. No behaviour change; nothing moves
  for users.

## [1.22.0] - 2026-09-25

### Added

- Waypoint library: up to 256 named waypoints, each in one of twelve
  colours, kept in `waypoints.json` next to the app. Add one with
  "Waypoint here" in the minimap's right-click menu (edit mode); it is
  named and tracked at once. Right-clicking a marker offers Track, Copy and
  Remove for it, and hovering one in edit mode shows its name in the
  footer.
- Settings → Waypoints: the whole library in a list — click the dot to
  change a waypoint's colour, edit its name, show or hide it, pick the one
  to track, delete one or all. Changes apply on Save.
- Tracking: the tracked waypoint is drawn as a ringed diamond, is the only
  one that sticks to the panel edge in the centered view, and the footer
  follows it by name with distance and ETA. Nothing tracked: the nearest
  visible one, as before.
- Settings → Minimap → Waypoints chooses what the map draws: all visible
  waypoints (default), only the tracked one, or the nearest ten.
- Share codes can carry a name (`pandora:62,-3168 Nest`): "Copy" on a
  marker includes it, and a pasted code becomes a waypoint with that name.

### Changed

- The three colour slots from 1.20 are gone: they become library entries
  named Blue, Green and Purple on first launch, and the map menu's three
  "here" entries are one "Waypoint here". Untracked waypoints are 6 px
  dots so a large library stays readable; "Paste waypoint" creates a new
  entry instead of filling a slot.

## [1.21.0] - 2026-09-25

### Changed

- Settings has pages now: Account, Controls, General, Stats panel, Minimap
  and Prime tracker sit in a list on the left, and one page shows at a
  time on the right. The dialog is wider and about half as tall, and it
  keeps one height across pages. It reopens on the page you last used
  (first run still starts on Account). No setting moved or changed meaning.

## [1.20.1] - 2026-09-25

### Changed

- Smaller waypoint diamonds on the minimap (10 px instead of 14): three of
  them at the old size crowded the player arrow, which should stay the
  biggest thing on the map. The right-click target for "Copy this spot" and
  Clear is unchanged.

## [1.20.0] - 2026-09-25

### Added

- Three waypoint slots on the minimap — blue, green, purple — set and
  cleared from a new right-click menu in edit mode ("Blue waypoint here",
  and so on; placing is still right-click then one click). The footer shows
  the nearest one in its colour, and while you're heading for it, an ETA at
  your current pace ("◆ 1.2 km · ~6 min"). Your existing waypoint becomes
  the blue one.
- Share a spot: "Copy this spot" in the map menu puts the right-clicked
  point (or the waypoint under the cursor) on the clipboard as a short
  code (`pandora:62,-3168`) to send over voice or chat, "Copy my position"
  does the same for where you are, and "Paste waypoint" turns a received
  code into a waypoint (first empty slot, else blue). A snapshot of a
  position, nothing is tracked and nothing goes to the site. "Clear all
  waypoints" appears once two or more are set.
- Heading and speed pill in the minimap's bottom-right corner: compass
  heading and km/h from your last few positions. "Show heading and speed"
  in Settings turns it off.

### Changed

- Right-clicking the minimap in edit mode opens the map menu instead of
  placing the waypoint directly, and right-clicking a marker no longer
  clears it — use the menu's Clear entries.

## [1.19.0] - 2026-09-24

### Added

- Check Prime hotkey (default **Ctrl+F8**, rebindable in Settings): runs a
  Prime check from gameplay without entering edit mode. If Ctrl+F8 is
  already one of your own combos, the overlay picks the next free one
  (Ctrl+F9, F11, F12, F6) instead of clashing with it.
- Growth stage blink: the growth readout blinks for a few seconds when you
  reach 25% (juvenile), 50% (subadult), 75% (adult) or 100% (elder).
- Two optional chimes (Settings → Stats panel, both off by default), using
  the Windows "Exclamation" sound: one when hunger or thirst drops under
  20% — repeated every five minutes while it stays there, and re-armed once
  you've eaten or drunk — and one at the growth stages above. For AFK
  growing, where a slow stat is easy to miss while alt-tabbed.
- Prime tracker: after a check, conditions that changed since the previous
  result stand out (a newly met one in bright text, a lost one in amber)
  until the next check, and the footer blinks briefly when the cooldown
  runs out.

### Changed

- "Check Prime status" is gone from the tray menu: it has a hotkey now, and
  the control panel's Check button stays. The tray is back to Edit mode,
  Hide/show overlay, Settings and Exit.

## [1.18.0] - 2026-09-24

### Added

- "Hide the overlay while not in-game" (Settings, off by default): after
  about 30 seconds of not being spawned in — the spawn menu, a server
  restart, the game closed — every widget hides itself, and comes back on
  the first update that sees you in-game. Meant for people who start the
  overlay with Windows and don't want three "Not in-game" panels on the
  desktop all day. Ctrl+F4, the tray, edit mode or Check Prime bring it
  back at once for another 30 seconds (edit mode itself never hides); a
  manual Ctrl+F4 hide is never undone by a spawn. The tray tooltip says "hidden until you
  spawn" while it's away.
- Attention fade (Settings, off by default): the stats panel and the Prime
  tracker rest at a faded opacity of your choice (20–80%) while nothing
  needs attention, and return to full opacity when something does. The
  stats panel wakes on a stat under 50%, a fracture, damage taken, or
  hunger/thirst with under 15 minutes left, and fades again once all of
  that is clear; the Prime tracker wakes for a check in flight, a fresh
  result, the cooldown ending, or the "as a different dino" cue, each for
  about half a minute. The minimap never fades, edit mode always shows
  everything in full, and the fade only ever makes a panel fainter than
  your background opacity setting, never brighter.

### Changed

- Settings regrouped: General now holds only app-wide options (start with
  Windows, hide while not in-game, background opacity, the fade), and each
  widget has its own section — Stats panel, Minimap, Prime tracker — with
  its Scale or Size slider and its own options. The cookie paste box folds
  away behind "Replace cookie…" once a cookie is stored, the fade's
  checkbox and slider share a row, and on small screens the sections
  scroll instead of the dialog running off the bottom. Nothing changed
  meaning or default.

## [1.17.0] - 2026-09-21

### Added

- Breadcrumb trail on the minimap: the path you walked over the last 30
  minutes, fading with age, in both views. Settings → Minimap → Trail picks
  Off / 10 / 30 / 60 min. It is drawn from the positions the overlay already
  receives (no extra requests), lives only for the session, and starts over
  when you die, switch dino or get teleported; a relog or server restart on
  the same spot keeps it.
- Scale bar in the minimap's bottom-left corner: a round real-world distance
  ("500 m", "2 km") that follows the view, zoom and map size — so the
  centered view's zoom finally means something. "Show scale bar" in
  Settings turns it off.

## [1.16.0] - 2026-09-21

### Added

- Time left on the hunger and thirst bars: once a stat has under about an
  hour to go, an estimate ("~40m") appears at the tip of the bar's fill, in
  the bar's own colour, measured from how fast the stat is draining right
  now. It needs about three minutes of play first, and is back right after
  you eat or drink because the drain rate is remembered. The panel keeps
  its exact size. A checkbox in Settings ("Show time left on the hunger and
  thirst bars") turns it off.

### Changed

- Adaptive polling: while you are not spawned in (menus, server restarts,
  the game closed) the overlay now checks every 15 seconds instead of every
  3, and once a minute after ten minutes — an overlay left running overnight
  used to send about 28,800 pointless requests a day, now about 1,440. The
  same applies once the connection has failed five times in a row (expired
  cookie, site down). In-game polling is unchanged. The status line says
  "checking every 15s/60s" while idling; entering edit mode, un-hiding the
  overlay or pressing Check Prime polls right away (never faster than the
  normal pace), so you don't have to wait the interval out after spawning.

## [1.15.0] - 2026-09-19

### Added

- "Prime tracker scale" slider in Settings (75–150%): the prime tracker no
  longer follows the stats panel's scale, so every widget now has its own
  size control. It starts out at your current stats panel scale, so nothing
  changes size when you update.

## [1.14.0] - 2026-09-19

### Added

- Prime tracker widget, approved by the server's dev: your Prime status and
  the ten Prime conditions as a ✓/✗ list, the same result as the website's
  "Prime Check" box. It docks to the left screen edge by default and drags,
  snaps and scales like the other panels. Checks are never automatic: press
  Check in the control panel's Prime group or "Check Prime status" in the
  tray menu.
  The server's cooldown is mirrored locally (with a live countdown), so a
  click during it sends no request, and neither does one made while you are
  not spawned in. The cooldown length is taken from the server after each
  check rather than assumed, so supporter ranks with a shorter cooldown are
  not held to the default 5 minutes, and it is remembered across restarts. The last result is kept across restarts with its time
  and dino, and turns amber once you are playing a different dino.

- Heatmap hotkey (default **Ctrl+F6**, rebindable in Settings like the
  others): flips the minimap's heatmap layer mid-game without entering edit
  mode. If Ctrl+F6 is already one of your own three combos, the overlay
  picks the next free one (Ctrl+F8, F9, F11) instead of clashing with it.
  The hotkey does nothing while the minimap is hidden.

### Changed

- The tray menu is short again: Edit mode, Hide/show overlay, Check Prime
  status, Settings and Exit. It keeps what must work while the overlay is
  locked or hidden; showing and hiding individual widgets (stats, minimap,
  prime tracker) is done from the control panel, and the heatmap entry is
  replaced by the new hotkey.
- The "Show activity heatmap" checkbox is gone from Settings: the heatmap is
  something you flip, not a preference you set once, so it lives on the
  hotkey and the control panel's Heatmap button. Your current on/off state
  is kept.
- The edit-mode control panel is organized by widget: still one row, but
  with a small caption over each widget's own controls — Stats (Show/hide),
  Minimap (Show/hide, Map view, Heatmap), Prime (Show/hide, Check) — between
  Settings and Lock/Exit. The button labels got shorter to match.

## [1.13.1] - 2026-09-16

### Fixed

- The minimap arrow (and waypoint placement) sat about 0.6% of the map
  width right and 1% of the map height below where the website draws
  them: the calibration's `pinOffset` turned out to be part of the
  site's coordinate transform for every marker, not a pin-icon anchor
  correction, and is now applied. Stored waypoints are unaffected (they
  live in world coordinates) and simply render at the corrected spot.

## [1.13.0] - 2026-09-15

### Added

- Optional activity heatmap on the minimap — approved by the server's dev:
  Settings → Minimap → "Show activity heatmap on the map", the edit-mode
  control panel's new Heatmap button, or "Show/hide heatmap" in the tray
  menu all toggle it. Overlays the
  same pre-rendered image the website's heatmap toggle shows (grayscale
  island, activity blobs, and its baked-in player-count + timestamp
  caption), blended at the website's own 55% opacity, in both map views.
  Refreshed every 60 s while enabled and the minimap is shown — the site's
  own page refetches every 10 s per open tab, so this stays well under its
  footprint — and the image is public, so no login cookie is ever sent for
  it. Off by default; if the server disables the heatmap, the layer simply
  hides until it returns.

## [1.12.0] - 2026-09-15

### Changed

- The default edit-mode hotkey moves from **Ctrl+F3** to **Ctrl+F7**:
  Ctrl+F3 turned out to be held globally by third-party software in the
  wild, which made edit mode look dead. The quick mid-game toggles keep
  the nearest keys — **Ctrl+F4** (hide/show overlay) and **Ctrl+F5**
  (minimap view) are unchanged — while edit mode, an occasional setup
  action, sits farthest out, still clear of the game's F2 (recording)
  and F10 (hide HUD) keys. Configs still holding an exact past default
  trio (F3/F4/F5 or the pre-1.11 F7/F8/F9) are migrated automatically;
  any customized set is left untouched, and everything remains
  rebindable in Settings.

### Fixed

- Hotkeys no longer mis-fire when the combo is held slightly too long:
  Windows' key auto-repeat used to fire the hotkey twice (edit mode
  toggled on and instantly off, looking like a dead keypress). Registration
  now uses MOD_NOREPEAT.
- If another app already holds one of our combos when the overlay launches,
  it is no longer silently dead for the session: the status line says so at
  launch, and — since that line is overwritten by the next poll — the tray
  now carries a persistent "Hotkey … in use elsewhere — open Settings" menu
  entry plus a tooltip note until the conflict is resolved by rebinding.
- The app's own hotkeys no longer fire while the settings dialog is open
  (pressing the hide hotkey mid-configuration used to hide the overlay behind the
  dialog), and the current combos can now be captured and reassigned
  between the hotkey boxes: all registrations are suspended for the
  dialog's lifetime and restored on close.

## [1.11.0] - 2026-09-13

### Changed

- Default hotkeys rebased to **Ctrl+F3** (edit mode), **Ctrl+F4** (hide/show
  overlay) and **Ctrl+F5** (minimap view), staying clear of the game's F2
  (recording) and F10 (hide HUD) keys — raw-input games can react to the
  bare F-key even with Ctrl held. Configs still holding the exact old
  F7/F8/F9 defaults are migrated automatically; any customized set is left
  untouched, and everything remains rebindable in Settings.

## [1.10.0] - 2026-09-13

### Added

- The stats panel can now be hidden, mirroring the minimap: toggle it from
  the control panel's new "Show/hide stats" button or the tray menu. The
  app keeps running from the tray; hotkeys and the minimap stay live, and
  a deliberately hidden panel stays hidden across hide-all round trips.
- Per-widget sizing: a "Map size" slider in Settings → Minimap resizes the
  map natively (160–400 px — bigger map, same crisp text), and the old
  "Overlay scale" slider is now "Stats panel scale", scaling only the stats
  panel (and the control panel). The two widgets size independently.

## [1.9.0] - 2026-09-13

### Changed

- Edit mode redesigned around a new **control panel**: the per-widget button
  banners are gone — panels now only recolor their border and stay
  pixel-identical in size and position in both modes — and a draggable
  control panel appears with edit mode (bottom-center by default, position
  remembered) carrying labeled buttons grouped as features (Settings,
  Show/hide minimap, Map view) and session controls (Lock, Exit), plus the
  hint line. This also retires the whole banner-compensation machinery
  behind the recent sizing/position bugs.

### Fixed

- Entering edit mode now takes focus (our own window only), so the game
  releases its mouse capture and the cursor appears immediately —
  previously the cursor stayed invisible until it wandered over a panel.
- Control panel buttons stay readable on hover: a faint glow overlay
  replaces the default chrome's bright highlight.

## [1.8.0] - 2026-09-13

### Added

- Snap guide lines: while dragging a panel in edit mode, a guide line lights
  up along whatever the panel snapped to — orange for screen edges and the
  inset stops, blue for the other panel's edges. Guides vanish the moment
  you release (or hold Alt).

## [1.7.0] - 2026-09-13

### Added

- Two new global hotkeys, both rebindable in Settings → Controls: hide/show
  the whole overlay (default Ctrl+F9 — for screenshots and cutscenes; polling
  continues, and the app always starts visible) and toggling the minimap
  island/centered view from gameplay (default Ctrl+F7). The tray menu gains
  a matching "Hide/show overlay" entry.
- Magnetic snapping while dragging in edit mode: panels snap to the
  monitor's true edges (taskbar deliberately included — the game covers it),
  a small inset from them, and to each other's edges (align or abut). Hold
  Alt while dragging for pixel-perfect freedom.
- Panels can no longer be lost off-screen: locking edit mode (and every
  launch) pulls each panel fully back into its monitor's bounds —
  dragging itself stays free, so cross-monitor moves still work. This also
  covers stale positions from a disconnected monitor or changed resolution.

### Fixed

- Entering edit mode no longer shifts the panels around: the edit banner now
  grows upward into empty space, so the position you set in edit mode is
  exactly where the panel sits once locked (previously the banner pushed the
  content down by its own height).
- The panels no longer widen in edit mode either: the banner is constrained
  to the content width (its text trims when space is tight), so snapping
  measures the true locked size and a right-edge snap stays flush after
  locking.

## [1.6.0] - 2026-09-13

### Added

- Update notifier: one quiet GitHub releases check at launch. On a newer
  version the status line mentions it once, the tray tooltip carries a note
  for the session, and the tray menu gains an "open download page" entry.
  Fails silently when offline; never re-checks or pops anything up.
- Minimap waypoint: right-click the minimap in edit mode to place or move a
  marker (right-click the marker to clear it). The footer shows the distance,
  and in the centered view an off-screen waypoint clamps to the panel edge as
  a direction indicator. Survives restarts.
- Critical-stat pulse: the health, hunger and thirst bars pulse when below
  25%. Stamina is deliberately excluded — it drains by design every sprint.
- Overlay scale (75–150%) and background opacity (30–100%) sliders in the
  settings General section, applied to both windows without a restart.
- Unit test suite (`PandoraOverlay.Tests`, xUnit) covering GrowthTracker,
  hotkey parsing, cookie cleaning, calibration parsing and release-tag
  comparison — run by CI on every push.

## [1.5.0] - 2026-09-13

### Added

- Growth ETA: after about five minutes of baseline, the stats header shows
  the estimated in-game time to full growth ("Growth 41.6% · ~3h 10m"),
  measured from a 15-minute sliding window so it adapts to growth events and
  buffs. If growth stalls while spawned, the readout turns amber and shows
  "paused". Session-only; resets on death, dino swap, or leaving the game.

## [1.4.0] - 2026-09-13

### Added

- Full settings window (tray → Settings…, or ⚙ in edit mode), sectioned into
  Account / Controls / General / Minimap: replace the cookie (leaving the box
  empty keeps the current one), rebind the edit-mode hotkey with live
  availability checking, toggle Start with Windows, and set the minimap view
  and centered zoom — all applied without a restart.
- Rebindable edit-mode hotkey (default Ctrl+F8) — previously changing it
  required editing the source and recompiling.
- Start with Windows toggle (HKCU Run entry).
- The tray icon's hover tooltip now shows live stats (dino · HP · growth).
- Single-instance guard: launching a second copy shows a notice and exits
  instead of silently doubling the poll rate.

## [1.3.1] - 2026-09-12

### Fixed

- The setup dialog's disabled Save button no longer renders as a near-white
  block with unreadable text (WPF's default disabled chrome ignored the dark
  theme); it now dims to a dark muted green until a valid cookie is pasted.

## [1.3.0] - 2026-09-12

### Added

- Footer under the minimap showing the active view — "island view" or
  "centered · N×" with the current zoom.
- System tray icon: right-click for Edit mode, Show/hide minimap, Settings,
  and Exit — the overlay finally has an always-visible way to quit
  (double-click toggles edit mode). The app also gains a proper icon.

### Changed

- Centered-view default zoom raised from 3× to 5×; the zoom range is now
  1.25–6× (was 1.25–4×).

## [1.2.0] - 2026-09-12

### Added

- Player-centered minimap view (north-up): the map pans under an arrow fixed
  at the centre. Toggle with the VIEW button on the minimap's edit banner;
  the mouse wheel adjusts zoom (1.25–4×) while in edit mode. The whole-island
  view remains the default; both modes and the zoom persist.

## [1.1.0] - 2026-09-12

### Added

- Minimap window: bundled island map with a player arrow that glides between
  polls (shortest-arc yaw smoothing); draggable in edit mode, hidden with its
  ✕ button, brought back with the new MAP button on the stats panel; position
  persists. Same Ctrl+F8 edit mode as the stats panel.
- Map calibration constants are fetched from `/api/map/calibration` once per
  launch and cached in `config.json` (`MinimapYawOffsetDegrees` there tunes
  the arrow orientation).

### Changed

- Polling extracted into a shared `PollService`: the stats panel and the
  minimap consume one request stream — the request rate is unchanged from
  v1.0.0 regardless of how many overlay windows are open.
- Debug symbols are now embedded in the executable (no separate `.pdb` file
  in release zips).

## [1.0.0] - 2026-09-12

Initial public release.

### Added

- Always-on-top, click-through overlay showing your own dino's health, stamina,
  hunger, thirst, growth, gender, and fracture status on Isla Pandora (The Isle:
  Evrima), fed exclusively by the islapandora.eu live-map API — fully external,
  never touches the game process.
- Global **Ctrl+F8** hotkey toggling edit mode: drag to reposition, open
  settings, close; window position persists.
- First-run setup dialog with cookie paste-box, live validation, and automatic
  cleanup of pasted values; saving hot-swaps the credentials without a restart.
- DPAPI-encrypted (CurrentUser scope) cookie storage in `config.json`; rolling
  `connect.sid` session renewal, persisted on exit.
- Health bar recoloring (amber below 50 %, red below 25 %) and fracture badges.
- Fail-soft status line with not-set-up / not-in-game / disconnected-retrying
  states; errors never crash the overlay.