using System.Web;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.PublicCdn;

internal class PublicCdnCommon
{
	public static void LogRequestHeaders()
	{
		uint tagID = TaggingUtilities.ReserveTag(19531350u);
		ULS.SendTraceTag(tagID, ULSCat.msoulscat_SPS_PublicCdn, ULSTraceLevel.Verbose, "TenantCdn - URL: {0}", HttpContext.Current.Request.Url.ToString());
		string[] allKeys = HttpContext.Current.Request.Headers.AllKeys;
		foreach (string text in allKeys)
		{
			ULS.SendTraceTag(tagID, ULSCat.msoulscat_SPS_PublicCdn, ULSTraceLevel.Verbose, "TenantCdn - header: {0} : {1}", text, HttpContext.Current.Request.Headers[text]);
		}
	}
}
