using System;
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
public class InputFormCheckBox : CheckBox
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

	public bool ToggleChildren
	{
		get
		{
			object obj = ViewState["ToggleChildren"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ToggleChildren"] = value;
		}
	}

	private string SetChildStateScript => "SetChildControlsDisabledStatus(document.getElementById('" + SPHttpUtility.NoEncode(ClientID) + "_child'), !document.getElementById('" + SPHttpUtility.NoEncode(ClientID) + "').checked);";

	private void SetChildStateOnClientSide(HtmlTextWriter writer)
	{
		if (ToggleChildren && HasControls() && !AutoPostBack)
		{
			if (writer == null)
			{
				base.Attributes.Add("onclick", "javascript:" + SetChildStateScript);
			}
			else
			{
				writer.Write("<script type=\"text/javascript\">" + SetChildStateScript + "</script>");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		SetChildStateOnClientSide(null);
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<tr><td width='{0}' valign='top'>", SPHttpUtility.NoEncode(11.ToString(NumberFormatInfo.InvariantInfo)));
		base.Render(writer);
		writer.Write("</td><td class='{0}'>", SPHttpUtility.HtmlEncode("ms-authoringcontrols"));
		if (!string.IsNullOrEmpty(LabelText))
		{
			if (!Enabled)
			{
				writer.Write("<span disabled='true'>");
			}
			writer.Write("<label for=\"" + SPHttpUtility.NoEncode(ClientID) + "\">");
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
			writer.Write("<tr id='");
			writer.Write(SPHttpUtility.NoEncode(ClientID) + "_child");
			writer.Write("'><td>");
			WebControlUtility.RenderBlankImage(writer, 11, 1);
			writer.Write("</td><td class='{0}'>", SPHttpUtility.HtmlEncode("ms-authoringcontrols"));
			RenderChildren(writer);
			writer.Write("</td></tr>");
		}
		writer.Write("<tr><td colspan='2' height='");
		writer.Write(ButtonSpacing);
		writer.Write("'>");
		WebControlUtility.RenderBlankImage(writer, 1, ButtonSpacing);
		writer.Write("</td></tr>");
		SetChildStateOnClientSide(writer);
	}
}
