using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FF3 RID: 8179
	internal static class OfficeGraphUtil
	{
		// Token: 0x17006109 RID: 24841
		// (get) Token: 0x060142D1 RID: 82641 RVA: 0x007CF95C File Offset: 0x007CDB5C
		internal static bool IsDocumentSharingEnabledWithDelveLink
		{
			get
			{
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebOneDriveEmailSharing))
				{
					using (new SPMonitoredScope("OfficeGraphUtil-GetIsDocumentSharingEnabledWithDelveLink", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						return OfficeGraphUtil.IsDelveEnabled;
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x1700610A RID: 24842
		// (get) Token: 0x060142D2 RID: 82642 RVA: 0x007CF9B4 File Offset: 0x007CDBB4
		private static bool IsOfficeGraphFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GraphQueryEnabled);
			}
		}

		// Token: 0x1700610B RID: 24843
		// (get) Token: 0x060142D3 RID: 82643 RVA: 0x007CF9C8 File Offset: 0x007CDBC8
		private static bool IsOfficeGraphEnabledByTenantAdmin
		{
			get
			{
				SPSiteSubscriptionSettings siteSubscriptionSettings = OfficeGraphUtil.SiteSubscriptionSettings;
				bool flag;
				return siteSubscriptionSettings != null && (!siteSubscriptionSettings.TryGetProperty("GraphEnabled", out flag) || flag);
			}
		}

		// Token: 0x1700610C RID: 24844
		// (get) Token: 0x060142D4 RID: 82644 RVA: 0x007CF9F4 File Offset: 0x007CDBF4
		private static bool IsDelveEnabled
		{
			get
			{
				if (!OfficeGraphUtil.IsOfficeGraphFlightEnabled)
				{
					ULS.SendTraceTag(7221539U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsOfficeGraphFlightEnabled : false", new object[0]);
					return false;
				}
				if (!OfficeGraphUtil.IsOfficeGraphEnabledByTenantAdmin)
				{
					ULS.SendTraceTag(7221568U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsOfficeGraphEnabledByTenantAdmin : false", new object[0]);
					return false;
				}
				if (!OfficeGraphUtil.IsUserOfficeGraphEnabledInUserSettings)
				{
					ULS.SendTraceTag(7221569U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsUserOfficeGraphEnabledInUserSettings : false", new object[0]);
					return false;
				}
				return true;
			}
		}

		// Token: 0x1700610D RID: 24845
		// (get) Token: 0x060142D5 RID: 82645 RVA: 0x007CFA65 File Offset: 0x007CDC65
		private static bool IsUserOfficeGraphEnabledInUserSettings
		{
			get
			{
				return MySiteUtility.GetOfficeGraphEnabled();
			}
		}

		// Token: 0x1700610E RID: 24846
		// (get) Token: 0x060142D6 RID: 82646 RVA: 0x007CFA6C File Offset: 0x007CDC6C
		private static SPSiteSubscription SiteSubscription
		{
			get
			{
				if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
				{
					return SPContext.Current.SiteSubscription;
				}
				ULS.SendTraceTag(6898443U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscription is null in OfficeGraphUtil", new object[0]);
				SPReliabilityMonitorBase.WriteFailureTag(6898444U, "SPSiteSubscription is null in OfficeGraphUtil", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				return null;
			}
		}

		// Token: 0x1700610F RID: 24847
		// (get) Token: 0x060142D7 RID: 82647 RVA: 0x007CFAD0 File Offset: 0x007CDCD0
		private static SPSiteSubscriptionSettings SiteSubscriptionSettings
		{
			get
			{
				if (OfficeGraphUtil.SiteSubscription != null)
				{
					return SPSiteSubscriptionSettings.GetSettings(SPContext.Current.SiteSubscription);
				}
				ULS.SendTraceTag(6898445U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSettings is null in OfficeGraphUtil", new object[0]);
				SPReliabilityMonitorBase.WriteFailureTag(6898446U, "SPSiteSubscriptionSettings is null in OfficeGraphUtil", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				return null;
			}
		}

		// Token: 0x0400D383 RID: 54147
		private const string GraphEnabledName = "GraphEnabled";
	}
}
