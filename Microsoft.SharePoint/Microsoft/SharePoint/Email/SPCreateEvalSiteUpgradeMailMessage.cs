using System;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001532 RID: 5426
	internal class SPCreateEvalSiteUpgradeMailMessage : SPSourceAndEvalSiteMailMessageBase
	{
		// Token: 0x0600DE2F RID: 56879 RVA: 0x005760F4 File Offset: 0x005742F4
		public SPCreateEvalSiteUpgradeMailMessage(SPSite sourceSite, SPSite evalsite)
			: base(sourceSite, evalsite)
		{
			base.TemplateName = "EvalSiteCreationWithUpgrade";
		}
	}
}
