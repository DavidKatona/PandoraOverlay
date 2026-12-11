# PandoraOverlay — CLAUDE.md

Personal in-game overlay for The Isle: Evrima (Isla Pandora EU server): the
player's own dino stats in always-on-top widgets, plus a minimap, the map, a
tray icon and a settings dialog, and since 1.45 a Games window. **v1.46.0 is
released, working, and endorsed by the server team.**

**Where the detail lives.** This file holds only what applies everywhere, and
what has no code to sit beside: the constraints, the permissions, the
conventions, the designs the owner turned down. Everything about how a
particular class works — its reasons, pitfalls, rejected implementations and
the owner's calls on it — is written as comments in that class (the code is
commented heavily on purpose) and pinned by its tests. Read a feature's files
before proposing a change to it. A few folders also have
`.claude/rules/*.md`, conventions for writing new code there, which load when
a file in the folder is touched.

## Hard constraints (never violate)

1. **Fully external, always.** Never read game memory, inject, hook, enumerate or
   touch the game process in any way. The Isle runs Easy Anti-Cheat. The ONLY data
   source is the islapandora.eu web API. If a feature seems to need game-side data,
   the answer is no. One accepted edge (the owner's reading, Oct 5 2026):
   Velopack's Setup.exe and Update.exe list every running program to find and
   stop copies running from the overlay's own folder ("Inspected 335 running
   processes" in their log), so a running game is among what they look at. It
   happens only on an install / update / uninstall click and compares exe
   locations with our folder. It is not a licence for OUR code: the overlay
   itself never lists, opens or looks at any process (`Process.Start` appears
   only to hand a URL — or the settings folder, About → Open folder, or the
   log folder, About → Open log folder — to the Windows shell). It activates only its OWN windows (the
   control panel, the map, the Games window, dialogs; our hotkey press grants
   the right); the game window is never found, focused or touched. A click on
   the game is known only as our own windows losing the focus (`OverlayFocus`,
   1.38: Settings closes, edit mode locks; with the games, the Games window
   closes); what took the focus is never asked. The overlay's sounds, the games'
   and the clicks', play on the default audio device through Windows' audio
   engine, which mixes them with The Isle's as it mixes any program's; the game
   process is never seen (A80, A86, A101).
2. **Approved endpoints only**, each with the trigger and pace below. Nothing is
   added, and nothing goes faster, without the owner's explicit okay.

   | Endpoint (islapandora.eu) | Cookie | Triggered by | At most |
   |---|---|---|---|
   | `POST /api/map/mylocation` (empty body) | yes | the poll timer; user nudges (edit mode, un-hide, opening Settings → Skins, a Check Prime or skin apply on a stale not-in-game state) | per constraint 3 |
   | `POST /api/map/calibration` (empty body) | yes (works without) | once per launch, and after a credential swap | a FAILED fetch is retried right after a successful poll, at most once a minute, until one succeeds; a bundled seed (`Assets/calibration.json`) stands in meanwhile |
   | `GET /map/api/heatmap-status` + `GET /map/heatmap-live.png` | **no** (the site headers are sent) | only while a heatmap layer is on: the minimap's (the minimap widget switched on, its layer on, and the overlay not hidden by hide-all or the auto-hide) or the open map's own Heatmap layer | never two fetches less than 60 s apart, whatever triggers them: within a minute the kept picture is reused, and a fetch re-arms the 60 s timer (the site's page: 10 s per tab, while its layer is on) |
   | `POST /api/prime/check` | yes | USER ONLY: the control panel's Check or the Check Prime hotkey, never a timer | the server's cooldown, mirrored locally: no session (signed out or ended), cooling down or not in game = no request (a STALE not-in-game state first gets one regular `mylocation` poll); 15 s floor |
   | `POST /api/prime/cooldown` | yes | exactly once after each SUCCESSFUL check (the success answer carries no cooldown, and its length varies with supporter rank; the site button's hard-coded 5 min is only the fallback when this request fails) | once per check |
   | `POST /api/map/friends` (empty body) | yes | only while a friends surface is switched on (the Activity widget with friends' events included, the minimap's friend arrows, the open map's Friends layer, the Pack widget switched on (OFF by default, for updates too: only the control panel's Pack button turns it on, never a Watch tick) and shown (every friend on your dino, or in its ticked mode a friend ticked); all off = zero requests; hide-all and the auto-hide don't stop it, on purpose: the friend chime and the Activity log work while hidden): right after a successful `mylocation` poll, or once for a hot trigger (a surface shown, including one switched on in Settings since 1.38, and the Pack appearing (turned on, switched to every friend in Settings, or, while on, at the first Watch tick in its ticked mode); a surface hidden or switched off, a friend's nickname or colour changed, or a Watch tick on a Pack already shown, sends nothing) when the last poll succeeded and the last roster is at least one poll interval old | every 2nd in-game poll, every idle poll, never two within one poll interval (the site: with every poll at 5 s); read-only |
   | `POST /api/extras/patreon/skins` (empty body); `POST /api/skins/patreon-skins` (empty body) only after a JSON answer with no list, as the site's page does (the list moved by Nov 9 2026; the old address alone then answered an empty one) | yes | opening Settings → Skins; Refresh | reused 10 min, 30 s floor; two requests at most per fetch |
   | `POST /api/skins/apply-patreon` `{skinId, patternIndex}` — **WRITE** | yes | a click on a pattern button (or Apply your favourite); the Apply my skin hotkey, which sends your favourite for this dino (1.38, the owner's okay Oct 24 2026) | 15 s mash guard; no session or not in game answered locally; no favourite for the dino = nothing sent |
   | `POST /api/auth/me` | yes | once right after a sign-in; once per dialog when Settings → Account is looked at | never on a timer |
   | `GET /auth/logout` | yes | a Sign out click | once |
   | `POST /api/user/dinos` (empty body) | yes | every opening of Settings → Dino storage (as the website's page does, the owner's call); Refresh | one at a time |
   | `POST /api/user/dinos/rename` `{dinoId, name, description}`, `POST /api/user/dinos/delete` `{dinoId}` — **WRITES** | yes | a card's rename Save; the armed Delete | one at a time, 3 s breather |

   Also allowed: the sign-in is the website's own `/auth/discord` flow, browsed
   by the player in the overlay's WebView2 window (SignInWindow), which stops
   the navigation after `/auth/discord/callback`, so no site page ever renders
   in it. Pictures from addresses the site names (skin tiles; the account's
   Discord avatar on Discord's image server, the one picture from outside the
   site, the owner's okay Oct 8 2026) are plain GETs from a separate client
   with NO cookie and none of the site headers, only for what is on screen,
   once each (kept as small copies). The GitHub releases API (the launch
   update check, `UpdateCheckEnabled`) and the update package (downloaded only
   for a click) are not islapandora endpoints and sit outside this constraint.

   NEVER called: the friends page's management calls (`/api/friends/data`,
   requests, accept/decline, block, `/api/preferences/*` — friends are managed
   on the website), the admin / staff endpoints (`/api/admin/*`, the skin-store
   and admin-skin editors). NOT cleared: the zone overlay images (see
   Permissions).
3. **Poll interval >= 2 s** (default 3 s, the owner's choice, kept Oct 16 2026;
   the website's live map polls every 5 s).
   Server-side rate limit is 300/window; the dev specifically praised the
   polling restraint. The cadence is adaptive, DOWNWARDS ONLY: the configured
   interval is the in-game pace; not in-game (or 5 straight failures) idles at
   15 s, then 60 s after 10 min. Off-schedule polls (user nudges, a new
   session's first poll) are floored at the configured interval and re-arm the
   timer — nothing may ever poll faster.
   A WRITE happens only for the player's own click or key press (the skin
   hotkey, 1.38), never on a timer.
4. **The cookie is a credential.** Never log it, print it, put it in exceptions,
   window text, or commit it. Error paths surface exception *type* only, or
   `ConnectionProblem`'s own words for it. It is
   stored only as the DPAPI blob (the rolled cookie re-encrypted on edit-mode
   lock and on exit). Server text reaches a window only mapped, or through
   `PatreonSkins.Clean` (which drops whole any string mentioning `connect.sid` /
   `cf_clearance`) and labelled as the website's words.
   **The site's access header is a credential too** (1.35, see Permissions):
   its name and its value are NEVER written into this repo — not code, docs,
   tests, commit messages — and never logged or shown. They live only in the
   GitHub Actions secret `PANDORA_OVERLAY_ACCESS`, the git-ignored, scrambled
   `Assets/overlay-access.bin` (`tools/overlay-access/`) and the owner's own
   records. Only the site client sends it, and only to the site's own host
   (`Core/OverlayAccess.cs`).
   **The log** (`AppLog`, 1.36) holds facts only: never the cookie, a header's
   value, a body, server text, a name, a Steam ID or a position; an exception
   as its type, codes and stack trace, never its message. The one header value
   it may hold is Cloudflare's Ray ID on a website's 4xx or 5xx (the owner's
   okay, Nov 6 2026; `RequestLogHandler`). It never leaves the PC unless the
   player sends it.
5. `config.json` is runtime state (holds the DPAPI blob) — stays in `.gitignore`;
   so does `Assets/overlay-access.bin`.

## Permissions status

- Approved by **instantnameofficial** (site dev, via admin Emilyana, Discord
  ticket Sep 2026): use of the overlay, explicitly including a **minimap** from
  the same endpoint. Distributing the app / public source is fine — it's a
  simple tracker and the server team has no problem with such tools.
- Approved Sep 15 2026 (same dev): the **heatmap layer** — mirroring the
  live-map page's pre-rendered `/map/heatmap-live.png` (+ its status endpoint).
- Approved Sep 19 2026 (relayed by the owner): the **Prime tracker** —
  rebuilding the live-map page's "Prime Check" box as an overlay widget.
- Approved Sep 27 2026 (relayed by the owner): **friends** — the
  `/api/map/friends` roster the live-map page polls. Consent stays the
  server's: a friend who enabled "hide my location" arrives flagged
  `hideLocation` and is never placed anywhere — no arrow, no distance, no
  "nearby" line, no area. Nicknames/colours are local and never leave the PC
  (the site's nicknames are browser-localStorage too, no API).
- Server rules (Sep 29 2026): the site has NO rules endpoint — `/rules` is a
  client-rendered page whose rules and pack-limit table are baked into the
  frontend bundle (which itself says the Discord rules have priority "due to
  the website requiring updates"). The overlay ships a DATED COPY as
  `Assets/rules.json` and makes no request for it; scraping the bundle at
  runtime was rejected (fragile minified names, ~600 KB per launch, uncleared
  traffic). A `GET /api/rules` ask to the dev is PENDING (the owner will ask);
  when it exists it follows the calibration pattern (once per launch, cached,
  the seed only a fresh install's first content).
- **Blanket go-ahead, Oct 1 2026** (the server owner, Tar, relayed by the
  owner; the overlay is endorsed and has its own announcement channel):
  "anything the site can do, we can do too. No need to ask now." So a normal
  player-facing endpoint of islapandora.eu no longer needs a per-endpoint ask
  to the site dev — it needs the OWNER's okay for the feature, as always. Used
  so far for the Patreon skins page, the sign-in's account pair and Dino
  storage. Such a feature mirrors the website's own page: the same requests
  and bodies, its input limits and fallbacks, never a faster pace than the
  page's. What still holds whatever the endpoint: fully external; the cookie
  is a credential; nothing polls faster than the site; a WRITE happens only for
  a click or the player's own key press; the admin / staff endpoints are never
  called.
- **The site's anti-abuse rule and the overlay's access header (Oct 2026).**
  Since Oct 12 a Cloudflare rule in front of the site guards mylocation,
  friends, the Prime check and its cooldown: browsers pass, the overlay (like
  any program) got Cloudflare's block page, so every player was stuck on
  "Disconnected · retrying". The site dev confirmed the rule as deliberate
  (Oct 16) and, turning down an honest User-Agent (anyone can copy what the
  public code sends), gave the overlay a header of its own (Oct 17), sent from
  1.35 (constraint 4 keeps it secret). The owner told him plainly that it is a
  speed bump: it ships inside every copy and can be read off one's own
  traffic, and per-account limits (every request carries the player's
  session) are the real backstop. A new value from him = update the secret and
  the local file, then a release. The rule is NEVER got past any other way:
  no browser imitation, TLS impersonation or requests run in WebView2.
- **NOT approved:** the zone overlay images (the live-map bundles patrols /
  sanctuaries / migrations / salt rocks as static PNGs) — ask the dev first.
  The map's zone layers (1.35) don't use them: their shapes are VulnonaMAP's
  community data (`Assets/zones.json`, converted by `tools/zones/`), the packs'
  basis, with no request; the site's pictures were also older than the game's
  layout (Oct 2026). A
  read-only API token feature was pitched to him; if it ships, auth migration
  happens inside `OverlayConfig.GetCookie/SetCookie` + the `PandoraClient`
  header — nothing else changes.

## What the API tells us

The player's live state comes only from `POST /api/map/mylocation`:
`{"inGame":false}`, or `inGame:true` with a `player` record — steamId, name,
dino, gender; growth, health, stamina, hunger, thirst as 0–1 floats; yaw
(facing, degrees); head / body / legs fractured; x, y, z in Unreal world cm.
Nothing else about the player's live state exists (the friends roster
carries the same record per friend). Auth is the `connect.sid` session
cookie only (the access header gets requests past the site's anti-abuse rule;
it is not a login). The request headers, the response shapes, the site's refusal and
the calibration are in `.claude/rules/core.md`, which loads with `Core/`.

## Stack & build

- .NET 8, WPF, x64. Three NuGet deps: `System.Security.Cryptography.ProtectedData`;
  `Velopack` 1.2.161 — the SAME version as the `vpk` packer the release
  workflow installs, bump both together; `Microsoft.Web.WebView2` (the sign-in
  window; needs Microsoft's WebView2 Runtime — part of Windows 11, on nearly
  every Windows 10 through Edge, and the installer fetches it where missing).
  Velopack is used only by `Program.cs` and `Core/Updater.cs`, WebView2 only by
  `Account/SignInWindow` — keep the packages there.
  WinForms interop (`UseWindowsForms`) enabled solely for the tray NotifyIcon.
- `dotnet build -c Release` → `bin/Release/net8.0-windows/PandoraOverlay.exe`.
  `PandoraOverlay.sln` also carries **PandoraOverlay.Tests** (xUnit; `dotnet
  test`; CI runs it on every push). The app csproj globs the repo root, so the
  test subtree is `Compile Remove`d from it.
- `PandoraOverlay.sln` also carries the games' projects, under `Games/`
  (`PandoraOverlay.Games.Contract`, `.Engine`, one project per game, and
  `PandoraOverlay.Games.Tests`, which builds and runs without the app). They add
  no NuGet package. The app's csproj removes `Games\**` from its globs.
- The app's sound, the games' and the clicks', is one speaker through winmm's
  `waveOut`, by P/Invoke in `Sound/` (`WaveOut.cs`: seven winmm calls and the
  three kernel32 calls for the device's event; A80, moved from `GamesHost/` by
  A101), beside the three window calls (user32, dwmapi) the Games window makes in
  `GamesHost/` (`GamesWindow.xaml.cs`). No package is added; nothing under
  `Games/` can reach it. Scans hold `Sound/`, `GamesHost/` and the two MainWindow
  parts that touch them (`MainWindow.Games.cs`, `MainWindow.Sound.cs`) to those
  native calls, thirteen in all, and to Windows' default output (A92, A102), and
  keep out `waveOutSetVolume`, the app's own volume in Windows' mixer, with every
  other volume setter (A93).
- The working copy is LF (`.gitattributes` `eol=lf`; the solution file CRLF).
- The site's access header gets into a build as `Assets/overlay-access.bin`,
  embedded when it exists. Release builds: the workflow runs
  `tools/overlay-access/make-access.ps1` with the `PANDORA_OVERLAY_ACCESS`
  secret (tags only) and refuses to release a build without the file. The
  owner's PC: the owner runs the script once (a hidden prompt; never the
  value on a command line). A build without the file runs, with the four
  guarded endpoints blocked — what any build from source gets.
- The user's files (`config.json`, `waypoints.json`, `route.json`, `friends.json`,
  the picture caches) live in `%AppData%\PandoraOverlay` (`DataFolder`); the
  install itself is Velopack's, under `%LocalAppData%\PandoraOverlay`, beside
  the sign-in browser's `WebView2` folder and the log's `Logs` folder.
- The themes' files are embedded (1.39): `Assets/Themes/*.json` by one
  wildcard (the loader finds every theme by its resource name), each font
  under `Assets/Fonts/` as a WPF Resource, and each family's `OFL.txt`
  embedded AND copied beside the exe (`Assets\Fonts\<family>\OFL.txt`), as
  the licence asks.
- The golden-render harness guards the drawing, in
  `Desktop\Pandora Overlay Files\pandora-big-map-sketch\golden-renders\`:
  `run-golden.ps1`, the minimap (76 renders), and `run-windows.ps1`, the
  windows mode (1.39; 114 renders: the stats panel, Prime, Activity, the
  control panel and every Settings page), each compared with its Default
  baseline. `-Theme <id>` renders another theme at 1×, 1.25× and 2× (114
  and 171 renders), fails if a render is not its Default twin's pixel
  size, and compares it with that theme's own baseline (`baseline-isle`,
  recorded Oct 26 2026, `baseline-pandora`, Oct 27, and
  `baseline-nightshade`, Oct 30, each after the owner's check in game; a
  new theme gets one only after that check). See the `release-pass` skill. The map's
  plan and decisions (D1–D12) live beside it: `ACTION-PLAN.md`, Fable's
  `PLAN.md` and the perf spike's `perf-spike\RESULTS.md` (code comments cite
  the D-numbers).
- The route's driver guards what renders can't: mouse handling, in
  `Desktop\Pandora Overlay Files\pandora-route\route-driver\` (Nov 2026). It
  shows the real Settings dialog and sends it real WPF input: button messages
  posted to that window only, the cursor placed with `SetCursorPos` (WPF reads
  the real one), so the pointer jumps while it runs: tell the owner first. Never
  `SendInput`, which a running game could receive (constraint 1). `drive` walks
  every drag path, `drive share` copy and paste on a stand-in clipboard, `chaos
  <seconds> <seed>` is seeded random input with the whole list checked after each
  action. Tests can't replace it: a window never shown can't hold a mouse capture,
  and the first drag passed every test and fell apart in the owner's hands.

## Layout

Files are grouped BY FEATURE — a widget, its pure helpers and its Settings page —
not by layer. ONE flat namespace `PandoraOverlay` on purpose (`.editorconfig`
silences IDE0130); the SDK-style csproj globs subfolders, so moving a file needs
no project edit. Big classes are PARTIAL CLASSES split by concern
(`MainWindow.Hotkeys.cs`, `SettingsWindow.Skins.cs`, `PollService.Storage.cs`):
same class, same fields — a reading aid, not decoupling; the pure helper classes
are the real decoupling. A feature's requests go in
`Core/PandoraClient.<Topic>.cs`, its gating in `Core/PollService.<Topic>.cs`,
its page in `Settings/SettingsWindow.<Topic>.cs`. The first features predate
that split: the mylocation, calibration, heatmap, Prime and friends requests
are in `PandoraClient.cs`, and Prime's and friends' gating in `PollService.cs`.

- `Core/` — the plumbing: PandoraClient (HTTP), PollService (the timers and
  EVERY request gate), OverlayConfig (config.json + the DPAPI vault),
  DataFolder, Updater (Velopack) + UpdateChecker (the fallback notice),
  HotkeySpec, StartupRegistration, and the log: AppLog (Unreal Engine's
  categories and verbosity levels) with LogFile and RequestLogHandler.
- `Shell/` — MainWindow (the orchestrator, and also the stats panel),
  OverlayWindowBase, WidgetFrame, DefaultLayout, SnapResolver, SnapGuideWindow,
  ControlPanelWindow + ControlPanelFrame, TrayIcon, OverlayFocus (the "click
  on the game" signal).
- `Themes/` — the look (1.39): `ThemeTokens` (the catalogue every theme
  colours: states, numbers, fonts, shape picks; no id, no name),
  `DefaultTheme` (Default, the 1.38 look, its one copy, in code), `Theme`
  (the list, the loader that lays a theme file over Default, `Apply`, the
  switch), `Controls.xaml` (every control template, shared by every window
  and every theme), the shape catalogue (`ShapeCatalogue`, drawn by
  `ThemeShape`), the frames (`ThemedBorder`, `FrameGeometry`, `ThemedBar`)
  and the painted glow (`PaintedGlow`, `CutOutline`); the fit factor
  (`Themes/Fit/`: `FitProbe`, the walk; `FrameContract`, the tight strings;
  `FitFactor`, the numbers). The plan and the
  owner's decisions: `Desktop\Pandora Overlay Files\pandora-themes\PLAN.md`,
  with `DESIGN.md`, `REVIEW.md` and `EDITOR.md` beside it.
- `Stats/` — the stats panel's trackers and rules.
- `Minimap/` — MinimapWindow; MapCanvas (the drawing every map shares) and the
  shared map menu; the area map (AreaMap, AreaBorders, AreaMapAsset); the zones
  (ZoneSet, ZoneAsset; drawn on the map only); the pure map helpers.
- `BigMap/` — BigMapWindow ("the map" to players) and ScrimWindow, its backdrop.
- `Route/` — the route: Route (the list and its current stop, `route.json`),
  RouteTracker (the rule that moves along it, pure), RouteCode (a shared route as
  text). What acts on it is `Minimap/MapActions.Route.cs`, what draws it
  `Minimap/RouteDrawing.cs` and `MapCanvas.Route.cs`, its page
  `Settings/SettingsWindow.Route.cs` and `.RouteDrag.cs`.
- `Pack/` — the Pack widget (PackWindow) and its pure helpers: PackRows (who
  gets a row, showing what, and the frame's capacity), PackLeavers (the held
  leavers) and PackAttention (its wake rule). Its MainWindow part is
  `Shell/MainWindow.Pack.cs`, its options on `Settings/SettingsWindow.Friends.cs`.
- `Waypoints/`, `Friends/`, `Activity/`, `Prime/`, `Rules/`, `Skins/`,
  `Storage/` (Dino storage), `Account/` (the in-app sign-in), `Updates/` (the
  update card), `Settings/` (the paged dialog, one partial per page).
- `Sound/` — the app's sound (Nov 2026, built on the branch `games`; A101): the
  one speaker for the whole app (`ISpeaker` with `NullSpeaker`; `WaveOutSpeaker`,
  its thread and the winmm device in `WaveOut.cs`; `SpeakerMix`, its pure mix),
  with two channels, `SpeakerChannel.Games` and `.Clicks`, so a game's stop never
  cuts a click and a click never touches a game's sound; and the click layer
  (G27): `UiClicks` (the one class handler and its marks), the gate `ClickSound`
  (the Settings switch, the Games window's mute and step, the 80 ms gap),
  `ClickBank` (the six files, read by the app's own reader) and `SoundSteps` (the
  five steps' one home). The speaker's lines go to the log's `LogSound` category.
  Its MainWindow part is `Shell/MainWindow.Sound.cs`. See `.claude/rules/sound.md`.
- `GamesHost/` — the app's side of the games (Nov 2026, built on the branch
  `games`): GamesWindow ("Games" to players, Ctrl+J), GamesFrame, GamesHost and
  GameCatalog (the listed games), GameSaveStore (their saves, under
  `%AppData%\PandoraOverlay\games`), GameGuard and GameFaults (a game that throws
  is closed, not the overlay), HealthWatch (the window's health warning),
  GamesGate and GamesKeys (the pure rules for what closes the window), and the
  games' sound gate (`GamesSound`: what may play, the mute and the five volume
  steps; it plays through the speaker in `Sound/` and hands a heard game's clicks
  to the click gate). Its MainWindow part is `Shell/MainWindow.Games.cs`.
- `Games/` — the games themselves, in projects of their own with their own
  namespaces (`PandoraOverlay.Games…`, the one exception to the flat namespace,
  G20): the Contract, the shared Engine, and one project per game (Hatchling, the
  first). They cannot reference the app; see `.claude/rules/games.md`.
- `Assets/` — `map.png`, `app.ico` (WPF Resources) and the embedded data
  (`rules.json`, `calibration.json`, `areas.png` + `areas.json`, `zones.json`;
  the CHANGELOG is embedded too, for the update card), and `Assets/Clicks/`, the
  six click sounds (`press`, `select`, `toggle-on`, `toggle-off`, `arm`, `back`;
  WAVs written by `tools/games-sound/clicks/`, checked in, embedded as
  `Clicks/<file>.wav`; A106).
- `Assets/Themes/` — one sparse file per theme but Default (`isle.json`,
  `pandora.json`, `nightshade.json`, `herbivore.json`, `carnivore.json`):
  only what differs from Default, by token path, and its fit factor. A new
  theme is one more file there and no other change (Pandora, the third,
  was, and Nightshade, the fourth; Herbivore and Carnivore, the fifth and
  sixth, were each designed and built by one session in an evening).
- `Assets/Fonts/` — one folder per bundled family, its files and its own
  licence as shipped (`Montserrat/`: four weights; `Rajdhani/`: three;
  `Orbitron/`: one; `Nunito/`: four; `Cinzel/`: one; each with its
  `OFL.txt`).
- `App.xaml(.cs)` (single-instance mutex, the settings move) and `Program.cs`
  (the entry point: Velopack's start-up call first, then WPF).
- `PandoraOverlay.Tests/` mirrors the folders.
- `packs/` — DATA, not code: five waypoint packs players import (with a README
  and an import walkthrough), converted once from VulnonaMAP's Gateway label
  data (vulnona.com, community-made): world cm = its Lat/Long × 1000, Long → X,
  Lat → Y (checked against hand-placed waypoints and a plot on
  `Assets/map.png`). Ids are deterministic (MD5 of "vulnona-gateway/<pack>/<record
  name>"), so a regenerated pack re-imports as duplicates. A credit line in
  each file (`Source`, `CopiedOn`) and in the README is enough (owner's call);
  the overlay never contacts vulnona.com; not in the release. Left out: fence
  gates, caves, air currents, other food spawns, zone shapes (those became the
  map's zone layers, below). These are
  user-imported waypoints from a community map — NOT the site's unapproved
  zone-overlay images (salt rocks included).
- `tools/area-map/` — the area map's generator and preview scripts, not part of
  the app. `Assets/areas.png` is HAND-CORRECTED: never re-run the generator over
  it without the owner's word. And nothing is ever written for one named area —
  everything about a particular map is input (owner's rule; see
  `.claude/rules/maps.md`).
- `tools/zones/` — `make-zones.ps1` converts a hand-downloaded VulnonaMAP data
  file into `Assets/zones.json` (the map's zone layers: where migration zones,
  patrol zones and sanctuaries CAN be; which is active is the game's secret).
  It makes no request and fails on anything it can't place; a re-run is a
  no-op. Refresh it after a game patch moves zones (Vulnona's index:
  vulnona.com/game/map/dat.txt), then a patch release. The plan and the owner's
  decisions: `Desktop\Pandora Overlay Files\pandora-zones\PLAN.md`.
- `tools/base-map/` — `make-base-map.ps1` makes `Assets/map.png` from a
  hand-downloaded VulnonaMAP picture (the owner's call, Dec 11 2026: a community
  tool, credited in the README and the CHANGELOG): it redraws the picture into
  the SITE's calibration frame through world coordinates (VulnonaMAP's placement,
  read from its page's script, is input: `vulnona-gateway.json`), so every marker
  keeps the site's calibration, and fills the frame past the picture with its
  sea; 2000 px by default (the map's zoom limit follows the picture's pixels). It
  makes no request; a new game patch = a new picture, a run, a look in game, the
  golden renders, a release. Placed by both sites' formulas the land overlapped
  92.3% (Dec 11), best at about 62 m east and 25 m south (`-ShiftEast`,
  `-ShiftSouth`, 0 until a check in game asks).
- `tools/map-sea/` — `clean-sea.ps1` cleans the open sea of the SITE's map picture (no
  longer the bundled one since `tools/base-map/`, Dec 11 2026): the
  site's picture pads the game's textured water with two flat colours, whose
  seams showed on the zoomed map; it makes the padding the textured sea's own
  average colour and fades the texture's grain into it over 120 px (land,
  shallows and the coasts' shadows untouched; the maps' fill beyond the picture
  reads the new corner, `MapBrushes.Sea`). Run on the site's
  ORIGINAL picture only (the bundled one is in git at 40e9a25), never on its
  own output: a second run fades further in, and the script refuses the same
  file for both. `Assets/map.png` was cleaned by it on Nov 29 2026.
- `tools/overlay-access/` — `make-access.ps1` turns the site's access header
  (one `name:value` line, from a hidden prompt or the release secret) into the
  scrambled, git-ignored `Assets/overlay-access.bin`; it never prints the line
  (see constraint 4 and Stack & build).
- `tools/app-icon/` — `make-icon.ps1` draws the app icon (`Assets/app.ico`: the
  tray, the windows, the update card, the installer) with WPF's vector drawing at
  every size from 16 to 256, each a PNG entry; never run by a build. The design is
  "Pandora frame" (the owner's pick, Nov 15 2026, from the icon canvas
  https://claude.ai/artifact/Qw7EGhw7RELx18uCMN374s): the minimap's arrow in the
  Pandora theme's orange on a near-black square with a lit top edge. It replaced
  the amber arrow of Sep 12 2026, which stopped at 64 px.
- `tools/games-art/` — the games' art generator (plain Node, no dependencies,
  never run by a build): sprites are drawn from shapes by one engine and written
  as atlases into each game's `Art/` folder, which is checked in and embedded.
- `tools/games-sound/` — the games' sound generator, beside the art's and apart
  from it (plain Node, no dependencies, never run by a build): each cue is
  rendered from its recipe by WebAudio's own definitions and written as a WAV
  into the game's `Sound/` folder (checked in and embedded), with a manifest, and
  `--board` writes the audition board into the git-ignored `out/`. One more set,
  `clicks/`, is not a game: the six click sounds, written to the app's
  `Assets/Clicks/` (A106). `SoundInStepTests` fails when a source changed without
  a rebuild (`node tools/games-sound/<game>/build.js`, or `clicks/build.js`).
- `.claude/rules/` — conventions for writing new code in `Settings/`, the maps
  (`Minimap/`, `BigMap/`, the area tool), `Shell/`, `Core/`, the themes
  (`Themes/`, `Assets/Themes/`, `Assets/Fonts/`), the games (`Games/`,
  `GamesHost/`, `tools/games-art/`, `tools/games-sound/`) and the app's sound
  (`Sound/`, `Assets/Clicks/`); each loads when a matching file is touched.
  `.claude/skills/release-pass/` — the release procedure (see Releases);
  `.claude/skills/patch-notes/` — the Discord post for a release
  (a short intro, then New / Changes / Fixes / Removed);
  `.claude/skills/orchestrated-build/` — how a big feature is built by a team of
  sessions: an orchestrator, a planner woken for plans and verdicts, workers in
  their own worktrees, and the planning folder as the shared board (the games').

## Architecture

- Dependency rule: `MainWindow` → { `PollService`, `OverlayConfig`,
  `WaypointLibrary` } and `PollService` → `PandoraClient`.
  `PandoraClient`/`OverlayConfig`/`WaypointLibrary` have zero WPF references —
  keep it that way. Windows receive the library like the config (pure
  consumers; the minimap redraws on its `Changed`, MainWindow saves on it).
- ONE request stream: PollService owns the client, the timers and the busy
  guard, and every request goes through its gates; windows are pure consumers
  of its events. N windows, still one stream — that is what preserves
  constraint 3.
- Every widget and the control panel derive from `OverlayWindowBase`
  (click-through, no-activate, edit-mode drag with snapping, appearance, the
  fade); the map, its backdrop and the snap guides are their own windows.
- MainWindow owns whatever must outlive a widget being hidden: the config, the
  PollService, the waypoint library, the route, the friend book, the activity log
  and its feeds, the area journal, the trail, the map menu's actions.
- The games are fed, never asking (Nov 2026): `MainWindow.OnSnapshot` hands
  every successful poll to `GamesHost.Feed`, which gives each game four values
  (in game, species, gender, growth; the gender only to tell one life from the
  next), window open or not. A game → the Engine →
  the Contract; the app → the Contract and each game; nothing under `Games/` can
  reference `PollService`, the client, the config or the session (the compiler
  holds that), and the forbidden list refuses the plain ways round it
  (networking, reflection by name, a picture fetched by address, another
  assembly's embedded files: the Engine alone reads a game's own, A94): a guard
  against an API reached for by accident, not a sandbox. A game's sound is the
  host's (`IGameHost.Sound`, A77): a game hands over one of its own, only for
  the player's clicks and their playback, never for a reading (A85), and the
  host plays it only while that game is on screen, not paused and not muted
  (A79). The games add no
  request and no request trigger (constraints 1 to 4 stand as they are).
- One speaker, MainWindow's (`Shell/MainWindow.Sound.cs`, A101): it makes the
  `WaveOutSpeaker` in its constructor and disposes it at the exit after both
  gates, the games' (`GamesSound`, over the speaker's Games channel) and the
  clicks' (`ClickSound`, over its Clicks channel). A click is the app's and no
  window asks for it: ONE class handler on every `ButtonBase` (`UiClicks`, A104)
  plays it for the player's own left click of the mouse, and a game's click is
  the Engine's rule through the Contract's `IGameSound.Click` (A105), handed to
  the click gate, only for the instance heard, by the games' gate (which takes the
  gate's interface, `IClickSink`, A114). Never for a key, automation or
  code, never on the tray (Windows' own menu); the sink that plays is null on any
  thread MainWindow did not set it on, so a test, a dialog a test builds and the
  render harness are silent. The click layer adds no request, no timer and no
  process (constraints 1 to 4 stand).

## Runtime expectations

- Game must run **borderless windowed** (overlay can't beat exclusive fullscreen).
- `inGame:false` during server restarts/menus is normal — UI shows "Not in-game"
  and self-recovers. `getplayerdata` upstream only includes spawned players.
- Growth (owner's server knowledge, Sep 2026): Isla Pandora runs a **1.3×**
  growth multiplier vs official; total grow time differs per species; growth
  does NOT appear to pause when starving/dehydrated. GrowthTracker measures
  the effective rate, so none of this needs configuring.
- Status line shows the last update; "Disconnected · retrying (…)" on errors,
  the brackets naming the cause in our own words since 1.36
  (`ConnectionProblem`: no connection, no answer, blocked by the website,
  website error 502 …; the type's name for anything else, as every case read
  before). The site's refusal twice running → "Session ended · sign in again
  from the tray" and the tray's "Sign in again…" entry. Cloudflare's block page
  (a build without the access header, or one the site no longer accepts) reads
  as "(blocked by the website)", and as "(HttpRequestException)" before 1.36:
  1.34 and older have shown that for every player since Oct 12 2026.

## Roadmap

The release history is CHANGELOG.md (player-facing; the update card shows it).

**Never tested in a real session** (checked by tests or renders only, or not at
all) — say so when it matters:
- From 1.46.0 (no pre-release and no fresh reviewer's read, the owner's call; the
  owner checked in game the heatmap with its grey backing, the sea and its edge,
  Port's closed border, the new map lining up with the arrow, the minimap's 12×, the
  Settings zoom slider, the map at its top zoom, Dino storage's small map, the heatmap
  and the islands' coasts: "checked everything, things look good", Dec 11 2026): a
  heatmap picture the lift can't separate, which hides the layer (made-up pictures
  only; the site's real ones always separated); the lift's ~27 ms per fetch on the UI
  thread on a weaker PC (timed on the build PC only); the 2000 px map, the map's 6.9×
  and the minimap's 12× on other PCs and display scales; `MapBrushes.Sea`'s fallback
  when the picture's corner can't be read (by reading only); area borders near coasts
  that moved in game 0.22 (`Assets/areas.png` was hand-fitted to the site's older
  picture; the borders follow it within about 60 m).
- From 1.45.0 (no pre-release and no fresh reviewer's read of the last work, the
  owner's call; the games were built Nov 14 to 16 2026 on the branch `games`, the
  first part by an unattended run). The owner ran the Release build in game on Nov
  16 and found that "everything turned out well" and "all the checks seem to pass",
  without itemising what he tried, so every item below stays listed: none was
  confirmed one by one. From the games: everything in game was checked before that
  by tests and off-screen renders only. The window over The Isle and its
  keys (Ctrl+J, the cursor let go, Esc and J on their release with the game not
  reacting); the focus rule and a click on the game closing it, and reopening
  mid-run; the frame rate (the presenter alone was timed: 0.6 ms a frame at 100%
  and 200%, 2.3 ms at 150%, not WPF's own composition over the game); pixel art at
  fractional display scales (the arithmetic is tested, the placement is not); the
  six themes (renders: the window and every Hatchling screen fit in each, and no
  theme's `Fit` moved); the health warning (a pure rule: a hit, or a fall of 2
  points within 2 minutes, so a drain slower than a point a minute is not
  caught, and whether anything harmless falls that fast is unknown; up to 15 s
  late after a spawn (60 s after ten minutes not in game), since opening Games
  nudges no poll, which constraint 2 leaves to the owner); saves across an
  update, Exit and a Windows shutdown (temp folders only,
  the real data folder never written by a test); growth seen against a storage
  swap (the rule, not the server's real growth); the API's spelling of the 21
  species against Hatchling's table (only "Deinosuchus" seen in a sample; a name
  the table doesn't know pays nothing, logged once each time the game is
  started, without the name); nothing seen moving (the walk,
  a bite, a turn's pace); Hatchling's balance, which is a bot's: nobody has
  played its rules by hand. From the games' sounds (G26, built Nov 15 2026; before
  the owner's run of Nov 16 nobody had heard a sound of the games in the overlay,
  every check being of what a game hands a fake speaker, a fake device or a
  board): the owner's seven picks and the 22 new cues by ear, the demo turns'
  density at Normal and Fast, and the second board whole (its 2.3 MB page was
  opened only in parts, its match figures only in Chromium); the default volume
  (step 3) against The Isle's own sound, and the bite landing with its blow;
  crackle, with The Isle running and after an hour with the window open (the real
  device ran once, silence only, on an idle PC, and the spike's full-load run is
  the only evidence under load); the first cue after a launch, which waits for the
  device's first open (about 93 ms from the play to the device on the build PC,
  silence only); a device unplugged or in exclusive use, none at all, one that
  stops handing buffers back (closed after 3 s, A91), a changed default device
  and a Bluetooth headset (the failure paths ran on a fake device only, and
  whether a real driver stalls is unknown); the overlay's entry in Windows'
  volume mixer, and the PC's sleep with the window closed; the mute, the `−`
  and `+`, the preview, and the speaker's glyphs
  and pips in a real session (renders at 96 DPI only; the glyphs are WPF's font
  fallback); nothing sounding with the window closed, on the grid, under the
  health warning or after a click on the game (tests with a fake speaker only);
  Exit from the tray while a turn plays, whose cue is cut, not faded (A90);
  MainWindow making the speaker and disposing it (compiled and tested lazy, never
  run); whether the gate's 40 ms and six-at-once limits ever drop one of
  Hatchling's cues at Fast (reasoning, not a test). From the click sounds (G27,
  built Nov 15 to 16 2026; before the owner's run of Nov 16 nobody had heard a
  click in the app, and no real mouse click has been made in a test: a
  window a test builds can't hold a mouse capture, so the tests open the click
  layer's bracket through the real input manager with a MouseUp of their own and
  call the button's own click inside it, A107; the known key paths (Space and
  Enter on a focused button, an access key, a key pressed inside a release),
  automation's Invoke and a click raised in code are tested silent, and any other
  key raises its click inside its own input item, never inside a left release,
  A111): a real left click ticking, and Space, Enter, Esc and
  every hotkey not (the mouse path is the owner's hand); each surface (Settings'
  nav, checks, radios, a slider's release, the click volume's own release at the
  new level, the armed buttons, ✕ and Close, the control panel with Exit silent,
  the maps' menus and their ticks, the update cards, the sign-in window's buttons,
  the Games window's tiles, "‹ Games", ✕ and the warning's button, its mute
  silencing its clicks and its step setting their level), and Hatchling's table
  above all, with nothing during a turn and no double with `hatch`, `choose`,
  `shuffle`, `unlock` or `reward`; the six by ear in the overlay with The Isle
  running (whether `select`, the commonest, is soft enough to hear twenty times a
  minute, whether `arm` is distinct without alarm, whether the 80 ms gap reads as
  a guard or as lost clicks, whether the clicks sit under the games' cues); the
  default (on, step 3) against The Isle; the first click after a launch, which
  waits for the device's first open (about 93 ms on the build PC, silence only),
  a click after the stream's 3 s idle close, a Bluetooth headset (which may
  swallow a click whole), the overlay's one entry in Windows' volume mixer for
  clicks and games together; Sign out's second click, the one armed site no test
  makes (it writes the real `config.json`), and the map's real popup menu (the
  builder's buttons were clicked outside a Popup); a touch or pen tap (WPF should
  promote it to a mouse event; not tried); the known limit that an exception
  contained in the middle of a release (a game's only) leaves that frame looking
  live, by reading (A112); MainWindow's constructor and exit with the click layer
  (compiled, never run). Guards: 2221 tests in the app's project and 2396 in the
  games' (4617, 0 failed); the golden renders: the minimap's identical in every
  theme, the windows mode differing only on Settings › Hotkeys in every theme
  (the new Games row; no baseline re-recorded), plus two one-off differences that
  did not repeat (three pixels of About's render once, one render step that
  failed once), and, since the Games window's scale (A75), run once, in Default
  only (C03's run, Nov 15 to 16 2026): Settings › Hotkeys and Settings › Widgets
  (A75's GAMES group) differing at 1x and 2x, and with the click layer Settings ›
  General too (the click row and a longer hint under SOUNDS); the other themes by
  reading, and the minimap mode not run since (untouched); the harness draws no
  Games window and makes MainWindow without running its constructor, so no
  sound's gate or speaker either, and never attaches the click layer; no baseline
  re-recorded; CI's SDK 8 not run (SDK 9 here).
- Dino storage's Delete (1.33; the owner kept their dino).
- The map's own friends rule (tests only), weaker PCs, high DPI (1.34).
- A PC without the WebView2 Runtime (1.31; the installer's fetch).
- Smart App Control; a PC without .NET 8 (the installer's runtime fetch) (1.30).
  Defender, Bitdefender and SentinelOne were tried: SmartScreen once on the
  installer, nothing on updates.
- The calibration retry after a failed launch fetch (1.31.2; tests only). A
  real failed fetch with the bundled seed standing in was seen in a player's
  log (Nov 6 2026), but no retry after a good poll.
- From the areas (1.29): the crossing blink, "Uncharted", and the edit-mode
  hover outline (tests and renders only at release).
- The map's zones (1.35): whether they match the game's own (the data covers
  0.21.720–0.21.772). The Layers menu, every zone kind and the readout were
  checked in game by the owner (Oct 19).
- The site client no longer following redirects (1.35): a redirect from the
  site would now fail (none seen in Oct 2026). The access header itself was
  checked in game on every page that talks to the site, with a local build
  and with the v1.35.0-rc.1 install, whose release build ran the access steps
  (Oct 19).
- The log (1.36): run in game by the owner with Detailed log on, from a
  plain-folder build (Oct 21: launch, idle, in game, the auto-hide,
  hide-all, edit mode, the map, a Prime check, Open log folder), and the
  requests in it matched the pacing rules; the hidden-surface fix (no
  roster request on a hide) was seen in the same evening's last log. Not
  yet seen: the update to 1.36, a refused session, the 2 MB roll-over, a
  real crash. An installed copy's log with failed requests came from a
  player (Nov 6 2026, 1.42.0).
- The status line's words for a failed poll (1.36, `ConnectionProblem`):
  a player reported "blocked by the website" on a real block (Nov 6 2026);
  the other words tests only (the owner skipped the network-off test). About's "Report a problem" opening GitHub's form chooser, and the
  bug-report form itself, were not tried (the chooser needs a login).
- Updating to 1.37 with the stats panel at a size other than 100%: the
  control panel then starts at 100% (`ControlPanelScale`; tests only). The
  rest of 1.37 was checked by the owner (Oct 22–23): every Settings page,
  the control panel's slider, and area-named waypoints on both maps,
  pasted codes included.
- From 1.38 (no pre-release, the owner's call): a Windows shutdown with the
  overlay running, so its save and log lines and the handler starting no
  request (`OnSessionEnding`; code only); the "update available" card
  closing on a click elsewhere (to try at 1.39: the card is drawn by the
  copy that runs, so 1.38's rule first shows on a newer release); the focus
  rule on other PCs. The rest was checked by the owner in game (Oct 24),
  the "not signed in" answers included, and the card after the update to
  1.38 closed on a click away.
- From the themes (1.39): Isle on other PCs and display scales (1.25×
  rendered only); a PC without hardware rendering; the "update available"
  card in Isle (drawn by the copy that runs: a 1.39 copy offered 1.40.0);
  the Settings dialog's small-screen limit (a probe only). The rest was
  checked by the owner in game (Oct 25–26, `pandora-themes\CHECKLIST.md`,
  no tweaks): the switch with every window up and Settings open
  (`config.json`'s layout keys identical, only `Theme` changed), hover and
  press, a real sign-in on Isle, a restart on Isle, an older
  `config.json`, a switch mid-glide, and the glow over the game (about 100
  fps in every phase; the painted glow cost what none did, a live effect
  more); and the "updated" card at the update to 1.39.0, which closed on a
  click away.
- From Pandora (1.40, no pre-release, the owner's call): other PCs and
  display scales (1.25× rendered only); a real update in Pandora (the
  cards are drawn by the copy that runs, and a 1.39 copy has no Pandora:
  its cards first show at 1.41). The rest was checked by the owner in game
  on a Release build (Oct 27–29, no tweaks): the switch between all three
  themes with every window up and Settings open (positions and Scale
  values the same, only `Theme` changed), About's font line in each theme,
  Skins, Dino storage and the sign-in window signed in, the map and its
  Layers menu, and a restart on Pandora.
- From 1.40.1 (no pre-release, the owner's call): the sign-in window at
  its new width on small screens and other display scales, and Discord's
  QR code showing in it without zoom (the layout test and the Oct 26
  measurement of Discord's page only). The QR login itself works in the
  window: a player signed in with it on 1.40 after zooming the page out
  (Oct 29).
- From 1.41.0 (no pre-release, the owner's call): Nightshade on other PCs
  and display scales (1.25× rendered only); the update cards in Nightshade
  (drawn by the copy that runs: a 1.41 copy first shows them at the next
  release); Skins' tiles and Dino storage's cards in Nightshade (the
  harness is signed out); the carry-over of the one Names tick into the
  map's three on a `config.json` from 1.40 (tests only). The rest was
  checked by the owner in game on the Release build (Oct 30): Nightshade's
  look, the switch between all four themes with every window up and
  Settings open (nothing moved), the map's three name ticks, the waypoint
  dots staying put when a names tick flips, About's credit line in each
  theme, Skins in Nightshade without a scrollbar, and the log's fit line.
- From 1.42.0 (no pre-release, the owner's call): the tracking line's glide
  on a weaker PC, and the map's line on other display scales (the minimap's
  renders only); whether a slow heal, under about 25 minutes per full bar
  at 3 s polls, ever shows the health label (tests only); Herbivore and
  Carnivore on other PCs and display scales (1.25× rendered only), their
  update cards (a 1.42 copy first shows them at the next release), their
  Skins tiles and Dino storage cards (the harness is signed out); the
  "nearest" markers fix as a deliberate check (a test, and a day's play);
  the Themes page's six rows on a small screen (a probe only). The owner
  played a day on the merged build (Nov 2–3) and reported no glaring
  issue, without a checklist: what was tried is not itemised.
- From 1.42.1 (no pre-release, the owner's call; the release pass's in-game
  list was not reported as tried): the heatmap kept through a real failed
  fetch (tests against a fake site only); the new failure words on the
  sign-in window (off-screen renders and the layout test in every theme),
  Settings → Account (no test or render reaches it), Skins, Dino storage
  and Prime (tests through the real client against a fake site, Prime's
  line measured in every theme); the log's Ray note in a shipped copy (a real
  block went through the handler once, in a temporary test) and on a real
  challenge (fake answers only); the update from 1.42.0 on Herbivore or
  Carnivore, those themes' first update cards.
- From 1.43.0 (no pre-release, the owner's call): a real respawn mid-route; a route across
  a server restart; a fast dino passing a stop between polls, and whether 50 m is
  right (the owner walked it, Nov 6, without calling it wrong); the real clipboard
  for Copy and Paste (the driver and tests use a stand-in, so as not to touch the
  player's), and a route pasted from a real chat; Esc on a drag (routed key events
  only, the driver's window has no keyboard focus); the map's menu entries for
  sharing (tests only); the drag in other themes and at other display scales (the
  driver runs Default at 100%, flipping themes only as chaos); a 64-stop route on
  a weaker PC. The drag itself was driven with real WPF input and tried by the
  owner, who found the two looks it replaced and could not bring its first bug
  back (Nov 6). The chaos run's last result: 0 failures (Nov 7).
- From 1.43.1 (no pre-release, the owner's call): the fallback to the old list
  address against the real site (tests against a fake site only: the new address
  answered every time); a session the website has ended, which now costs two list
  requests, as on the site's page; the skin hotkey, "Apply your favourite" and the
  ★ on a tile since the move (the favourites' ids were found in the new list from
  the owner's browser, the key itself not pressed); Refresh inside the 30 s floor; a
  list where some skins have colours and some have none (tiles of two heights in a
  row). The list (90 skins), its pictures, an apply from a tile and the tiles
  without dots were seen by the owner in game (Nov 9).
- From 1.44.0 (after the pre-release 1.44.0-rc.1; no fresh reviewer's read, the
  owner's call): the shipped Pack rules with friends in game: the nearest filling
  the frame and the 100 m margin before a swap, the held "Not in game" row, a
  friend hiding their location left out, the ticked mode, switching Shows back to
  all (tests and renders only; rc.1's Pack, with Watch ticks and a cap of 11, is
  what Findert and friends tried, and their feedback became these rules); the Pack
  starting off on an update (tests only); the Layers menu in the owner's hands (the
  build session's driver, with the real pointer: 28 of 28, Nov 9); other PCs and
  display scales. The owner ran it in game on Nov 10, in Pandora with nobody on
  their dino: the empty Pack and the new control panel ("seems to work well").

SHIPPED in 1.46.0 (Dec 11 2026, no pre-release, the owner's call; built Nov 24 to
Dec 11 on `main`, one commit a piece; the plan, the measurements and every call:
`Desktop\Pandora Overlay Files\pandora-heatmap\PLAN.md`): **the heatmap without the
site's map**: `HeatmapLift` takes the heat alone out of the site's opaque picture
(over its grey ground, alpha = max − min and the premultiplied heat = pixel − min,
exact), the caption dropped, a picture that can't be separated hiding the layer, and
`Compose` lays a grey of our own map only under the heat's footprint, then the heat at
the site's 55%, so weak heat reads on the forest; **VulnonaMAP's newer island picture**
(the owner: "a community tool, so we can use it"; credited in the README and the
CHANGELOG), Gateway for game 0.22, redrawn into the site's calibration frame at 2000 px
by `tools/base-map/` so every marker keeps the site's calibration (it lined up in
game, no shift); the map's zoom limit follows the picture's pixels (about 6.9×) and so
does **the minimap's centered zoom, now up to 12×** (`MinimapWindow.MaxZoom`); the sea
beyond the picture read from its corner (`MapBrushes.Sea`), and area borders closed
along the picture's edge (`AreaBorders`). `tools/map-sea/` cleans the site's picture's
padded sea; it was the bundled map's for two weeks and stays for the site's picture
only. No endpoint, pace, cookie or process change. Guards: 2265 tests in the app's
project and 2396 in the games', 0 failed; every theme's baselines re-recorded in both
modes after the owner's look (the minimap's all, for the new picture; the windows
mode's Settings › General, Hotkeys, Widgets and Maps, the first three carried since
1.45), then identical in every theme (646 and 1,207 renders).

SHIPPED in 1.45.0 (Nov 16 2026, no pre-release, the owner's call; built Nov 14 to
16 on the branch `games` and merged into `main` at 6e6ba85): **games in the overlay**,
for AFK growing: a Games window (Ctrl+J) with a grid of games, and the first,
**Hatchling**, a turn-based roguelite that rewards growing every species on the
server. The owner's decisions (G1 to G27 and G29), the plans, every decision made
without him (A, H, R) and the report: `Desktop\Pandora Overlay Files\pandora-games\`.
The games now have sounds (G26, Nov 15 2026; `PLAN-SOUND.md` there, decisions A77
to A90, H95 to H101, R1 to R7): 29 cues for Hatchling, made by code
(`tools/games-sound/`), played by the host, and a mute and five volume steps on
the Games window's header (the third the default, sound on).
The overlay and the games have click sounds (G27, built Nov 15 to 16 2026;
`PLAN-CLICKS.md` there, decisions A98 to A114, H102, H103, R8 to R11, G29): six cues
in one family (`press`, `select`, `toggle-on`, `toggle-off`, `arm`, `back`, 15 to 80
ms each; take A of each is the owner's), made by code (`tools/games-sound/clicks/`)
and played for the player's own left clicks of the mouse in the overlay's windows,
the Games window and a game, never for a key, automation or code and never on the
tray. Settings › General › Sounds has one row, "Click sounds", a box owning a
1-to-5 slider, **on by default at step 3** (A103), so an update turns clicks on for
every player: the release's notes must say so (`PLAN-CLICKS.md` 5.2). In the Games
window the clicks also obey its mute and its step. The speaker moved to `Sound/` and
became the whole app's (A101). With them: **the new app icon** ("Pandora frame",
`tools/app-icon/`), and two hotkey fixes from the run's review (G34): the map
ignores the bare M repeat of the Ctrl+M that opened it (`BigMap/MapKeys.cs`), and
the tray's sign-in window suspends the hotkeys as Settings does (`SuspendHotkeys`).
Guards at the release: 2229 tests in the app's project and 2396 in the games', 0
failed; the golden renders (rp145, every theme, both modes): the minimap identical
to its baselines, the windows mode differing only on Settings › General, Hotkeys and
Widgets (the click row, the Games row, the GAMES scale), and Nightshade's About at 2x
by the 3 pixels seen once before; every size its Default twin's; no baseline
re-recorded. No endpoint, cookie or process change in the diff.

SHIPPED in 1.44.0 (Nov 10 2026, after the pre-release 1.44.0-rc.1 on Nov 9; no
fresh reviewer's read, the owner's call): **the Pack widget**, the stats of your
friends on your dino. The plan, the board and every decision:
`Desktop\Pandora Overlay Files\pandora-friend-strips\` (NOTES.md, BRIEF.md);
built by one Opus 5.5 session from the brief. The rows follow the website's own
Friends stats panel (read from its script, Nov 9): bars only for a friend in
game, sharing their location, on exactly your dino; the small frame by default,
the large a choice, full or compact rows, its own Scale. rc.1 went to Findert,
who asked for it, and friends: it had Watch ticks and a cap of 11. Their feedback
(why a cap, why other species, a "follow all") became the shipped rules: every
friend on your dino by default ("Shows: Only ticked" the other choice), no cap,
the nearest filling the frame with a 100 m margin before a swap, rows in name
order, "+N more", other species and hidden friends not listed, a leaver's row held
five minutes. **The Pack starts off** for everyone (the owner, Nov 10: it can be
empty, unlike the other widgets, and an update must not put it on anyone's screen
or resume friends requests); the control panel's Pack button shows it. **The
control panel's Layers menu**: Map view, Heatmap and Areas in one menu (the view,
the two layers, their hotkeys), to make room for the PACK group in the same
940 × 74. No endpoint, cookie or process change: the Pack is one more friends
surface in `FriendsWantedFor` and asks once when it appears. Guards: 1436 tests;
the minimap's renders identical in every theme; in the windows mode only the
control panel's and the Friends page's renders changed, plus the Pack's new
scenarios, recorded as baselines in every theme at 0803d98 after the owner's look
in game (Nov 10); the harness's `WindowScenarios.cs` took the build session's
scenarios. The hero is the owner's Pandora shot with the empty Pack filled from a
render (Vonczz and Zorro) and the caption box under the Activity feed, since the
Pack sits in the box's usual place.

SHIPPED in 1.43.1 (Nov 9 2026, no pre-release and no fresh reviewer's read, the
owner's call): a patch. **Settings › Skins shows the skins again.** The website
moved its list to `POST /api/extras/patreon/skins`; its page asks that first and
the old `/api/skins/patreon-skins` only after a JSON answer with no list in it, and
the old one, which the overlay asked alone since 1.28, answered a success with no
skins (87 skins on Nov 8, 0 on Nov 9, in the owner's log). The overlay does what the
page does (`PatreonSkins.IsList`, the second request decided in `PollService.Skins`):
two requests at most per fetch, under the old floors. The skins keep their fields
and ids, but for the colours and `sv`, which the new list leaves out: **a tile
shows no colour dots** when the website sends no colours, instead of the site's
seven greys (the owner's call). Guards: 1379 tests; every theme's renders identical
to its baseline in both modes (1,615), Skins drawn signed out; no baseline changed.
Constraint review offered, not run.

SHIPPED in 1.43.0 (Nov 7 2026, no pre-release and no fresh reviewer's read, the
owner's call; built Nov 6–7 on `main`, one commit a step): **the route**. Ordered
stops on both maps, walked like a GPS; the plan, every decision and
what building changed: `Desktop\Pandora Overlay Files\pandora-route\PLAN.md`; the
mockup: https://claude.ai/artifact/UK1sYYTGNPMKfn97nhissM. The idea that carries it:
the current stop IS the tracked waypoint, so the ring, the edge indicator, the
footer and the line from your arrow follow it with nothing new, and running or
paused is read from the tracking, never stored. No constraint touched: computed from
the position already polled, no endpoint, no pace, no write; a shared route is
clipboard text. A player with no route sees no change on the maps. A reached stop
wakes the Activity widget: the owner's call against the rule on chores. Guards:
1352 tests; the driver above. The owner's calls on the drag are in
`SettingsWindow.RouteDrag.cs`'s summary. The owner looked at sharing in game and
called it good (Nov 7), without itemising what was tried. Every baseline in every
theme was recorded after that, at 4d08dae: before it the minimap's renders were all
identical, so a player with no route draws as before, and the windows differed only
on the Settings pages, whose nav gained a row. At the release every theme's renders
matched their baselines in both modes (1,615). No network, cookie or process change in
the diff; the one new timer scrolls a list during a drag and leads to no request.

SHIPPED in 1.42.1 (Nov 6 2026, no pre-release, the owner's call): a patch.
**A failed heatmap fetch keeps the last picture** while it is under ten
minutes old, instead of blanking both maps for a minute or more (no request
added; `PollService.Maps.cs`). **A blocked request says so:** a player's
sign-in succeeded and Cloudflare then refused the one `auth/me` that confirms
it, and the window showed "HttpRequestException" and sent him to his browser,
which can't help. The sign-in window, Settings → Account, Skins, Dino storage
and Prime now use the status line's words (`ConnectionProblem`), and a block
has advice of its own (`SignInPolicy.ConfirmFailure`). **The log's line for a
website's 4xx or 5xx carries a note** (`RequestLogHandler`): Cloudflare's Ray
ID and block or challenge, or "no Cloudflare ray"; the Ray is the one header
value the log may hold, on the owner's okay (constraint 4). That player's case
stays open with the site's dev: his home ethernet and WiFi are refused while
his phone's hotspot and a VPN pass, with the same PC, copy and session, so it
follows his home connection, and the overlay does nothing to get past it.
Guards: 1079 tests; every theme's renders identical to its baseline in both
modes (1,411); no baseline changed. Constraint review offered, not run: no
network, timer, cookie or process change in the diff.

SHIPPED in 1.42.0 (Nov 3 2026, no pre-release, the owner's call; the five
features built in one evening by five parallel Opus 5.5 sessions from the
briefs in `Desktop\Pandora Overlay Files\pandora-four-features\`, merged
the same night, the release pass run alone on the owner's word): **the
growth header counts to the next stage** (`Stats/GrowthReadout.cs`: "64% ·
~1h 20m to Adult", no "Growth", no decimal, the percent floored; "64%"
while measuring, "64% · paused", "Elder" at 100%; the last stage is
"elder" everywhere, the theme token `Growth.FullyGrown` keeping its name;
the frame contract's header strings are the longest new forms); **the
tracking lines** (`MapCanvas`: a dashed line from your arrow to the tracked
waypoint and another to the tracked friend, in the target's own data
colour, no casing, the ends moved with the arrow's and the marker's glides,
a stub to the clamped marker in the centered view; no setting); **the
health bar's time label** (`Stats/HealthTracker.cs`: "full ~14m" after two
rising steps, "~3m" after four similar small drops and no spike of about
2% within 30 s, shown under 60 min and kept to 65, stamina's format, both
views, under the time-left tick, no cue); **Herbivore** (`herbivore.json`,
"Forest": moss green and cream in Nunito, rounded, a quiet frame, honey
amber for Prime Elder and the highlights, the bullet ❧, Fit 0.97) and
**Carnivore** (`carnivore.json`, "Blood and bone": crimson in Rajdhani, cut
corners and hexagons, two lit corners, the under-25% state bone-white with
its halo, old gold, the bullet ◆, Fit 1.00), each designed on a canvas the
owner approved inside the session that built it (`pandora-themes\
HERBIVORE.md`, `CARNIVORE.md`); the Waypoints and Friends lists taking the
frame's room; and a fix found on the way: under the "nearest" policy a
rebuilt set of markers glided in from the panel's corner (`Marker.Fresh`
and the carry-over, as friends had). Found and fixed at the merge: the two
repo-wide theme scans walked into the app's worktrees under `.claude` (they
skip it now), and the golden harness's project took main's build whatever
`-Repo` said (both run scripts set `OverlayDir`/`OverlayRepo` now; the
five sessions had worked round it). Clear, the colour-blind theme, stays
designed and unbuilt (the owner, Nov 2: not now). Guards: 1051 tests;
Default re-recorded in both modes after the owner's day of play (the
header text, the 13 tracking scenarios, the Themes page's rows, the
reworded time-left tick), Herbivore's and Carnivore's baselines recorded
then too.

SHIPPED in 1.41.0 (Oct 30 2026, no pre-release, the owner's call): **the
fit factor** (`pandora-themes\FIT.md`), **Nightshade**, the fourth theme,
which it was built for, and two map changes from other sessions. Nightshade
and Calico are both designed in Nunito, whose line box runs taller than
Segoe UI's, so a theme's body font is drawn at one factor, `"Fit"` in its
file (0.85 to 1.00), computed by `FitFactorTests` from the frame contract
and the walk over the dialogs; below 0.85 a font is refused. Every body
text size is a `Theme.Size.N` key now, the Settings pages not shown are
Collapsed (each measured on its own), and a theme switch logs one line with
the theme's factor and a count of overflows. The walk gives a scroll area
no slack: it spills where WPF would draw its bar, by WPF's own comparison
(Nightshade's Skins page showed a bar 0.46 px over its column at 0.98,
which a half pixel had let through). Default, Isle and Pandora compute
1.00. Nightshade (`nightshade.json`, from `pandora-themes\NIGHTSHADE.md`:
Cinzel titles over Nunito, the violet `#A879FF`, a pink `#F38BD9` lighting
two corners of every rounded frame and "Prime Elder", red only under 25%)
computes 0.97, its text 3% smaller; its baselines were recorded after the
owner's look. The map's one Names tick became three, Area names, Waypoint
names and Friend names, in a section of the Layers menu under the layers
(a player's ask; `BigMapNames` keeps its key as the area names, and the
two new keys read as it until a file holds their own, so an update opens
the map as it was), and the waypoint dots no longer shift by a pixel when
a names tick flips (the markers' cached picture now has a frame on whole
device pixels round the map, `MapCanvas.PlaceCacheFrame`). Guards: 963
tests; every theme's renders identical to its baseline in both modes.

SHIPPED in 1.40.1 (Oct 29 2026, no pre-release, the owner's call): **the
sign-in window shows Discord's QR code**. Discord's login leaves the code
out on a page under about 831 px; the window was 620 wide from 1.31 on
(its browser 584), so every sign-in took a password, which Discord can
follow with an email check for a new device (the window forgets Discord
on close), and a player without access to their email could not sign in
(a support ticket, Oct 26). Now 920 × 690 (`SignInFrame`), the browser
884, held to 860 by `SignInFrameTests`, with no theme in the test.

SHIPPED in 1.40.0 (Oct 29 2026, no pre-release, the owner's call: no code
changed, and the owner checked it in game): **Pandora**,
the third theme, the islapandora.eu website's own look (Rajdhani with
Orbitron titles, near-black glass, the orange `#FF7A1A`, a 2 px lit top
edge on every frame, red only under 25%, a gold "Prime Elder"): one more
theme file, `Assets/Themes/pandora.json`, and its fonts, with no change
in `Themes/` (1.39's inert `Font.TitleFamily` and `Lit.Top` came alive).
The owner's calls on `pandora-themes\PANDORA.md`: no title glow, no
menu-row outline (an orange tint and orange text), no badge outline, the
check and the radio one look (solid orange, a dark mark). With it, the
rule that theme tests test the framework, never a theme (Conventions,
Oct 27). Pandora's baselines (93 and 156) after the owner's look. Guards:
905 tests; Default 62/62 and 104/104 identical, Isle and Pandora 93/93 and
156/156 against their own baselines, every themed render its Default
twin's size. The owner told the server team about a theme named after the
server before the release.

SHIPPED in 1.39.0 (Oct 26 2026), after the pre-release 1.39.0-rc.1 the
same day: **Themes**, a
Settings page of its own after General, one theme per line: **Default**,
the 1.38 look pixel for pixel, compiled in, and **Isle**, the game's own
look (Montserrat, dark glass, the cyan `#7FE3F0`, two cut corners lit in
cyan, hexagons), a sparse `Assets/Themes/isle.json`; switched live. The
owner's calls (PLAN.md's questions 1–30): every bar has the same four
quarter states, whose lines are the code's (25% the pulse, 50% Wounded and
the Survival wake, 75% the Combat wake); Isle is cyan and red only (health,
hunger and thirst red under 25%; stamina and damage always cyan; an amber
became a red text for a loss, the label colour for a state; green and gold
the accent); the map square-cornered with lit accents and no cut (it is
opaque). After the owner's looks in game: the control panel's compact
fixed frame (940 × 74, 10 px buttons) and the Settings dialog's fixed
frame in EVERY theme, the panel the one change to Default's look; an
ellipsis wherever Isle's font runs long, never another wording; Isle's
cards on solid surfaces. Inert in both themes, for later ones: a title
font (`Font.TitleFamily`), a lit top edge (`Lit.Top`), lit corners on a
rounded frame, a casing under the trail. Four more themes (Pandora,
Nightshade, Clear, Calico) are the owner's mockups, design only, beside the
plan; the editor is a later release (`EDITOR.md`). Guards: 916 tests;
Default 62/62 and 104/104 identical, every Isle render its Default twin's
size. Checked by the owner in game, the whole checklist (Oct 25–26, no
tweaks), and Isle's renders made a baseline of their own (Oct 26: 93 and
156). Out first as the pre-release 1.39.0-rc.1 (the owner's call: Isle's
1.5 px lit strokes and its glow depend on the display scale and hardware
rendering, and only the owner's PC had run them), after a fresh
reviewer's read of the diff against the hard constraints
(`pandora-themes\REVIEW-1.39-constraints.md`): no violation, one near miss
in the tests (a dialog test opening the website's pages with the real
site client), fixed before the tag with the notes that made the proof
stronger (a46eed1: a counting fake behind every Settings dialog a test
opens, the theme switch's test signed in so its count can fail, the unused
`Theme.Changed` gone). The rc.1 round: the owner installed it by hand,
not through the overlay's own update (so no update card was seen), and ran
Isle on it. No tester on another PC or display scale, so those stay
untried.

SHIPPED in 1.38.0 (Oct 24 2026): a player was attacked
with Settings open, and a click on the game left it on top with every hotkey
off. So: **Settings applies every change at once** (no Save or Cancel), and
**a click on the game** closes Settings, the update cards and What's new and
locks edit mode (`OverlayFocus`); the trail is kept an hour whatever its
setting; About's "Import from an older copy…" is cut; a Windows shutdown
saves and logs before the process is ended (`MainWindow.OnSessionEnding`;
before, the Oct 24 log just stopped); **the skin hotkey** (Ctrl+F9), which
applies **a favourite skin per species**, chosen with a ☆ on a Skins tile
and sending nothing (it replaced "Apply again"; the attacked player's idea,
the owner's per-species call); and **Esc locks edit mode**. A link or
folder Settings hands to the browser counts as a click away (the owner tried
both ways with a trial switch, now gone: the browser loading behind the
overlay "felt controlled"). **Esc acts on its RELEASE everywhere** (edit
mode, Settings, the map's Esc and M, the update cards), and a window keeps
the keystroke it acts on: the map closed on the press, the release reached
the game, and The Isle opened its menu (the owner, Oct 24; Esc on the
release in edit mode and Settings never did, which confirmed it). What's new
closing on an unhandled press also handed that keystroke on to Settings, so
one Esc closed both; now one Esc closes one window. The skin key was
Ctrl+F11 at first: F11 switches the game between windowed and fullscreen and
F12 is Steam's screenshot (the owner, Oct 24), so the other keys' fallbacks
dropped both too. **A new default layout** (the owner's ask, Oct 24): the
F-row's blocks, F1–F4 the overlay, F5–F8 the widgets in the control panel's
order, F9 the website, M the map (`OverlayConfig.DefaultHotkey`); an update
keeps a player's keys, and Settings → Hotkeys → "Use the default keys"
moves one over (the owner's pick of three; a migration of untouched
defaults was turned down). Checked by the owner in game (Oct 24), the
new layout, its button and the favourites included. The constraint review
before the tag (a fresh reviewer, the owner's ask) found no violation and
two near misses, both fixed: with no session (signed out, or ended by the
website) Check Prime and a skin apply answer "not signed in" and send
nothing (`PollService.NoSession`), and the shutdown handler marks the
overlay as exiting before Settings closes.

SHIPPED in 1.37.0 (Oct 23 2026): the **Settings revision** (owner's ask, Oct
22): the grouped nav (the overlay's pages, the website's under a caption,
About), the Widgets and Maps pages, General's Look and Sounds, Hotkeys, and
the control panel's own scale; and **area-named waypoints**. The dialog's
layout rules: `.claude/rules/settings.md`.

SHIPPED in 1.36.0 (Oct 21 2026): **app-wide logging**, modelled on Unreal
Engine's (owner's ask): categories, verbosity levels, Unreal's line and its
backup files. The owner's choices: on for every player at quiet levels;
`%LocalAppData%\PandoraOverlay\Logs`, ten files of 2 MB at most, backups
gone after 14 days; Settings → About's "Open log folder" and "Detailed log",
with the per-category levels in `config.json` only; an exception as its type
and stack trace. How it works: AppLog's summary.

Areas: new waypoints and pasted codes without a name are named after their
area ("Delta", "Delta 2"; "Waypoint N" at sea) since 1.37. Further border
corrections are painted into `Assets/areas.png`.

Later/maybe: official token auth (the nudge
went out with the heatmap ask ~Sep 14 2026, unanswered); Segoe Fluent Icons for
stat glyphs; layout presets beyond the default; splitting the stats panel out
of MainWindow into its own window (a refactor); if the Patreon skins page (a
pilot) works: the website's own favourites and custom presets (other
endpoints; the overlay's local per-species favourite came in 1.38); the
Lucky Wheel, Dino storage's sibling on the website
(owner: "ignore it for now"); code signing (SignPath
Foundation is the free route, the owner's side; Azure Artifact Signing is closed
to EU individuals).

## Decided against — don't re-propose

The owner turned these down; bring one back only if the owner raises it.
(Implementation-level rejections are commented in the code they concern.)

Widgets and the stats panel
- A widget that changes size (see Conventions): a shorter Combat panel (the
  player's literal ask) was turned down for the frame's sake.
- Emphasis by size: large health/stamina bars, big percents, bigger badges were
  rejected on sight — size is not how this overlay emphasises anything.
- Content changing by itself: no automatic switch to the Combat view on damage.
- The Combat view always lit (combat can be someone's default view; the fade
  would silently be off for them).
- Hunger/thirst estimates beyond 1 h (3 h read as clutter).
- Bundled or custom alert sounds: the Windows Exclamation sound; a custom one
  only if players ask.
- The games' sounds (G26) are the games' own, made by code, on the Games window's
  own mute and volume: no licence for the overlay's alerts, which stay Windows'
  "Exclamation" (`PLAN-SOUND.md`, risk 9).
- The click sounds (G27) are input feedback for the player's own left clicks, never
  an alert (no click for a reading, a timer, a hotkey, an update, a friend or a
  route stop, and none on hover, focus or a key), and no licence for the overlay's
  alerts, which stay Windows' "Exclamation" (`PLAN-CLICKS.md`, risk 10).
- A two-row control panel (one row, grouped by widget).
- A global scale multiplier on top of the per-widget sliders (Windows display
  scaling already does it, two multiplying sliders confuse, and scaling
  everything at once breaks snapped layouts).
- Vertical centring of the default layout (it runs into the game's
  bottom-right stat hexes).
- Per-widget show/hide or Check Prime in the tray.
- Persisting the hidden state; an auto-hide reveal that "stays until the next
  spawn" (tried Sep 24 2026: it read as a bug).

Activity and friends
- A row-per-friend Activity list (it would resize with the roster; the arrows
  already say who is where), and an Activity rows setting.
- A friend's stats anywhere on the overlay but the Pack (reversed for the Pack
  by the owner, Nov 3–8 2026, and opened to every friend on your dino by
  default after the first testers, Nov 10: your own dino only, by the website's
  own Friends stats rule), including a stats line for the
  tracked friend in the minimap footer (the footer is navigation only).
- A friends-only feed: your own events are always on, friends' are the
  default-on extra.
- Per-kind wake rules: any new line wakes the Activity widget (owner, Oct 5 2026).
- Feed lines for chores: waypoint edits, layer toggles, connection blips, Dino
  storage rename/delete, updates.
- A sound in the Activity widget, or the friend alert as an Activity option (it
  is MainWindow's, on General's Sounds with the other chimes since 1.37).
- Managing friends in the overlay (add, remove, requests, block, privacy): it
  stays on the website.

Maps
- A rotating (facing-up) minimap mode (Sep 2026).
- The map as a widget: no position, snapping, scale slider, Settings page or
  remembered zoom — it opens fitted to the land every time.
- Walking time in the map's cursor readout (the dino stands still while the map
  has focus).
- A name box in the map's right-click menu (names are typed on Settings →
  Waypoints); timing rules on that menu, or swallowing the click that closes it.
- Area borders in light lines, in the area colours, or cut down (a land mask,
  per-case outlines): every line, in dark navy (owner, Oct 2 2026).
- "Uncharted waters", or any word that claims water: it is "Uncharted".
- Caves and elevation in the area map: dropped, not deferred.
- Imported waypoint packs arriving visible: an import must never bury the map.
- Zones on the minimap (owner, Oct 12 2026): the map only. And the site's zone
  pictures as their source (raster, stale, patrols as points): VulnonaMAP's
  vectors were chosen.
- A route that works out a path or an order, and the word "planner" (Nov 6 2026):
  the overlay has no terrain data, so the lines are straight and the order is yours.
  A hotkey for Skip: "there's already enough" hotkeys. Stop numbers on the minimap:
  no room.

Settings and site features
- Mid-game flips in Settings (the heatmap checkbox was removed: a layer you flip
  is not a preference).
- A hidden warm-up to speed up the first opening of Settings ("we can live with
  this"); a cover or spinner over a list while it builds.
- An "Updates" page (About instead); an underlined "What's new" link (a button).
- Stock WPF chrome, the stock TabControl.
- Patreon skins as a widget or a control-panel button (a widget needs clicks and
  isn't watched); a local skin cooldown (the server's may vary by rank, like
  Prime's).
- Storing or retrieving dinos (the website can't either).
- Scraping the site's frontend bundle for data (see Permissions → Server rules).

Updates and the account
- Installing or downloading an update without a click: no "install
  automatically", no silent pre-download (Sep 2026).
- Tray balloons / Windows notifications for updates (Windows can snooze or
  swallow them): the overlay's own update card.
- The plain zip (dropped in 1.32).
- The cookie paste box and its DevTools walkthrough (Oct 7 2026): the
  `config.json` `Cookie` inbox stays as the undocumented emergency route.
- An API-first update check to stop the README's download badge inflating
  (Velopack reads `releases.win.json` from the last ten releases at every
  launch): the owner accepts the inflation, and the badge goes if it gets silly.

Themes (Oct 24–25 2026)
- Amber anywhere in Isle, and a colour per stat in Isle: cyan and red only.
- A theme editor, custom colours or a custom accent in 1.39: a later release,
  if ever asked (`EDITOR.md` beside the themes plan).
- A text-size step or a font-size offset per theme, or any size of a
  widget, a frame or a window (it could clip or rescale a frame); the few
  sizes inside a frame that the catalogue names (the badges, the map's two
  name sizes, the bar height, the panel's button size; themes PLAN.md
  section 12) are the exception. Another wording per theme (an ellipsis
  instead).
- The theme choice as a radio row on General: a page of its own.
- An `Effect` for a glow (measured: a live DropShadowEffect halves WPF's
  frame rate); a theme's own XAML (a theme picks from the shape catalogue).

The four-features brainstorm (Nov 2–3 2026)
- A "Waypoint here" hotkey and a "Copy my spot" hotkey: "there's already
  enough" hotkeys.
- A fight summary line in Activity: the tracker sees health drop, not why,
  so starvation or a fall would be summed up as a fight.
- Player theme files loaded from a folder before the theme editor exists:
  it waits for the editor.

## Conventions

- Code-behind over MVVM — deliberate at this size; don't introduce frameworks.
- Where a control goes (owner's rules, Sep 2026 — apply them to every new
  feature, and don't put one thing on all three surfaces by reflex):
  **Settings** = a preference: it has a value (number, text, key combo,
  choice) or is an on/off decided once; changed rarely; may need
  explanation or validation. Test: "set once and forget?"
  **Control panel** = arranging the HUD: changes what is on screen right
  now, belongs to one widget (goes in that widget's captioned group), fine
  to be unreachable while locked. Test: "part of composing my layout?"
  **Tray** = only (1) lifelines that must work while locked, hidden or with
  dead hotkeys — edit mode, hide/show overlay, settings, exit; (2) alerts
  needing a persistent home — update, hotkey conflict, session ended; (3)
  mid-game actions with no hotkey — "Server rules…". The tray must never grow
  with the number of widgets: no per-widget show/hide. A mid-game action used
  often earns a **hotkey** instead of a tray line (the heatmap and Check Prime
  did).
- **A button's click sound** (G27, A104): a new button needs nothing, the class
  handler gives every `ButtonBase` its click by type. A button that dismisses
  (✕, Close, Cancel, Later, Keep) is marked `Back` (`UiClicks.Cue`), a two-click
  one `Arm` with `UiClicks.Armed(button)` in its arming branch, and one with a
  sound of its own, or that must be silent, `None`. Details:
  `.claude/rules/sound.md`.
- Every distinct widget gets its OWN size slider in Settings (owner's rule):
  `UiScale` (stats panel), `MinimapScale`, `PrimeScale`, `ActivityScale`,
  `PackScale` — a new
  widget ships with one (override `AppearanceScale`). The control panel has its
  own too, `ControlPanelScale` (1.37; it rode `UiScale` before), and so has
  the Games window, `GamesScale` (Nov 15 2026, the branch `games`: 75% to
  150% like the rest, clamped to the screen, the layout fixed). All behave
  alike (owner, Oct 6 2026): plain numbers defaulting to 1.0, no seeding from
  another widget, no migration. No global multiplier on top.
- **A widget never changes size.** Every widget is 298 wide on one of two fixed
  frames (`WidgetFrame`: the minimap and the Prime tracker share the large one,
  the stats panel and the Activity feed the small one; the Pack takes either,
  the player's choice on Settings → Friends, and never switches by itself) and
  lays its content out
  inside; additions overlay existing space, transient things are popups. An
  update must never resize an existing widget — 1.25's move to the frames was
  the one accepted exception, never again. Since 1.39 the control panel
  (`ControlPanelFrame`) and the Settings dialog (`SettingsFrame`) are fixed
  frames too, the same in every theme. (How to build one:
  `.claude/rules/shell.md`.)
- **The look is a theme's** (1.39; how: `.claude/rules/themes.md`). A colour,
  corner, font or glow is a theme token, never a literal outside `Themes/`;
  data colours are the exception, the same in every theme (`MapBrushes`,
  `SiteBrushes`). No code outside `Themes/` asks which theme is on: the code
  names STATES (a bar's quarters, a Prime row's Met / Unmet / Lost / Fresh, a
  frame's Locked / Edit) and decides which applies; a theme colours them. A
  theme paints only: never a size, a position, a wording or a behaviour. A
  string that no longer fits in a theme's font ends in an ellipsis. A theme's
  body font is held to the frames by its fit factor (FIT.md, Oct 30 2026: one
  number per theme, `"Fit"` in its file, 0.85 to 1.00, computed and checked
  by `FitFactorTests`; below 0.85 the font is refused), so no body text size
  is a literal: `Theme.Size.N` in XAML, `Theme.Current.Size(n)` in code, a
  title alone keeping its own. A glow is painted, never an `Effect`. A
  code-built Settings page redraws from the
  data it holds, never by its `Open…` (a theme click must never become a
  request trigger, constraint 2).
- **Tests test the theme framework, never a theme** (the owner, Oct 27
  2026): every theme, a player's own later included, must work within the
  framework, so no test names a bundled theme, pins its values or keeps a
  list of exceptions per theme. A test holds EVERY theme to a framework rule
  (iterating `Theme.All`) or builds a sample theme of its own; a theme's
  design is judged in game and in the golden renders. The one exception is
  Default's pin (`DefaultIsTodaysLook`): today's look must never move.
- Settings apply at once (1.38, the owner's call, Oct 24 2026: no Save or
  Cancel, like Windows 11's Settings), and no setting ever needs a restart.
  A click on the game, Esc, ✕ or Close closes the dialog and loses nothing.
  What removes many things at once or moves the layout asks for a second click.
- Destructive actions are armed in place by a first click, never a modal box.
- The app always starts visible; hidden states are runtime-only.
- No stock WPF chrome in any of our windows: every control kind has its own
  dark template (one set, `Themes/Controls.xaml`, since 1.39); icons are font
  glyphs (✕ ♂ ♀, text badges), not image files.
- Game art may be image files (G21, the owner, Nov 2026): sprites and tiles are
  data art, the same in every theme, like the map's data colours. The overlay's
  own chrome keeps "icons are font glyphs", and every WORD a game shows is themed
  text held by the fit factor.
- User content (`waypoints.json`, `route.json`, `friends.json`) is kept apart from config and
  the cookie vault.
- Player-facing text states only what the API shows: never "died" (a fresh life
  "started a fresh Deino", leaving "is no longer in game"); never that drain
  varies with activity (unverified), who hit you, or that every hit is caught.
- Players never see "big map": it is "Map" / "the map" in Settings, the
  CHANGELOG, the README and Discord posts. The classes and `BigMap*` keys keep
  their names (owner's call).
- CHANGELOG entries are player-facing text: the update card and the GitHub
  release show them.
- Fail soft: config/crypto/HTTP errors degrade to a UI state, never crash.
- File size (owner, Oct 9 2026): split a class into another partial part
  (`Class.Topic.cs`) when it holds a second topic that reads on its own,
  such as a feature's requests or a page's section, not to meet a line
  count; past about 800 lines, look for such a seam. Never a "manager"
  class or a folder shuffle. Current style is regions + XML doc comments.

## Releases

- Current: 1.46.0. The csproj `<Version>` is the single source of truth
  (SemVer: features bump minor, fixes patch); each release is an annotated
  `vX.Y.Z` tag, and pushing it runs `.github/workflows/release.yml`.
- Never bump the version or tag a release without the owner's explicit "do
  the release pass" (a version number in a request is not that); push only
  when the owner asks. When they say it, or ask for any
  release, pre-release or hotfix, use the `release-pass` skill
  (`.claude/skills/release-pass/SKILL.md`). It starts with a checklist for the
  owner, never with the bump, and holds the release model, rc tags and
  hotfixing.
- Never move or re-tag an existing tag; a broken release is fixed forward with
  the next patch.
