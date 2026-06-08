using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.HtmlTrans;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016D9 RID: 5849
	[Obsolete("This class is obsolete.", false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPTransformUtilities
	{
		// Token: 0x0600EDD2 RID: 60882 RVA: 0x005D2980 File Offset: 0x005D0B80
		[Obsolete("This member is obsolete.", false)]
		public static BrowserType GetBrowserType(string userAgent)
		{
			string text = Regex.Match(userAgent, "^\\s*([\\w\\/\\s]+)").ToString();
			string text2;
			if ((text2 = text) != null)
			{
				if (text2 == "Mozilla/4")
				{
					return BrowserType.BT_IE4;
				}
				if (text2 == "Mozilla/1" || text2 == "Mozilla/2" || text2 == "Mozilla/3")
				{
					return BrowserType.BT_IE3;
				}
			}
			return BrowserType.BT_IE4;
		}

		// Token: 0x0600EDD3 RID: 60883 RVA: 0x005D29E4 File Offset: 0x005D0BE4
		[Obsolete("This member is obsolete.", false)]
		public static SPTransformCacheType GetCacheType(string userAgent)
		{
			SPTransformCacheType sptransformCacheType = SPTransformCacheType.IE3;
			switch (SPTransformUtilities.GetBrowserType(userAgent))
			{
			case BrowserType.BT_IE3:
				sptransformCacheType = SPTransformCacheType.IE3;
				break;
			case BrowserType.BT_IE4:
				sptransformCacheType = SPTransformCacheType.IE4;
				break;
			case BrowserType.BT_UNKNOWN:
				throw new Exception("Unknown cache type");
			}
			return sptransformCacheType;
		}

		// Token: 0x0600EDD4 RID: 60884 RVA: 0x005D2A24 File Offset: 0x005D0C24
		[Obsolete("This member is obsolete.", false)]
		public static string GenerateTaskName(string originalFile, BrowserType bt)
		{
			int num = (int)bt;
			return originalFile + num.ToString(NumberFormatInfo.InvariantInfo) + "htmltrans";
		}

		// Token: 0x0600EDD5 RID: 60885 RVA: 0x005D2A4A File Offset: 0x005D0C4A
		public static string GenerateTaskName(string originalFile)
		{
			return originalFile + "doctrans";
		}
	}
}
