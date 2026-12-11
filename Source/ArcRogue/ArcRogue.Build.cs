// Copyright Epic Games, Inc. All Rights Reserved.
// Use of this file is governed by the Unreal Engine End User License Agreement in LICENSE.txt (https://www.unrealengine.com/eula), unless a custom license from Epic governs your use.

using UnrealBuildTool;

public class ArcRogue : ModuleRules
{
	public ArcRogue(ReadOnlyTargetRules Target) : base(Target)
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
			// GAS：技能系统本体、标签、技能里的异步任务
			"GameplayAbilities",
			"GameplayTags",
			"GameplayTasks"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"ArcRogue",
			"ArcRogue/Variant_Platforming",
			"ArcRogue/Variant_Platforming/Animation",
			"ArcRogue/Variant_Combat",
			"ArcRogue/Variant_Combat/AI",
			"ArcRogue/Variant_Combat/Animation",
			"ArcRogue/Variant_Combat/Gameplay",
			"ArcRogue/Variant_Combat/Interfaces",
			"ArcRogue/Variant_Combat/UI",
			"ArcRogue/Variant_SideScrolling",
			"ArcRogue/Variant_SideScrolling/AI",
			"ArcRogue/Variant_SideScrolling/Gameplay",
			"ArcRogue/Variant_SideScrolling/Interfaces",
			"ArcRogue/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
