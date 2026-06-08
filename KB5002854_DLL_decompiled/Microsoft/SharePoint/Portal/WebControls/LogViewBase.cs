using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class LogViewBase : WebControl
{
	protected void RenderHeader(HtmlTextWriter output, LocStringId lsidHeaderText)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		output.Write("<table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" class=\"ms-location\"><tr><td colspan=\"2\" class=\"ms-locationhead\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(lsidHeaderText)) + "</td></tr>");
	}

	protected void RenderItem(HtmlTextWriter output, bool selected, string strLink, LocStringId lsidLinkText)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		string text;
		string text2;
		if (selected)
		{
			text = "ms-viewiconsel";
			text2 = "ms-viewbuttonsel";
		}
		else
		{
			text = "ms-viewicon";
			text2 = "ms-viewbutton";
		}
		string text3 = SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "trans.gif"));
		string text4 = StringResourceManager.GetString(lsidLinkText);
		int num = strLink.LastIndexOf('/');
		string text5 = ((num > 0) ? strLink.Substring(num) : "");
		output.Write("<tr><td class=\"" + text + "\"><img src=\"" + text3 + "\"></td>");
		output.Write("<td class=\"" + text2 + "\"><a id=\"" + text5 + "\" href=\"" + HttpEncodingUtility.HtmlAttributeEncode(strLink) + "\"");
		output.Write(" target=_self title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text4) + "\">");
		output.Write(SPHttpUtility.HtmlEncode(text4));
		output.Write("</a></td></tr>");
	}

	protected void RenderFooter(HtmlTextWriter output)
	{
		output.Write("</table>");
	}
}
