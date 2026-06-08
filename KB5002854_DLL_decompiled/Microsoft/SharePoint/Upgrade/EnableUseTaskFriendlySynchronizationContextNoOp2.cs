namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.16.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class EnableUseTaskFriendlySynchronizationContextNoOp2 : SPWebConfigIisSiteAction
{
	public override string Description => "No-op Action";

	public override void Upgrade()
	{
	}
}
