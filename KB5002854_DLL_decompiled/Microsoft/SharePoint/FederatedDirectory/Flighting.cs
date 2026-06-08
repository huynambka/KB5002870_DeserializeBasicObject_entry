using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FederatedDirectory;

internal static class Flighting
{
	public static bool IsExpFeatureEnabledForSubscription(ExpFeatureId featureId, SPSiteSubscription subscription, bool logAsNewCode = false)
	{
		bool flag = false;
		try
		{
			if (subscription == null)
			{
				ULS.SendTraceTag(17162378u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsFeatureEnabledForSubscription received a null or empty subscription. Feature: '{0}'.", featureId);
			}
			else
			{
				using (new SPMonitoredScope("IsExpFeatureEnabledForSubscription"))
				{
					KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>("tenant", subscription.Id.ToString());
					VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(keyValuePair);
					IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
					flag = expFeature.Enabled;
					ULS.SendTraceTag(17162379u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "IsExpFeatureEnabledForSubscription checked flight status for a Subscription. Feature: '{0}', Subscription: '{1}', Enabled: '{2}'.", featureId, subscription.Id, flag);
					if (logAsNewCode && flag)
					{
						ULS.SendTraceTag(17162380u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "=== NEW CODE EXECUTING IN THIS SUBSCRIPTION. Feature: '{0}', Subscription: '{1}'.", featureId, subscription.Id);
					}
				}
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(17162381u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsExpFeatureEnabledForSubscription caught an exception checking flight status for Subscription. Feature: '{0}', Subscription: '{1}', Exception: '{2}'.", featureId, (subscription == null) ? "Null" : subscription.Id.ToString(), ex);
		}
		return flag;
	}

	public static bool IsExpFeatureEnabledForSubscriptionId(ExpFeatureId featureId, Guid subscriptionId, bool logAsNewCode = false)
	{
		bool flag = false;
		try
		{
			using (new SPMonitoredScope("IsExpFeatureEnabledForSubscriptionId"))
			{
				KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>("tenant", subscriptionId.ToString());
				VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(keyValuePair);
				IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
				flag = expFeature.Enabled;
				ULS.SendTraceTag(17162382u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "IsExpFeatureEnabledForSubscriptionId checked flight status for a Subscription. Feature: '{0}', Subscription: '{1}', Enabled: '{2}'.", featureId, subscriptionId, flag);
				if (logAsNewCode && flag)
				{
					ULS.SendTraceTag(17162383u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "=== NEW CODE EXECUTING. Feature: '{0}', Subscription: '{1}'.", featureId, subscriptionId);
				}
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(17162384u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsExpFeatureEnabledForSubscriptionId caught an exception checking flight status for subscription. Feature: '{0}', Subscription: '{1}', Exception: '{2}'.", featureId, subscriptionId, ex);
		}
		return flag;
	}

	public static bool IsExpFeatureEnabledOnGlobalSnapshot(ExpFeatureId featureId, bool logAsNewCode = false)
	{
		bool flag = false;
		using (new SPMonitoredScope("FeatureEnabledOnGlobalSnapshot"))
		{
			flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(featureId);
		}
		ULS.SendTraceTag(17162389u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "FeatureEnabledOnGlobalSnapshot checked a flighting flag on the global snapshot. Feature: '{0}' Enabled: '{1}'.", featureId, flag);
		if (logAsNewCode && flag)
		{
			ULS.SendTraceTag(17162390u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "=== NEW CODE EXECUTING IN THIS REQUEST. Feature: '{0}'.", featureId);
		}
		return flag;
	}
}
