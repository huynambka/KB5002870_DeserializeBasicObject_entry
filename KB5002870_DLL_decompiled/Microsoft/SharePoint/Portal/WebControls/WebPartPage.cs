using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("This class is obsolete.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class WebPartPage : WebPartPage
{
	public WebPartPage()
	{
		((TemplateControl)this).Error += ErrorHandler;
	}

	private void ErrorHandler(object sender, EventArgs e)
	{
		Exception lastError = ((Page)this).Server.GetLastError();
		ErrorUtils.ReportUnhandledPageLevelException(lastError, "Microsoft.SharePoint.Portal.PageBase::ErrorHandler()");
	}

	protected void StopProcessingRequestIfNotNeeded()
	{
		SPSCommon.StopProcessingRequestIfNotNeeded(((Control)(object)this).Page);
	}

	protected override void OnInit(EventArgs e)
	{
		StopProcessingRequestIfNotNeeded();
		SiteInfo.RedirectToErrorPageIfProductHasExpired();
		((WebPartPage)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		StopProcessingRequestIfNotNeeded();
		((Control)this).OnLoad(e);
	}

	protected override void CreateChildControls()
	{
		StopProcessingRequestIfNotNeeded();
		((Control)this).CreateChildControls();
	}

	protected override void OnPreRender(EventArgs e)
	{
		PortalLog.EnterFunctionTag(926036594u, ULSCat.msoulscat_webpartpage_cs, "WebPartPage:OnPreRender");
		StopProcessingRequestIfNotNeeded();
		((WebPartPage)this).OnPreRender(e);
		PortalLog.LeaveFunctionTag(926036595u, ULSCat.msoulscat_webpartpage_cs, "WebPartPage:OnPreRender");
	}

	protected override void RenderChildren(HtmlTextWriter writer)
	{
		StopProcessingRequestIfNotNeeded();
		((Control)this).RenderChildren(writer);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		PortalLog.EnterFunctionTag(926036596u, ULSCat.msoulscat_webpartpage_cs, "WebPartPage:Render");
		StopProcessingRequestIfNotNeeded();
		((WebPartPage)this).Render(writer);
		PortalLog.EnterFunctionTag(926036597u, ULSCat.msoulscat_webpartpage_cs, "WebPartPage:Render");
	}
}
