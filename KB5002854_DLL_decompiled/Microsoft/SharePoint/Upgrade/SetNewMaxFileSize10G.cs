using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.15.0")]
internal class SetNewMaxFileSize10G : SPWebApplicationAction
{
	public override string Description => "Set the new (10GB) maximum file size value.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		wssWebApplication.MaximumFileSize = 10240;
		wssWebApplication.Update();
	}
}
