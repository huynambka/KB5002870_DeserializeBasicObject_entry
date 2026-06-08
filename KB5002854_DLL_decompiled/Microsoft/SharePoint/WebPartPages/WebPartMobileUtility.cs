using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class WebPartMobileUtility
{
	private static string DefaultTargetWebPartPage = "default.aspx";

	internal static string WebPartDetailViewPage = "mblwpdetail.aspx";

	internal static string WebPartPageUrlKey = "Url";

	internal static string WebPartIdKey = "WebPartId";

	internal static string PageViewUrlKey = "PageView";

	internal static string MobileIsClosedProperty = "MobileIsClosed";

	internal static string MobileZoneIndexProperty = "MobileZoneIndex";

	internal static string ZoneIdProperty = "ZoneID";

	internal static string WebPartMobileExpandCollapseDisabled = "webPartMobileExpandCollapseDisabled";

	internal static string WebPartMobileContentPanelId = "__WebPartMobileContentPanel";

	internal static string ExpandCollapseFunctionName = "ExpandCollapse";

	internal static string SummaryViewIdPostFix = "__Summary";

	internal static string DetailViewIdPostFix = "__Detail";

	internal static string WebPartSummaryViewPage
	{
		get
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				return "mblwp.aspx";
			}
			return "mblwpa.aspx";
		}
	}

	public static string GetTargetWebPartPageUrl()
	{
		string text = GetUrlQueryString();
		if (!string.IsNullOrEmpty(text))
		{
			return SPHttpUtility.UrlPathEncodeEx(text, allowHashParameter: true, encodeUnicodeCharacters: true);
		}
		SPWeb contextWeb = GetContextWeb();
		if (contextWeb != null)
		{
			text = GetDefaultWebPartPageUrl(contextWeb);
		}
		return text;
	}

	public static string GetTargetWebPartPageUrlForEditMobilePage()
	{
		string text = GetUrlQueryString();
		if (!string.IsNullOrEmpty(text))
		{
			text = SPHttpUtility.UrlPathDecode(text, allowHashParameter: true);
			return SPMobileUtility.EncodePathAndQueryStrings(text);
		}
		SPWeb contextWeb = GetContextWeb();
		if (contextWeb != null)
		{
			text = GetDefaultWebPartPageUrl(contextWeb);
		}
		return text;
	}

	private static string GetDefaultWebPartPageUrl(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string text = web.Url + '/';
		string welcomePageUrl = SPMobileUtility.GetWelcomePageUrl(web);
		text = (string.IsNullOrEmpty(welcomePageUrl) ? (text + DefaultTargetWebPartPage) : (text + welcomePageUrl));
		return SPHttpUtility.UrlPathEncodeEx(text, allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	private static string GetUrlQueryString()
	{
		string webPartPageUrlKey = WebPartPageUrlKey;
		string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, webPartPageUrlKey);
		if (!string.IsNullOrEmpty(urlKeyValue))
		{
			return urlKeyValue;
		}
		return string.Empty;
	}

	public static string GetSummaryViewPageUrl(SPWeb web)
	{
		string applicationPath = SPMobileUtility.GetApplicationPath(web);
		if (string.IsNullOrEmpty(applicationPath))
		{
			return string.Empty;
		}
		string url = SPHttpUtility.UrlPathEncodeEx(applicationPath + WebPartSummaryViewPage, allowHashParameter: true, encodeUnicodeCharacters: true);
		return AppendWebPartPageUrl(url);
	}

	public static string GetDetailViewPageUrl(SPWeb web, string webPartId)
	{
		string applicationPath = SPMobileUtility.GetApplicationPath(web);
		if (!string.IsNullOrEmpty(applicationPath) && !string.IsNullOrEmpty(webPartId))
		{
			applicationPath += WebPartDetailViewPage;
			applicationPath = SPHttpUtility.UrlPathEncodeEx(applicationPath, allowHashParameter: true, encodeUnicodeCharacters: true);
			string url = applicationPath + "?" + WebPartIdKey + "=" + SPHttpUtility.UrlKeyValueEncode(webPartId);
			return AppendWebPartPageUrl(url);
		}
		return string.Empty;
	}

	public static string GetExpandCollapseFunctionUrl(string controlId)
	{
		if (string.IsNullOrEmpty(controlId))
		{
			throw new ArgumentException("controlId");
		}
		string text = "javascript:";
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(controlId);
		string text3 = text + ExpandCollapseFunctionName + "(" + text2 + SummaryViewIdPostFix + ")";
		string text4 = text + ExpandCollapseFunctionName + "(" + text2 + DetailViewIdPostFix + ")";
		return text3 + ";" + text4;
	}

	public static SPWeb GetContextWeb()
	{
		SPContext sPContext = null;
		try
		{
			sPContext = SPContext.GetContext(HttpContext.Current);
		}
		catch (ArgumentNullException)
		{
		}
		return sPContext?.Web;
	}

	public static string AppendWebPartPageUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentException("url");
		}
		string webPartPageUrlKey = WebPartPageUrlKey;
		string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, webPartPageUrlKey);
		if (string.IsNullOrEmpty(urlKeyValue))
		{
			return url;
		}
		string urlAppendSymbol = SPMobileUtility.GetUrlAppendSymbol(url);
		return url + urlAppendSymbol + webPartPageUrlKey + "=" + SPHttpUtility.HtmlUrlAttributeEncode(urlKeyValue);
	}

	internal static string AppendPageViewQueryString(string url, PageView pageView)
	{
		string keyValue = SPUtility.ToString(pageView);
		return SPMobileUtility.AppendQueryString(url, PageViewUrlKey, keyValue);
	}

	public static IList<System.Web.UI.WebControls.WebParts.WebPart> GetWebPartsInMobilePage(SPWebPartManager manager, bool includeClosed)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		List<System.Web.UI.WebControls.WebParts.WebPart> list = new List<System.Web.UI.WebControls.WebParts.WebPart>();
		manager.InitWebPartsInMobilePage();
		if (manager.WebPartsInMobilePage != null)
		{
			list.AddRange(manager.WebPartsInMobilePage);
			if (includeClosed && manager.ClosedWebPartsInMobilePage != null)
			{
				list.AddRange(manager.ClosedWebPartsInMobilePage);
			}
		}
		return list;
	}

	public static SPAttachedProperty GetMobileIsClosed(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (manager.AttachedProperties == null)
		{
			return null;
		}
		return manager.AttachedProperties.Get(webPart, MobileIsClosedProperty);
	}

	public static SPAttachedProperty GetMobileZoneIndex(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (manager.AttachedProperties == null)
		{
			return null;
		}
		return manager.AttachedProperties.Get(webPart, MobileZoneIndexProperty);
	}

	internal static bool IsMobileEnabledXsltLvwp(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (!(webPart is XsltListViewWebPart xsltListViewWebPart))
		{
			return false;
		}
		xsltListViewWebPart.EnsureView();
		if (xsltListViewWebPart.view == null)
		{
			return false;
		}
		return xsltListViewWebPart.view.MobileView;
	}

	internal static bool IsMobileEnabledLvwp(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (!(webPart is ListViewWebPart listViewWebPart))
		{
			return false;
		}
		if (listViewWebPart.View == null)
		{
			return false;
		}
		return listViewWebPart.View.MobileView;
	}

	internal static System.Web.UI.WebControls.WebParts.WebPart GetFirstPCWebpart(SPWebPartManager manager)
	{
		if (manager.SupersetWebParts != null)
		{
			IEnumerator enumerator = manager.SupersetWebParts.GetEnumerator();
			if (enumerator != null && enumerator.MoveNext())
			{
				return (System.Web.UI.WebControls.WebParts.WebPart)enumerator.Current;
			}
		}
		return null;
	}
}
