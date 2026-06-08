using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AppMonitoringDetailsSiteAdmin : AppMonitoringDetailsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		AppMonitoringPageBase.ValidateCurrentSiteAdmin();
		if (base.IsAppDetailsPage)
		{
			ULS.SendTraceTag(18655384u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringDetailsSiteAdmin:OnLoad SiteAdmin cannot view App Product Details Page");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppMonDetailsQueryStringParamEmpty", new object[1] { "AppInstanceId" }));
		}
		siteId = SPContext.Current.Site.ID;
		webId = SPContext.Current.Web.ID;
		base.OnLoad(e);
	}
}
