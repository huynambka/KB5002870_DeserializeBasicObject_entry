using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal static class PWAGlobalSiteMapNav
{
	private const string PWASiteMapProviderName = "PWASiteMapProvider";

	private const string GlobalNavMenuId = "idPwaGlobalQuickLaunch";

	private const string PdpNavMenuId = "idPDPQuickLaunch";

	private const string GlobalNavDataSourceId = "idPwaGlobalQuickLaunchSiteMap";

	private const string PdpNavDataSourceId = "PDPLeftNavDataSource";

	internal static void Render(Control parentControl)
	{
		Control control = CreateHtmlDiv(width100: false);
		parentControl.Controls.Add(control);
		Control control2 = CreateHtmlDiv(width100: true);
		control.Controls.Add(control2);
		control2.Controls.Add(CreateSiteMapProvider());
		control2.Controls.Add(CreateNavControl("idPwaGlobalQuickLaunch", "idPwaGlobalQuickLaunchSiteMap"));
	}

	internal static void Render(Control parentControl, SiteMapProvider pdpSiteMap)
	{
		Control control = CreateHtmlDiv(width100: false);
		parentControl.Controls.Add(control);
		Control control2 = CreateHtmlDiv(width100: true);
		control.Controls.Add(control2);
		if (pdpSiteMap != null)
		{
			control2.Controls.Add(CreateSiteMapProvider(pdpSiteMap));
			control2.Controls.Add(CreateNavControl("idPDPQuickLaunch", "PDPLeftNavDataSource"));
			control2.Controls.Add(new LiteralControl("<hr/>"));
		}
		control2.Controls.Add(CreateSiteMapProvider());
		control2.Controls.Add(CreateNavControl("idPwaGlobalQuickLaunch", "idPwaGlobalQuickLaunchSiteMap"));
	}

	private static Control CreateHtmlDiv(bool width100)
	{
		HtmlControl htmlControl = new HtmlGenericControl("div");
		if (width100)
		{
			htmlControl.Attributes.Add("style", "width:100%");
		}
		return htmlControl;
	}

	private static Control CreateSiteMapProvider()
	{
		SiteMapDataSource siteMapDataSource = new SiteMapDataSource();
		siteMapDataSource.ID = "idPwaGlobalQuickLaunchSiteMap";
		siteMapDataSource.SiteMapProvider = "PWASiteMapProvider";
		siteMapDataSource.ShowStartingNode = false;
		siteMapDataSource.StartFromCurrentNode = false;
		siteMapDataSource.StartingNodeOffset = 0;
		return siteMapDataSource;
	}

	private static Control CreateSiteMapProvider(SiteMapProvider pdpSiteMap)
	{
		SiteMapDataSource siteMapDataSource = new SiteMapDataSource();
		siteMapDataSource.ID = "PDPLeftNavDataSource";
		siteMapDataSource.Provider = pdpSiteMap;
		siteMapDataSource.ShowStartingNode = false;
		siteMapDataSource.StartFromCurrentNode = false;
		siteMapDataSource.StartingNodeOffset = 0;
		return siteMapDataSource;
	}

	private static Control CreateNavControl(string strControlId, string strDataSourceId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AspMenu val = new AspMenu();
		((Control)(object)val).EnableViewState = false;
		((Control)(object)val).ID = strControlId;
		((BaseDataBoundControl)(object)val).DataSourceID = strDataSourceId;
		val.UseSimpleRendering = true;
		val.UseSeparateCSS = false;
		((Menu)(object)val).Orientation = Orientation.Vertical;
		val.StaticDisplayLevels = 2;
		((Menu)(object)val).MaximumDynamicDisplayLevels = 0;
		((Menu)(object)val).SkipLinkText = "";
		return (Control)(object)val;
	}
}
