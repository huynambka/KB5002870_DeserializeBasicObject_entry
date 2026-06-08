using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.15.0", FromBuild = "14.0.4514.1000", ToBuild = "15.0.0.0")]
internal class AppendNewWebFileExtension : SPWebApplicationAction
{
	public override string Description => "Upgrades the Web file extension to include xsf";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!wssWebApplication.WebFileExtensions.Contains("xsf"))
		{
			wssWebApplication.WebFileExtensions.Add("xsf");
		}
	}
}
