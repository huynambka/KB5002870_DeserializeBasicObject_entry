using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AddQuickLinkToolBarButton : ToolBarButton
{
	private PageInfo m_pi;

	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 64u);
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.AllowScriptInUrl = true;
		m_pi = PageInfo.GetPageInfo();
		if (m_pi.CategoryId == Guid.Empty)
		{
			Visible = false;
			return;
		}
		if (!DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			QuickLinkCreator.Initialize(Page);
		}
		base.OnLoad(e);
	}

	protected override string GetHrefString()
	{
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return "http://www.microsoft.com";
		}
		return QuickLinkCreator.GetLink("urn:content-classes:SPSCategory");
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPServiceContext context = SPServiceContext.GetContext(SiteInfo.CurrentWeb().Site);
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(context);
		if (!proxy.CheckUserAccess(context, UserProfileApplicationUserRights.UsePersonalFeatures))
		{
			Visible = false;
		}
		base.OnPreRender(e);
	}
}
