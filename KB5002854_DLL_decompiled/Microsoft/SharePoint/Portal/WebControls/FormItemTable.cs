using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FormItemTable : Control
{
	private int m_iColumns;

	private int m_cellspacing;

	public int ColSpan
	{
		get
		{
			return m_iColumns;
		}
		set
		{
			m_iColumns = value;
		}
	}

	public int RowSpace
	{
		get
		{
			return m_cellspacing;
		}
		set
		{
			m_cellspacing = value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (ColSpan > 0)
		{
			output.Write("<tr><td colspan=\"" + HttpEncodingUtility.HtmlAttributeEncode(ColSpan.ToString(CultureInfo.CurrentCulture)) + "\">\n");
		}
		output.Write("<table cellspacing=\"" + HttpEncodingUtility.HtmlAttributeEncode(RowSpace.ToString(CultureInfo.CurrentCulture)) + "\" border=\"0\" cellpadding=\"0\" width=\"100%\">");
		output.Write("<tr><td width=\"1%\"><img alt=\"\" height='1' width='60' ");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedOrStsGlobalAdminImageUrl("blank.gif"), output);
		output.Write("/></td><td width=\"100%\"></td></tr>");
		base.Render(output);
		output.Write("</table>");
		if (ColSpan > 0)
		{
			output.Write("</td></tr>\n");
		}
	}
}
