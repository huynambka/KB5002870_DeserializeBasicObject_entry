using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal static class SPResourceThrottlingCategory
{
	private static List<string> ThrottledApplications = new List<string> { "SkyDriveSync", "SkyDriveSyncVerification", "OneDriveSync", "OneDriveSyncVerification" };

	internal static string GetThrottlingCategory(HttpContext context)
	{
		string result = null;
		if (context != null)
		{
			string text = HttpContext.Current.Request.Headers["Application"];
			if (!string.IsNullOrEmpty(text))
			{
				foreach (string throttledApplication in ThrottledApplications)
				{
					if (text.Contains(throttledApplication))
					{
						result = text;
						break;
					}
				}
			}
		}
		else
		{
			ULS.SendTraceTag(5888221u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "HttpContext.Current is null. Throttling category is only associated with requests with HttpContext.");
		}
		return result;
	}
}
