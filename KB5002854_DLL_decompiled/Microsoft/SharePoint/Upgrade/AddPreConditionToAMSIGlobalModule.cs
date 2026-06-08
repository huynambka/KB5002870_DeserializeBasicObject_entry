using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.4")]
internal class AddPreConditionToAMSIGlobalModule : SPServerAction
{
	public override string Description => "Add pre-condition to AMSI to each server.";

	public override void Upgrade()
	{
		AntimalwareScanFeatureReceiver.ChangeGlobalConfiguration();
	}
}
