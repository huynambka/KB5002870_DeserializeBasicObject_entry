using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002320 RID: 8992
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPToolBarButton : SPLinkButton
	{
		// Token: 0x06016112 RID: 90386 RVA: 0x0086F57A File Offset: 0x0086D77A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.CssClass = "ms-toolbar";
		}

		// Token: 0x06016113 RID: 90387 RVA: 0x0086F58E File Offset: 0x0086D78E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (!base.ShouldRender)
			{
				return;
			}
			output.Write("<table cellpadding='1' cellspacing='0' border='0'><tr><td nowrap='nowrap'>");
			base.Render(output);
			output.Write("</td></tr></table>");
		}
	}
}
