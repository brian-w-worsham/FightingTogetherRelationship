using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;

namespace FightingTogetherRelationship
{
    /// <summary>
    /// Campaign behavior that applies relationship changes for the player and AI
    /// after battles using the original Fighting Together Relationship formulas.
    /// </summary>
    public class FightingTogetherRelationshipBehavior : CampaignBehaviorBase
    {
        private readonly FightingTogetherRelationshipRuntimeService _runtimeService;

        /// <summary>
        /// Initializes a new behavior instance.
        /// </summary>
        public FightingTogetherRelationshipBehavior()
            : this(new FightingTogetherRelationshipRuntimeService())
        {
        }

        internal FightingTogetherRelationshipBehavior(FightingTogetherRelationshipRuntimeService runtimeService)
        {
            _runtimeService = runtimeService;
        }

        /// <summary>
        /// Registers the player-battle and general map-event listeners.
        /// </summary>
        public override void RegisterEvents()
        {
            CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, OnPlayerBattleEnd);
            CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnMapEventEnded);
        }

        /// <summary>
        /// This behavior does not persist any custom save data.
        /// </summary>
        public override void SyncData(IDataStore dataStore)
        {
        }

        internal void OnPlayerBattleEnd(MapEvent mapEvent)
        {
            _runtimeService.ApplyPlayerBattleRelations(
                mapEvent,
                FightingTogetherRelationshipContext.Settings);
        }

        internal void OnMapEventEnded(MapEvent mapEvent)
        {
            _runtimeService.ApplyAiBattleRelations(
                mapEvent,
                FightingTogetherRelationshipContext.Settings);
        }
    }
}
