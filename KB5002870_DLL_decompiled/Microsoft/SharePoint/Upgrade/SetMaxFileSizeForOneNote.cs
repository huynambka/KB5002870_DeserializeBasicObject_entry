using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.4.0")]
internal class SetMaxFileSizeForOneNote : SPWebApplicationAction
{
	public override string Description => "Set the maximum file size value for OneNote extensions.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		wssWebApplication.InitMaxFileSizePerExtension();
		wssWebApplication.Update();
	}
}
