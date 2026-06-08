using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class CategoryUtil
{
	private static Type m_Type = typeof(CategoryUtil);

	public static void WriteLastVisitedCookies(string strUrl, string strID, Page page)
	{
		if (SearchCommon.IsBrowserIE(page.Request.Browser))
		{
			string text = "\r\n                    \r\n                    window.attachEvent('onbeforeunload', setStateCookies);\r\n                    var\tcookieLastSitePageKey = 'SPSLastVisitedSitePage'; \r\n                    var\tcookieLastSitePageVal = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(strUrl) + "'; \r\n                    var\tcookieLastCatIDKey = 'SPSLastVisitedCatID'; \r\n                    var\tcookieLastCatIDVal = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(strID) + "'; \r\n                    function setStateCookies(){\r\n                        document.cookie\t= cookieLastSitePageKey+'='+cookieLastSitePageVal+'; path=/';\r\n                        document.cookie\t= cookieLastCatIDKey+'='+cookieLastCatIDVal+'; path=/';\r\n                    }\r\n                    ";
			SPPageContentManager.RegisterClientScriptBlock(page, m_Type, "spslastvisitedsitepgesetcookiescript", text);
			return;
		}
		HttpCookie httpCookie = new HttpCookie("SPSLastVisitedSitePage");
		if (page.Request.IsSecureConnection)
		{
			httpCookie.Secure = true;
		}
		httpCookie.Value = strUrl;
		httpCookie.Expires = DateTime.Now.AddDays(1.0);
		httpCookie.Path = "/";
		page.Response.Cookies.Add(httpCookie);
		httpCookie = new HttpCookie("SPSLastVisitedCatID");
		httpCookie.Value = strID;
		httpCookie.Expires = DateTime.Now.AddDays(1.0);
		httpCookie.Path = "/";
		page.Response.Cookies.Add(httpCookie);
	}

	public static void ReadLastVisitedCookies(ref string strUrl, ref string strID, Page page)
	{
		HttpCookie HCCookieUrl = null;
		HttpCookie HCCookieID = null;
		ReadLastVisitedCookies(ref strUrl, ref strID, ref HCCookieUrl, ref HCCookieID, page);
	}

	public static void ReadLastVisitedCookies(ref string strUrl, ref string strID, ref HttpCookie HCCookieUrl, ref HttpCookie HCCookieID, Page page)
	{
		HCCookieUrl = page.Request.Cookies.Get("SPSLastVisitedSitePage");
		if (HCCookieUrl != null)
		{
			string value = HCCookieUrl.Value;
			if (value != null && value.Length > 0)
			{
				value = HttpUtility.UrlDecode(value);
				if (SPUrlUtility.IsProtocolAllowed(value))
				{
					strUrl = value;
				}
			}
		}
		HCCookieID = page.Request.Cookies.Get("SPSLastVisitedCatID");
		if (HCCookieID != null)
		{
			strID = HCCookieID.Value;
		}
	}

	public static string MakeUrlSiteRelative(string strUrl)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		string serverRelativeUrl = contextWeb.ServerRelativeUrl;
		if (serverRelativeUrl != "/")
		{
			strUrl = serverRelativeUrl + strUrl;
		}
		return strUrl;
	}

	public static void RenderLargeCatIcon(string strLargeIconUrl, HtmlTextWriter HtwWriter, string strCSSClass, uint nWidth, uint nHeight, string strId)
	{
		if (strLargeIconUrl == null || strLargeIconUrl.Length <= 0)
		{
			return;
		}
		HtwWriter.Write("<img");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", strLargeIconUrl, HtwWriter);
		if (strCSSClass != null && strCSSClass.Length > 0)
		{
			HttpEncodingUtility.HtmlAttributeEncode("class", strCSSClass, HtwWriter);
		}
		else
		{
			HttpEncodingUtility.HtmlAttributeEncode("class", "LargeIcon", HtwWriter);
		}
		if (strId != null && strId.Length > 0)
		{
			string attributeToEncode = "imgResizeMaxHW('" + SPHttpUtility.EcmaScriptStringLiteralEncode(strId) + "', " + nWidth.ToString(NumberFormatInfo.CurrentInfo) + ", " + nHeight.ToString(NumberFormatInfo.CurrentInfo) + ");";
			HttpEncodingUtility.HtmlAttributeEncode("id", strId, HtwWriter);
			HttpEncodingUtility.HtmlAttributeEncode("onload", attributeToEncode, HtwWriter);
		}
		else
		{
			if (nWidth != 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("width", nWidth.ToString(NumberFormatInfo.CurrentInfo), HtwWriter);
			}
			if (nHeight != 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("height", nHeight.ToString(NumberFormatInfo.CurrentInfo), HtwWriter);
			}
		}
		HtwWriter.Write("/>");
	}
}
