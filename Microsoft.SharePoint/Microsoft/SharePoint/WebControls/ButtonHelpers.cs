using System;
using System.Reflection;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F63 RID: 3939
	internal static class ButtonHelpers
	{
		// Token: 0x0600A01D RID: 40989 RVA: 0x004114A8 File Offset: 0x0040F6A8
		public static string GetCancelButtonOnClick(Page page, HttpContext pageContext)
		{
			string text = null;
			if (!SPRequestParameterUtility.QueryStringEquals(page.Request, "CloseOnCancel", "1", StringComparison.OrdinalIgnoreCase))
			{
				Type type = page.GetType();
				PropertyInfo propertyInfo = type.GetProperty("PageToRedirectOnCancel");
				string text2 = null;
				if (propertyInfo != null)
				{
					text2 = (string)propertyInfo.GetValue(page, null);
				}
				bool flag = SPUtility.DetermineRedirectUrl(text2, SPRedirectFlags.UseSource, pageContext, null, out text2);
				SPContext spcontext = SPContext.Current;
				if ((!flag || string.IsNullOrEmpty(text2)) && spcontext != null)
				{
					SiteMapNode siteMapNode = spcontext.SiteMapNode;
					if (siteMapNode != null && siteMapNode.ParentNode != null)
					{
						text2 = siteMapNode.ParentNode.Url;
						flag = true;
					}
				}
				if (!flag)
				{
					text2 = SPControl.GetContextWeb(HttpContext.Current).Url;
				}
				if (spcontext != null && spcontext.IsPopUI)
				{
					propertyInfo = type.GetProperty("PageToRedirectOnCancelPopup");
					if (null != propertyInfo)
					{
						text2 = (string)propertyInfo.GetValue(page, null);
					}
					else
					{
						text2 = null;
					}
					if (string.IsNullOrEmpty(text2))
					{
						text = "try { \r\n                                        window.frameElement.cancelPopUp(); \r\n                                    }\r\n                                    catch(e) {\r\n                                        if (Boolean(top) && Boolean(top.postMessage)) \r\n                                            top.postMessage('CloseDialog', '*');\r\n                                    } \r\n                                    return false;";
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "');";
				}
			}
			else
			{
				text = "window.close()";
			}
			return text;
		}
	}
}
