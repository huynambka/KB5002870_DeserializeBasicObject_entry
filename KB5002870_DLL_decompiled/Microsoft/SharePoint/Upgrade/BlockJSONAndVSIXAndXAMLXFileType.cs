using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.11.0")]
internal class BlockJSONAndVSIXAndXAMLXFileType : SPWebApplicationAction
{
	public override string Description => "Add a few unsafe file types to the blocked extensions list.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!wssWebApplication.BlockedFileExtensions.Contains("json"))
		{
			wssWebApplication.BlockedFileExtensions.Add("json");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("vsix"))
		{
			wssWebApplication.BlockedFileExtensions.Add("vsix");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("xamlx"))
		{
			wssWebApplication.BlockedFileExtensions.Add("xamlx");
		}
	}
}
