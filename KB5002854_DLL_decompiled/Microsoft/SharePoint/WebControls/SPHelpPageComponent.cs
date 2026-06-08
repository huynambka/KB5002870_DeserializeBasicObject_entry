using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHelpPageComponent : WebControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Items[typeof(SPHelpPageComponent)] = this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Visible)
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "CUI.js", localizable: false, defer: true);
			string script = "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n    function _registerHelpComponent()\r\n    {{\r\n        SP.Ribbon.HelpPageComponent.registerWithPageManager();\r\n    }}\r\n    ExecuteOrDelayUntilScriptLoaded(_registerHelpComponent, \"sp.ribbon.js\");    \r\n//]]>\r\n</script>";
			ScriptManager.RegisterStartupScript(this, typeof(SPHelpPageComponent), "Initialize", script, addScriptTags: false);
		}
	}
}
