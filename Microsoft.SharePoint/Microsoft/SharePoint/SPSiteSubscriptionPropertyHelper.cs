using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020015C8 RID: 5576
	internal static class SPSiteSubscriptionPropertyHelper
	{
		// Token: 0x0600E3BA RID: 58298 RVA: 0x0059865C File Offset: 0x0059685C
		public static bool GetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, string propertyName, out bool propertyValue, bool? useCachedValues = null)
		{
			propertyValue = false;
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings spsiteSubscriptionSettings = ((useCachedValues != null) ? SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues.Value) : SPSiteSubscriptionSettings.GetSettings(siteSubscription));
				if (spsiteSubscriptionSettings != null)
				{
					return spsiteSubscriptionSettings.TryGetProperty(propertyName, out propertyValue);
				}
				SPSiteSubscriptionPropertyHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Error while retrieving property {0} from site subscription {1}. Site subscription settings not found.", new object[] { propertyName, siteSubscription.Id }));
			}
			else
			{
				SPSiteSubscriptionPropertyHelper.LogErrorMessage("Site subscription for the current tenant does not exist.");
			}
			return false;
		}

		// Token: 0x0600E3BB RID: 58299 RVA: 0x005986D8 File Offset: 0x005968D8
		public static void SetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, string propertyName, bool propertyValue)
		{
			if (siteSubscription == null)
			{
				SPSiteSubscriptionPropertyHelper.LogErrorMessage("Site subscription for the current tenant does not exist.");
				return;
			}
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (local != null)
			{
				SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
				properties.SetValue(propertyName, propertyValue);
				properties.Update();
				return;
			}
			SPSiteSubscriptionPropertyHelper.LogErrorMessage("Site subscription settings manager is not available.");
		}

		// Token: 0x0600E3BC RID: 58300 RVA: 0x00598720 File Offset: 0x00596920
		public static bool GetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, string propertyName, out string propertyValue)
		{
			propertyValue = null;
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (settings != null)
				{
					return settings.TryGetProperty(propertyName, out propertyValue);
				}
				SPSiteSubscriptionPropertyHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Error while retrieving property {0} from site subscription {1}. Site subscription settings not found.", new object[] { propertyName, siteSubscription.Id }));
			}
			else
			{
				SPSiteSubscriptionPropertyHelper.LogErrorMessage("Site subscription for the current tenant does not exist.");
			}
			return false;
		}

		// Token: 0x0600E3BD RID: 58301 RVA: 0x00598784 File Offset: 0x00596984
		public static void SetSiteSubscriptionPropertyOrThrow(SPSiteSubscription siteSubscription, string propertyName, string propertyValue)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Site subscription settings manager is not available.");
			}
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
			properties.SetValue(propertyName, propertyValue);
			properties.Update();
		}

		// Token: 0x0600E3BE RID: 58302 RVA: 0x005987CC File Offset: 0x005969CC
		public static void RemoveSiteSubscriptionProperty(SPSiteSubscription siteSubscription, string propertyName, bool throwOnError = false)
		{
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
				if (local != null)
				{
					SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
					if (properties.ContainsKey(propertyName))
					{
						properties.Remove(propertyName);
						properties.Update();
						return;
					}
				}
				else
				{
					SPSiteSubscriptionPropertyHelper.LogErrorMessage("Site subscription settings manager is not available.");
					if (throwOnError)
					{
						throw new InvalidOperationException("Site subscription settings manager is not available.");
					}
				}
			}
			else
			{
				SPSiteSubscriptionPropertyHelper.LogErrorMessage("Site subscription for the current tenant does not exist.");
				if (throwOnError)
				{
					throw new ArgumentNullException("siteSubscription");
				}
			}
		}

		// Token: 0x0600E3BF RID: 58303 RVA: 0x00598835 File Offset: 0x00596A35
		public static void RemoveSiteSubscriptionPropertyOrThrow(SPSiteSubscription siteSubscription, string propertyName)
		{
			SPSiteSubscriptionPropertyHelper.RemoveSiteSubscriptionProperty(siteSubscription, propertyName, true);
		}

		// Token: 0x0600E3C0 RID: 58304 RVA: 0x0059883F File Offset: 0x00596A3F
		private static void LogErrorMessage(string message)
		{
			ULS.SendTraceTag(4764054U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, message);
		}
	}
}
