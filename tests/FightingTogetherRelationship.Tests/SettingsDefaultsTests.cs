using FightingTogetherRelationship.Models;
using Xunit;

namespace FightingTogetherRelationship.Tests
{
    /// <summary>
    /// Verifies that the default settings mirror the original mod's XML defaults.
    /// </summary>
    public class SettingsDefaultsTests
    {
        [Fact]
        public void Defaults_MatchOriginalConfig()
        {
            FightingTogetherRelationshipSettings settings = new FightingTogetherRelationshipSettings();

            Assert.True(settings.EnableCompanions);
            Assert.Equal(0, settings.CompanionBaseValue);
            Assert.True(settings.EnableSpouse);
            Assert.Equal(0, settings.SpouseBaseValue);
            Assert.True(settings.EnableChildren);
            Assert.Equal(0, settings.ChildrenBaseValue);
            Assert.False(settings.EnableCustomValues);
            Assert.Equal(50, settings.MinimumEnemy);
            Assert.Equal(30, settings.MinimumAlly);
            Assert.Equal(100, settings.RelationCap);
            Assert.True(settings.EnableRelationshipLoss);
            Assert.Equal(1.0d, settings.LossMultiplier);
            Assert.True(settings.EnableRelationshipGain);
            Assert.Equal(1.0d, settings.GainMultiplier);
            Assert.False(settings.EnableChatLogOutput);
            Assert.False(settings.EnableRelationshipBetweenPlayerAndHostileAI);
            Assert.False(settings.EnableRelationBetweenAI);
            Assert.False(settings.EnableRelationGainAI);
            Assert.False(settings.EnableRelationLossAI);
            Assert.False(settings.EnableRelationBetweenHostileAI);
            Assert.Equal(1.0d, settings.RelationGainMultiplierAI);
            Assert.Equal(1.0d, settings.RelationLossMultiplierAI);
        }
    }
}
