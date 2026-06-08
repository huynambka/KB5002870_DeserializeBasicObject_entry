using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:WarnOnUnsupportedBrowsers runat=\"server\" />")]
public sealed class WarnOnUnsupportedBrowsers : SPControl
{
	private bool m_writeWarnScript;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb != null && contextWeb.UIVersion >= 4)
		{
			HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
			if (browser != null && ((browser.Browser == "IE" && browser.MajorVersion < 7) || (browser.Browser == "Firefox" && browser.MajorVersion < 3)))
			{
				m_writeWarnScript = true;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("WarnOnUnsupportedBrowsers Control Render"))
		{
			if (m_writeWarnScript)
			{
				string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("UnsupportedBrowserWarningMessage"));
				writer.Write("<script type=\"text/javascript\">\r\n                            var dMessage = \"" + text + "\";\r\n                            var loadWarningDialog = function () {\r\n                                alert(dMessage);\r\n                            }\r\n                            window.setTimeout(loadWarningDialog, 0);\r\n                            </script>");
			}
		}
	}
}
