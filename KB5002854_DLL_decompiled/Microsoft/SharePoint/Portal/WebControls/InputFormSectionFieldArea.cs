using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormSectionFieldArea : Control
{
	private string m_strWidthOverride = string.Empty;

	public string WidthOverride
	{
		get
		{
			return m_strWidthOverride;
		}
		set
		{
			m_strWidthOverride = value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		string value = "";
		if (m_strWidthOverride.Length > 0)
		{
			value = "width: " + HttpEncodingUtility.HtmlAttributeEncode(m_strWidthOverride.Trim()) + ";";
		}
		output.Write("<td class=\"ms-authoringcontrols ms-formwidth\" valign='top'    style=\"padding-bottom: 20px; padding-left: 8px; border-top: 0px solid white; padding-right: 10px;");
		output.Write(value);
		output.Write("\"><table cellspacing='0' cellpadding='0' border='0' class='ms-authoringcontrols' width=\"100%\">");
		base.Render(output);
		output.Write("</table></td>");
	}
}
