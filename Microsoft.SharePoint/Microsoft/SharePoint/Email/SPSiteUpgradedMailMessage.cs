using System;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x0200153A RID: 5434
	internal class SPSiteUpgradedMailMessage : SPSiteUpgradeMailMessageBase
	{
		// Token: 0x0600DE37 RID: 56887 RVA: 0x005762F6 File Offset: 0x005744F6
		public SPSiteUpgradedMailMessage(SPSite site)
			: base(site)
		{
			base.TemplateName = "SiteUpgraded";
		}
	}
}
