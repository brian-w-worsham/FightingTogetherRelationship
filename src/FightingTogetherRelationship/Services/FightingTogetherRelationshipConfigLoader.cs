using System;
using System.Globalization;
using System.IO;
using System.Xml;
using FightingTogetherRelationship.Models;

namespace FightingTogetherRelationship
{
    /// <summary>
    /// Loads the XML config used by Fighting Together Relationship.
    /// </summary>
    internal sealed class FightingTogetherRelationshipConfigLoader
    {
        /// <summary>
        /// Loads settings from a file path.
        /// </summary>
        internal FightingTogetherRelationshipSettings LoadFromPath(string configPath)
        {
            if (string.IsNullOrWhiteSpace(configPath))
            {
                throw new ArgumentException("A config path is required.", nameof(configPath));
            }

            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException("The requested config file could not be found.", configPath);
            }

            return LoadFromString(File.ReadAllText(configPath));
        }

        /// <summary>
        /// Loads settings from an XML string. Used by tests and runtime file loading.
        /// </summary>
        internal FightingTogetherRelationshipSettings LoadFromString(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
            {
                throw new ArgumentException("Config XML must not be empty.", nameof(xml));
            }

            XmlDocument document = new XmlDocument();
            document.LoadXml(xml);

            if (document.DocumentElement == null)
            {
                throw new InvalidOperationException("Config XML did not contain a root element.");
            }

            FightingTogetherRelationshipSettings settings = new FightingTogetherRelationshipSettings();

            foreach (XmlNode node in document.DocumentElement.ChildNodes)
            {
                switch (node.Name)
                {
                    case "Custom_Values":
                        settings.EnableCustomValues = GetEnabledAttribute(node);
                        if (settings.EnableCustomValues)
                        {
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                switch (child.Name)
                                {
                                    case "Minimum_Enemies":
                                        settings.MinimumEnemy = ParseInt(child.InnerText);
                                        break;
                                    case "Minimum_Allies":
                                        settings.MinimumAlly = ParseInt(child.InnerText);
                                        break;
                                    case "Relation_Cap":
                                        settings.RelationCap = ParseInt(child.InnerText);
                                        break;
                                }
                            }
                        }

                        break;
                    case "Relationship_Loss":
                        settings.EnableRelationshipLoss = GetEnabledAttribute(node);
                        if (settings.EnableRelationshipLoss)
                        {
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                if (child.Name == "Loss_Multiplier")
                                {
                                    settings.LossMultiplier = ParseDouble(child.InnerText);
                                }
                            }
                        }

                        break;
                    case "Relationship_Gain":
                        settings.EnableRelationshipGain = GetEnabledAttribute(node);
                        if (settings.EnableRelationshipGain)
                        {
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                if (child.Name == "Gain_Multiplier")
                                {
                                    settings.GainMultiplier = ParseDouble(child.InnerText);
                                }
                            }
                        }

                        break;
                    case "Relationship_Player_HostileAI":
                        settings.EnableRelationshipBetweenPlayerAndHostileAI = GetEnabledAttribute(node);
                        break;
                    case "Companions":
                        settings.EnableCompanions = GetEnabledAttribute(node);
                        if (settings.EnableCompanions)
                        {
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                if (child.Name == "Base_Value")
                                {
                                    settings.CompanionBaseValue = ParseInt(child.InnerText);
                                }
                            }
                        }

                        break;
                    case "Spouse":
                        settings.EnableSpouse = GetEnabledAttribute(node);
                        if (settings.EnableSpouse)
                        {
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                if (child.Name == "Base_Value")
                                {
                                    settings.SpouseBaseValue = ParseInt(child.InnerText);
                                }
                            }
                        }

                        break;
                    case "Children":
                        settings.EnableChildren = GetEnabledAttribute(node);
                        if (settings.EnableChildren)
                        {
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                if (child.Name == "Base_Value")
                                {
                                    settings.ChildrenBaseValue = ParseInt(child.InnerText);
                                }
                            }
                        }

                        break;
                    case "Chatlog_Output":
                        settings.EnableChatLogOutput = GetEnabledAttribute(node);
                        break;
                    case "Relationship_Between_AI":
                        settings.EnableRelationBetweenAI = GetEnabledAttribute(node);
                        if (settings.EnableRelationBetweenAI)
                        {
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                switch (child.Name)
                                {
                                    case "Relationship_Loss":
                                        settings.EnableRelationLossAI = GetEnabledAttribute(child);
                                        foreach (XmlNode grandChild in child.ChildNodes)
                                        {
                                            if (grandChild.Name == "Loss_Multiplier")
                                            {
                                                settings.RelationLossMultiplierAI = ParseDouble(grandChild.InnerText);
                                            }
                                        }

                                        break;
                                    case "Relationship_Gain":
                                        settings.EnableRelationGainAI = GetEnabledAttribute(child);
                                        foreach (XmlNode grandChild in child.ChildNodes)
                                        {
                                            if (grandChild.Name == "Gain_Multiplier")
                                            {
                                                settings.RelationGainMultiplierAI = ParseDouble(grandChild.InnerText);
                                            }
                                        }

                                        break;
                                    case "Relationship_Change_Hostile_AI":
                                        settings.EnableRelationBetweenHostileAI = GetEnabledAttribute(child);
                                        break;
                                }
                            }
                        }

                        break;
                }
            }

            return settings;
        }

        private static bool GetEnabledAttribute(XmlNode node)
        {
            XmlAttribute attribute = node.Attributes?["enable"];
            return attribute != null && attribute.InnerText.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        private static int ParseInt(string value)
        {
            return int.Parse(value, CultureInfo.InvariantCulture);
        }

        private static double ParseDouble(string value)
        {
            return double.Parse(value, CultureInfo.InvariantCulture);
        }
    }
}
