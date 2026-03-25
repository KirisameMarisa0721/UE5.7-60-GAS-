// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class AbilitiesLab : ModuleRules
{
	public AbilitiesLab(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate",
			"GameplayAbilities",
			"GameplayTags",
			"GameplayTasks"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"AbilitiesLab",
			"AbilitiesLab/Variant_Platforming",
			"AbilitiesLab/Variant_Platforming/Animation",
			"AbilitiesLab/Variant_Combat",
			"AbilitiesLab/Variant_Combat/AI",
			"AbilitiesLab/Variant_Combat/Animation",
			"AbilitiesLab/Variant_Combat/Gameplay",
			"AbilitiesLab/Variant_Combat/Interfaces",
			"AbilitiesLab/Variant_Combat/UI",
			"AbilitiesLab/Variant_SideScrolling",
			"AbilitiesLab/Variant_SideScrolling/AI",
			"AbilitiesLab/Variant_SideScrolling/Gameplay",
			"AbilitiesLab/Variant_SideScrolling/Interfaces",
			"AbilitiesLab/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
