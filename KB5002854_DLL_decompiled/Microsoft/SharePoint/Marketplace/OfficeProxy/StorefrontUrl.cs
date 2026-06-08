using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class StorefrontUrl
{
	public const string PageName = "storefront.aspx";

	private StorefrontUrl()
	{
	}

	public static string ConstructWebRelativeBaseUrl()
	{
		return ConstructLayoutsBaseUrl(webRelative: true);
	}

	public static string ConstructLayoutsBaseUrl(bool webRelative)
	{
		return SPUtility.MakeLayoutsUrlCore(SPControl.GetContextWeb(HttpContext.Current), "storefront.aspx", null, webRelative, localizable: false);
	}

	public static string ConstructBaseQueryString(string source, string sourceName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}={1}&{2}={3}", "source", SPHttpUtility.UrlKeyValueEncode(source), "sname", SPHttpUtility.UrlKeyValueEncode(sourceName));
	}

	public static string ConstructDetailsQueryString(string source, string sourceName, string appId, SPAppMetadataCatalogType catalog, string billingMarket, string contentMarket)
	{
		string text = ConstructBaseQueryString(source, sourceName);
		return text + string.Format(CultureInfo.InvariantCulture, "#{0}={1},{2}={3},{4}={5},{6}={7},{8}={9}", "vw", "AppDetailsView", "app", SPHttpUtility.UrlKeyValueEncode(appId), "clg", (int)catalog, "bm", SPHttpUtility.UrlKeyValueEncode(billingMarket), "cm", SPHttpUtility.UrlKeyValueEncode(contentMarket));
	}

	public static string ConstructSearchQueryString(string source, string sourceName, string query)
	{
		string text = ConstructBaseQueryString(source, sourceName);
		return text + string.Format(CultureInfo.InvariantCulture, "#{0}={1}", new object[2]
		{
			"qry",
			SPHttpUtility.UrlKeyValueEncode(query)
		});
	}

	public static StringBuilder GetGoToOfficeUrl(OfficeServiceUrlType urlType, string contentMarket)
	{
		StringBuilder stringBuilder = new StringBuilder(ConstructWebRelativeBaseUrl());
		AddKeyValueQueryString(stringBuilder, "task", "GoToOfficeUrl");
		int num = (int)urlType;
		AddKeyValueQueryString(stringBuilder, "osut", num.ToString(CultureInfo.InvariantCulture));
		AddKeyValueQueryString(stringBuilder, "clid", contentMarket);
		return stringBuilder;
	}

	public static string GetOfficeCallbackUrl()
	{
		string value = SPControl.GetContextWeb(HttpContext.Current).Url + ConstructLayoutsBaseUrl(webRelative: false);
		StringBuilder stringBuilder = new StringBuilder(value);
		AddKeyValueQueryString(stringBuilder, "task", "OfficeRedirect");
		return stringBuilder.ToString();
	}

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

	public static void AddForwardKeyValueQueryString(StringBuilder builder, string key, string value)
	{
		key = "SPStorefrontQueryStringForward" + key;
		AddKeyValueQueryString(builder, key, value);
	}
}
