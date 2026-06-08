using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E02 RID: 7682
	internal static class SPResourceThrottlingCategory
	{
		// Token: 0x06012F38 RID: 77624 RVA: 0x00749760 File Offset: 0x00747960
		internal static string GetThrottlingCategory(HttpContext context)
		{
			string text = null;
			if (context != null)
			{
				string text2 = HttpContext.Current.Request.Headers["Application"];
				if (string.IsNullOrEmpty(text2))
				{
					return text;
				}
				using (List<string>.Enumerator enumerator = SPResourceThrottlingCategory.ThrottledApplications.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text3 = enumerator.Current;
						if (text2.Contains(text3))
						{
							text = text2;
							break;
						}
					}
					return text;
				}
			}
			ULS.SendTraceTag(5888221U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "HttpContext.Current is null. Throttling category is only associated with requests with HttpContext.");
			return text;
		}

		// Token: 0x0400C6A5 RID: 50853
		private static List<string> ThrottledApplications = new List<string> { "SkyDriveSync", "SkyDriveSyncVerification", "OneDriveSync", "OneDriveSyncVerification" };
	}
}
