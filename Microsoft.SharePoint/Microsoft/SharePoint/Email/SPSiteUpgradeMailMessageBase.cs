using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001538 RID: 5432
	internal class SPSiteUpgradeMailMessageBase : SPMailMessage
	{
		// Token: 0x0600DE35 RID: 56885 RVA: 0x00576244 File Offset: 0x00574444
		protected SPSiteUpgradeMailMessageBase(SPSite site)
			: base(site.RootWeb)
		{
			base.Context["siteurl"] = site.Url;
			base.Context["sitehealthcheckurl"] = SPUtility.GetWebLayoutsFolder(site.RootWeb) + "sitehealthcheck.aspx";
			base.Context["siteupgradeurl"] = SPUtility.GetWebLayoutsFolder(site.RootWeb) + "siteupgrade.aspx";
			base.Context["sitewhatsnewurl"] = SPUtility.GetWebLayoutsFolder(site.RootWeb) + "siteupgrade.aspx";
		}
	}
}
