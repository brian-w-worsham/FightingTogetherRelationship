using System;
using System.Collections.Generic;
using System.Linq;
using FightingTogetherRelationship.Models;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FightingTogetherRelationship
{
    /// <summary>
    /// Runtime bridge between Bannerlord map events and the pure relation calculators.
    /// </summary>
    internal sealed class FightingTogetherRelationshipRuntimeService
    {
        private readonly PlayerRelationCalculator _playerRelationCalculator;
        private readonly AIRelationCalculator _aiRelationCalculator;

        internal FightingTogetherRelationshipRuntimeService()
            : this(new PlayerRelationCalculator(), new AIRelationCalculator())
        {
        }

        internal FightingTogetherRelationshipRuntimeService(
            PlayerRelationCalculator playerRelationCalculator,
            AIRelationCalculator aiRelationCalculator)
        {
            _playerRelationCalculator = playerRelationCalculator;
            _aiRelationCalculator = aiRelationCalculator;
        }

        internal void ApplyPlayerBattleRelations(MapEvent mapEvent, FightingTogetherRelationshipSettings settings)
        {
            if (mapEvent == null || settings == null)
            {
                return;
            }

            if (Hero.MainHero == null ||
                !Hero.MainHero.IsAlive ||
                (!mapEvent.IsFieldBattle && !mapEvent.IsSiegeAssault && !mapEvent.IsSiegeOutside))
            {
                return;
            }

            MapEventSide playerSide = GetPlayerSide(mapEvent);
            MapEventSide enemySide = GetEnemySide(mapEvent);
            if (playerSide == null || enemySide == null)
            {
                return;
            }

            List<PartyBase> initialAllyParties = GetInitialParties(playerSide.Parties);
            List<PartyBase> initialEnemyParties = GetInitialParties(enemySide.Parties);
            List<PartyBase> allyParties = ConfigurePlayerAllyParties(initialAllyParties);
            List<PartyBase> enemyParties = ConfigureEligibleParties(initialEnemyParties, includeMainParty: false);

            if (allyParties.Count == 0 || enemyParties.Count == 0)
            {
                return;
            }

            if (settings.EnableRelationshipBetweenPlayerAndHostileAI)
            {
                ApplyPlayerHostileRelations(initialAllyParties, enemyParties, mapEvent, settings);
            }

            PlayerBattleCalculationContext context = new PlayerBattleCalculationContext(
                new BattleSideSnapshot(playerSide.TroopCount, playerSide.TroopCasualties),
                new BattleSideSnapshot(enemySide.TroopCount, enemySide.TroopCasualties),
                CalculatePlayerContributionRate(playerSide),
                playerSide == mapEvent.Winner,
                Equals(playerSide.LeaderParty, PartyBase.MainParty));

            foreach (int change in _playerRelationCalculator.CalculateRelationChanges(context, settings))
            {
                ApplyPlayerAllyRelations(change, allyParties, enemyParties, !context.PlayerWon, settings);
            }
        }

        internal void ApplyAiBattleRelations(MapEvent mapEvent, FightingTogetherRelationshipSettings settings)
        {
            if (mapEvent == null || settings == null || !settings.EnableRelationBetweenAI)
            {
                return;
            }

            if ((!mapEvent.IsFieldBattle && !mapEvent.IsSiegeAssault && !mapEvent.IsSiegeOutside) ||
                mapEvent.Winner == null ||
                mapEvent.DefenderSide == null ||
                mapEvent.AttackerSide == null)
            {
                return;
            }

            MapEventSide defeatedSide = GetDefeatedSide(mapEvent);
            MapEventSide winnerSide = mapEvent.Winner;
            if (defeatedSide == null)
            {
                return;
            }

            List<PartyBase> winnerParties = ConfigureAiParties(GetInitialParties(winnerSide.Parties));
            List<PartyBase> defeatedParties = ConfigureAiParties(GetInitialParties(defeatedSide.Parties));
            if (winnerParties.Count == 0 || defeatedParties.Count == 0)
            {
                return;
            }

            AIBattleCalculationContext context = new AIBattleCalculationContext(
                new BattleSideSnapshot(winnerSide.TroopCount, winnerSide.TroopCasualties),
                new BattleSideSnapshot(defeatedSide.TroopCount, defeatedSide.TroopCasualties),
                defeatedSide == mapEvent.DefenderSide);

            if (context.WinnerSide.TotalTroops < 30 || context.DefeatedSide.TotalTroops < 30)
            {
                return;
            }

            int? winnerChange = _aiRelationCalculator.CalculateWinnerSideRelationChange(context, settings);
            if (winnerChange.HasValue)
            {
                AddAiIntraSideRelationships(winnerChange.Value, winnerParties, settings);
            }

            foreach (int change in _aiRelationCalculator.CalculateDefeatedSideRelationChanges(context, settings))
            {
                AddAiIntraSideRelationships(change, defeatedParties, settings);
            }

            if (settings.EnableRelationBetweenHostileAI)
            {
                int? hostileChange = _aiRelationCalculator.CalculateHostileAiRelationChange(
                    context.WinnerSide,
                    context.DefeatedSide);
                if (hostileChange.HasValue)
                {
                    AddAiHostileRelationships(hostileChange.Value, winnerParties, defeatedParties, settings);
                }
            }
        }

        private void ApplyPlayerAllyRelations(
            int change,
            List<PartyBase> allyParties,
            List<PartyBase> enemyParties,
            bool lostBattle,
            FightingTogetherRelationshipSettings settings)
        {
            AddPlayerRelationshipsWithLords(change, allyParties, settings);

            if (settings.EnableCompanions)
            {
                AddPlayerRelationshipsWithCompanions(
                    change + settings.CompanionBaseValue,
                    allyParties,
                    enemyParties,
                    lostBattle,
                    settings);
            }

            if (settings.EnableSpouse && Hero.MainHero.Spouse != null)
            {
                AddPlayerRelationshipsWithSpouse(
                    change + settings.SpouseBaseValue,
                    allyParties,
                    enemyParties,
                    lostBattle,
                    settings);
            }

            if (settings.EnableChildren && Hero.MainHero.Children != null && Hero.MainHero.Children.Count > 0)
            {
                AddPlayerRelationshipsWithChildren(
                    change + settings.ChildrenBaseValue,
                    allyParties,
                    enemyParties,
                    lostBattle,
                    settings);
            }
        }

        private void AddPlayerRelationshipsWithLords(
            int change,
            List<PartyBase> allyParties,
            FightingTogetherRelationshipSettings settings)
        {
            HashSet<Clan> clansPendingLeaderMirror = new HashSet<Clan>();
            foreach (PartyBase party in allyParties)
            {
                if (party?.Owner?.Clan != null)
                {
                    clansPendingLeaderMirror.Add(party.Owner.Clan);
                }
            }

            foreach (PartyBase party in allyParties)
            {
                Hero alliedHero = party?.Owner;
                if (alliedHero == null || alliedHero == Hero.MainHero || alliedHero.Clan == null)
                {
                    continue;
                }

                int currentRelation = CharacterRelationManager.GetHeroRelation(
                    Hero.MainHero,
                    alliedHero.Clan.Leader);
                bool mirrorLeader = clansPendingLeaderMirror.Contains(alliedHero.Clan);
                ApplyPlayerRelationChange(alliedHero, currentRelation, change, mirrorLeader, settings);
                clansPendingLeaderMirror.Remove(alliedHero.Clan);
            }
        }

        private void AddPlayerRelationshipsWithCompanions(
            int change,
            List<PartyBase> allyParties,
            List<PartyBase> enemyParties,
            bool lostBattle,
            FightingTogetherRelationshipSettings settings)
        {
            List<Hero> companionsInMainParty = Hero.MainHero.CompanionsInParty?.ToList() ?? new List<Hero>();
            List<Hero> clanCompanions = Clan.PlayerClan.Companions?.ToList() ?? new List<Hero>();
            List<Hero> unresolvedCompanions = Clan.PlayerClan.Companions?.ToList() ?? new List<Hero>();

            foreach (Hero companion in companionsInMainParty)
            {
                int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, companion);
                ApplyPlayerRelationChange(companion, currentRelation, change, setClanLeader: false, settings);
                unresolvedCompanions.Remove(companion);
            }

            if (unresolvedCompanions.Count > 0)
            {
                foreach (PartyBase party in allyParties)
                {
                    foreach (Hero companion in clanCompanions)
                    {
                        if (PartyMatchesHeroPartyName(party, companion))
                        {
                            int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, companion);
                            ApplyPlayerRelationChange(companion, currentRelation, change, setClanLeader: false, settings);
                            unresolvedCompanions.Remove(companion);
                        }
                    }
                }
            }

            if (!lostBattle || unresolvedCompanions.Count == 0 || enemyParties.Count == 0)
            {
                return;
            }

            foreach (PartyBase enemyParty in enemyParties)
            {
                if (enemyParty == null || enemyParty == PartyBase.MainParty || enemyParty.Owner == null)
                {
                    continue;
                }

                foreach (Hero companion in unresolvedCompanions.ToList())
                {
                    if (Equals(enemyParty.Owner.GetMapPoint(), companion.GetMapPoint()))
                    {
                        int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, companion);
                        ApplyPlayerRelationChange(companion, currentRelation, change, setClanLeader: false, settings);
                        unresolvedCompanions.Remove(companion);
                    }
                }
            }
        }

        private void AddPlayerRelationshipsWithSpouse(
            int change,
            List<PartyBase> allyParties,
            List<PartyBase> enemyParties,
            bool lostBattle,
            FightingTogetherRelationshipSettings settings)
        {
            Hero spouse = Hero.MainHero.Spouse;
            if (spouse == null)
            {
                return;
            }

            bool resolved = false;
            if (PartyBase.MainParty.MemberRoster.Contains(spouse.CharacterObject))
            {
                int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, spouse);
                ApplyPlayerRelationChange(spouse, currentRelation, change, setClanLeader: false, settings);
                resolved = true;
            }

            if (!resolved)
            {
                foreach (PartyBase party in allyParties)
                {
                    if (PartyMatchesHeroPartyName(party, spouse))
                    {
                        int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, spouse);
                        ApplyPlayerRelationChange(spouse, currentRelation, change, setClanLeader: false, settings);
                        resolved = true;
                        break;
                    }
                }
            }

            if (resolved || !lostBattle || enemyParties.Count == 0)
            {
                return;
            }

            foreach (PartyBase enemyParty in enemyParties)
            {
                Hero leader = enemyParty?.LeaderHero;
                if (enemyParty == null || enemyParty == PartyBase.MainParty || leader == null)
                {
                    continue;
                }

                if (Equals(spouse.GetMapPoint(), leader.GetMapPoint()))
                {
                    int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, spouse);
                    ApplyPlayerRelationChange(spouse, currentRelation, change, setClanLeader: false, settings);
                    break;
                }
            }
        }

        private void AddPlayerRelationshipsWithChildren(
            int change,
            List<PartyBase> allyParties,
            List<PartyBase> enemyParties,
            bool lostBattle,
            FightingTogetherRelationshipSettings settings)
        {
            List<Hero> children = Hero.MainHero.Children?.ToList() ?? new List<Hero>();
            List<Hero> unresolvedChildren = Hero.MainHero.Children?.ToList() ?? new List<Hero>();

            foreach (Hero child in children)
            {
                if (!child.IsChild && PartyBase.MainParty.MemberRoster.Contains(child.CharacterObject))
                {
                    int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, child);
                    ApplyPlayerRelationChange(child, currentRelation, change, setClanLeader: false, settings);
                    unresolvedChildren.Remove(child);
                }
            }

            if (unresolvedChildren.Count > 0)
            {
                foreach (PartyBase party in allyParties)
                {
                    foreach (Hero child in children)
                    {
                        if (!child.IsChild && PartyMatchesHeroPartyName(party, child))
                        {
                            int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, child);
                            ApplyPlayerRelationChange(child, currentRelation, change, setClanLeader: false, settings);
                            unresolvedChildren.Remove(child);
                        }
                    }
                }
            }

            if (!lostBattle || unresolvedChildren.Count == 0 || enemyParties.Count == 0)
            {
                return;
            }

            foreach (PartyBase enemyParty in enemyParties)
            {
                Hero leader = enemyParty?.LeaderHero;
                if (enemyParty == null || enemyParty == PartyBase.MainParty || leader == null)
                {
                    continue;
                }

                foreach (Hero child in unresolvedChildren.ToList())
                {
                    if (child.IsChild)
                    {
                        continue;
                    }

                    if (Equals(leader.GetMapPoint(), child.GetMapPoint()))
                    {
                        int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, child);
                        ApplyPlayerRelationChange(child, currentRelation, change, setClanLeader: false, settings);
                        unresolvedChildren.Remove(child);
                    }
                }
            }
        }

        private void ApplyPlayerHostileRelations(
            List<PartyBase> allyParties,
            List<PartyBase> enemyParties,
            MapEvent mapEvent,
            FightingTogetherRelationshipSettings settings)
        {
            MapEventSide defeatedSide = GetDefeatedSide(mapEvent);
            MapEventSide winnerSide = mapEvent.Winner;
            if (defeatedSide == null || winnerSide == null)
            {
                return;
            }

            int? change = _playerRelationCalculator.CalculateHostilePlayerRelationChange(
                new BattleSideSnapshot(winnerSide.TroopCount, winnerSide.TroopCasualties),
                new BattleSideSnapshot(defeatedSide.TroopCount, defeatedSide.TroopCasualties));
            if (!change.HasValue)
            {
                return;
            }

            List<PartyBase> playerClanParties = ConfigurePlayerClanParties(allyParties);
            if (playerClanParties.Count == 0 || enemyParties.Count == 0)
            {
                return;
            }

            HashSet<Clan> mirroredEnemyClans = new HashSet<Clan>();
            foreach (PartyBase enemyParty in enemyParties)
            {
                Hero enemyHero = enemyParty?.Owner;
                if (enemyHero == null)
                {
                    continue;
                }

                bool mirrorLeader = enemyHero.Clan != null && mirroredEnemyClans.Add(enemyHero.Clan);
                int currentRelation = CharacterRelationManager.GetHeroRelation(Hero.MainHero, enemyHero);
                ApplyPlayerRelationChange(enemyHero, currentRelation, change.Value, mirrorLeader, settings);
            }
        }

        private void AddAiIntraSideRelationships(
            int change,
            List<PartyBase> parties,
            FightingTogetherRelationshipSettings settings)
        {
            List<PartyBase> remainingParties = new List<PartyBase>(parties);
            HashSet<Clan> pendingClanLeaderMirrors = new HashSet<Clan>(
                parties.Where(p => p?.Owner?.Clan != null && !p.Owner.IsDead).Select(p => p.Owner.Clan));

            foreach (PartyBase left in parties)
            {
                if (left?.Owner == null || !remainingParties.Contains(left))
                {
                    continue;
                }

                foreach (PartyBase right in parties)
                {
                    if (right?.Owner == null || left == right || !remainingParties.Contains(right))
                    {
                        continue;
                    }

                    bool mirrorClanLeader =
                        left.Owner.Clan != null &&
                        pendingClanLeaderMirrors.Contains(left.Owner.Clan) &&
                        !Equals(left.Owner.Clan, right.Owner.Clan);

                    int currentRelation = CharacterRelationManager.GetHeroRelation(left.Owner, right.Owner);
                    ApplyAiRelationChange(left.Owner, right.Owner, currentRelation, change, mirrorClanLeader, settings);
                }

                remainingParties.Remove(left);
                if (left.Owner.Clan != null)
                {
                    pendingClanLeaderMirrors.Remove(left.Owner.Clan);
                }
            }
        }

        private void AddAiHostileRelationships(
            int change,
            List<PartyBase> winnerParties,
            List<PartyBase> defeatedParties,
            FightingTogetherRelationshipSettings settings)
        {
            List<PartyBase> remainingDefeated = new List<PartyBase>(defeatedParties);
            HashSet<Clan> remainingDefeatedClans = new HashSet<Clan>(
                defeatedParties.Where(p => p?.Owner?.Clan != null).Select(p => p.Owner.Clan));
            HashSet<Clan> initialWinnerClans = new HashSet<Clan>(
                winnerParties.Where(p => p?.Owner?.Clan != null).Select(p => p.Owner.Clan));

            foreach (PartyBase defeatedParty in defeatedParties)
            {
                if (defeatedParty?.Owner == null || !remainingDefeated.Contains(defeatedParty))
                {
                    continue;
                }

                HashSet<Clan> pendingWinnerClans = new HashSet<Clan>(initialWinnerClans);
                foreach (PartyBase winnerParty in winnerParties)
                {
                    if (winnerParty?.Owner == null)
                    {
                        continue;
                    }

                    bool mirrorClanLeader =
                        pendingWinnerClans.Contains(winnerParty.Owner.Clan) &&
                        remainingDefeatedClans.Contains(defeatedParty.Owner.Clan) &&
                        !Equals(defeatedParty.Owner.Clan, winnerParty.Owner.Clan);

                    int currentRelation = CharacterRelationManager.GetHeroRelation(defeatedParty.Owner, winnerParty.Owner);
                    ApplyAiRelationChange(
                        defeatedParty.Owner,
                        winnerParty.Owner,
                        currentRelation,
                        change,
                        mirrorClanLeader,
                        settings);

                    pendingWinnerClans.Remove(winnerParty.Owner.Clan);
                }

                remainingDefeated.Remove(defeatedParty);
                remainingDefeatedClans.Remove(defeatedParty.Owner.Clan);
            }
        }

        private static void ApplyPlayerRelationChange(
            Hero alliedHero,
            int currentRelation,
            int requestedChange,
            bool setClanLeader,
            FightingTogetherRelationshipSettings settings)
        {
            if (alliedHero == null)
            {
                return;
            }

            if (!PlayerRelationCalculator.TryResolveCappedChange(
                    currentRelation,
                    requestedChange,
                    settings.RelationCap,
                    out int appliedChange,
                    out int newRelation))
            {
                return;
            }

            CharacterRelationManager.SetHeroRelation(Hero.MainHero, alliedHero, newRelation);
            if (setClanLeader && alliedHero.Clan?.Leader != null)
            {
                CharacterRelationManager.SetHeroRelation(Hero.MainHero, alliedHero.Clan.Leader, newRelation);
            }

            ShowPlayerRelationMessage(appliedChange, newRelation, alliedHero, settings);
        }

        private static void ApplyAiRelationChange(
            Hero sourceHero,
            Hero targetHero,
            int currentRelation,
            int requestedChange,
            bool setClanLeader,
            FightingTogetherRelationshipSettings settings)
        {
            if (sourceHero == null || targetHero == null)
            {
                return;
            }

            if (!PlayerRelationCalculator.TryResolveCappedChange(
                    currentRelation,
                    requestedChange,
                    settings.RelationCap,
                    out _,
                    out int newRelation))
            {
                return;
            }

            CharacterRelationManager.SetHeroRelation(sourceHero, targetHero, newRelation);
            if (setClanLeader && sourceHero.Clan?.Leader != null && targetHero.Clan?.Leader != null)
            {
                CharacterRelationManager.SetHeroRelation(sourceHero.Clan.Leader, targetHero.Clan.Leader, newRelation);
            }
        }

        private static void ShowPlayerRelationMessage(
            int appliedChange,
            int newRelation,
            Hero alliedHero,
            FightingTogetherRelationshipSettings settings)
        {
            if (appliedChange == 0)
            {
                return;
            }

            TextObject message;
            Color color;
            if (appliedChange < 0)
            {
                message = new TextObject(
                    "{=FTR_Output_001}Your relation is decreased by {DECREASED_VALUE} to {NEW_RELATION_VALUE} with {HERO}");
                message.SetTextVariable("DECREASED_VALUE", Math.Abs(appliedChange));
                message.SetTextVariable("NEW_RELATION_VALUE", newRelation);
                message.SetTextVariable("HERO", alliedHero.ToString());
                color = Colors.Red;
            }
            else
            {
                message = new TextObject(
                    "{=FTR_Output_002}Your relation is increased by {INCREASED_VALUE} to {NEW_RELATION_VALUE} with {HERO}");
                message.SetTextVariable("INCREASED_VALUE", appliedChange);
                message.SetTextVariable("NEW_RELATION_VALUE", newRelation);
                message.SetTextVariable("HERO", alliedHero.ToString());
                color = Colors.Green;
            }

            string rendered = message.ToString();
            if (settings.EnableChatLogOutput)
            {
                InformationManager.DisplayMessage(new InformationMessage(rendered, color));
            }
            else
            {
                InformationManager.AddSystemNotification(rendered);
            }
        }

        private static MapEventSide GetPlayerSide(MapEvent mapEvent)
        {
            return mapEvent.PlayerSide == BattleSideEnum.Defender
                ? mapEvent.DefenderSide
                : mapEvent.PlayerSide == BattleSideEnum.Attacker
                    ? mapEvent.AttackerSide
                    : null;
        }

        private static MapEventSide GetEnemySide(MapEvent mapEvent)
        {
            return mapEvent.PlayerSide == BattleSideEnum.Defender
                ? mapEvent.AttackerSide
                : mapEvent.PlayerSide == BattleSideEnum.Attacker
                    ? mapEvent.DefenderSide
                    : null;
        }

        private static MapEventSide GetDefeatedSide(MapEvent mapEvent)
        {
            if (mapEvent.Winner == mapEvent.AttackerSide)
            {
                return mapEvent.DefenderSide;
            }

            if (mapEvent.Winner == mapEvent.DefenderSide)
            {
                return mapEvent.AttackerSide;
            }

            return null;
        }

        private static float CalculatePlayerContributionRate(MapEventSide playerSide)
        {
            if (playerSide?.Parties == null)
            {
                return 0f;
            }

            MapEventParty playerParty = playerSide.Parties.FirstOrDefault(p => Equals(p?.Party, PartyBase.MainParty));
            if (playerParty == null)
            {
                return 0f;
            }

            int playerContribution = Math.Max(0, playerParty.ContributionToBattle);
            int sideContribution = playerSide.Parties.Sum(p => Math.Max(0, p?.ContributionToBattle ?? 0));
            if (sideContribution > 0)
            {
                return MBMath.ClampFloat((float)playerContribution / sideContribution, 0f, 1f);
            }

            int playerTroops = Math.Max(0, playerParty.HealthyManCountAtStart);
            int sideTroops = playerSide.Parties.Sum(p => Math.Max(0, p?.HealthyManCountAtStart ?? 0));
            if (sideTroops > 0)
            {
                return MBMath.ClampFloat((float)playerTroops / sideTroops, 0f, 1f);
            }

            return 0f;
        }

        private static List<PartyBase> GetInitialParties(IEnumerable<MapEventParty> eventParties)
        {
            return eventParties.Select(party => party.Party).Where(party => party != null).ToList();
        }

        private static List<PartyBase> ConfigurePlayerAllyParties(List<PartyBase> parties)
        {
            return ConfigureEligibleParties(parties, includeMainParty: true);
        }

        private static List<PartyBase> ConfigureAiParties(List<PartyBase> parties)
        {
            List<PartyBase> result = new List<PartyBase>();
            foreach (PartyBase party in parties)
            {
                if (!IsEligibleLordParty(party))
                {
                    continue;
                }

                if (party == PartyBase.MainParty)
                {
                    continue;
                }

                if (Hero.MainHero?.Clan != null && Equals(party.Owner?.Clan, Hero.MainHero.Clan))
                {
                    continue;
                }

                result.Add(party);
            }

            return result;
        }

        private static List<PartyBase> ConfigurePlayerClanParties(List<PartyBase> parties)
        {
            List<PartyBase> result = new List<PartyBase>();
            foreach (PartyBase party in parties)
            {
                if (!IsEligibleLordParty(party))
                {
                    continue;
                }

                if (Hero.MainHero?.Clan != null && Equals(party.Owner?.Clan, Hero.MainHero.Clan) &&
                    !result.Contains(PartyBase.MainParty))
                {
                    result.Add(PartyBase.MainParty);
                }
            }

            return result;
        }

        private static List<PartyBase> ConfigureEligibleParties(List<PartyBase> parties, bool includeMainParty)
        {
            List<PartyBase> result = new List<PartyBase>();
            if (includeMainParty && !parties.Contains(PartyBase.MainParty))
            {
                result.Add(PartyBase.MainParty);
            }

            foreach (PartyBase party in parties)
            {
                if (IsEligibleLordParty(party))
                {
                    result.Add(party);
                }
            }

            return result;
        }

        private static bool IsEligibleLordParty(PartyBase party)
        {
            return party != null &&
                   !party.IsSettlement &&
                   party.MobileParty != null &&
                   !party.MobileParty.IsBandit &&
                   !party.MobileParty.IsBanditBossParty &&
                   !party.MobileParty.IsCaravan &&
                   !party.MobileParty.IsGarrison &&
                   party.MobileParty.IsLordParty &&
                   party.Owner != null &&
                   !party.Owner.IsDead;
        }

        private static bool PartyMatchesHeroPartyName(PartyBase party, Hero hero)
        {
            return party != null && hero != null &&
                   party.ToString().Equals($"{hero}'s Party", StringComparison.Ordinal);
        }
    }
}
