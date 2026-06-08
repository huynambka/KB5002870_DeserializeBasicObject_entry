using System;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001537 RID: 5431
	internal class SPEvalSiteRequestedMailMessage : SPMailMessage
	{
		// Token: 0x0600DE34 RID: 56884 RVA: 0x00576214 File Offset: 0x00574414
		public SPEvalSiteRequestedMailMessage(SPSite sourceSite)
			: base(sourceSite.RootWeb)
		{
			base.TemplateName = "EvalSiteRequested";
			base.Context["sourcesiteurl"] = sourceSite.Url;
		}
	}
}
