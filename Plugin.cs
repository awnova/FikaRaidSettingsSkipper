using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using RaidSettingsSkipper.Patches;
using SPTushonka.Reflection.Patching;

namespace RaidSettingsSkipper
{
    [BepInPlugin("com.awnova.raidsettingsskipper", "RaidSettingsSkipper", "2.0.0")]
    [BepInProcess("EscapeFromTarkov.exe")]
    [BepInDependency("com.sptushonka.core")]
    [BepInDependency("com.sptushonka.custom")]
    // Fika.Headless drives this menu itself.
    [BepInIncompatibility("com.fika.headless")]
    public sealed class Plugin : BasePlugin
    {
        internal static ManualLogSource LOG;
        internal static ConfigEntry<bool> SkipRaidSettings;

        // Fika is only consulted when the user opted out: a server that disables raid settings
        // leaves the screen empty, so it is skipped either way.
        internal static bool ShouldSkip => SkipRaidSettings.Value || !FikaDetection.CanEditRaidSettings;

        public override void Load()
        {
            LOG = Log;
            SkipRaidSettings = Config.Bind(
                "General",
                "Skip raid settings screen",
                true,
                "Skip the pre-raid settings screen. When off, the screen is still skipped if a Fika server has raid settings disabled."
            );

            try
            {
                new SkipRaidSettingsScreenPatch().Enable();
            }
            catch (Exception ex)
            {
                LOG.LogWarning($"Failed to enable {nameof(SkipRaidSettingsScreenPatch)}; the game version is likely newer or older than this build. {ex}");
            }
        }
    }
}
