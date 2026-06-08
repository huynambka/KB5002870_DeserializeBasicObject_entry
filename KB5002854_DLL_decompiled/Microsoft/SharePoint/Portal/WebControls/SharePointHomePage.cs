using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.Home;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SharePointHomePage : LayoutsPageBase
{
	protected Literal PageStartupBlock;

	private SharePointHomePageRequestProcessor pageRequestProcessor;

	public SharePointHomePage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
	}

	protected override void OnInit(EventArgs e)
	{
		SPSecurity.CatchAccessDeniedException = false;
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		pageRequestProcessor = new SharePointHomePageRequestProcessor(((Control)(object)this).Page);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSharePointHomeShowMobileAppBanner))
		{
			MobileAppBanner.InjectMobileAppBanner(((Control)(object)this).Page);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((UnsecuredLayoutsPageBase)this).Render(writer);
		if (!((UnsecuredLayoutsPageBase)this).ClassicToModernOnePageNavigationEnabled)
		{
			((DeltaPage)this).RenderDeferredContent(writer);
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected override void RegisterDeferredControl()
	{
		((DeltaPage)this).RegisterDeferredRenderControl((IDeferredRender)(object)new SharePointHomePageDeferredRender(pageRequestProcessor));
		if (SharePointHomePageUtilities.IsDeferServiceContextFlightEnabled)
		{
			((DeltaPage)this).RegisterDeferredRenderControl((IDeferredRender)(object)new SharePointHomeServiceDeferredRenderer(pageRequestProcessor));
		}
	}
}
