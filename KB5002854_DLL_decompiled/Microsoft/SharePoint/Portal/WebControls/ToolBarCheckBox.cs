using System;
using System.IO;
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
public class ToolBarCheckBox : CheckBox
{
	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			base.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value);
		}
	}

	public string TextUnencoded => SPHttpUtility.HtmlEncode(Text);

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

	protected override void Render(HtmlTextWriter output)
	{
		if (!(Parent is ToolBar toolBar))
		{
			throw new InvalidOperationException("The parent control of a ToolBarCheckBox control must be a ToolBar control.");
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
		string text = Text;
		if (text == null)
		{
			text = string.Empty;
		}
		Text = null;
		output.Write("<td>");
		base.Render(output);
		output.Write("</td>");
		output.Write("<td class=\"ms-toolbar\" nowrap><label ");
		HttpEncodingUtility.HtmlAttributeEncode("for", ClientID, output);
		output.Write("\">");
		SPHttpUtility.HtmlEncode(text, (TextWriter)output);
		output.Write("</label></td>");
		if (toolBar.Orientation == ToolBarOrientation.Vertical)
		{
			output.Write("</tr>");
		}
		else
		{
			output.Write("</tr></table></td>");
		}
		Text = text;
	}
}
