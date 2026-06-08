using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.28.0")]
internal class UpgradeEMLMimeTypSettings : SPWebApplicationAction
{
	public override string Description => "Update Mimetype setting to set .eml MIMEtype to application/eml";

	public override void Upgrade()
	{
		using SPIisMimeMap sPIisMimeMap = new SPIisMimeMap();
		sPIisMimeMap.Add(".eml", "application/eml");
		sPIisMimeMap.Update();
	}
}
