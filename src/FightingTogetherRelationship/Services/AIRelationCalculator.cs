using System;
using System.Collections.Generic;
using FightingTogetherRelationship.Models;

namespace FightingTogetherRelationship
{
    /// <summary>
    /// Pure implementation of the original AI-side relationship formulas.
    /// </summary>
    internal sealed class AIRelationCalculator
    {
        internal int? CalculateWinnerSideRelationChange(
            AIBattleCalculationContext context,
            FightingTogetherRelationshipSettings settings)
        {
            if (context == null || settings == null || !settings.EnableRelationGainAI)
            {
                return null;
            }

            int winnerTotal = context.WinnerSide.TotalTroops;
            int defeatedTotal = context.DefeatedSide.TotalTroops;
            int winnerCasualties = context.WinnerSide.Casualties;
            int defeatedCasualties = context.DefeatedSide.Casualties;

            if (winnerTotal >= defeatedTotal)
            {
                if (IntDivideAsDouble(winnerTotal, defeatedTotal) <= 1.2d && winnerTotal - defeatedTotal <= 80)
                {
                    if (defeatedCasualties > winnerCasualties)
                    {
                        return RoundAway(
                            RoundAway(1.5d + IntDivide(defeatedCasualties - winnerCasualties, 75)) *
                            settings.RelationGainMultiplierAI);
                    }

                    return RoundAway(RoundAway(2.0d) * settings.RelationGainMultiplierAI);
                }

                if (defeatedCasualties > winnerCasualties)
                {
                    return RoundAway(
                        RoundAway(1.1d + IntDivide(defeatedCasualties - winnerCasualties, 75)) *
                        settings.RelationGainMultiplierAI);
                }

                return 1;
            }

            if (IntDivideAsDouble(defeatedTotal, winnerTotal) >= 1.2d && defeatedTotal - winnerTotal > 60)
            {
                double ratio = IntDivideAsDouble(defeatedTotal, winnerTotal);
                return RoundAway(
                    RoundAway(2.4d + ratio + IntDivide(defeatedCasualties - winnerCasualties, 75)) *
                    settings.RelationGainMultiplierAI);
            }

            return RoundAway(
                RoundAway(2.0d + IntDivide(defeatedCasualties - winnerCasualties, 75)) *
                settings.RelationGainMultiplierAI);
        }

        internal IReadOnlyList<int> CalculateDefeatedSideRelationChanges(
            AIBattleCalculationContext context,
            FightingTogetherRelationshipSettings settings)
        {
            List<int> changes = new List<int>();
            if (context == null || settings == null || !settings.EnableRelationLossAI)
            {
                return changes;
            }

            int winnerTotal = context.WinnerSide.TotalTroops;
            int defeatedTotal = context.DefeatedSide.TotalTroops;
            int winnerCasualties = context.WinnerSide.Casualties;
            int defeatedCasualties = context.DefeatedSide.Casualties;

            if (winnerTotal >= defeatedTotal)
            {
                if (defeatedCasualties <= winnerCasualties)
                {
                    double ratio = IntDivideAsDouble(winnerTotal, defeatedTotal);
                    if (context.DefeatedIsDefender && (ratio < 1.2d || winnerTotal - defeatedTotal <= 40))
                    {
                        int casualtyBonus = IntDivide(winnerCasualties - defeatedCasualties, 35);
                        int relation = 1 + RoundAway(casualtyBonus);
                        changes.Add(Ceiling(relation * settings.RelationGainMultiplierAI));
                    }

                    if (context.DefeatedIsDefender && (ratio >= 1.2d || winnerTotal - defeatedTotal >= 90))
                    {
                        int casualtyBonus = IntDivide(winnerCasualties - defeatedCasualties, 30);
                        int relation = 2 + RoundAway(casualtyBonus);
                        changes.Add(Ceiling(relation * settings.RelationGainMultiplierAI));
                    }
                    else
                    {
                        int relation = RoundAway(-2 + IntDivide(winnerCasualties - defeatedCasualties, 75));
                        changes.Add(Ceiling(relation * settings.RelationLossMultiplierAI));
                    }

                    return changes;
                }

                int casualtyPenalty = IntDivide(defeatedCasualties - winnerCasualties, 50);
                changes.Add(Ceiling((-2 - casualtyPenalty) * settings.RelationLossMultiplierAI));
                return changes;
            }

            if (defeatedCasualties > winnerCasualties)
            {
                int sizePenalty = IntDivide(defeatedTotal - winnerTotal, 50);
                int casualtyPenalty = IntDivide(defeatedCasualties - winnerCasualties, 50);
                changes.Add(Ceiling((-3 - sizePenalty - casualtyPenalty) * settings.RelationLossMultiplierAI));
                return changes;
            }

            int finalSizePenalty = IntDivide(defeatedTotal - winnerTotal, 50);
            changes.Add(Ceiling((-3 - finalSizePenalty) * settings.RelationLossMultiplierAI));
            return changes;
        }

        internal int? CalculateHostileAiRelationChange(
            BattleSideSnapshot winnerSide,
            BattleSideSnapshot defeatedSide)
        {
            if (winnerSide == null || defeatedSide == null)
            {
                return null;
            }

            if (defeatedSide.Casualties <= winnerSide.Casualties || winnerSide.Casualties <= 0)
            {
                return null;
            }

            double value = -1.7d - IntDivide(defeatedSide.Casualties - winnerSide.Casualties, 50);
            return RoundAway(value);
        }

        private static double IntDivideAsDouble(int numerator, int denominator)
        {
            return denominator <= 0 ? 0d : numerator / denominator;
        }

        private static int IntDivide(int numerator, int denominator)
        {
            return denominator <= 0 ? 0 : numerator / denominator;
        }

        private static int RoundAway(double value)
        {
            return (int)Math.Round(value, 0, MidpointRounding.AwayFromZero);
        }

        private static int Ceiling(double value)
        {
            return (int)Math.Ceiling(value);
        }
    }
}
