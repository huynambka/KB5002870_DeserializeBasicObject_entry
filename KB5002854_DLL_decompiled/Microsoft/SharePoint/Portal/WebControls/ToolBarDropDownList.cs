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
public class ToolBarDropDownList : DropDownListLoc
{
	public new string Text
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

	public string TextRight
	{
		get
		{
			object obj = ViewState["TextRight"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["TextRight"] = value;
		}
	}

	public LocStringId TextRightLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TextRightLocId"];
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
			ViewState["TextRightLocId"] = value;
			TextRight = StringResourceManager.GetString(value);
		}
	}

	public int TextRightLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TextRightLocId;
		}
		set
		{
			TextRightLocId = (LocStringId)value;
		}
	}

	public string ToolTipText
	{
		get
		{
			object obj = ViewState["ToolTipText"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ToolTipText"] = value;
		}
	}

	public LocStringId ToolTipTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ToolTipTextLocId"];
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
			ViewState["ToolTipTextLocId"] = value;
			ToolTipText = StringResourceManager.GetString(value);
		}
	}

	public int ToolTipTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ToolTipTextLocId;
		}
		set
		{
			ToolTipTextLocId = (LocStringId)value;
		}
	}

	public string ClientOnChangeScript
	{
		get
		{
			object obj = ViewState["ClientOnChangeScript"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ClientOnChangeScript"] = value;
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		if (ClientOnChangeScript != null && ClientOnChangeScript.Length > 0)
		{
			base.Attributes["onchange"] = ClientOnChangeScript + Page.ClientScript.GetPostBackEventReference(this, "");
		}
		if (ToolTipText != null && ToolTipText.Length > 0)
		{
			base.Attributes["title"] = ToolTipText;
		}
		else if (Text != null && Text.Length > 0)
		{
			base.Attributes["title"] = Text;
		}
		base.AddAttributesToRender(writer);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!(Parent is ToolBar toolBar))
		{
			throw new InvalidOperationException("The parent control of a ToolBarButton control must be a ToolBar control.");
		}
		string text = "margin-left: 3px; margin-right: 5px;";
		string text2 = null;
		if (toolBar.Orientation == ToolBarOrientation.Horizontal && Text != null && Text.Length > 0)
		{
			text = "margin-left: 3px";
			text2 = "margin-right: 5px";
		}
		if (toolBar.Orientation == ToolBarOrientation.Vertical)
		{
			output.Write("<tr><td ");
			HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetImageCellClassName(toolBar.Orientation), output);
			output.Write("></td>");
		}
		else
		{
			output.Write("<td><table cellspacing=0 cellpadding=0 border=0 style=\"" + text + "\"><tr>");
		}
		if (Text != null && Text.Length > 0)
		{
			ToolBarHelper.WriteLabelTableCell(output, Text, ToolTipText, toolBar.Orientation, "height: 18px;");
			if (toolBar.Orientation == ToolBarOrientation.Horizontal)
			{
				output.Write("</tr></table></td><td><table cellspacing=0 cellpadding=0 border=0 style=\"" + text2 + "\"><tr>");
			}
		}
		output.Write("<td style=\"padding-left:4px; padding-right:4px;\" ");
		HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetTextLabelClassName(toolBar.Orientation), output);
		if (ToolTipText != null && ToolTipText.Length > 0)
		{
			HttpEncodingUtility.HtmlAttributeEncode("title", ToolTipText, output);
		}
		output.Write(" style=\"padding-left: 4px;\" >");
		base.Render(output);
		output.Write("</td>");
		if (TextRight != null && TextRight.Length > 0)
		{
			ToolBarHelper.WriteLabelTableCell(output, TextRight, ToolTipText, toolBar.Orientation);
		}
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
