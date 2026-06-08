using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPShortcutIcon : SPControl
{
	private const string c_linkMarkup = "<link rel=\"shortcut icon\" href=\"{0}\" type=\"image/vnd.microsoft.icon\" id=\"favicon\" />";

	public Uri IconUrl { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Items[typeof(SPShortcutIcon)] = this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ImageLink.AddImageToPage(IconUrl.ToString());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("SPShortcutIcon Control Render"))
		{
			if (Visible && IconUrl != null)
			{
				string value = string.Format(CultureInfo.InvariantCulture, "<link rel=\"shortcut icon\" href=\"{0}\" type=\"image/vnd.microsoft.icon\" id=\"favicon\" />", new object[1] { SPHttpUtility.HtmlEncode(IconUrl.ToString()) });
				writer.Write(value);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static SPShortcutIcon GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SPShortcutIcon)] as SPShortcutIcon;
	}
}
