using System;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Syndication
{
	// Token: 0x02001FFC RID: 8188
	[Serializable]
	internal class RssDefault
	{
		// Token: 0x06014328 RID: 82728 RVA: 0x007D0438 File Offset: 0x007CE638
		public static string ImageUrl(SPWeb spWeb)
		{
			StringBuilder stringBuilder = new StringBuilder(spWeb.ServerRelativeUrl);
			if (!spWeb.ServerRelativeUrl.EndsWith("/"))
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(SPUtility.GetLayoutsFolder(spWeb) + "/images/siteIcon.png");
			return stringBuilder.ToString();
		}

		// Token: 0x06014329 RID: 82729 RVA: 0x007D048C File Offset: 0x007CE68C
		public static string ListChannelDescription(SPWeb spWeb, SPList spList)
		{
			return SPResource.GetString("ListRssChannelDescription", new object[] { spList.Title });
		}

		// Token: 0x0601432A RID: 82730 RVA: 0x007D04B4 File Offset: 0x007CE6B4
		public static string ListChannelTitle(SPWeb spWeb, SPList spList)
		{
			return SPResource.GetString("ListRssChannelTitle", new object[] { spWeb.Title, spList.Title });
		}

		// Token: 0x0601432B RID: 82731 RVA: 0x007D04E5 File Offset: 0x007CE6E5
		public static string ListChannelCategory(SPWeb spWeb, SPList spList)
		{
			return spList.Title;
		}

		// Token: 0x0601432C RID: 82732 RVA: 0x007D04F0 File Offset: 0x007CE6F0
		public static string SiteChannelDescription(SPWeb spWeb)
		{
			return SPResource.GetString("SiteRssChannelDescription", new object[] { spWeb.Title });
		}

		// Token: 0x0601432D RID: 82733 RVA: 0x007D0518 File Offset: 0x007CE718
		public static string SiteChannelTitle(SPWeb spWeb)
		{
			return spWeb.Title;
		}

		// Token: 0x0400D3AD RID: 54189
		public const string String = "";

		// Token: 0x0400D3AE RID: 54190
		public const int Int = -1;

		// Token: 0x0400D3AF RID: 54191
		public static string Copyright = string.Empty;

		// Token: 0x0400D3B0 RID: 54192
		public static string WebMaster = string.Empty;

		// Token: 0x0400D3B1 RID: 54193
		public static string ManagingEditor = string.Empty;

		// Token: 0x0400D3B2 RID: 54194
		public static int TimeToLive = 60;

		// Token: 0x0400D3B3 RID: 54195
		public static string Contributors = string.Empty;

		// Token: 0x0400D3B4 RID: 54196
		public static uint ItemLimit = 25U;

		// Token: 0x0400D3B5 RID: 54197
		public static int LimitDescriptionLength = 0;

		// Token: 0x0400D3B6 RID: 54198
		public static uint DayLimit = 7U;

		// Token: 0x0400D3B7 RID: 54199
		public static readonly DateTime DateTime = DateTime.MinValue;

		// Token: 0x0400D3B8 RID: 54200
		public static readonly Uri Uri = new Uri("http://defaulturi");

		// Token: 0x0400D3B9 RID: 54201
		public static string Generator = SPResource.GetString("RssGeneratorTitle", new object[0]);
	}
}
