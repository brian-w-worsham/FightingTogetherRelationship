using System.Linq;
using FightingTogetherRelationship.Models;
using Xunit;

namespace FightingTogetherRelationship.Tests
{
    /// <summary>
    /// Tests the extracted player and AI relation calculators.
    /// </summary>
    public class RelationCalculatorTests
    {
        [Fact]
        public void PlayerCalculator_WhenBattleBelowThresholds_ReturnsNoChanges()
        {
            PlayerRelationCalculator calculator = new PlayerRelationCalculator();
            var context = new PlayerBattleCalculationContext(
                new BattleSideSnapshot(10, 5),
                new BattleSideSnapshot(20, 5),
                0.5f,
                playerWon: true,
                playerLeaderIsMainParty: true);

            var changes = calculator.CalculateRelationChanges(
                context,
                new FightingTogetherRelationshipSettings());

            Assert.Empty(changes);
        }

        [Fact]
        public void PlayerCalculator_WhenPlayerWinsOutnumberedBattle_ReturnsExpectedBoost()
        {
            PlayerRelationCalculator calculator = new PlayerRelationCalculator();
            var context = new PlayerBattleCalculationContext(
                new BattleSideSnapshot(70, 30),
                new BattleSideSnapshot(120, 80),
                0.5f,
                playerWon: true,
                playerLeaderIsMainParty: true);

            var changes = calculator.CalculateRelationChanges(
                context,
                new FightingTogetherRelationshipSettings());

            Assert.Equal(new[] { 5 }, changes.ToArray());
        }

        [Fact]
        public void PlayerCalculator_WhenPlayerWinsNarrowBattle_ReturnsExpectedBoost()
        {
            PlayerRelationCalculator calculator = new PlayerRelationCalculator();
            var context = new PlayerBattleCalculationContext(
                new BattleSideSnapshot(90, 30),
                new BattleSideSnapshot(80, 20),
                0.3f,
                playerWon: true,
                playerLeaderIsMainParty: true);

            var changes = calculator.CalculateRelationChanges(
                context,
                new FightingTogetherRelationshipSettings());

            Assert.Equal(new[] { 2 }, changes.ToArray());
        }

        [Fact]
        public void PlayerCalculator_WhenPlayerLosesWithStrongPerformance_ReturnsPositiveChange()
        {
            PlayerRelationCalculator calculator = new PlayerRelationCalculator();
            var context = new PlayerBattleCalculationContext(
                new BattleSideSnapshot(70, 10),
                new BattleSideSnapshot(70, 30),
                0.5f,
                playerWon: false,
                playerLeaderIsMainParty: true);

            var changes = calculator.CalculateRelationChanges(
                context,
                new FightingTogetherRelationshipSettings());

            Assert.Equal(new[] { 2 }, changes.ToArray());
        }

        [Fact]
        public void PlayerCalculator_WhenPlayerLosesAndIntegerDivisionTriggersBothLateBranches_ReturnsTwoChanges()
        {
            PlayerRelationCalculator calculator = new PlayerRelationCalculator();
            var context = new PlayerBattleCalculationContext(
                new BattleSideSnapshot(90, 10),
                new BattleSideSnapshot(150, 40),
                0.5f,
                playerWon: false,
                playerLeaderIsMainParty: true);

            var changes = calculator.CalculateRelationChanges(
                context,
                new FightingTogetherRelationshipSettings());

            Assert.Equal(new[] { 2, 4 }, changes.ToArray());
        }

        [Fact]
        public void PlayerCalculator_WhenHostileRelationApplies_ReturnsPenalty()
        {
            PlayerRelationCalculator calculator = new PlayerRelationCalculator();

            int? change = calculator.CalculateHostilePlayerRelationChange(
                new BattleSideSnapshot(0, 10),
                new BattleSideSnapshot(0, 70));

            Assert.Equal(-3, change);
        }

        [Fact]
        public void TryResolveCappedChange_WhenPositiveChangeExceedsCap_AppliesPartialChange()
        {
            bool applied = PlayerRelationCalculator.TryResolveCappedChange(
                98,
                5,
                100,
                out int appliedChange,
                out int newRelation);

            Assert.True(applied);
            Assert.Equal(2, appliedChange);
            Assert.Equal(100, newRelation);
        }

        [Fact]
        public void AiCalculator_WhenWinnerWasOutnumbered_ReturnsExpectedGain()
        {
            AIRelationCalculator calculator = new AIRelationCalculator();
            FightingTogetherRelationshipSettings settings = new FightingTogetherRelationshipSettings
            {
                EnableRelationGainAI = true
            };

            int? change = calculator.CalculateWinnerSideRelationChange(
                new AIBattleCalculationContext(
                    new BattleSideSnapshot(80, 20),
                    new BattleSideSnapshot(120, 80),
                    defeatedIsDefender: true),
                settings);

            Assert.Equal(4, change);
        }

        [Fact]
        public void AiCalculator_WhenDefenderLosesNarrowBattleWithFewerCasualties_ReturnsGainAndLoss()
        {
            AIRelationCalculator calculator = new AIRelationCalculator();
            FightingTogetherRelationshipSettings settings = new FightingTogetherRelationshipSettings
            {
                EnableRelationLossAI = true,
                EnableRelationGainAI = true
            };

            var changes = calculator.CalculateDefeatedSideRelationChanges(
                new AIBattleCalculationContext(
                    new BattleSideSnapshot(90, 20),
                    new BattleSideSnapshot(90, 10),
                    defeatedIsDefender: true),
                settings);

            Assert.Equal(new[] { 1, -2 }, changes.ToArray());
        }

        [Fact]
        public void AiCalculator_WhenHostileAiPenaltyApplies_ReturnsPenalty()
        {
            AIRelationCalculator calculator = new AIRelationCalculator();

            int? change = calculator.CalculateHostileAiRelationChange(
                new BattleSideSnapshot(0, 10),
                new BattleSideSnapshot(0, 80));

            Assert.Equal(-3, change);
        }
    }
}
