using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FF8 RID: 4088
	internal static class SPApplicationFeatureManager
	{
		// Token: 0x0600A5ED RID: 42477 RVA: 0x00437AA0 File Offset: 0x00435CA0
		internal static SPWeb GetSPWeb()
		{
			SPWeb spweb = null;
			try
			{
				if (SPContext.IsCurrentContextInitialized && SPContext.Current != null)
				{
					spweb = SPContext.Current.Web;
				}
				else
				{
					ULS.SendTraceTag(7680456U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPContext is null.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7680457U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Failed to get SPWeb. Exception Message: {0}.", new object[] { ex.ToString() });
			}
			ULS.SendTraceTag(7680458U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Returning SPWeb is null: '{0}'", new object[] { null == spweb });
			return spweb;
		}

		// Token: 0x0600A5EE RID: 42478 RVA: 0x00437B48 File Offset: 0x00435D48
		internal static bool IsOfficeClientADALDisabled()
		{
			bool flag = false;
			SPWeb spweb = SPApplicationFeatureManager.GetSPWeb();
			if (spweb != null && spweb.SiteSubscriptionSettingsCache.IsEnabled)
			{
				flag = spweb.SiteSubscriptionSettingsCache.OfficeClientADALDisabled;
				ULS.SendTraceTag(7680459U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Getting 'OfficeClientADALDisabled' property from site subscription settings, Value: '{0}'. Web Id: '{1}', Site Id: '{2}'.", new object[]
				{
					flag,
					spweb.ID,
					spweb.Site.ID
				});
			}
			return flag;
		}

		// Token: 0x04005FC3 RID: 24515
		internal const string OfficeClientADALDisabled = "OfficeClientADALDisabled";

		// Token: 0x04005FC4 RID: 24516
		internal const string OfficeClientADALDisabledSuspendedFeatureAlias = "730110709";
	}
}
