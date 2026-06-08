using System;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001534 RID: 5428
	internal class SPEvalSiteMailMessageBase : SPMailMessage
	{
		// Token: 0x0600DE31 RID: 56881 RVA: 0x00576144 File Offset: 0x00574344
		protected SPEvalSiteMailMessageBase(SPSite evalSite)
			: base(evalSite.RootWeb)
		{
			base.Context["evalsiteurl"] = evalSite.Url;
			TimeSpan timeSpan = evalSite.ExpirationDate.ToUniversalTime() - DateTime.UtcNow;
			base.Context["remainingtime"] = timeSpan.Days.ToString(evalSite.RootWeb.LanguageCulture);
			base.Context["expirationdate"] = evalSite.ExpirationDate.ToLocalTime().Date.ToString();
		}
	}
}
