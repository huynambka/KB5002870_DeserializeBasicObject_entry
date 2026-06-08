using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

[ActionBaseType(typeof(IisWebSiteAction))]
[TargetSchemaVersion("14.0.1.0")]
[TargetUpgradableObject(typeof(SPIisWebSite))]
internal class IisWebSiteSequence : SPIisWebSiteSequence
{
}
