using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003349 RID: 13129
	[TargetUpgradableObject(typeof(SPIisWebSite))]
	[ActionBaseType(typeof(SPIisWebSiteWssAction))]
	internal sealed class SPIisWebSiteWssSequence : SPIisWebSiteSequence
	{
		// Token: 0x17009F21 RID: 40737
		// (set) Token: 0x0601ECEA RID: 126186 RVA: 0x00A9B895 File Offset: 0x00A99A95
		public override Version BuildVersion
		{
			set
			{
				SPWebApplication.SetVersionOnIisWebSite(SPProvisioningAssistant.GetBinaryVersion(value).ToString(), value.ToString(), base.IisWebSite.GetRootVirtualDirectoryPhysicalPath(), true);
			}
		}
	}
}
