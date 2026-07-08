using UnrealBuildTool;

public class MyRPG_UE5_1Target : TargetRules
{
	public MyRPG_UE5_1Target(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.V2;
		Type = TargetType.Game;
		ExtraModuleNames.Add("MyRPG_UE5_1");
	}
}
