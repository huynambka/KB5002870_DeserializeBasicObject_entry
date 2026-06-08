using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPinnedSiteTile : SPControl
{
	public Uri TileUrl { get; set; }

	public string TileColor { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Items[typeof(SPPinnedSiteTile)] = this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		using (SPControl.NewSPMonitoredScope("SPPinnedSiteTile Control CreateChildControls"))
		{
			if (Visible && TileUrl != null)
			{
				HtmlMeta htmlMeta = new HtmlMeta();
				htmlMeta.Name = "msapplication-TileImage";
				htmlMeta.Content = TileUrl.ToString();
				Controls.Add(htmlMeta);
				if (!string.IsNullOrWhiteSpace(TileColor))
				{
					HtmlMeta htmlMeta2 = new HtmlMeta();
					htmlMeta2.Name = "msapplication-TileColor";
					htmlMeta2.Content = TileColor;
					Controls.Add(htmlMeta2);
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static SPPinnedSiteTile GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SPPinnedSiteTile)] as SPPinnedSiteTile;
	}
}
