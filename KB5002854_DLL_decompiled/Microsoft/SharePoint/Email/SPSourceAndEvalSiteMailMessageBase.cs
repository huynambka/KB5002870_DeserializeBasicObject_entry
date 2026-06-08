using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email;

internal class SPSourceAndEvalSiteMailMessageBase : SPMailMessage
{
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
