using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HtcMenuUtility
{
	public static string WzScriptRegistration(HttpContext context)
	{
		return "<script type=\"text/javascript\">\n// <![CDATA[ \n" + WzScriptRegistration(null, context) + "\n// ]]>\n</script>";
	}

	public static string WzScriptRegistration(Control control, HttpContext context)
	{
		if (context == null)
		{
			context = HttpContext.Current;
		}
		Page page = null;
		if (context != null)
		{
			page = context.Handler as Page;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		bool flag = !SPUtility.IsCompatibilityLevel15Up;
		if (contextWeb != null)
		{
			bool flag2 = false;
			bool flag3 = false;
			if (context != null)
			{
				if (ScriptLink.IsCoreRegistered())
				{
					flag2 = true;
				}
				if (ScriptLink.IsCoreRegisteredDeferred(isDeferred: true))
				{
					flag3 = true;
				}
			}
			string result = "var L_Menu_BaseUrl=\"" + ((contextWeb.ServerRelativeUrl == "/") ? "" : SPHttpUtility.UrlPathEncodeEx(contextWeb.ServerRelativeUrl, allowHashParameter: true, encodeUnicodeCharacters: true)) + "\";\nvar L_Menu_LCID=\"" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(NumberFormatInfo.InvariantInfo) + "\";\nvar L_Menu_SiteTheme=\"null\";\n";
			if (!flag2 && !flag3)
			{
				if (page != null && !ScriptLink.IsMinimalMode)
				{
					ScriptLink.Register(control, page, "init.js", flag);
					if (flag)
					{
						ScriptLink.Register(control, page, "msstring.js", localizable: true);
					}
					ScriptLink.Register(control, page, "Menu.js", flag);
				}
				if (flag)
				{
					CssRegistration.Register(control, "Menu.css");
				}
				return result;
			}
			return result;
		}
		if (page != null)
		{
			ScriptLink.Register(control, page, "owsbrows.js", flag);
			ScriptLink.Register(control, page, "Menu.js", flag);
		}
		if (flag)
		{
			CssRegistration.Register(control, "Menu.css");
		}
		return string.Empty;
	}

	public static string WzScriptRegistration(Control control)
	{
		return WzScriptRegistration(control, null);
	}

	public static string WzScriptRegistration()
	{
		return WzScriptRegistration((HttpContext)null);
	}

	public static string WzGetMenuCssPath()
	{
		return SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl("styles/Menu.css", !SPUtility.IsCompatibilityLevel15Up), allowHashParameter: true);
	}

	public static string WzGetMenuHtcPath()
	{
		return SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl("Menu.htc", localizable: false), allowHashParameter: true);
	}

	public static string WzGetMenuJsPath()
	{
		return SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl("Menu.js", localizable: false), allowHashParameter: true);
	}
}
