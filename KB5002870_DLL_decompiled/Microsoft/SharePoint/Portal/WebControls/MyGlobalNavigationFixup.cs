using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class MyGlobalNavigationFixup : SPControl
{
	private class HiddenRibbonStyle : Style
	{
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			base.FillStyleAttributes(attributes, urlResolver);
			attributes["visibility"] = "hidden";
			attributes["height"] = "0px";
			attributes["min-height"] = "0px";
		}
	}

	private void HideMasterPageControl(string strID)
	{
		Control control = ((Control)(object)this).Page.Master.FindControl(strID);
		if (control != null)
		{
			control.Visible = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)this).OnPreRender(e);
		if (((Control)this).DesignMode)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb.CurrentUser != null && contextWeb.CurrentUser.IsSiteAdmin)
		{
			HideMasterPageControl("RibbonTabRowRight");
			return;
		}
		bool flag = false;
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current != null)
		{
			flag = ((Ribbon)(object)current).HasAvailableTabs;
		}
		if (flag)
		{
			HideMasterPageControl("RibbonTabRowRight");
			HideMasterPageControl("SiteActionsMenuMain");
		}
		else
		{
			((Control)(object)current).Visible = false;
			HiddenRibbonStyle style = new HiddenRibbonStyle();
			((Control)(object)this).Page.Header.StyleSheet.CreateStyleRule(style, (IUrlResolutionService)(object)this, "body #s4-ribbonrow");
		}
	}
}
