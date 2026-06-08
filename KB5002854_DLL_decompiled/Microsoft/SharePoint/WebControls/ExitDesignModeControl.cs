using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ExitDesignModeControl : WebControl
{
	private const string ExitDesignModeArguement = "ExitDesignMode";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<table cellpadding=\"0\" cellspacing=\"0\"><tr><td>");
		writer.Write("<a class=\"ms-consoletoolbar\" ");
		writer.Write("id=\"" + ID + "\" ");
		writer.Write("href=\"#\" onclick=\"javascript:MSOLayout_ChangeLayoutMode(null, true);return false;\"");
		writer.Write(">" + SPHttpUtility.HtmlEncode(SPResource.GetString("ExitDesignMode")) + "</a>");
		writer.Write("</td><td>");
		writer.Write("<a id=\"" + ID + "_imagelink\" class=\"ms-consoletoolbar\" ");
		writer.Write("href=\"#\" onclick=\"javascript:MSOLayout_ChangeLayoutMode(null, true);return false;\"");
		writer.Write("title=\"" + SPHttpUtility.HtmlEncode(SPResource.GetString("ExitDesignMode")) + "\">");
		writer.Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/exitedit.gif\" id=\"" + ID + "_image\" alt=\"" + SPHttpUtility.HtmlEncode(SPResource.GetString("ExitDesignMode")) + "\" border=\"0\" width=\"16\" height=\"16\"></img></a>");
		writer.Write("</td></tr></table>");
	}
}
