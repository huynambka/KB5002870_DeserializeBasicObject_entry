using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AppMonitoringDetailsTenantAdmin : AppMonitoringDetailsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		AppMonitoringPageBase.ValidateCurrentTenantAdmin();
		if (!base.IsAppDetailsPage)
		{
			siteId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)(object)this).Request, "SiteId");
			webId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)(object)this).Request, "WebId");
			SPSite val = new SPSite(siteId);
			try
			{
				if (val.SiteSubscription.Id.Id != SPContext.Current.SiteSubscription.Id.Id)
				{
					ULS.SendTraceTag(18655385u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringDetailsTenantAdmin:OnLoad AppSite does not belong to current Tenant");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsSiteNotInTenant", new object[0]));
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		tenantId = SPContext.Current.SiteSubscription.Id.Id;
		base.OnLoad(e);
	}
}
