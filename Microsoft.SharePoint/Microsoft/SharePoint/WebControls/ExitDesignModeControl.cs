using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E7 RID: 9191
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ExitDesignModeControl : WebControl
	{
		// Token: 0x06016938 RID: 92472 RVA: 0x008A1B30 File Offset: 0x0089FD30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("<table cellpadding=\"0\" cellspacing=\"0\"><tr><td>");
			writer.Write("<a class=\"ms-consoletoolbar\" ");
			writer.Write("id=\"" + this.ID + "\" ");
			writer.Write("href=\"#\" onclick=\"javascript:MSOLayout_ChangeLayoutMode(null, true);return false;\"");
			writer.Write(">" + SPHttpUtility.HtmlEncode(SPResource.GetString("ExitDesignMode", new object[0])) + "</a>");
			writer.Write("</td><td>");
			writer.Write("<a id=\"" + this.ID + "_imagelink\" class=\"ms-consoletoolbar\" ");
			writer.Write("href=\"#\" onclick=\"javascript:MSOLayout_ChangeLayoutMode(null, true);return false;\"");
			writer.Write("title=\"" + SPHttpUtility.HtmlEncode(SPResource.GetString("ExitDesignMode", new object[0])) + "\">");
			writer.Write(string.Concat(new string[]
			{
				"<img src=\"/",
				SPUtility.ContextLayoutsFolder,
				"/images/exitedit.gif\" id=\"",
				this.ID,
				"_image\" alt=\"",
				SPHttpUtility.HtmlEncode(SPResource.GetString("ExitDesignMode", new object[0])),
				"\" border=\"0\" width=\"16\" height=\"16\"></img></a>"
			}));
			writer.Write("</td></tr></table>");
		}

		// Token: 0x0400E6CC RID: 59084
		private const string ExitDesignModeArguement = "ExitDesignMode";
	}
}
