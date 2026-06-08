using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PopoutMenu : WebControl, INamingContainer
{
	private string m_iconUrl = "";

	private string m_hoverIconUrl;

	private string m_iconAlt = "";

	private string m_labelText = "";

	private string m_anchorCss = "";

	private string m_anchorOpenCss = "";

	private string m_menuCss = "";

	private string m_themeKey;

	private bool m_IsClustered;

	private int m_iconOffsetX;

	private int m_iconOffsetY;

	private int m_iconWidth;

	private int m_iconHeight;

	private bool m_HoverIsClustered;

	private int m_hoverIconOffsetX;

	private int m_hoverIconOffsetY;

	private int m_hoverIconWidth;

	private int m_hoverIconHeight;

	public string IconUrl
	{
		get
		{
			return m_iconUrl;
		}
		set
		{
			m_iconUrl = value;
		}
	}

	public string HoverIconUrl
	{
		get
		{
			return m_hoverIconUrl;
		}
		set
		{
			m_hoverIconUrl = value;
		}
	}

	public string IconAlt
	{
		get
		{
			return m_iconAlt;
		}
		set
		{
			m_iconAlt = value;
		}
	}

	public string LabelText
	{
		get
		{
			return m_labelText;
		}
		set
		{
			m_labelText = value;
		}
	}

	public string AnchorCss
	{
		get
		{
			return m_anchorCss;
		}
		set
		{
			m_anchorCss = value;
		}
	}

	public string AnchorOpenCss
	{
		get
		{
			if (m_anchorOpenCss == null)
			{
				return "";
			}
			return m_anchorOpenCss;
		}
		set
		{
			m_anchorOpenCss = value;
		}
	}

	public string MenuCss
	{
		get
		{
			return m_menuCss;
		}
		set
		{
			m_menuCss = value;
		}
	}

	public string ThemeKey
	{
		get
		{
			return m_themeKey;
		}
		set
		{
			m_themeKey = value;
		}
	}

	public int IconOffsetX
	{
		get
		{
			return m_iconOffsetX;
		}
		set
		{
			m_iconOffsetX = value;
			m_IsClustered = true;
		}
	}

	public int IconOffsetY
	{
		get
		{
			return m_iconOffsetY;
		}
		set
		{
			m_iconOffsetY = value;
			m_IsClustered = true;
		}
	}

	public int IconWidth
	{
		get
		{
			return m_iconWidth;
		}
		set
		{
			m_iconWidth = value;
		}
	}

	public int IconHeight
	{
		get
		{
			return m_iconHeight;
		}
		set
		{
			m_iconHeight = value;
		}
	}

	public int HoverIconOffsetX
	{
		get
		{
			return m_hoverIconOffsetX;
		}
		set
		{
			m_hoverIconOffsetX = value;
			m_HoverIsClustered = true;
		}
	}

	public int HoverIconOffsetY
	{
		get
		{
			return m_hoverIconOffsetY;
		}
		set
		{
			m_hoverIconOffsetY = value;
			m_HoverIsClustered = true;
		}
	}

	public int HoverIconWidth
	{
		get
		{
			return m_hoverIconWidth;
		}
		set
		{
			m_hoverIconWidth = value;
		}
	}

	public int HoverIconHeight
	{
		get
		{
			return m_hoverIconHeight;
		}
		set
		{
			m_hoverIconHeight = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		IconUrl = SPUtility.GetThemedImageUrl(IconUrl, ThemeKey);
		HoverIconUrl = SPUtility.GetThemedImageUrl(HoverIconUrl, ThemeKey);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
		if (!string.IsNullOrEmpty(HoverIconUrl) && (m_IsClustered ^ m_HoverIsClustered))
		{
			throw new SPException(SPResource.GetString("PopoutMenuBothImagesMustBeClustered"));
		}
		ImageLink.AddImageToPage(IconUrl);
		ImageLink.AddImageToPage(HoverIconUrl);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		string empty = string.Empty;
		empty = ((!m_HoverIsClustered) ? (string.IsNullOrEmpty(HoverIconUrl) ? "" : string.Format("CoreInvoke('PopoutMenuMaybeSwapImage', '{0}', '{1}', '{2}');", ID + "-anchor", ID + "-img", HoverIconUrl)) : (string.IsNullOrEmpty(HoverIconUrl) ? "" : string.Format("CoreInvoke('PopoutMenuMaybeSwapImageClustered', '{0}', '{1}', '{2}', {3}, {4}, {5}, {6});", ID + "-anchor", ID + "-img", HoverIconUrl, HoverIconOffsetX, HoverIconOffsetY, HoverIconHeight, HoverIconWidth)));
		string empty2 = string.Empty;
		empty2 = ((!m_IsClustered || string.IsNullOrEmpty(HoverIconUrl)) ? string.Format("CoreInvoke('callOpenBreadcrumbMenu', event, '{0}', '{1}', '{2}', '{3}', '{4}', '{5}', {6});{7} return false;", ID + "-anchor", ID + "-menu", ID + "-img", AnchorOpenCss, SPResource.GetString("DirectionDirValue"), string.IsNullOrEmpty(HoverIconUrl) ? "" : IconUrl, "false", empty) : string.Format("CoreInvoke('callOpenBreadcrumbMenu', event, '{0}', '{1}', '{2}', '{3}', '{4}', '{5}', {6}, {7}, {8}, {9}, {10});{11} return false;", ID + "-anchor", ID + "-menu", ID + "-img", AnchorOpenCss, SPResource.GetString("DirectionDirValue"), IconUrl, "true", IconOffsetX, IconOffsetY, IconHeight, IconWidth, empty));
		string text = "";
		string text2 = "";
		if (!string.IsNullOrEmpty(HoverIconUrl))
		{
			string format = "CoreInvoke('PopoutMenuMaybeSwapImageClustered', '{0}-anchor', '{0}-img', '{1}', {2}, {3}, {4}, {5});";
			string format2 = "CoreInvoke('PopoutMenuMaybeSwapImage', '{0}-anchor', '{0}-img', '{1}');";
			text = ((!m_HoverIsClustered) ? string.Format(format2, ID, HoverIconUrl) : string.Format(format, ID, HoverIconUrl, HoverIconOffsetX, HoverIconOffsetY, HoverIconHeight, HoverIconWidth));
			text2 = ((!m_IsClustered) ? string.Format(format2, ID, IconUrl) : string.Format(format, ID, IconUrl, IconOffsetX, IconOffsetY, IconHeight, IconWidth));
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (m_IsClustered)
		{
			stringBuilder.Append($"<span class=\"{AnchorCss}\">");
			ClusteredHyperlink clusteredHyperlink = new ClusteredHyperlink();
			clusteredHyperlink.OffsetX = m_iconOffsetX;
			clusteredHyperlink.OffsetY = m_iconOffsetY;
			clusteredHyperlink.Height = m_iconHeight;
			clusteredHyperlink.Width = m_iconWidth;
			clusteredHyperlink.ImageUrl = SPHttpUtility.UrlPathEncode(m_iconUrl, allowHashParameter: false, encodeUnicodeCharacters: true);
			clusteredHyperlink.ID = ID + "-anchor";
			clusteredHyperlink.Text = SPHttpUtility.NoEncode(IconAlt);
			clusteredHyperlink.NavigateUrl = "javascript:;";
			clusteredHyperlink.Attributes.Add("onclick", empty2);
			clusteredHyperlink.Attributes.Add("onmouseover", text);
			clusteredHyperlink.Attributes.Add("onmouseout", text2);
			clusteredHyperlink.Attributes.Add("title", IconAlt);
			using (StringWriter writer2 = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				using HtmlTextWriter writer3 = new HtmlTextWriter(writer2);
				clusteredHyperlink.RenderControl(writer3);
			}
			stringBuilder.Append("</span>");
		}
		else
		{
			stringBuilder.Append(string.Format("<a href=\"#\" class=\"{0}\" id=\"{1}\" onclick=\"{2}\" onmouseover=\"{3}\" onmouseout=\"{4}\" title=\"{5}\">", AnchorCss, ID + "-anchor", empty2, text, text2, IconAlt));
			if (!string.IsNullOrEmpty(IconUrl))
			{
				stringBuilder.Append(string.Format("<img src=\"{0}\" id=\"{1}\" />", IconUrl, ID + "-img"));
			}
			if (!string.IsNullOrEmpty(LabelText))
			{
				stringBuilder.Append($"{LabelText}");
			}
			stringBuilder.Append("</a>");
		}
		stringBuilder.Append(string.Format("<div class=\"ms-popoutMenu {0}\" id=\"{1}\" style=\"display:none;\">", MenuCss, ID + "-menu"));
		writer.Write(stringBuilder.ToString());
		foreach (Control control in Controls)
		{
			control.RenderControl(writer);
		}
		string value = "</div>";
		writer.Write(value);
	}
}
