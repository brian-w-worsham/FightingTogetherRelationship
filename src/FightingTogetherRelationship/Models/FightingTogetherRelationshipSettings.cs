namespace FightingTogetherRelationship.Models
{
    /// <summary>
    /// XML-backed settings that mirror the original mod's config surface and defaults.
    /// </summary>
    public class FightingTogetherRelationshipSettings
    {
        public bool EnableCompanions { get; set; } = true;

        public int CompanionBaseValue { get; set; }

        public bool EnableSpouse { get; set; } = true;

        public int SpouseBaseValue { get; set; }

        public bool EnableChildren { get; set; } = true;

        public int ChildrenBaseValue { get; set; }

        public bool EnableCustomValues { get; set; }

        public int MinimumEnemy { get; set; } = 50;

        public int MinimumAlly { get; set; } = 30;

        public int RelationCap { get; set; } = 100;

        public bool EnableRelationshipLoss { get; set; } = true;

        public double LossMultiplier { get; set; } = 1.0d;

        public bool EnableRelationshipGain { get; set; } = true;

        public double GainMultiplier { get; set; } = 1.0d;

        public bool EnableChatLogOutput { get; set; }

        public bool EnableRelationshipBetweenPlayerAndHostileAI { get; set; }

        public bool EnableRelationBetweenAI { get; set; }

        public bool EnableRelationGainAI { get; set; }

        public bool EnableRelationLossAI { get; set; }

        public bool EnableRelationBetweenHostileAI { get; set; }

        public double RelationGainMultiplierAI { get; set; } = 1.0d;

        public double RelationLossMultiplierAI { get; set; } = 1.0d;
    }
}
