using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true, "MenuItems")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HtmlMenu : WebControl
{
	private HtmlMenuItemCollection m_HtmlMenuItemCollection;

	public HtmlMenuItemCollection MenuItems => m_HtmlMenuItemCollection;

	public HtmlMenu()
	{
		m_HtmlMenuItemCollection = new HtmlMenuItemCollection();
	}

	protected override void OnPreRender(EventArgs e)
	{
		CssRegistration.Register("Themable/portal.css");
		if (SearchCommon.IsIE5Plus(HttpContext.Current.Request.Browser) || SearchCommon.IsSafari(HttpContext.Current.Request.Browser) || SearchCommon.IsChrome(HttpContext.Current.Request.Browser))
		{
			ScriptLink.Register(Page, "HtmlMenus.js", false);
			ScriptLink.Register(Page, "owsbrows.js", SPUtility.ContextCompatibilityLevel < 15);
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if ((!SearchCommon.IsIE5Plus(HttpContext.Current.Request.Browser) && !SearchCommon.IsSafari(HttpContext.Current.Request.Browser) && !SearchCommon.IsChrome(HttpContext.Current.Request.Browser)) || m_HtmlMenuItemCollection.Count == 0)
		{
			return;
		}
		output.AddStyleAttribute("display", "none");
		output.AddAttribute("id", HttpEncodingUtility.HtmlAttributeEncode(ClientID), fEndode: false);
		output.AddAttribute("CLASS", "ms-MenuUIPopupBody");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute("CLASS", "ms-MenuUI");
		output.AddAttribute("CELLPADDING", "0");
		output.AddAttribute("CELLSPACING", "0");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag("TBody");
		foreach (HtmlMenuItem item in m_HtmlMenuItemCollection)
		{
			item.RenderControl(output);
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
