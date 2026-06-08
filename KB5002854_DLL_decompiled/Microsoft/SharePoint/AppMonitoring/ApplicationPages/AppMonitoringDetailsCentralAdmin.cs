using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AppMonitoringDetailsCentralAdmin : AppMonitoringDetailsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		string text = ((Control)(object)this).Context.Request.RawUrl.ToUpperInvariant();
		if (!text.StartsWith("/_admin/", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(18655386u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMonitoring, (ULSTraceLevel)20, "AppMonitoringDetailsCentralAdmin:OnLoad requested path does not belong to admin");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentCulture, "AdminVs401Message", new object[0])));
		}
		ValidateCurrentCentralAdmin();
		if (!base.IsAppDetailsPage)
		{
			siteId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)(object)this).Request, "SiteId");
			webId = AppMonPagesUtil.ProcessQueryStringGuidParameter(((Page)(object)this).Request, "WebId");
		}
		else
		{
			tenantId = Guid.Empty;
		}
		base.OnLoad(e);
	}
}
