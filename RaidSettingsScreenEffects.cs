using System;
using System.Text.Json;
using EFT;
using EFT.Bots;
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
            // SPT turns the offline toggle off, and Show's CheckCoopGameAvailable then sets SetRaidMode(false).
            if (raidSettings != null)
            {
                raidSettings.RaidMode = ERaidMode.Online;
            }

            if (offlineRaidSettings == null)
            {
                return;
            }

            offlineRaidSettings.RaidMode = ERaidMode.Online;

            try
            {
                DefaultRaidSettings defaults = JsonSerializer.Deserialize<DefaultRaidSettings>(
                    RequestHandler.GetJson("/singleplayer/settings/raid/menu"),
                    DefaultRaidSettings.SerializerOptions);
                if (defaults != null)
                {
                    BotControllerSettings botSettings = offlineRaidSettings.BotSettings;
                    botSettings.BotAmount = defaults.AiAmount;
                    botSettings.IsScavWars = false;
                    offlineRaidSettings.BotSettings = botSettings;

                    WavesSettings wavesSettings = offlineRaidSettings.WavesSettings;
                    wavesSettings.BotAmount = defaults.AiAmount;
                    wavesSettings.BotDifficulty = defaults.AiDifficulty;
                    wavesSettings.IsBosses = defaults.BossEnabled;
                    wavesSettings.IsTaggedAndCursed = defaults.TaggedAndCursed;
                    offlineRaidSettings.WavesSettings = wavesSettings;

                    TimeAndWeatherSettings timeAndWeatherSettings = offlineRaidSettings.TimeAndWeatherSettings;
                    timeAndWeatherSettings.IsRandomWeather = defaults.RandomWeather;
                    timeAndWeatherSettings.IsRandomTime = defaults.RandomTime;
                    offlineRaidSettings.TimeAndWeatherSettings = timeAndWeatherSettings;
                }
            }
            catch (Exception ex)
            {
                Plugin.LOG.LogWarning($"Could not load the server's raid settings defaults: {ex.Message}");
            }
        }

        // Mirrors MatchmakerOfflineRaidScreen.Close and Fika's MatchmakerOfflineRaidScreen_Close_Patch, the only way
        // the offline settings reach a Fika raid.
        internal static void OnScreenClosed(RaidSettings raidSettings, RaidSettings offlineRaidSettings)
        {
            if (raidSettings == null || offlineRaidSettings == null)
            {
                return;
            }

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
