using System.Runtime.InteropServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SiteAction))]
[Guid("6D62303E-E1BD-4CE5-B3BF-5E3556A4BDE8")]
[TargetSchemaVersion("15.0.2.0")]
[TargetUpgradableObject(typeof(SPSite))]
internal sealed class SiteSequence : SPSiteSequence
{
}
