# RaidSettingsSkipper

A client-side BepInEx mod for SPT 5.0 that skips the pre-raid settings screen — the step between
location select and the raid. Fika is supported but not required.

## What it does

The screen is skipped whenever either of these is true:

- **The config checkbox is ticked** (the default). PMCs go straight from location select to insurance
  (when that screen would show) or match accept.
- **Fika is installed and the server sets `canEditRaidSettings = false`.** Fika blocks the settings
  window and only shows a "raid settings are disabled" notification, so the screen isn't needed.

Untick the checkbox on a plain SPT install, or on a Fika server that allows raid settings, and the
screen behaves exactly as vanilla.

Skipped raids still use the server's raid settings. The defaults the screen would have loaded from
the SPT server (AI amount and difficulty, bosses, tagged & cursed, random weather/time) are loaded
anyway, and on Fika they are handed to the raid the same way closing the screen would.

Because the screen is never built and never enters the screen queue, it is also gone in the back
direction: pressing Back on the following screen returns you to whichever screen came before it
(location select, or map point select if you went through it).

Vanilla SPT 5.0 already sends Scavs from location select to match accept, so there is no separate
Scav raid-settings path to skip.

## Configuration

`BepInEx\config\com.awnova.raidsettingsskipper.cfg`, or the F12 menu in game:

| Section | Setting | Default |
| --- | --- | --- |
| General | Skip raid settings screen | `true` |

The value is read each time the screen would be queued, so changes apply immediately — no restart.

## How it works

`MatchmakerOfflineRaidScreen` is built by `MatchmakerOperation.ShowMatchmakerOfflineRaidScreen`.
Location select and map points both funnel through it. A Harmony prefix takes the screen's own
"Next" branch (`_ShowMatchmakerOfflineRaidScreen_b__59_0`) and skips the body: Labs still forces
bosses, then insurance or match accept runs as vanilla would.

A skipped screen never runs its own `Show`/`Close` or the patches SPT and Fika attach to them, so the
mod replays the parts that matter. When the screen would show: SPT's
`SetPreRaidSettingsScreenDefaultsPatch` (server raid-menu defaults, offline toggle off). When it
would close: the screen's own raid mode hand-off and Fika's close patch (time/weather, waves,
metabolism, spawn place).

Fika is never referenced at compile time. `CanEditRaidSettings` (a property on `FikaPlugin.Settings`)
is looked up reflectively because Fika is optional. If Fika is absent or the property is not found,
the mod reports "can edit" and the config entry alone decides. Fika is found through BepInEx's plugin
list (`com.fika.core`), not by scanning assemblies.

The mod does not load alongside Fika.Headless, which drives this menu itself and patches the same
methods.

There is no simulated button click and no coroutine waiting on UI layout.

## Requirements

- **SPT 5.0** IL2CPP client. Fika optional.

## Build

Requires the .NET 10 SDK and an SPT 5.0 install.

```sh
dotnet build -c Release -p:GameDir="D:\SPT_5.0"
# add -p:DeployToGame=true to copy the DLL into BepInEx/plugins/RaidSettingsSkipper
```

## Credits

Approach inspired by [no-insurance](https://gitlab.com/vibrantrida/no-insurance), which showed that
these menu steps are best removed at the matchmaker transition rather than papered over in the UI.
