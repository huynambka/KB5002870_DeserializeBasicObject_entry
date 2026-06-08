using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CF1 RID: 7409
	internal class StorefrontUrl
	{
		// Token: 0x060124FF RID: 75007 RVA: 0x0070718A File Offset: 0x0070538A
		private StorefrontUrl()
		{
		}

		// Token: 0x06012500 RID: 75008 RVA: 0x00707192 File Offset: 0x00705392
		public static string ConstructWebRelativeBaseUrl()
		{
			return StorefrontUrl.ConstructLayoutsBaseUrl(true);
		}

		// Token: 0x06012501 RID: 75009 RVA: 0x0070719A File Offset: 0x0070539A
		public static string ConstructLayoutsBaseUrl(bool webRelative)
		{
			return SPUtility.MakeLayoutsUrlCore(SPControl.GetContextWeb(HttpContext.Current), "storefront.aspx", null, webRelative, false, 0, 0);
		}

		// Token: 0x06012502 RID: 75010 RVA: 0x007071B8 File Offset: 0x007053B8
		public static string ConstructBaseQueryString(string source, string sourceName)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}={1}&{2}={3}", new object[]
			{
				"source",
				SPHttpUtility.UrlKeyValueEncode(source),
				"sname",
				SPHttpUtility.UrlKeyValueEncode(sourceName)
			});
		}

		// Token: 0x06012503 RID: 75011 RVA: 0x00707200 File Offset: 0x00705400
		public static string ConstructDetailsQueryString(string source, string sourceName, string appId, SPAppMetadataCatalogType catalog, string billingMarket, string contentMarket)
		{
			string text = StorefrontUrl.ConstructBaseQueryString(source, sourceName);
			return text + string.Format(CultureInfo.InvariantCulture, "#{0}={1},{2}={3},{4}={5},{6}={7},{8}={9}", new object[]
			{
				"vw",
				"AppDetailsView",
				"app",
				SPHttpUtility.UrlKeyValueEncode(appId),
				"clg",
				(int)catalog,
				"bm",
				SPHttpUtility.UrlKeyValueEncode(billingMarket),
				"cm",
				SPHttpUtility.UrlKeyValueEncode(contentMarket)
			});
		}

		// Token: 0x06012504 RID: 75012 RVA: 0x0070728C File Offset: 0x0070548C
		public static string ConstructSearchQueryString(string source, string sourceName, string query)
		{
			string text = StorefrontUrl.ConstructBaseQueryString(source, sourceName);
			return text + string.Format(CultureInfo.InvariantCulture, "#{0}={1}", new object[]
			{
				"qry",
				SPHttpUtility.UrlKeyValueEncode(query)
			});
		}

		// Token: 0x06012505 RID: 75013 RVA: 0x007072D4 File Offset: 0x007054D4
		public static StringBuilder GetGoToOfficeUrl(OfficeServiceUrlType urlType, string contentMarket)
		{
			StringBuilder stringBuilder = new StringBuilder(StorefrontUrl.ConstructWebRelativeBaseUrl());
			StorefrontUrl.AddKeyValueQueryString(stringBuilder, "task", "GoToOfficeUrl");
			StringBuilder stringBuilder2 = stringBuilder;
			string text = "osut";
			int num = (int)urlType;
			StorefrontUrl.AddKeyValueQueryString(stringBuilder2, text, num.ToString(CultureInfo.InvariantCulture));
			StorefrontUrl.AddKeyValueQueryString(stringBuilder, "clid", contentMarket);
			return stringBuilder;
		}

		// Token: 0x06012506 RID: 75014 RVA: 0x00707324 File Offset: 0x00705524
		public static string GetOfficeCallbackUrl()
		{
			string text = SPControl.GetContextWeb(HttpContext.Current).Url + StorefrontUrl.ConstructLayoutsBaseUrl(false);
			StringBuilder stringBuilder = new StringBuilder(text);
			StorefrontUrl.AddKeyValueQueryString(stringBuilder, "task", "OfficeRedirect");
			return stringBuilder.ToString();
		}

		// Token: 0x06012507 RID: 75015 RVA: 0x0070736B File Offset: 0x0070556B
		public static void AddKeyValueQueryString(StringBuilder builder, string key, string value)
		{
			if (builder.ToString().Contains('?'))
			{
				builder.Append("&");
			}
			else
			{
				builder.Append("?");
			}
			builder.Append(SPHttpUtility.UrlKeyValueEncode(key, value));
		}

		// Token: 0x06012508 RID: 75016 RVA: 0x007073A4 File Offset: 0x007055A4
		public static void AddForwardKeyValueQueryString(StringBuilder builder, string key, string value)
		{
			key = "SPStorefrontQueryStringForward" + key;
			StorefrontUrl.AddKeyValueQueryString(builder, key, value);
		}

		// Token: 0x0400C10F RID: 49423
		public const string PageName = "storefront.aspx";
	}
}
