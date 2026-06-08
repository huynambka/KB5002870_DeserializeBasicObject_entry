using System;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001539 RID: 5433
	internal class SPUpgradeAvailableMailMessage : SPSiteUpgradeMailMessageBase
	{
		// Token: 0x0600DE36 RID: 56886 RVA: 0x005762E2 File Offset: 0x005744E2
		public SPUpgradeAvailableMailMessage(SPSite site)
			: base(site)
		{
			base.TemplateName = "UpgradeAvailable";
		}
	}
}
