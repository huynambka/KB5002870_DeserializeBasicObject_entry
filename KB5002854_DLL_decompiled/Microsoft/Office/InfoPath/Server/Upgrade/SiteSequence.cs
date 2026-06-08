using System.Runtime.InteropServices;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

[ActionBaseType(typeof(SiteAction))]
[Guid("C1B02A31-2DFD-4c76-9748-D8DBB47662CB")]
[TargetSchemaVersion("14.0.1.0")]
[TargetUpgradableObject(typeof(SPSite))]
internal sealed class SiteSequence : SPSiteSequence
{
	public override bool PlaceHolderSequence => true;
}
