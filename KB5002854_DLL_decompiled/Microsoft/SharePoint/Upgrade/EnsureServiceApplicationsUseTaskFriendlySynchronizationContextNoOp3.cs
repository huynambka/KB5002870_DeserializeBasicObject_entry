namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.21.0")]
internal sealed class EnsureServiceApplicationsUseTaskFriendlySynchronizationContextNoOp3 : SPFarmAction
{
	public override string Description => "No-op";

	public override void Upgrade()
	{
	}
}
