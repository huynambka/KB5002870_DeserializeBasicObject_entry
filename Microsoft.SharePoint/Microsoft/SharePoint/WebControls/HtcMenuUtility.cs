using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002CA4 RID: 11428
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class HtcMenuUtility
	{
		// Token: 0x0601BBE3 RID: 113635 RVA: 0x0096E8C5 File Offset: 0x0096CAC5
		public static string WzScriptRegistration(HttpContext context)
		{
			return "<script type=\"text/javascript\">\n// <![CDATA[ \n" + HtcMenuUtility.WzScriptRegistration(null, context) + "\n// ]]>\n</script>";
		}

		// Token: 0x0601BBE4 RID: 113636 RVA: 0x0096E8E0 File Offset: 0x0096CAE0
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
			if (contextWeb == null)
			{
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
			bool flag2 = false;
			bool flag3 = false;
			if (context != null)
			{
				if (ScriptLink.IsCoreRegistered())
				{
					flag2 = true;
				}
				if (ScriptLink.IsCoreRegisteredDeferred(true))
				{
					flag3 = true;
				}
			}
			string text = string.Concat(new string[]
			{
				"var L_Menu_BaseUrl=\"",
				(contextWeb.ServerRelativeUrl == "/") ? "" : SPHttpUtility.UrlPathEncodeEx(contextWeb.ServerRelativeUrl, true, true),
				"\";\nvar L_Menu_LCID=\"",
				Thread.CurrentThread.CurrentUICulture.LCID.ToString(NumberFormatInfo.InvariantInfo),
				"\";\nvar L_Menu_SiteTheme=\"null\";\n"
			});
			if (!flag2 && !flag3)
			{
				if (page != null && !ScriptLink.IsMinimalMode)
				{
					ScriptLink.Register(control, page, "init.js", flag);
					if (flag)
					{
						ScriptLink.Register(control, page, "msstring.js", true);
					}
					ScriptLink.Register(control, page, "Menu.js", flag);
				}
				if (flag)
				{
					CssRegistration.Register(control, "Menu.css");
				}
				return text;
			}
			return text;
		}

		// Token: 0x0601BBE5 RID: 113637 RVA: 0x0096EA30 File Offset: 0x0096CC30
		public static string WzScriptRegistration(Control control)
		{
			return HtcMenuUtility.WzScriptRegistration(control, null);
		}

		// Token: 0x0601BBE6 RID: 113638 RVA: 0x0096EA39 File Offset: 0x0096CC39
		public static string WzScriptRegistration()
		{
			return HtcMenuUtility.WzScriptRegistration(null);
		}

		// Token: 0x0601BBE7 RID: 113639 RVA: 0x0096EA41 File Offset: 0x0096CC41
		public static string WzGetMenuCssPath()
		{
			return SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl("styles/Menu.css", !SPUtility.IsCompatibilityLevel15Up), true);
		}

		// Token: 0x0601BBE8 RID: 113640 RVA: 0x0096EA5B File Offset: 0x0096CC5B
		public static string WzGetMenuHtcPath()
		{
			return SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl("Menu.htc", false), true);
		}

		// Token: 0x0601BBE9 RID: 113641 RVA: 0x0096EA6E File Offset: 0x0096CC6E
		public static string WzGetMenuJsPath()
		{
			return SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl("Menu.js", false), true);
		}
	}
}
