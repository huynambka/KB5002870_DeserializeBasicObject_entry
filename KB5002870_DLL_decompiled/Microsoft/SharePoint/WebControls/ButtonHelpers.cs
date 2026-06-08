using System;
using System.Reflection;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal static class ButtonHelpers
{
	public static string GetCancelButtonOnClick(Page page, HttpContext pageContext)
	{
		string result = null;
		if (!SPRequestParameterUtility.QueryStringEquals(page.Request, "CloseOnCancel", "1", StringComparison.OrdinalIgnoreCase))
		{
			Type type = page.GetType();
			PropertyInfo property = type.GetProperty("PageToRedirectOnCancel");
			string urlRedirect = null;
			bool flag = false;
			if (property != null)
			{
				urlRedirect = (string)property.GetValue(page, null);
			}
			flag = SPUtility.DetermineRedirectUrl(urlRedirect, SPRedirectFlags.UseSource, pageContext, null, out urlRedirect);
			SPContext current = SPContext.Current;
			if ((!flag || string.IsNullOrEmpty(urlRedirect)) && current != null)
			{
				SiteMapNode siteMapNode = current.SiteMapNode;
				if (siteMapNode != null && siteMapNode.ParentNode != null)
				{
					urlRedirect = siteMapNode.ParentNode.Url;
					flag = true;
				}
			}
			if (!flag)
			{
				urlRedirect = SPControl.GetContextWeb(HttpContext.Current).Url;
			}
			if (current != null && current.IsPopUI)
			{
				property = type.GetProperty("PageToRedirectOnCancelPopup");
				urlRedirect = ((!(null != property)) ? null : ((string)property.GetValue(page, null)));
				if (string.IsNullOrEmpty(urlRedirect))
				{
					result = "try { \r\n                                        window.frameElement.cancelPopUp(); \r\n                                    }\r\n                                    catch(e) {\r\n                                        if (Boolean(top) && Boolean(top.postMessage)) \r\n                                            top.postMessage('CloseDialog', '*');\r\n                                    } \r\n                                    return false;";
				}
			}
			if (!string.IsNullOrEmpty(urlRedirect))
			{
				result = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(urlRedirect) + "');";
			}
		}
		else
		{
			result = "window.close()";
		}
		return result;
	}
}
