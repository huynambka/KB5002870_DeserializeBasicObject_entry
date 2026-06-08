using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationServices;

internal static class SPApplicationFeatureManager
{
	internal const string OfficeClientADALDisabled = "OfficeClientADALDisabled";

	internal const string OfficeClientADALDisabledSuspendedFeatureAlias = "730110709";

	internal static SPWeb GetSPWeb()
	{
		SPWeb sPWeb = null;
		try
		{
			if (SPContext.IsCurrentContextInitialized && SPContext.Current != null)
			{
				sPWeb = SPContext.Current.Web;
			}
			else
			{
				ULS.SendTraceTag(7680456u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPContext is null.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7680457u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Failed to get SPWeb. Exception Message: {0}.", ex.ToString());
		}
		ULS.SendTraceTag(7680458u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Returning SPWeb is null: '{0}'", null == sPWeb);
		return sPWeb;
	}

	internal static bool IsOfficeClientADALDisabled()
	{
		bool flag = false;
		SPWeb sPWeb = GetSPWeb();
		if (sPWeb != null && sPWeb.SiteSubscriptionSettingsCache.IsEnabled)
		{
			flag = sPWeb.SiteSubscriptionSettingsCache.OfficeClientADALDisabled;
			ULS.SendTraceTag(7680459u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Getting 'OfficeClientADALDisabled' property from site subscription settings, Value: '{0}'. Web Id: '{1}', Site Id: '{2}'.", flag, sPWeb.ID, sPWeb.Site.ID);
		}
		return flag;
	}
}
