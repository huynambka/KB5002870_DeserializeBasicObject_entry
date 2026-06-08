using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class UpgradeMimeTypSettings : SPWebApplicationAction
{
	public override string Description => "Update Mimetype setting to reset .ai MIMEtype";

	public override void Upgrade()
	{
		using SPIisMimeMap sPIisMimeMap = new SPIisMimeMap();
		sPIisMimeMap.Remove(".ai");
		sPIisMimeMap.Update();
	}
}
