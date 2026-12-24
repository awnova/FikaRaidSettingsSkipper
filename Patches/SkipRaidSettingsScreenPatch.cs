using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace RaidSettingsSkipper.Patches
{
    // Location select and the map points screen both jump here, for PMCs only: Scavs go straight to match accept.
    // Skipping it means Back never lands here either, since a screen only joins the back chain via ShowScreen.
    internal sealed class SkipRaidSettingsScreenPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // The prefix binds to these directly; checking them here turns a mismatched game build into an
            // Enable failure instead of a MissingMethodException when the player clicks Next.
            if (AccessTools.Method(typeof(MatchmakerOperation), nameof(MatchmakerOperation._ShowMatchmakerOfflineRaidScreen_b__59_0)) == null
                || AccessTools.Property(typeof(MatchmakerOperation), nameof(MatchmakerOperation._raidSettings)) == null
                || AccessTools.Property(typeof(MatchmakerOperation), nameof(MatchmakerOperation._offlineRaidSettings)) == null)
            {
                return null;
            }

            return AccessTools.Method(
                typeof(MatchmakerOperation),
                nameof(MatchmakerOperation.ShowMatchmakerOfflineRaidScreen)
            );
        }

        [PatchPrefix]
        private static bool Prefix(MatchmakerOperation __instance)
        {
            if (!Plugin.ShouldSkip)
            {
                return true;
            }

            RaidSettingsScreenEffects.OnScreenShown(__instance._raidSettings, __instance._offlineRaidSettings);

            // The screen's own Next handler: Labs' forced bosses, then insurance or match accept.
            __instance._ShowMatchmakerOfflineRaidScreen_b__59_0();

            // Vanilla closes the screen after the Next handler ran, so Labs' forced bosses are carried over too.
            RaidSettingsScreenEffects.OnScreenClosed(__instance._raidSettings, __instance._offlineRaidSettings);

            return false;
        }
    }
}
