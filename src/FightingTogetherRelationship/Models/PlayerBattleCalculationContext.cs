namespace FightingTogetherRelationship.Models
{
    /// <summary>
    /// Pure calculation context for player-side post-battle relationship changes.
    /// </summary>
    internal sealed class PlayerBattleCalculationContext
    {
        internal PlayerBattleCalculationContext(
            BattleSideSnapshot allySide,
            BattleSideSnapshot enemySide,
            float contributionRate,
            bool playerWon,
            bool playerLeaderIsMainParty)
        {
            AllySide = allySide;
            EnemySide = enemySide;
            ContributionRate = contributionRate;
            PlayerWon = playerWon;
            PlayerLeaderIsMainParty = playerLeaderIsMainParty;
        }

        internal BattleSideSnapshot AllySide { get; }

        internal BattleSideSnapshot EnemySide { get; }

        internal float ContributionRate { get; }

        internal bool PlayerWon { get; }

        internal bool PlayerLeaderIsMainParty { get; }
    }
}
