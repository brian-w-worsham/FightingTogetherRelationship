using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using Xunit;

namespace FightingTogetherRelationship.Tests
{
    /// <summary>
    /// Structural tests for the Bannerlord integration types.
    /// </summary>
    public class StructureTests
    {
        [Fact]
        public void SubModule_InheritsFromMBSubModuleBase()
        {
            Assert.True(typeof(MBSubModuleBase).IsAssignableFrom(typeof(SubModule)));
        }

        [Fact]
        public void Behavior_InheritsFromCampaignBehaviorBase()
        {
            Assert.True(typeof(CampaignBehaviorBase).IsAssignableFrom(typeof(FightingTogetherRelationshipBehavior)));
        }

        [Fact]
        public void SubModule_CanBeInstantiated()
        {
            Assert.NotNull(new SubModule());
        }

        [Fact]
        public void Behavior_CanBeInstantiated()
        {
            Assert.NotNull(new FightingTogetherRelationshipBehavior());
        }

        [Fact]
        public void Behavior_ContainsRuntimeServiceField()
        {
            FieldInfo field = typeof(FightingTogetherRelationshipBehavior).GetField(
                "_runtimeService",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.NotNull(field);
        }

        [Fact]
        public void Assembly_ExposesInternalsToTests()
        {
            var attributes = typeof(SubModule).Assembly.GetCustomAttributes<
                System.Runtime.CompilerServices.InternalsVisibleToAttribute>();

            Assert.Contains(attributes, attribute =>
                attribute.AssemblyName == "FightingTogetherRelationship.Tests");
        }
    }
}