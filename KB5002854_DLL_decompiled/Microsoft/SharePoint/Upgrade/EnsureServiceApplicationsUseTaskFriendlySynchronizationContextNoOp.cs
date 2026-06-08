namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal sealed class EnsureServiceApplicationsUseTaskFriendlySynchronizationContextNoOp : SPFarmAction
{
	public override string Description => "No-op action.";

	public override void Upgrade()
	{
	}
}
