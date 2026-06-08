using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.16.0")]
internal class BlockPerlScriptFileType : SPWebApplicationAction
{
	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!wssWebApplication.BlockedFileExtensions.Contains("pl"))
		{
			wssWebApplication.BlockedFileExtensions.Add("pl");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("mcf"))
		{
			wssWebApplication.BlockedFileExtensions.Add("mcf");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("grp"))
		{
			wssWebApplication.BlockedFileExtensions.Add("grp");
		}
	}
}
