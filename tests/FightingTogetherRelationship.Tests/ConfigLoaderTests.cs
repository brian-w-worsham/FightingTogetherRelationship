using Xunit;

namespace FightingTogetherRelationship.Tests
{
    /// <summary>
    /// Tests for XML settings parsing.
    /// </summary>
    public class ConfigLoaderTests
    {
        [Fact]
        public void LoadFromString_WhenUsingOriginalDefaults_ParsesExpectedValues()
        {
            string xml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Fighting_Together_Relationship>
  <Custom_Values enable=""false""><Minimum_Enemies>99</Minimum_Enemies></Custom_Values>
  <Relationship_Loss enable=""true""><Loss_Multiplier>1.0</Loss_Multiplier></Relationship_Loss>
  <Relationship_Gain enable=""true""><Gain_Multiplier>1.0</Gain_Multiplier></Relationship_Gain>
  <Relationship_Player_HostileAI enable=""false""></Relationship_Player_HostileAI>
  <Companions enable=""true""><Base_Value>0</Base_Value></Companions>
  <Spouse enable=""true""><Base_Value>0</Base_Value></Spouse>
  <Children enable=""true""><Base_Value>0</Base_Value></Children>
  <Chatlog_Output enable=""false""></Chatlog_Output>
  <Relationship_Between_AI enable=""false""></Relationship_Between_AI>
</Fighting_Together_Relationship>";

            FightingTogetherRelationshipConfigLoader loader = new FightingTogetherRelationshipConfigLoader();
            var settings = loader.LoadFromString(xml);

            Assert.False(settings.EnableCustomValues);
            Assert.Equal(50, settings.MinimumEnemy);
            Assert.Equal(30, settings.MinimumAlly);
            Assert.Equal(100, settings.RelationCap);
            Assert.True(settings.EnableRelationshipLoss);
            Assert.True(settings.EnableRelationshipGain);
            Assert.False(settings.EnableRelationshipBetweenPlayerAndHostileAI);
            Assert.True(settings.EnableCompanions);
            Assert.True(settings.EnableSpouse);
            Assert.True(settings.EnableChildren);
            Assert.False(settings.EnableChatLogOutput);
            Assert.False(settings.EnableRelationBetweenAI);
        }

        [Fact]
        public void LoadFromString_WhenCustomValuesEnabled_OverridesThresholdsAndCap()
        {
            string xml = @"<Fighting_Together_Relationship>
  <Custom_Values enable=""true"">
    <Minimum_Enemies>75</Minimum_Enemies>
    <Minimum_Allies>45</Minimum_Allies>
    <Relation_Cap>85</Relation_Cap>
  </Custom_Values>
  <Relationship_Loss enable=""false""></Relationship_Loss>
  <Relationship_Gain enable=""false""></Relationship_Gain>
  <Relationship_Player_HostileAI enable=""true""></Relationship_Player_HostileAI>
  <Companions enable=""false""></Companions>
  <Spouse enable=""false""></Spouse>
  <Children enable=""false""></Children>
  <Chatlog_Output enable=""true""></Chatlog_Output>
  <Relationship_Between_AI enable=""false""></Relationship_Between_AI>
</Fighting_Together_Relationship>";

            FightingTogetherRelationshipConfigLoader loader = new FightingTogetherRelationshipConfigLoader();
            var settings = loader.LoadFromString(xml);

            Assert.True(settings.EnableCustomValues);
            Assert.Equal(75, settings.MinimumEnemy);
            Assert.Equal(45, settings.MinimumAlly);
            Assert.Equal(85, settings.RelationCap);
            Assert.False(settings.EnableRelationshipLoss);
            Assert.False(settings.EnableRelationshipGain);
            Assert.True(settings.EnableRelationshipBetweenPlayerAndHostileAI);
            Assert.False(settings.EnableCompanions);
            Assert.False(settings.EnableSpouse);
            Assert.False(settings.EnableChildren);
            Assert.True(settings.EnableChatLogOutput);
        }

        [Fact]
        public void LoadFromString_WhenAiFlagsEnabled_ParsesNestedSettings()
        {
            string xml = @"<Fighting_Together_Relationship>
  <Custom_Values enable=""false""></Custom_Values>
  <Relationship_Loss enable=""true""><Loss_Multiplier>1.25</Loss_Multiplier></Relationship_Loss>
  <Relationship_Gain enable=""true""><Gain_Multiplier>0.75</Gain_Multiplier></Relationship_Gain>
  <Relationship_Player_HostileAI enable=""false""></Relationship_Player_HostileAI>
  <Companions enable=""true""><Base_Value>2</Base_Value></Companions>
  <Spouse enable=""true""><Base_Value>3</Base_Value></Spouse>
  <Children enable=""true""><Base_Value>4</Base_Value></Children>
  <Chatlog_Output enable=""true""></Chatlog_Output>
  <Relationship_Between_AI enable=""true"">
    <Relationship_Loss enable=""true""><Loss_Multiplier>1.5</Loss_Multiplier></Relationship_Loss>
    <Relationship_Gain enable=""false""><Gain_Multiplier>2.0</Gain_Multiplier></Relationship_Gain>
    <Relationship_Change_Hostile_AI enable=""true""></Relationship_Change_Hostile_AI>
  </Relationship_Between_AI>
</Fighting_Together_Relationship>";

            FightingTogetherRelationshipConfigLoader loader = new FightingTogetherRelationshipConfigLoader();
            var settings = loader.LoadFromString(xml);

            Assert.True(settings.EnableRelationBetweenAI);
            Assert.True(settings.EnableRelationLossAI);
            Assert.False(settings.EnableRelationGainAI);
            Assert.True(settings.EnableRelationBetweenHostileAI);
            Assert.Equal(1.5d, settings.RelationLossMultiplierAI);
            Assert.Equal(2.0d, settings.RelationGainMultiplierAI);
            Assert.Equal(2, settings.CompanionBaseValue);
            Assert.Equal(3, settings.SpouseBaseValue);
            Assert.Equal(4, settings.ChildrenBaseValue);
        }
    }
}
