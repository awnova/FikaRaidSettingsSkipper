using System;
using System.Text.Json;
using EFT;
using SPTushonka.Common.Http;
using SPTushonka.Custom.Models;

namespace RaidSettingsSkipper
{
    // A skipped MatchmakerOfflineRaidScreen never runs its own Show and Close, nor the patches SPT and Fika
    // hang off them, so the parts that touch raid settings are replayed here.
    internal static class RaidSettingsScreenEffects
    {
        // Mirrors SPT's SetPreRaidSettingsScreenDefaultsPatch (Show).
        internal static void OnScreenShown(RaidSettings raidSettings, RaidSettings offlineRaidSettings)
        {
            raidSettings.RaidMode = ERaidMode.Online;
            offlineRaidSettings.RaidMode = ERaidMode.Online;

            try
            {
                DefaultRaidSettings defaults = JsonSerializer.Deserialize<DefaultRaidSettings>(
                    RequestHandler.GetJson("/singleplayer/settings/raid/menu"),
                    DefaultRaidSettings.SerializerOptions
                );
                if (defaults != null)
                {
                    ApplyDefaults(offlineRaidSettings, defaults);
                }
            }
            catch (Exception ex)
            {
                Plugin.LOG.LogWarning($"Could not load the server's raid settings defaults: {ex.Message}");
            }
        }

        // The settings groups are structs behind interop properties: each has to be read, changed and written back.
        private static void ApplyDefaults(RaidSettings offlineRaidSettings, DefaultRaidSettings defaults)
        {
            var bots = offlineRaidSettings.BotSettings;
            bots.BotAmount = defaults.AiAmount;
            bots.IsScavWars = false;
            offlineRaidSettings.BotSettings = bots;

            var waves = offlineRaidSettings.WavesSettings;
            waves.BotAmount = defaults.AiAmount;
            waves.BotDifficulty = defaults.AiDifficulty;
            waves.IsBosses = defaults.BossEnabled;
            waves.IsTaggedAndCursed = defaults.TaggedAndCursed;
            offlineRaidSettings.WavesSettings = waves;

            var timeAndWeather = offlineRaidSettings.TimeAndWeatherSettings;
            timeAndWeather.IsRandomWeather = defaults.RandomWeather;
            timeAndWeather.IsRandomTime = defaults.RandomTime;
            offlineRaidSettings.TimeAndWeatherSettings = timeAndWeather;
        }

        // Mirrors MatchmakerOfflineRaidScreen.Close and Fika's MatchmakerOfflineRaidScreen_Close_Patch, the only way
        // the offline settings reach a Fika raid.
        internal static void OnScreenClosed(RaidSettings raidSettings, RaidSettings offlineRaidSettings)
        {
            raidSettings.RaidMode = offlineRaidSettings.RaidMode;

            if (!FikaDetection.IsLoaded)
            {
                return;
            }

            raidSettings.TimeAndWeatherSettings = offlineRaidSettings.TimeAndWeatherSettings;
            raidSettings.WavesSettings = offlineRaidSettings.WavesSettings;
            raidSettings.MetabolismDisabled = offlineRaidSettings.MetabolismDisabled;
            raidSettings.PlayersSpawnPlace = offlineRaidSettings.PlayersSpawnPlace;
        }
    }
}
