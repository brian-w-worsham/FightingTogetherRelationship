using System.IO;
using FightingTogetherRelationship.Models;
using TaleWorlds.Library;

namespace FightingTogetherRelationship
{
    /// <summary>
    /// Shared module-level state used by the submodule and campaign behavior.
    /// </summary>
    internal static class FightingTogetherRelationshipContext
    {
        internal const string ModuleId = "FightingTogetherRelationship";

        internal static FightingTogetherRelationshipSettings Settings { get; set; } =
            new FightingTogetherRelationshipSettings();

        internal static string ModulePath => Path.Combine(BasePath.Name, "Modules", ModuleId);

        internal static string ConfigPath => Path.Combine(ModulePath, "ModuleData", "FTR_Config.xml");

        internal static string LanguageFilePath => Path.Combine(
            ModulePath,
            "ModuleData",
            "Languages",
            "eng_module_strings.xml");
    }
}
