using System;
using System.Globalization;
using System.ServiceModel;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public static class ServerUrl
{
	private const string _PPSWebService = "/_vti_bin/PPS/";

	private const string _PPS14Resources = "/_layouts/PPSWebParts/";

	private const string _PPSResources = "/_layouts/{0}/PPSWebParts/";

	private const string _WSSResources = "/_layouts/";

	private const string _WSSWebService = "/_vti_bin/";

	private const string _WSSImages = "/_layouts/{0}/images/";

	private const string _DecompTreePage = "OlapDecompTree.aspx";

	private const string _DrillThroughPage = "DrillThrough.aspx";

	private const string _DynamicReportLocation = "DynamicReportView.aspx";

	private const string _DynamicScorecardView = "DynamicScorecardView.aspx";

	private const string _OfficeExportPage = "OfficeExportPage.aspx";

	private const string _ExcelServicesPage = "ExcelServicesPage.aspx";

	private const string _IndicatorImagePage = "IndicatorImage.aspx";

	private const string _OlapViewCachePage = "OlapViewCache.aspx";

	private const string _RenderVisioPage = "RenderVisio.aspx";

	private const string _DspStsWebService = "DspSts.asmx";

	private const string _ListsWebService = "Lists.asmx";

	private const string _RenderingWebService = "PPSRenderingService.json";

	private const string _DecompTreeWebService = "PPSDecompRenderingService.asmx";

	private const string _LoadingImage = "progress-circle-24.gif";

	private static string _DefaultWebSiteUrl = string.Empty;

	public static string DefaultWebSiteUrl
	{
		get
		{
			return _DefaultWebSiteUrl;
		}
		set
		{
			_DefaultWebSiteUrl = value;
		}
	}

	public static int CompatibilityLevel
	{
		get
		{
			int result = 14;
			if (SPContext.Current != null)
			{
				if (SPContext.Current.Site != null)
				{
					result = SPContext.Current.Site.CompatibilityLevel;
				}
			}
			else if (OperationContext.Current != null)
			{
				try
				{
					result = OperationContext.Current.IncomingMessageHeaders.GetHeader<int>("CompatibilityLevel", "PPSMA");
				}
				catch
				{
				}
			}
			return result;
		}
	}

	public static string ServerAbsolute
	{
		get
		{
			Uri webSiteAbsoluteUri = WebSiteAbsoluteUri;
			if (webSiteAbsoluteUri != null)
			{
				return webSiteAbsoluteUri.GetLeftPart(UriPartial.Authority);
			}
			return string.Empty;
		}
	}

	public static string WebSite
	{
		get
		{
			Uri webSiteAbsoluteUri = WebSiteAbsoluteUri;
			if (webSiteAbsoluteUri != null)
			{
				return webSiteAbsoluteUri.AbsolutePath;
			}
			return string.Empty;
		}
	}

	public static string WebSiteAbsolute
	{
		get
		{
			Uri webSiteAbsoluteUri = WebSiteAbsoluteUri;
			if (webSiteAbsoluteUri != null)
			{
				return webSiteAbsoluteUri.AbsoluteUri;
			}
			return string.Empty;
		}
	}

	public static string WebSiteAbsoluteNoEncode
	{
		get
		{
			Uri webSiteAbsoluteUri = WebSiteAbsoluteUri;
			if (webSiteAbsoluteUri != null)
			{
				return webSiteAbsoluteUri.GetComponents(UriComponents.AbsoluteUri, UriFormat.Unescaped);
			}
			return string.Empty;
		}
	}

	public static Uri WebSiteAbsoluteUri
	{
		get
		{
			string text = _DefaultWebSiteUrl;
			if (SPContext.Current != null)
			{
				if (SPContext.Current.Web != null)
				{
					text = SPContext.Current.Web.Url;
				}
				else if (SPContext.Current.Site != null)
				{
					text = SPContext.Current.Site.Url;
				}
			}
			else if (OperationContext.Current != null)
			{
				try
				{
					text = OperationContext.Current.IncomingMessageHeaders.GetHeader<string>("WebSiteAbsoluteUrl", "PPSMA");
				}
				catch
				{
				}
			}
			else if (SPAlternateUrl.ContextUri != null)
			{
				text = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority);
				string absoluteUri = SPAlternateUrl.ContextUri.AbsoluteUri;
				int num = absoluteUri.IndexOf("/_layouts/", StringComparison.OrdinalIgnoreCase);
				if (num == -1)
				{
					num = absoluteUri.IndexOf("/_vti_bin/", StringComparison.OrdinalIgnoreCase);
				}
				if (num != -1)
				{
					text = absoluteUri.Remove(num);
				}
			}
			else if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			Uri uri = new Uri(text, UriKind.Absolute);
			if (uri.AbsolutePath.Length > 1 && uri.AbsolutePath.EndsWith("/", StringComparison.Ordinal))
			{
				return new Uri(uri.AbsoluteUri.TrimEnd('/'));
			}
			return uri;
		}
	}

	public static string UserAgentString
	{
		get
		{
			string result = string.Empty;
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				result = HttpContext.Current.Request.UserAgent;
			}
			else if (OperationContext.Current != null)
			{
				try
				{
					result = OperationContext.Current.IncomingMessageHeaders.GetHeader<string>("UserAgentString", "PPSMA");
				}
				catch
				{
				}
			}
			return result;
		}
	}

	public static string Site => SiteAbsoluteUri.AbsolutePath;

	public static string SiteAbsolute => SiteAbsoluteUri.AbsoluteUri;

	public static Uri SiteAbsoluteUri
	{
		get
		{
			string uriString;
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				uriString = SPContext.Current.Site.Url;
			}
			else
			{
				string text = (uriString = WebSiteAbsolute);
				int num = text.LastIndexOf("/", StringComparison.Ordinal);
				if (num > 0 && text[num - 1] != '/')
				{
					uriString = text.Substring(0, num);
				}
			}
			Uri uri = new Uri(uriString, UriKind.Absolute);
			if (uri.AbsolutePath.Length > 1 && uri.AbsolutePath.EndsWith("/", StringComparison.Ordinal))
			{
				return new Uri(uri.AbsoluteUri.TrimEnd('/'));
			}
			return uri;
		}
	}

	public static string Resources
	{
		get
		{
			string text = WebSiteAbsolute.TrimEnd('/', ' ');
			string text2 = string.Format(CultureInfo.InvariantCulture, "/_layouts/{0}/PPSWebParts/", new object[1] { CompatibilityLevel });
			if (CompatibilityLevel == 14)
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "/_layouts/PPSWebParts/");
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text, text2 });
		}
	}

	public static string Images => string.Format(CultureInfo.InvariantCulture, "/_layouts/{0}/images/", new object[1] { CompatibilityLevel });

	public static Uri ResourcesUri => new Uri(Resources, UriKind.Absolute);

	public static string DecompTreePage => WebSiteResourcesItem("OlapDecompTree.aspx");

	public static string DrillThroughPage => WebSiteResourcesItem("DrillThrough.aspx");

	public static string DynamicReportView => WebSiteResourcesItem("DynamicReportView.aspx");

	public static string DynamicScorecardView => WebSiteResourcesItem("DynamicScorecardView.aspx");

	public static string OfficeExportPage => WebSiteResourcesItem("OfficeExportPage.aspx");

	public static string ExcelServicesPage => WebSiteResourcesItem("ExcelServicesPage.aspx");

	public static string IndicatorImagePage => WebSiteResourcesItem("IndicatorImage.aspx");

	public static string OlapViewCachePage => WebSiteResourcesItem("OlapViewCache.aspx");

	public static string RenderVisioPage => WebSiteResourcesItem("RenderVisio.aspx");

	public static string LoadingImagePath => ImagesItem("progress-circle-24.gif");

	public static string DspStsWebService => WebService("DspSts.asmx");

	public static string ListsWebService => "/_vti_bin/Lists.asmx";

	public static string RenderingWebService => WebService("PPSRenderingService.json");

	public static string DecompTreeWebService => WebService("PPSDecompRenderingService.asmx");

	public static string DecompTreeWebServiceAbsolute => WebServiceAbsolute("PPSDecompRenderingService.asmx");

	public static Guid GetSiteCollectionID()
	{
		Guid result = Guid.Empty;
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			result = SPContext.Current.Site.ID;
		}
		else if (OperationContext.Current != null)
		{
			try
			{
				result = new Guid(OperationContext.Current.IncomingMessageHeaders.GetHeader<string>("WebSiteId", "PPSMA"));
			}
			catch
			{
			}
		}
		return result;
	}

	public static SPUrlZone GetWebApplicationZone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		SPUrlZone result = (SPUrlZone)0;
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			result = SPContext.Current.Site.Zone;
		}
		else if (OperationContext.Current != null)
		{
			try
			{
				string header = OperationContext.Current.IncomingMessageHeaders.GetHeader<string>("WebAppZone", "PPSMA");
				result = (SPUrlZone)Enum.Parse(typeof(SPUrlZone), header);
			}
			catch (Exception)
			{
				result = (SPUrlZone)0;
			}
		}
		return result;
	}

	public static string ImagesItem(string item)
	{
		return Images + SPHttpUtility.UrlPathEncode(item, false, true);
	}

	public static string WebSiteResourcesItem(string item)
	{
		return Resources + SPHttpUtility.UrlPathEncode(item, false, true);
	}

	public static string WebSiteImagesItem(string item)
	{
		string text = WebSite.TrimEnd('/', ' ');
		return text + ImagesItem(item);
	}

	public static Uri WebSiteResourcesItemUri(string item)
	{
		return new Uri(WebSiteResourcesItem(item), UriKind.RelativeOrAbsolute);
	}

	public static string WebService(string service)
	{
		string text = WebSite.TrimEnd('/', ' ');
		return text + "/_vti_bin/PPS/" + SPHttpUtility.UrlPathEncode(service, false, true);
	}

	public static string WebServiceAbsolute(string service)
	{
		string text = WebSiteAbsolute.TrimEnd('/', ' ');
		return text + "/_vti_bin/PPS/" + SPHttpUtility.UrlPathEncode(service, false, true);
	}

	public static string DspStsWebServiceApi(string api)
	{
		return DspStsWebService + "/" + SPHttpUtility.UrlPathEncode(api, false, true);
	}

	public static string ListsWebServiceApi(string api)
	{
		return ListsWebService + "/" + SPHttpUtility.UrlPathEncode(api, false, true);
	}

	public static string RenderingWebServiceApi(string api)
	{
		return RenderingWebService + "/" + SPHttpUtility.UrlPathEncode(api, false, true);
	}

	public static string DecompTreeWebServiceApi(string api)
	{
		return DecompTreeWebService + "/" + SPHttpUtility.UrlPathEncode(api, false, true);
	}

	public static bool TryValidateEncode(string url, out string encodedUrl)
	{
		return TryValidateEncode(url, UriKind.RelativeOrAbsolute, out encodedUrl);
	}

	public static bool TryValidateEncode(string url, UriKind uriKind, out string encodedUrl)
	{
		if (string.IsNullOrEmpty(url))
		{
			encodedUrl = string.Empty;
			return false;
		}
		string text = SPHttpUtility.UrlPathDecode(url, false);
		Uri result;
		bool flag = Uri.TryCreate(text, uriKind, out result);
		if (flag && result.IsAbsoluteUri)
		{
			flag = result.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) || result.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
		}
		encodedUrl = (flag ? SPHttpUtility.UrlPathEncode(text, false, true) : string.Empty);
		return flag;
	}
}
