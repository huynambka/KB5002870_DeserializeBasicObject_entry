using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FB9 RID: 12217
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class WebPartMobileUtility
	{
		// Token: 0x17009831 RID: 38961
		// (get) Token: 0x0601D938 RID: 121144 RVA: 0x00A309A3 File Offset: 0x00A2EBA3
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

		// Token: 0x0601D939 RID: 121145 RVA: 0x00A309BC File Offset: 0x00A2EBBC
		public static string GetTargetWebPartPageUrl()
		{
			string text = WebPartMobileUtility.GetUrlQueryString();
			if (!string.IsNullOrEmpty(text))
			{
				return SPHttpUtility.UrlPathEncodeEx(text, true, true);
			}
			SPWeb contextWeb = WebPartMobileUtility.GetContextWeb();
			if (contextWeb != null)
			{
				text = WebPartMobileUtility.GetDefaultWebPartPageUrl(contextWeb);
			}
			return text;
		}

		// Token: 0x0601D93A RID: 121146 RVA: 0x00A309F4 File Offset: 0x00A2EBF4
		public static string GetTargetWebPartPageUrlForEditMobilePage()
		{
			string text = WebPartMobileUtility.GetUrlQueryString();
			if (!string.IsNullOrEmpty(text))
			{
				text = SPHttpUtility.UrlPathDecode(text, true);
				return SPMobileUtility.EncodePathAndQueryStrings(text);
			}
			SPWeb contextWeb = WebPartMobileUtility.GetContextWeb();
			if (contextWeb != null)
			{
				text = WebPartMobileUtility.GetDefaultWebPartPageUrl(contextWeb);
			}
			return text;
		}

		// Token: 0x0601D93B RID: 121147 RVA: 0x00A30A30 File Offset: 0x00A2EC30
		private static string GetDefaultWebPartPageUrl(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			string text = web.Url + '/';
			string welcomePageUrl = SPMobileUtility.GetWelcomePageUrl(web);
			if (!string.IsNullOrEmpty(welcomePageUrl))
			{
				text += welcomePageUrl;
			}
			else
			{
				text += WebPartMobileUtility.DefaultTargetWebPartPage;
			}
			return SPHttpUtility.UrlPathEncodeEx(text, true, true);
		}

		// Token: 0x0601D93C RID: 121148 RVA: 0x00A30A8C File Offset: 0x00A2EC8C
		private static string GetUrlQueryString()
		{
			string webPartPageUrlKey = WebPartMobileUtility.WebPartPageUrlKey;
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, webPartPageUrlKey);
			if (!string.IsNullOrEmpty(urlKeyValue))
			{
				return urlKeyValue;
			}
			return string.Empty;
		}

		// Token: 0x0601D93D RID: 121149 RVA: 0x00A30ABC File Offset: 0x00A2ECBC
		public static string GetSummaryViewPageUrl(SPWeb web)
		{
			string applicationPath = SPMobileUtility.GetApplicationPath(web);
			if (string.IsNullOrEmpty(applicationPath))
			{
				return string.Empty;
			}
			string text = SPHttpUtility.UrlPathEncodeEx(applicationPath + WebPartMobileUtility.WebPartSummaryViewPage, true, true);
			return WebPartMobileUtility.AppendWebPartPageUrl(text);
		}

		// Token: 0x0601D93E RID: 121150 RVA: 0x00A30AF8 File Offset: 0x00A2ECF8
		public static string GetDetailViewPageUrl(SPWeb web, string webPartId)
		{
			string text = SPMobileUtility.GetApplicationPath(web);
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(webPartId))
			{
				text += WebPartMobileUtility.WebPartDetailViewPage;
				text = SPHttpUtility.UrlPathEncodeEx(text, true, true);
				string text2 = string.Concat(new string[]
				{
					text,
					"?",
					WebPartMobileUtility.WebPartIdKey,
					"=",
					SPHttpUtility.UrlKeyValueEncode(webPartId)
				});
				return WebPartMobileUtility.AppendWebPartPageUrl(text2);
			}
			return string.Empty;
		}

		// Token: 0x0601D93F RID: 121151 RVA: 0x00A30B70 File Offset: 0x00A2ED70
		public static string GetExpandCollapseFunctionUrl(string controlId)
		{
			if (string.IsNullOrEmpty(controlId))
			{
				throw new ArgumentException("controlId");
			}
			string text = "javascript:";
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(controlId);
			string text3 = string.Concat(new string[]
			{
				text,
				WebPartMobileUtility.ExpandCollapseFunctionName,
				"(",
				text2,
				WebPartMobileUtility.SummaryViewIdPostFix,
				")"
			});
			string text4 = string.Concat(new string[]
			{
				text,
				WebPartMobileUtility.ExpandCollapseFunctionName,
				"(",
				text2,
				WebPartMobileUtility.DetailViewIdPostFix,
				")"
			});
			return text3 + ";" + text4;
		}

		// Token: 0x0601D940 RID: 121152 RVA: 0x00A30C28 File Offset: 0x00A2EE28
		public static SPWeb GetContextWeb()
		{
			SPContext spcontext = null;
			try
			{
				spcontext = SPContext.GetContext(HttpContext.Current);
			}
			catch (ArgumentNullException)
			{
			}
			if (spcontext == null)
			{
				return null;
			}
			return spcontext.Web;
		}

		// Token: 0x0601D941 RID: 121153 RVA: 0x00A30C64 File Offset: 0x00A2EE64
		public static string AppendWebPartPageUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentException("url");
			}
			string webPartPageUrlKey = WebPartMobileUtility.WebPartPageUrlKey;
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, webPartPageUrlKey);
			if (string.IsNullOrEmpty(urlKeyValue))
			{
				return url;
			}
			string urlAppendSymbol = SPMobileUtility.GetUrlAppendSymbol(url);
			return string.Concat(new string[]
			{
				url,
				urlAppendSymbol,
				webPartPageUrlKey,
				"=",
				SPHttpUtility.HtmlUrlAttributeEncode(urlKeyValue)
			});
		}

		// Token: 0x0601D942 RID: 121154 RVA: 0x00A30CD4 File Offset: 0x00A2EED4
		internal static string AppendPageViewQueryString(string url, PageView pageView)
		{
			string text = SPUtility.ToString(pageView);
			return SPMobileUtility.AppendQueryString(url, WebPartMobileUtility.PageViewUrlKey, text);
		}

		// Token: 0x0601D943 RID: 121155 RVA: 0x00A30CF4 File Offset: 0x00A2EEF4
		public static IList<WebPart> GetWebPartsInMobilePage(SPWebPartManager manager, bool includeClosed)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			List<WebPart> list = new List<WebPart>();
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

		// Token: 0x0601D944 RID: 121156 RVA: 0x00A30D47 File Offset: 0x00A2EF47
		public static SPAttachedProperty GetMobileIsClosed(SPWebPartManager manager, WebPart webPart)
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
			return manager.AttachedProperties.Get(webPart, WebPartMobileUtility.MobileIsClosedProperty);
		}

		// Token: 0x0601D945 RID: 121157 RVA: 0x00A30D80 File Offset: 0x00A2EF80
		public static SPAttachedProperty GetMobileZoneIndex(SPWebPartManager manager, WebPart webPart)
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
			return manager.AttachedProperties.Get(webPart, WebPartMobileUtility.MobileZoneIndexProperty);
		}

		// Token: 0x0601D946 RID: 121158 RVA: 0x00A30DBC File Offset: 0x00A2EFBC
		internal static bool IsMobileEnabledXsltLvwp(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
			if (xsltListViewWebPart == null)
			{
				return false;
			}
			xsltListViewWebPart.EnsureView();
			return xsltListViewWebPart.view != null && xsltListViewWebPart.view.MobileView;
		}

		// Token: 0x0601D947 RID: 121159 RVA: 0x00A30E00 File Offset: 0x00A2F000
		internal static bool IsMobileEnabledLvwp(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
			return listViewWebPart != null && listViewWebPart.View != null && listViewWebPart.View.MobileView;
		}

		// Token: 0x0601D948 RID: 121160 RVA: 0x00A30E3C File Offset: 0x00A2F03C
		internal static WebPart GetFirstPCWebpart(SPWebPartManager manager)
		{
			if (manager.SupersetWebParts != null)
			{
				IEnumerator enumerator = manager.SupersetWebParts.GetEnumerator();
				if (enumerator != null && enumerator.MoveNext())
				{
					return (WebPart)enumerator.Current;
				}
			}
			return null;
		}

		// Token: 0x04018BDB RID: 101339
		private static string DefaultTargetWebPartPage = "default.aspx";

		// Token: 0x04018BDC RID: 101340
		internal static string WebPartDetailViewPage = "mblwpdetail.aspx";

		// Token: 0x04018BDD RID: 101341
		internal static string WebPartPageUrlKey = "Url";

		// Token: 0x04018BDE RID: 101342
		internal static string WebPartIdKey = "WebPartId";

		// Token: 0x04018BDF RID: 101343
		internal static string PageViewUrlKey = "PageView";

		// Token: 0x04018BE0 RID: 101344
		internal static string MobileIsClosedProperty = "MobileIsClosed";

		// Token: 0x04018BE1 RID: 101345
		internal static string MobileZoneIndexProperty = "MobileZoneIndex";

		// Token: 0x04018BE2 RID: 101346
		internal static string ZoneIdProperty = "ZoneID";

		// Token: 0x04018BE3 RID: 101347
		internal static string WebPartMobileExpandCollapseDisabled = "webPartMobileExpandCollapseDisabled";

		// Token: 0x04018BE4 RID: 101348
		internal static string WebPartMobileContentPanelId = "__WebPartMobileContentPanel";

		// Token: 0x04018BE5 RID: 101349
		internal static string ExpandCollapseFunctionName = "ExpandCollapse";

		// Token: 0x04018BE6 RID: 101350
		internal static string SummaryViewIdPostFix = "__Summary";

		// Token: 0x04018BE7 RID: 101351
		internal static string DetailViewIdPostFix = "__Detail";
	}
}
