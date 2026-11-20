// Copyright NoOpArmy 2026
using UnrealBuildTool;

public class WFInfluenceMapsIntegrationTests : ModuleRules
{
    public WFInfluenceMapsIntegrationTests(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PrivateDependencyModuleNames.AddRange(new[] {
            "Core", "CoreUObject", "Engine", "AIModule", "NavigationSystem",
            "WiseFeline", "WiseFelineInfluenceMaps", "WFInfluenceMapsIntegration"
        });
    }
}
