namespace FightingTogetherRelationship.Models
{
    /// <summary>
    /// Minimal battle-side snapshot used by the pure relation calculators.
    /// </summary>
    internal sealed class BattleSideSnapshot
    {
        internal BattleSideSnapshot(int troopCount, int casualties)
        {
            TroopCount = troopCount;
            Casualties = casualties;
        }

        internal int TroopCount { get; }

        internal int Casualties { get; }

        internal int TotalTroops => TroopCount + Casualties;
    }
}
