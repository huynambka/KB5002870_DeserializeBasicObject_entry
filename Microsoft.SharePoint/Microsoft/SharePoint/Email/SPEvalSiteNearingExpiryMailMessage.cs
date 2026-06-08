using System;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001535 RID: 5429
	internal class SPEvalSiteNearingExpiryMailMessage : SPEvalSiteMailMessageBase
	{
		// Token: 0x0600DE32 RID: 56882 RVA: 0x005761EC File Offset: 0x005743EC
		public SPEvalSiteNearingExpiryMailMessage(SPSite evalSite)
			: base(evalSite)
		{
			base.TemplateName = "EvalSiteNearingExpiry";
		}
	}
}
