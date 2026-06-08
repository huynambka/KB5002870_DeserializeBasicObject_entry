using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA;

internal static class PJContextHelper
{
	internal static string GetPWAUrlForCurrentRequest()
	{
		SPWeb web = SPContext.Current.Web;
		string text = web.AllProperties["PWAURL"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return SPContext.Current.Web.ServerRelativeUrl;
	}
}
