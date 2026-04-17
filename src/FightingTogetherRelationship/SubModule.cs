using System;
using System.IO;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace FightingTogetherRelationship
{
    /// <summary>
    /// Entry point for the Fighting Together Relationship mod.
    /// Loads XML settings and registers the campaign behavior that applies
    /// relationship changes after battles.
    /// </summary>
    public class SubModule : MBSubModuleBase
    {
        /// <summary>
        /// Loads module data files and initializes settings.
        /// </summary>
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            try
            {
                VerifyModuleDataFilesExist();
                FightingTogetherRelationshipContext.Settings =
                    new FightingTogetherRelationshipConfigLoader().LoadFromPath(
                        FightingTogetherRelationshipContext.ConfigPath);

                InformationManager.DisplayMessage(
                    new InformationMessage("Loaded 'Fighting Together Relationship'.", Colors.Green));
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(
                    new InformationMessage(
                        $"Fighting Together Relationship load error: {ex.Message}",
                        Colors.Red));
            }
        }

        /// <summary>
        /// Registers the campaign behavior when a campaign starts.
        /// </summary>
        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);

            if (game.GameType is Campaign)
            {
                CampaignGameStarter campaignStarter = (CampaignGameStarter)gameStarterObject;
                campaignStarter.AddBehavior(new FightingTogetherRelationshipBehavior());
            }
        }

        private static void VerifyModuleDataFilesExist()
        {
            if (!File.Exists(FightingTogetherRelationshipContext.ConfigPath))
            {
                throw new FileNotFoundException(
                    "The mod settings file could not be found.",
                    FightingTogetherRelationshipContext.ConfigPath);
            }

            if (!File.Exists(FightingTogetherRelationshipContext.LanguageFilePath))
            {
                throw new FileNotFoundException(
                    "The language string file could not be found.",
                    FightingTogetherRelationshipContext.LanguageFilePath);
            }
        }
    }
}
