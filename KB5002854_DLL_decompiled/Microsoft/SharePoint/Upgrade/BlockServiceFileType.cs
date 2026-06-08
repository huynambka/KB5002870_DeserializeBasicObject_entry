using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.14.0")]
internal class BlockServiceFileType : SPWebApplicationAction
{
	public override string Description => "Upgrades the blocked file types to include .svc";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!wssWebApplication.BlockedFileExtensions.Contains("svc"))
		{
			wssWebApplication.BlockedFileExtensions.Add("svc");
		}
	}
}
