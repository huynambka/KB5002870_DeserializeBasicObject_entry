using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C4 RID: 8900
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPHelpPageComponent : WebControl
	{
		// Token: 0x06015D8A RID: 89482 RVA: 0x0085EF6E File Offset: 0x0085D16E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(SPHelpPageComponent)] = this;
		}

		// Token: 0x06015D8B RID: 89483 RVA: 0x0085EF94 File Offset: 0x0085D194
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Visible)
			{
				return;
			}
			ScriptLink.RegisterScriptAfterUI(this, this.Page, "CUI.js", false, true);
			string text = "\r\n<script type=\"text/javascript\">\r\n//<![CDATA[\r\n    function _registerHelpComponent()\r\n    {{\r\n        SP.Ribbon.HelpPageComponent.registerWithPageManager();\r\n    }}\r\n    ExecuteOrDelayUntilScriptLoaded(_registerHelpComponent, \"sp.ribbon.js\");    \r\n//]]>\r\n</script>";
			ScriptManager.RegisterStartupScript(this, typeof(SPHelpPageComponent), "Initialize", text, false);
		}
	}
}
