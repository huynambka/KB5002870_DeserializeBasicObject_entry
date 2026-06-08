using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class ChangeAllowDownloadDefault : SPWebServiceAction
{
	public override string Description => "Change AllowDownload default.";

	public override void Upgrade()
	{
		SPWebService webService = base.WebService;
		webService.AntivirusSettings.AllowDownload = true;
		webService.Update();
	}
}
