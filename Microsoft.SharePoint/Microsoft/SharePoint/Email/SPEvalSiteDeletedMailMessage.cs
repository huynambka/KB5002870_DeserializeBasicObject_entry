using System;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001536 RID: 5430
	internal class SPEvalSiteDeletedMailMessage : SPEvalSiteMailMessageBase
	{
		// Token: 0x0600DE33 RID: 56883 RVA: 0x00576200 File Offset: 0x00574400
		public SPEvalSiteDeletedMailMessage(SPSite evalSite)
			: base(evalSite)
		{
			base.TemplateName = "EvalSiteDeleted";
		}
	}
}
