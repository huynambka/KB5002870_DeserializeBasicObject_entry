using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002231 RID: 8753
	[ToolboxData("<{0}:WarnOnUnsupportedBrowsers runat=\"server\" />")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WarnOnUnsupportedBrowsers : SPControl
	{
		// Token: 0x060157A7 RID: 87975 RVA: 0x00840D58 File Offset: 0x0083EF58
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb != null && contextWeb.UIVersion >= 4)
			{
				HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
				if (browser != null && ((browser.Browser == "IE" && browser.MajorVersion < 7) || (browser.Browser == "Firefox" && browser.MajorVersion < 3)))
				{
					this.m_writeWarnScript = true;
				}
			}
		}

		// Token: 0x060157A8 RID: 87976 RVA: 0x00840DD4 File Offset: 0x0083EFD4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("WarnOnUnsupportedBrowsers Control Render"))
			{
				if (this.m_writeWarnScript)
				{
					string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("UnsupportedBrowserWarningMessage", new object[0]));
					writer.Write("<script type=\"text/javascript\">\r\n                            var dMessage = \"" + text + "\";\r\n                            var loadWarningDialog = function () {\r\n                                alert(dMessage);\r\n                            }\r\n                            window.setTimeout(loadWarningDialog, 0);\r\n                            </script>");
				}
			}
		}

		// Token: 0x0400DE67 RID: 56935
		private bool m_writeWarnScript;
	}
}
