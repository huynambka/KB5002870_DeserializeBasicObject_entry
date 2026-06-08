using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.10.0")]
internal class BlockPowerShellFileType : SPWebApplicationAction
{
	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!wssWebApplication.BlockedFileExtensions.Contains("ps1"))
		{
			wssWebApplication.BlockedFileExtensions.Add("ps1");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("ps1xml"))
		{
			wssWebApplication.BlockedFileExtensions.Add("ps1xml");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("ps2"))
		{
			wssWebApplication.BlockedFileExtensions.Add("ps2");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("ps2xml"))
		{
			wssWebApplication.BlockedFileExtensions.Add("ps2xml");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("psc1"))
		{
			wssWebApplication.BlockedFileExtensions.Add("psc1");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("psc2"))
		{
			wssWebApplication.BlockedFileExtensions.Add("psc2");
		}
	}
}
