using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001533 RID: 5427
	internal class SPCreateEvalSiteNoUpgradeMailMessage : SPSourceAndEvalSiteMailMessageBase
	{
		// Token: 0x0600DE30 RID: 56880 RVA: 0x00576109 File Offset: 0x00574309
		public SPCreateEvalSiteNoUpgradeMailMessage(SPSite sourceSite, SPSite evalsite)
			: base(sourceSite, evalsite)
		{
			base.TemplateName = "EvalSiteCreationWithNoUpgrade";
			base.Context["evalsiteupgradeurl"] = SPUtility.GetWebLayoutsFolder(evalsite.RootWeb) + "siteupgrade.aspx";
		}
	}
}
