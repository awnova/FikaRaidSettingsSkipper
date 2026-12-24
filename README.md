# RaidSettingsSkipper

A client-side BepInEx mod for SPT 5.0 that skips the pre-raid settings screen — the step between
location select and the raid. Fika is supported but not required.

## What it does

The screen is skipped whenever either of these is true:

- **The config checkbox is ticked** (the default). PMCs go straight from location select to insurance,
  or to match accept if no trader offers insurance.
- **Fika is installed and the server sets `canEditRaidSettings = false`.** Fika blocks the settings
  window and only shows a "raid settings are disabled" notification, so the screen isn't needed.

Scav raids don't have this screen in SPT 5.0: the game goes straight to match accept, with or without
this mod.

Untick the checkbox on a plain SPT install, or on a Fika server that allows raid settings, and the
screen behaves exactly as vanilla.

Skipped raids still use the server's raid settings. The defaults the screen would have loaded from
the SPT server (AI amount and difficulty, bosses, tagged & cursed, random weather/time) are loaded
anyway, and on Fika they are handed to the raid the same way closing the screen would.

Because the screen is never built and never enters the screen queue, it is also gone in the back
direction: pressing Back on the following screen returns you to whichever screen came before it
(location select, or map point select if you went through it).

## Configuration

`BepInEx\config\com.awnova.raidsettingsskipper.cfg`, or the F12 menu in game:

| Section | Setting | Default |
| --- | --- | --- |
| General | Skip raid settings screen | `true` |

The value is read each time the screen would be queued, so changes apply immediately — no restart.

## How it works

`MatchmakerOfflineRaidScreen` is built in `MatchmakerOperation.ShowMatchmakerOfflineRaidScreen`. Location
select and the map points screen both funnel through it, for PMCs only. A Harmony prefix runs the
screen's own "Next" handler (`_ShowMatchmakerOfflineRaidScreen_b__59_0`) and skips the body: the handler
continues to the insurance screen, or to match accept when insurance isn't available.

A skipped screen never runs its own `Show`/`Close` or the patches SPT and Fika attach to them, so the
mod replays the parts that matter. When the screen would show: SPT's
`SetPreRaidSettingsScreenDefaultsPatch` (server raid-menu defaults, offline toggle off). When it would
close: the screen's own raid mode hand-off and Fika's `MatchmakerOfflineRaidScreen_Close_Patch`
(time/weather, waves, metabolism, spawn place).

Skipping it forward removes it backward too, for free. Queued screens form a linked list — each one
walks back to the current screen controller and stores it as its previous screen. A screen that
never calls `ShowScreen` never joins that list, so Back on the following screen returns to the screen
before it rather than to a settings screen you never saw.

Fika is never referenced at compile time. `CanEditRaidSettings` (a property on `FikaPlugin.Settings`)
is looked up reflectively because Fika is optional. If Fika is absent or the property is not found,
the mod reports "can edit" and the config entry alone decides. Fika is found through BepInEx's plugin
list (`com.fika.core`), not by scanning assemblies.

The mod does not load alongside Fika.Headless, which drives this menu itself.

There is no simulated button click and no coroutine waiting on UI layout.

## Requirements

- **SPT 5.0**. Fika optional (written against 3.0.0).
- .NET 10 SDK (for building).

SPT 5.0 moved the game to IL2CPP and BepInEx 6, so versions 2.0.0 and later target 5.0 only. Use 1.3.1 for
SPT 4.1.x and 1.1.0 for SPT 4.0.x.

## Upgrading to 2.0.0

2.0.0 is SPT 5.0 only. The DLL now lives in its own folder,
`BepInEx\plugins\RaidSettingsSkipper\RaidSettingsSkipper.dll`. The plugin GUID and config file name are
unchanged, so a config copied over from 4.1 still works. The separate Scav patch is gone, because SPT 5.0
no longer adds the screen to Scav raids.

## Upgrading to 1.3.1

Drop-in replacement for 1.3.0; your config is kept. No behaviour change: skipped screens now replay
the screen's own raid mode hand-off exactly as vanilla does, and support for Fika 2.2.x (SPT 4.0 only)
was removed from the Fika check.

## Upgrading to 1.3.0

Drop-in replacement for 1.2.0; your config is kept. New: Scav raids are skipped too, and skipped raids
now pick up the server's raid-menu defaults (and hand them to Fika raids).

## Upgrading to 1.2.0

1.2.0 is SPT 4.1 only. It will not load on 4.0.x — the type it patches does not exist there, and
BepInEx logs a patch error at startup. The DLL name and plugin GUID are unchanged since 1.1.0, so it
overwrites the old file cleanly and your config is kept.

## Upgrading from 1.0.x

Delete `BepInEx\plugins\FikaRaidSettingsSkipper.dll` before installing. The DLL name and the plugin
GUID both changed in 1.1.0, so the old file is not overwritten and both copies would load and patch.

## Build

1. Start the game once, so BepInEx generates `BepInEx\interop`.
2. Set `SPTBaseDir` in `RaidSettingsSkipper.csproj` to your SPT root folder (default `..\..\SPT 5`),
   or pass it on the command line.
3. Run `dotnet build`, or `dotnet build -c Release -p:SPTBaseDir=C:\SPT`.

The build writes `RaidSettingsSkipper.zip` to the project root, containing
`BepInEx/plugins/RaidSettingsSkipper/RaidSettingsSkipper.dll`. Extract it into your SPT folder.

## Credits

Approach inspired by [no-insurance](https://gitlab.com/vibrantrida/no-insurance), which showed me that
these menu steps are best removed at the `MainMenuShowOperation` transition rather than papered
over in the UI like my first attempt.
