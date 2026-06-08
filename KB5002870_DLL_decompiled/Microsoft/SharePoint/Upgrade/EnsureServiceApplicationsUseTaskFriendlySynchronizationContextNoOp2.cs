namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.14.0")]
internal sealed class EnsureServiceApplicationsUseTaskFriendlySynchronizationContextNoOp2 : SPFarmAction
{
	public override string Description => "No-op action.";

	public override void Upgrade()
	{
	}
}
