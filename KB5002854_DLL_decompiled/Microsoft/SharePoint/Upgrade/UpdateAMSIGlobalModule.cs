using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.2")]
internal class UpdateAMSIGlobalModule : SPServerAction
{
	public override string Description => "Add AMSI to each server as global module.";

	public override void Upgrade()
	{
		AntimalwareScanFeatureReceiver.EnsureGlobalConfiguration();
	}
}
