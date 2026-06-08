using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001531 RID: 5425
	internal class SPSourceAndEvalSiteMailMessageBase : SPMailMessage
	{
		// Token: 0x0600DE2E RID: 56878 RVA: 0x0057600C File Offset: 0x0057420C
		protected SPSourceAndEvalSiteMailMessageBase(SPSite sourceSite, SPSite evalSite)
			: base(sourceSite.RootWeb)
		{
			base.Context["sourcesiteurl"] = sourceSite.Url;
			base.Context["evalsiteurl"] = evalSite.Url;
			TimeSpan timeSpan = evalSite.ExpirationDate.ToUniversalTime() - DateTime.UtcNow;
			base.Context["remainingtime"] = timeSpan.Days.ToString(sourceSite.RootWeb.LanguageCulture);
			base.Context["expirationdate"] = evalSite.ExpirationDate.ToLocalTime().Date.ToString(sourceSite.RootWeb.LanguageCulture);
			base.Context["evalsitehealthcheckurl"] = SPUtility.GetWebLayoutsFolder(evalSite.RootWeb) + "sitehealthcheck.aspx";
		}
	}
}
