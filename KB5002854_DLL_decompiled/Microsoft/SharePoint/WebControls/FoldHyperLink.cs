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
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FoldHyperLink : UserControl, INamingContainer
{
	private string divIdToFold;

	protected Panel foldLinkWrapper;

	protected Panel foldLinkPanel;

	protected HyperLink _moreDetailsLink;

	public HyperLink MoreDetailsLink => _moreDetailsLink;

	public string CssClass
	{
		get
		{
			return ViewState["CssClass"] as string;
		}
		set
		{
			ViewState["CssClass"] = value;
		}
	}

	public string LinkTitleWhenFoldOpened
	{
		get
		{
			return ViewState["LinkTitleWhenFoldOpened"] as string;
		}
		set
		{
			ViewState["LinkTitleWhenFoldOpened"] = value;
		}
	}

	public string CustomClientClick
	{
		get
		{
			string text = ViewState["CustomClientClick"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				if (text.EndsWith(";", StringComparison.OrdinalIgnoreCase))
				{
					text = text.TrimEnd(';');
				}
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["CustomClientClick"] = value;
		}
	}

	public string LinkTitleWhenFoldClosed
	{
		get
		{
			return ViewState["LinkTitleWhenFoldClosed"] as string;
		}
		set
		{
			ViewState["LinkTitleWhenFoldClosed"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (string.IsNullOrEmpty(LinkTitleWhenFoldClosed))
		{
			LinkTitleWhenFoldClosed = LinkTitleWhenFoldOpened;
		}
		MoreDetailsLink.Text = LinkTitleWhenFoldClosed;
		if (!string.IsNullOrEmpty(CssClass))
		{
			foldLinkWrapper.CssClass = CssClass;
		}
		if (LinkTitleWhenFoldOpened == null)
		{
			LinkTitleWhenFoldOpened = string.Empty;
		}
		if (LinkTitleWhenFoldClosed == null)
		{
			LinkTitleWhenFoldClosed = string.Empty;
		}
		if (divIdToFold == null)
		{
			divIdToFold = Guid.NewGuid().ToString("N");
		}
		string format = "EnsureScriptParams('foldhyperlink.js', 'ToggleFoldText', '{0}', '{1}', '{2}', '{3}');{4};return false;";
		foldLinkPanel.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.HtmlEncode(divIdToFold), SPHttpUtility.HtmlEncode(MoreDetailsLink.ClientID), SPHttpUtility.HtmlEncode(LinkTitleWhenFoldOpened), SPHttpUtility.HtmlEncode(LinkTitleWhenFoldClosed), CustomClientClick));
		MoreDetailsLink.Attributes.Add("href", "#");
		MoreDetailsLink.Attributes.Add("onclick", "PreventDefaultNavigation();");
		ScriptLink.RegisterOnDemand(Page, "foldhyperlink.js", localizable: false);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		foreach (Control control in Controls)
		{
			control.RenderControl(writer);
			if (control.ID == "foldLinkWrapper")
			{
				writer.Write("<div class=\"ms-hide\" id=\"" + divIdToFold + "\">");
			}
		}
		writer.Write("</div>");
	}
}
