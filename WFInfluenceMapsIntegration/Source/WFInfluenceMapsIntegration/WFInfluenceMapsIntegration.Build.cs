// Copyright NoOpArmy 2026
using UnrealBuildTool;

public class WFInfluenceMapsIntegration : ModuleRules
{
    public WFInfluenceMapsIntegration(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new[] {
            "Core", "CoreUObject", "Engine", "AIModule", "WiseFeline", "WiseFelineInfluenceMaps"
        });
        PrivateDependencyModuleNames.Add("NavigationSystem");
    }
}
