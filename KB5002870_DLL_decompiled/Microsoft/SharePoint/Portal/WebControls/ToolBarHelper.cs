using System;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ToolBarHelper
{
	private ToolBarHelper()
	{
	}

	public static void RenderHorizontalLineControl(HtmlTextWriter output, string strTitle, string strDetailsLink, string strClassName, string strClientID)
	{
		if (output == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "output");
		}
		output.Write("<tr><td colspan=2");
		HttpEncodingUtility.HtmlAttributeEncode("id", strClientID, output);
		if (strClassName != null && strClassName.Length > 0)
		{
			HttpEncodingUtility.HtmlAttributeEncode("class", strClassName, output);
		}
		output.Write(">");
		if (strTitle != null && strTitle.Length > 0)
		{
			if (strDetailsLink != null && strDetailsLink.Length > 0)
			{
				output.Write("<a href='{0}' class='ms-pvtbt'>", HttpEncodingUtility.HtmlAttributeEncode(strDetailsLink));
			}
			SPHttpUtility.HtmlEncode(strTitle, (TextWriter)output);
			if (strDetailsLink != null && strDetailsLink.Length > 0)
			{
				output.Write("</a>");
			}
		}
		output.Write("</td></tr>");
	}

	public static string GetTableClassName(ToolBarOrientation ornt)
	{
		if (ornt == ToolBarOrientation.Vertical)
		{
			return "ms-pvtb";
		}
		return "ms-toolbar";
	}

	public static string GetTitleCellClassName(ToolBarOrientation ornt)
	{
		if (ornt == ToolBarOrientation.Vertical)
		{
			return "ms-pvtbt";
		}
		return "ms-toolbar";
	}

	public static string GetImageCellClassName(ToolBarOrientation ornt)
	{
		if (ornt == ToolBarOrientation.Vertical)
		{
			return "ms-pvtbicon";
		}
		return "ms-toolbar";
	}

	public static string GetTextCellClassName(ToolBarOrientation ornt)
	{
		if (ornt == ToolBarOrientation.Vertical)
		{
			return "ms-pvtbbutton";
		}
		return string.Empty;
	}

	public static string GetTextLabelClassName(ToolBarOrientation ornt)
	{
		if (ornt == ToolBarOrientation.Vertical)
		{
			return string.Empty;
		}
		return "ms-toolbar";
	}

	public static string GetSeparatorCellClassName(ToolBarOrientation ornt)
	{
		if (ornt == ToolBarOrientation.Vertical)
		{
			return "ms-pvtbs";
		}
		return "ms-separator";
	}

	public static void WriteLabelTableCell(HtmlTextWriter output, string strText, string strToolTip, ToolBarOrientation tbo)
	{
		if (output == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "output");
		}
		WriteLabelTableCell(output, strText, strToolTip, tbo, string.Empty);
	}

	public static void WriteLabelTableCell(HtmlTextWriter output, string strText, string strToolTip, ToolBarOrientation tbo, string strStyle)
	{
		if (output == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "output");
		}
		output.Write("<td ");
		HttpEncodingUtility.HtmlAttributeEncode("class", GetTextLabelClassName(tbo), output);
		if (!string.IsNullOrEmpty(strStyle))
		{
			HttpEncodingUtility.HtmlAttributeEncode("style", strStyle, output);
		}
		if (!string.IsNullOrEmpty(strToolTip))
		{
			HttpEncodingUtility.HtmlAttributeEncode("title", strToolTip, output);
		}
		if (tbo == ToolBarOrientation.Horizontal)
		{
			output.Write(" nowrap");
		}
		output.Write(">");
		if (!string.IsNullOrEmpty(strText))
		{
			SPHttpUtility.HtmlEncode(strText, (TextWriter)output);
		}
		output.Write("</td>");
	}
}
