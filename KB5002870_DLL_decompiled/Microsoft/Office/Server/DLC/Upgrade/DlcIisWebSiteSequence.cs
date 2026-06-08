using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[ActionBaseType(typeof(DlcIisWebSiteAction))]
[TargetSchemaVersion("13.0.8.0")]
[TargetUpgradableObject(typeof(SPIisWebSite))]
internal class DlcIisWebSiteSequence : SPIisWebSiteSequence
{
}
