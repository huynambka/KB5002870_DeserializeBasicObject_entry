using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ToolBarLabel : Control
{
	public string Text
	{
		get
		{
			object obj = ViewState["Text"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Text"] = value;
		}
	}

	public LocStringId TextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TextLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["TextLocId"] = value;
			Text = StringResourceManager.GetString(value);
		}
	}

	public int TextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TextLocId;
		}
		set
		{
			TextLocId = (LocStringId)value;
		}
	}

	public string ToolTip
	{
		get
		{
			object obj = ViewState["ToolTip"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ToolTip"] = value;
		}
	}

	public LocStringId ToolTipLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ToolTipLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["ToolTipLocId"] = value;
			ToolTip = StringResourceManager.GetString(value);
		}
	}

	public int ToolTipLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ToolTipLocId;
		}
		set
		{
			ToolTipLocId = (LocStringId)value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!(Parent is ToolBar toolBar))
		{
			throw new InvalidOperationException("The parent control of a ToolBarButton control must be a ToolBar control.");
		}
		if (toolBar.Orientation == ToolBarOrientation.Vertical)
		{
			output.Write("<tr><td ");
			HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetImageCellClassName(toolBar.Orientation), output);
			output.Write("></td>");
		}
		else
		{
			output.Write("<td><table cellspacing=0 cellpadding=0 border=0 style=\"margin-left: 3px; margin-right: 5px;\"><tr>");
		}
		ToolBarHelper.WriteLabelTableCell(output, Text, ToolTip, toolBar.Orientation);
		if (toolBar.Orientation == ToolBarOrientation.Vertical)
		{
			output.Write("</tr>");
		}
		else
		{
			output.Write("</tr></table></td>");
		}
	}
}
