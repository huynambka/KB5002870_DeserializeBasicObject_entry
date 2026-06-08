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
public class ToolBarTextBox : TextBoxLoc
{
	public string TextLeft
	{
		get
		{
			object obj = ViewState["TextLeft"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["TextLeft"] = value;
		}
	}

	public LocStringId TextLeftLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TextLeftLocId"];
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
			ViewState["TextLeftLocId"] = value;
			TextLeft = StringResourceManager.GetString(value);
		}
	}

	public int TextLeftLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TextLeftLocId;
		}
		set
		{
			TextLeftLocId = (LocStringId)value;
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

	public string ClientOnKeyDownScript
	{
		get
		{
			object obj = ViewState["ClientOnKeyDownScript"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ClientOnKeyDownScript"] = value;
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		if (ClientOnKeyDownScript != null && ClientOnKeyDownScript.Length > 0)
		{
			base.Attributes["onkeydown"] = ClientOnKeyDownScript;
		}
		base.AddAttributesToRender(writer);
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
		if (TextLeft != null && TextLeft.Length > 0)
		{
			ToolBarHelper.WriteLabelTableCell(output, TextLeft, ToolTipText, toolBar.Orientation);
		}
		output.Write("<td ");
		HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetTextLabelClassName(toolBar.Orientation), output);
		if (ToolTipText != null && ToolTipText.Length > 0)
		{
			HttpEncodingUtility.HtmlAttributeEncode("title", ToolTipText, output);
		}
		output.Write(">");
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
