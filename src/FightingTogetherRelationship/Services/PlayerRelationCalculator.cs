using System;
using System.Collections.Generic;
using FightingTogetherRelationship.Models;

namespace FightingTogetherRelationship
{
    /// <summary>
    /// Pure implementation of the original player-side relationship formulas.
    /// </summary>
    internal sealed class PlayerRelationCalculator
    {
        internal IReadOnlyList<int> CalculateRelationChanges(
            PlayerBattleCalculationContext context,
            FightingTogetherRelationshipSettings settings)
        {
            List<int> changes = new List<int>();

            if (context == null || settings == null)
            {
                return changes;
            }

            if (context.AllySide.TotalTroops < settings.MinimumAlly ||
                context.EnemySide.TotalTroops < settings.MinimumEnemy)
            {
                return changes;
            }

            if (context.PlayerWon)
            {
                if (!settings.EnableRelationshipGain)
                {
                    return changes;
                }

                changes.Add(CalculateWinningChange(context, settings));
                return changes;
            }

            if (!context.PlayerLeaderIsMainParty || !settings.EnableRelationshipLoss)
            {
                return changes;
            }

            int allyTotal = context.AllySide.TotalTroops;
            int enemyTotal = context.EnemySide.TotalTroops;
            int allyCasualties = context.AllySide.Casualties;
            int enemyCasualties = context.EnemySide.Casualties;

            if (allyTotal >= enemyTotal)
            {
                if (allyCasualties <= enemyCasualties)
                {
                    int contribution = RoundAway(context.ContributionRate * 1.3d);
                    int relation = -2 + contribution;
                    changes.Add(Ceiling(relation * settings.LossMultiplier));
                }
                else
                {
                    int casualtyPenalty = IntDivide(allyCasualties - enemyCasualties, 50);
                    int contribution = RoundAway(context.ContributionRate * 1.3d);
                    int relation = -2 - casualtyPenalty + contribution;
                    changes.Add(Ceiling(relation * settings.LossMultiplier));
                }

                return changes;
            }

            if (allyCasualties > enemyCasualties)
            {
                int sizePenalty = IntDivide(enemyTotal - allyTotal, 50);
                int casualtyPenalty = IntDivide(allyCasualties - enemyCasualties, 50);
                int contribution = RoundAway(context.ContributionRate * 1.3d);
                int relation = -4 - sizePenalty - casualtyPenalty + contribution;
                changes.Add(Ceiling(relation * settings.LossMultiplier));
                return changes;
            }

            double enemyRatio = IntDivideAsDouble(enemyTotal, allyTotal);
            if (enemyRatio < 1.2d || enemyTotal - allyTotal <= 40)
            {
                int casualtyBonus = IntDivide(enemyCasualties - allyCasualties, 35);
                int value = RoundAway(casualtyBonus + context.ContributionRate * 1.3d);
                int relation = 1 + value;
                changes.Add(Ceiling(relation * settings.GainMultiplier));
            }

            if (enemyRatio >= 1.2d || enemyTotal - allyTotal >= 90)
            {
                int casualtyBonus = IntDivide(enemyCasualties - allyCasualties, 30);
                int value = RoundAway(casualtyBonus + context.ContributionRate * 1.3d);
                int relation = 2 + value;
                changes.Add(Ceiling(relation * settings.GainMultiplier));
            }

            return changes;
        }

        internal int? CalculateHostilePlayerRelationChange(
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

        internal static bool TryResolveCappedChange(
            int currentRelation,
            int requestedChange,
            int relationCap,
            out int appliedChange,
            out int newRelation)
        {
            appliedChange = 0;
            newRelation = currentRelation;

            if (relationCap <= currentRelation)
            {
                return false;
            }

            int requestedRelation = currentRelation + requestedChange;
            if (requestedRelation <= relationCap)
            {
                appliedChange = requestedChange;
                newRelation = requestedRelation;
                return true;
            }

            int remainingRoom = relationCap - currentRelation;
            if (requestedChange >= remainingRoom)
            {
                appliedChange = remainingRoom;
                newRelation = currentRelation + remainingRoom;
                return true;
            }

            return false;
        }

        private static int CalculateWinningChange(
            PlayerBattleCalculationContext context,
            FightingTogetherRelationshipSettings settings)
        {
            int allyTotal = context.AllySide.TotalTroops;
            int enemyTotal = context.EnemySide.TotalTroops;
            int allyCasualties = context.AllySide.Casualties;
            int enemyCasualties = context.EnemySide.Casualties;

            if (allyTotal >= enemyTotal)
            {
                if (IntDivideAsDouble(allyTotal, enemyTotal) <= 1.2d && allyTotal - enemyTotal <= 80)
                {
                    if (enemyCasualties > allyCasualties)
                    {
                        return RoundAway(
                            RoundAway(1.75d + context.ContributionRate * 1.3d) *
                            settings.GainMultiplier);
                    }

                    return RoundAway(
                        RoundAway(1.25d + context.ContributionRate * 1.3d) *
                        settings.GainMultiplier);
                }

                if (enemyCasualties > allyCasualties)
                {
                    return RoundAway(
                        RoundAway(1.1d + context.ContributionRate * 1.3d) *
                        settings.GainMultiplier);
                }

                return 1;
            }

            if (IntDivideAsDouble(enemyTotal, allyTotal) >= 1.2d && enemyTotal - allyTotal >= 70)
            {
                double ratio = IntDivideAsDouble(enemyTotal, allyTotal);
                return RoundAway(
                    RoundAway(2.25d + ratio + context.ContributionRate * 1.3d) *
                    settings.GainMultiplier);
            }

            return RoundAway(
                RoundAway(2.25d + context.ContributionRate * 1.3d) *
                settings.GainMultiplier);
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
