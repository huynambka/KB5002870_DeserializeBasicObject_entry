using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FederatedDirectory
{
	// Token: 0x02001A9B RID: 6811
	internal static class Flighting
	{
		// Token: 0x0601106C RID: 69740 RVA: 0x0069658C File Offset: 0x0069478C
		public static bool IsExpFeatureEnabledForSubscription(ExpFeatureId featureId, SPSiteSubscription subscription, bool logAsNewCode = false)
		{
			bool flag = false;
			try
			{
				if (subscription == null)
				{
					ULS.SendTraceTag(17162378U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsFeatureEnabledForSubscription received a null or empty subscription. Feature: '{0}'.", new object[] { featureId });
				}
				else
				{
					using (new SPMonitoredScope("IsExpFeatureEnabledForSubscription"))
					{
						KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>("tenant", subscription.Id.ToString());
						VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[] { keyValuePair });
						IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
						flag = expFeature.Enabled;
						ULS.SendTraceTag(17162379U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "IsExpFeatureEnabledForSubscription checked flight status for a Subscription. Feature: '{0}', Subscription: '{1}', Enabled: '{2}'.", new object[] { featureId, subscription.Id, flag });
						if (logAsNewCode && flag)
						{
							ULS.SendTraceTag(17162380U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "=== NEW CODE EXECUTING IN THIS SUBSCRIPTION. Feature: '{0}', Subscription: '{1}'.", new object[] { featureId, subscription.Id });
						}
					}
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(17162381U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsExpFeatureEnabledForSubscription caught an exception checking flight status for Subscription. Feature: '{0}', Subscription: '{1}', Exception: '{2}'.", new object[]
				{
					featureId,
					(subscription == null) ? "Null" : subscription.Id.ToString(),
					ex
				});
			}
			return flag;
		}

		// Token: 0x0601106D RID: 69741 RVA: 0x00696730 File Offset: 0x00694930
		public static bool IsExpFeatureEnabledForSubscriptionId(ExpFeatureId featureId, Guid subscriptionId, bool logAsNewCode = false)
		{
			bool flag = false;
			try
			{
				using (new SPMonitoredScope("IsExpFeatureEnabledForSubscriptionId"))
				{
					KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>("tenant", subscriptionId.ToString());
					VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[] { keyValuePair });
					IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
					flag = expFeature.Enabled;
					ULS.SendTraceTag(17162382U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "IsExpFeatureEnabledForSubscriptionId checked flight status for a Subscription. Feature: '{0}', Subscription: '{1}', Enabled: '{2}'.", new object[] { featureId, subscriptionId, flag });
					if (logAsNewCode && flag)
					{
						ULS.SendTraceTag(17162383U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "=== NEW CODE EXECUTING. Feature: '{0}', Subscription: '{1}'.", new object[] { featureId, subscriptionId });
					}
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(17162384U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsExpFeatureEnabledForSubscriptionId caught an exception checking flight status for subscription. Feature: '{0}', Subscription: '{1}', Exception: '{2}'.", new object[] { featureId, subscriptionId, ex });
			}
			return flag;
		}

		// Token: 0x0601106E RID: 69742 RVA: 0x0069687C File Offset: 0x00694A7C
		public static bool IsExpFeatureEnabledOnGlobalSnapshot(ExpFeatureId featureId, bool logAsNewCode = false)
		{
			bool flag = false;
			using (new SPMonitoredScope("FeatureEnabledOnGlobalSnapshot"))
			{
				flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(featureId);
			}
			ULS.SendTraceTag(17162389U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "FeatureEnabledOnGlobalSnapshot checked a flighting flag on the global snapshot. Feature: '{0}' Enabled: '{1}'.", new object[] { featureId, flag });
			if (logAsNewCode && flag)
			{
				ULS.SendTraceTag(17162390U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "=== NEW CODE EXECUTING IN THIS REQUEST. Feature: '{0}'.", new object[] { featureId });
			}
			return flag;
		}
	}
}
