using System;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x0200153B RID: 5435
	internal class SPSiteUpgradeFailedMailMessage : SPSiteUpgradeMailMessageBase
	{
		// Token: 0x0600DE38 RID: 56888 RVA: 0x0057630A File Offset: 0x0057450A
		public SPSiteUpgradeFailedMailMessage(SPSite site)
			: base(site)
		{
			base.TemplateName = "SiteUpgradeFailed";
		}
	}
}
