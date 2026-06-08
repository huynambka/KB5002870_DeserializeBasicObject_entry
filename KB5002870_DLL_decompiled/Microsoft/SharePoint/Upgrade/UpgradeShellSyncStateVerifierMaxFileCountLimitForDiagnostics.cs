namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.34.0")]
internal class UpgradeShellSyncStateVerifierMaxFileCountLimitForDiagnostics : SPWebApplicationAction
{
	public override string Description => "Updates sync client policy settings for ShellSyncStateVerifierMaxFileCountLimitForDiagnostics.";

	public override void Upgrade()
	{
	}
}
