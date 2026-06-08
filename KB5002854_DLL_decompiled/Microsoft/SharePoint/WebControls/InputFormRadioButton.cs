using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InputFormRadioButton : RadioButton
{
	public string LabelText
	{
		get
		{
			object obj = ViewState["LabelText"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["LabelText"] = value;
		}
	}

	public int ButtonSpacing
	{
		get
		{
			object obj = ViewState["ButtonSpacing"];
			if (obj == null)
			{
				return 2;
			}
			return (int)obj;
		}
		set
		{
			ViewState["ButtonSpacing"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<tr><td width='{0}'>", SPHttpUtility.NoEncode(11.ToString(NumberFormatInfo.InvariantInfo)));
		base.Render(writer);
		WebControlUtility.RenderBlankImageBlock(writer, 1, 1);
		writer.Write("</td><td class='{0}'>", SPHttpUtility.HtmlEncode("ms-authoringcontrols"));
		bool flag = !string.IsNullOrEmpty(ToolTip);
		if (!string.IsNullOrEmpty(LabelText))
		{
			if (!Enabled)
			{
				writer.Write("<span disabled='true'>");
			}
			writer.Write("<label for=\"" + SPHttpUtility.NoEncode(ClientID) + "\"");
			if (flag)
			{
				writer.Write(" title='{0}'", SPHttpUtility.HtmlEncode(ToolTip));
			}
			writer.Write(">");
			SPHttpUtility.HtmlEncode(LabelText, writer);
			writer.Write("</label>");
			if (!Enabled)
			{
				writer.Write("</span>");
			}
		}
		writer.Write("</td></tr>");
		if (HasControls())
		{
			if (flag)
			{
				writer.Write("<span title='{0}'>", SPHttpUtility.HtmlEncode(ToolTip));
			}
			writer.Write("<tr id='");
			writer.Write(SPHttpUtility.NoEncode(ClientID) + "_child");
			writer.Write("'><td>");
			WebControlUtility.RenderBlankImageBlock(writer, 11, 1);
			writer.Write("</td><td class='{0}'>", SPHttpUtility.HtmlEncode("ms-authoringcontrols"));
			RenderChildren(writer);
			writer.Write("</td></tr>");
			if (flag)
			{
				writer.Write("</span>");
			}
		}
		writer.Write("<tr><td colspan='2' height='");
		writer.Write(ButtonSpacing);
		writer.Write("'>");
		WebControlUtility.RenderBlankImageBlock(writer, 1, ButtonSpacing);
		writer.Write("</td></tr>");
	}
}
