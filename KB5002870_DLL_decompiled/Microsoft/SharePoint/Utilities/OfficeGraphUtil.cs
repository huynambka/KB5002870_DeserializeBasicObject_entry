using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities;

internal static class OfficeGraphUtil
{
	private const string GraphEnabledName = "GraphEnabled";

	internal static bool IsDocumentSharingEnabledWithDelveLink
	{
		get
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebOneDriveEmailSharing))
			{
				using (new SPMonitoredScope("OfficeGraphUtil-GetIsDocumentSharingEnabledWithDelveLink", TraceSeverity.Medium))
				{
					return IsDelveEnabled;
				}
			}
			return false;
		}
	}

	private static bool IsOfficeGraphFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GraphQueryEnabled);

	private static bool IsOfficeGraphEnabledByTenantAdmin
	{
		get
		{
			SPSiteSubscriptionSettings siteSubscriptionSettings = SiteSubscriptionSettings;
			if (siteSubscriptionSettings != null)
			{
				if (siteSubscriptionSettings.TryGetProperty("GraphEnabled", out bool value))
				{
					return value;
				}
				return true;
			}
			return false;
		}
	}

	private static bool IsDelveEnabled
	{
		get
		{
			if (!IsOfficeGraphFlightEnabled)
			{
				ULS.SendTraceTag(7221539u, (ULSCat)0, (ULSTraceLevel)50, "IsOfficeGraphFlightEnabled : false", new object[0]);
				return false;
			}
			if (!IsOfficeGraphEnabledByTenantAdmin)
			{
				ULS.SendTraceTag(7221568u, (ULSCat)0, (ULSTraceLevel)50, "IsOfficeGraphEnabledByTenantAdmin : false", new object[0]);
				return false;
			}
			if (!IsUserOfficeGraphEnabledInUserSettings)
			{
				ULS.SendTraceTag(7221569u, (ULSCat)0, (ULSTraceLevel)50, "IsUserOfficeGraphEnabledInUserSettings : false", new object[0]);
				return false;
			}
			return true;
		}
	}

	private static bool IsUserOfficeGraphEnabledInUserSettings => MySiteUtility.GetOfficeGraphEnabled();

	private static SPSiteSubscription SiteSubscription
	{
		get
		{
			if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
			{
				return SPContext.Current.SiteSubscription;
			}
			ULS.SendTraceTag(6898443u, (ULSCat)0, (ULSTraceLevel)10, "SPSiteSubscription is null in OfficeGraphUtil", new object[0]);
			SPReliabilityMonitorBase.WriteFailureTag(6898444u, "SPSiteSubscription is null in OfficeGraphUtil");
			return null;
		}
	}

	private static SPSiteSubscriptionSettings SiteSubscriptionSettings
	{
		get
		{
			if (SiteSubscription != null)
			{
				return SPSiteSubscriptionSettings.GetSettings(SPContext.Current.SiteSubscription);
			}
			ULS.SendTraceTag(6898445u, (ULSCat)0, (ULSTraceLevel)10, "SPSiteSubscriptionSettings is null in OfficeGraphUtil", new object[0]);
			SPReliabilityMonitorBase.WriteFailureTag(6898446u, "SPSiteSubscriptionSettings is null in OfficeGraphUtil");
			return null;
		}
	}
}
