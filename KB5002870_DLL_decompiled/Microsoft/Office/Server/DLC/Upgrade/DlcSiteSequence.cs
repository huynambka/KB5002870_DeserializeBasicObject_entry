using System.Runtime.InteropServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[ActionBaseType(typeof(DlcSiteAction))]
[Guid("03C49BEA-7EA9-4B20-B239-AF6758A13359")]
[TargetSchemaVersion("15.0.2.0")]
[TargetUpgradableObject(typeof(SPSite))]
internal sealed class DlcSiteSequence : SPSiteSequence
{
}
