namespace FightingTogetherRelationship.Models
{
    /// <summary>
    /// Pure calculation context for AI-only post-battle relationship changes.
    /// </summary>
    internal sealed class AIBattleCalculationContext
    {
        internal AIBattleCalculationContext(
            BattleSideSnapshot winnerSide,
            BattleSideSnapshot defeatedSide,
            bool defeatedIsDefender)
        {
            WinnerSide = winnerSide;
            DefeatedSide = defeatedSide;
            DefeatedIsDefender = defeatedIsDefender;
        }

        internal BattleSideSnapshot WinnerSide { get; }

        internal BattleSideSnapshot DefeatedSide { get; }

        internal bool DefeatedIsDefender { get; }
    }
}
