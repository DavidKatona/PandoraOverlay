---
paths:
  - "Core/**"
---

# Writing code in Core/

- `PandoraClient` and `OverlayConfig` have no WPF reference (nor has
  `Waypoints/WaypointLibrary`) — keep it that way. `PollService` (DispatcherTimer) and
  `HotkeySpec` (WPF key types) legitimately have one.
- **A new site call** goes through PandoraClient's site client (`_http`), which attaches the
  site's access header (`OverlayAccess`) and follows no redirects; never a client of its own
  for a site endpoint. The request in a `PandoraClient.<Feature>.cs` part, ALL its gating
  (busy flags, guards, floors) in a `PollService.<Feature>.cs` part, the pure parsing in
  the feature's own folder. The request sends the Cookie header and the Referer of the site
  page it mirrors, calls `UpdateRollingCookie` straight after SendAsync (before any status
  check — a failing answer may still carry the renewal), reads the body whatever the
  status where the site does, turns the site's refusal into `SessionEndedException`, and
  uses `ConfigureAwait(false)` inside. A write method is documented "NEVER on a timer or
  without a click". Results carry a Problem in `ConnectionProblem`'s words or cleaned
  server words — never raw text; server strings are mapped, or go through
  `PatreonSkins.Clean`.
- Every request gate is a pure `internal static` rule tested in `PandoraOverlay.Tests/Core`
  (`NextInterval`, `FriendsDue`, `CalibrationDue`, `SignedOutAfter`, `HeatmapWantedFor`,
  `FriendsWantedFor`, `HeatmapFresh` …). New gating follows suit.
- A new feature adds no timer or request stream of its own: windows consume PollService's
  events, which it raises on the UI thread.
- New network calls fail soft and surface `ConnectionProblem`'s words at most.
- **The log** (`AppLog`): a feature writes through its own category (a new one is declared
  in AppLog and listed in `Categories`), Unreal-style: `AppLog.Prime.Log("…")`,
  `.Warning(…)`, `.Verbose(…)`. State changes and outcomes at Log, anything every few
  seconds at Verbose, failures as Warnings with `AppLog.Short(ex)`, a crash with
  `Exception(LogVerbosity.Fatal, …)`. Facts and counts only (CLAUDE.md, constraint 4):
  never a header's value (but `RequestLogHandler`'s Ray ID), a body, server text (log "the website declined", not its
  words), a name, a Steam ID or a position. A new HttpClient is built with
  `RequestLogHandler` outermost, so its requests get their LogNet line. A new trigger
  of a poll, a roster or the heatmap names itself (`Nudge("…")`, `PollNowAsync("…")`,
  `RefreshFriendsAsync("…")`, `RefreshHeatmapAsync("…")`): the log writes the reason.

## The site's API (verified Sep–Oct 2026)

- `POST https://islapandora.eu/api/map/mylocation`, empty body (Content-Length: 0).
  Headers: `Cookie` (`connect.sid=...`, plus `cf_clearance=...` if one exists — the
  sign-in found none, Oct 2026), `User-Agent` (browser-like, from config),
  `Origin: https://islapandora.eu`, `Referer: https://islapandora.eu/live-map`,
  `Accept: */*`, and since 1.35 the site's access header (never named in this repo:
  CLAUDE.md, constraint 4).
- Answers: `{"inGame":false}`, or in game:
  `{"inGame":true,"player":{"steamId":"7656...","name":"Dave94Punk","dino":"Deinosuchus","gender":"Male","growth":0.416,"health":0.995,"stamina":1,"hunger":0.322,"thirst":0.77,"yaw":-140.394,"headFractured":false,"bodyFractured":false,"legsFractured":false,"x":6167.09,"y":-316782.07,"z":20754.4}}`
  Stats are 0–1 floats; x/y/z are Unreal world coords (cm); yaw is facing (deg).
- Every answer carries `Set-Cookie` renewing `connect.sid` (a rolling ~1-month
  session): `PandoraClient.UpdateRollingCookie` splices it in; persisted on exit.
- No session: a dead or missing cookie gets `403 {"error":"Forbidden"}` (a 403 with a
  JSON body); a Cloudflare block is a 403 with HTML and stays an ordinary failure.
- Behind Cloudflare. Since Oct 12 2026 the site's anti-abuse rule guards mylocation,
  friends, `/api/prime/check` and `/api/prime/cooldown`: browsers pass, a program gets
  Cloudflare's "Sorry, you have been blocked" page (403 `text/html`, a `CF-RAY` id, none
  of Express's headers), unless it sends the access header. Every other endpoint takes a
  plain HttpClient. Never get past the rule another way (browser imitation, TLS
  impersonation, requests run in WebView2). The backend is Express (`X-Powered-By:
  Express` and its `X-RateLimit-*` headers on its own answers); auth is the session
  cookie only. No endpoint tried in Oct 2026 redirects.
- `POST /api/map/calibration`: empty body, same headers; POST-only (GET 404s); works
  even unauthenticated. Verified answer (Sep 2026):
  `{"success":true,"scaleX":0.002001...,"scaleY":-0.002000...,"offsetX":1160.92...,"offsetY":1223.28...,"mapSize":2500,"pinOffset":{"x":-15,"y":25}}`
  The transform (note the negative scaleY and the flip; pinOffset applies to EVERY
  marker, the player's arrow included) is `MapCalibration.ToFraction` in
  `PandoraClient.cs`, with its comment.
- The site's map picture is `/assets/map-<hash>.png` (1000×1000); the hash changes per
  deploy. A copy was bundled as `Assets/map.png` from Sep 12 2026 (in git at 40e9a25;
  its sea cleaned by `tools/map-sea/` on Nov 29). Since Dec 11 2026 `Assets/map.png` is
  VulnonaMAP's newer picture instead, redrawn into the site's calibration frame by
  `tools/base-map/make-base-map.ps1` (2000 px), so the calibration still places every
  marker on it; the site's picture is no longer shown (the heatmap's heat is lifted out
  of it, `HeatmapLift`).
