using System;

namespace Microsoft.SharePoint.Email;

internal class SPEvalSiteMailMessageBase : SPMailMessage
{
	protected SPEvalSiteMailMessageBase(SPSite evalSite)
		: base(evalSite.RootWeb)
	{
		base.Context["evalsiteurl"] = evalSite.Url;
		TimeSpan timeSpan = evalSite.ExpirationDate.ToUniversalTime() - DateTime.UtcNow;
		base.Context["remainingtime"] = timeSpan.Days.ToString(evalSite.RootWeb.LanguageCulture);
		base.Context["expirationdate"] = evalSite.ExpirationDate.ToLocalTime().Date.ToString();
	}
}
