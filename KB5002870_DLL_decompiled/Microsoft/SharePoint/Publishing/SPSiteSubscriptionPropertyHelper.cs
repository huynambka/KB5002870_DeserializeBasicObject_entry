using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

internal static class SPSiteSubscriptionPropertyHelper
{
	public static bool GetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, string propertyName, out bool propertyValue, bool? useCachedValues = null)
	{
		propertyValue = false;
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings val = (useCachedValues.HasValue ? SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues.Value) : SPSiteSubscriptionSettings.GetSettings(siteSubscription));
			if (val != null)
			{
				if (val.TryGetProperty(propertyName, ref propertyValue))
				{
					return true;
				}
				return false;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Error while retrieving property {0} from site subscription {1}. Site subscription settings not found.", new object[2] { propertyName, siteSubscription.Id }));
		}
		else
		{
			LogErrorMessage("Site subscription for the current tenant does not exist.");
		}
		return false;
	}

	public static void SetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, string propertyName, bool propertyValue)
	{
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (local != null)
			{
				SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
				properties.SetValue(propertyName, propertyValue);
				((SPSiteSubscriptionSettingsObject)properties).Update();
			}
			else
			{
				LogErrorMessage("Site subscription settings manager is not available.");
			}
		}
		else
		{
			LogErrorMessage("Site subscription for the current tenant does not exist.");
		}
	}

	public static bool GetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, string propertyName, out string propertyValue)
	{
		propertyValue = null;
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (settings != null)
			{
				if (settings.TryGetProperty(propertyName, ref propertyValue))
				{
					return true;
				}
				return false;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Error while retrieving property {0} from site subscription {1}. Site subscription settings not found.", new object[2] { propertyName, siteSubscription.Id }));
		}
		else
		{
			LogErrorMessage("Site subscription for the current tenant does not exist.");
		}
		return false;
	}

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
		((SPSiteSubscriptionSettingsObject)properties).Update();
	}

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
					((SPSiteSubscriptionSettingsObject)properties).Update();
				}
			}
			else
			{
				LogErrorMessage("Site subscription settings manager is not available.");
				if (throwOnError)
				{
					throw new InvalidOperationException("Site subscription settings manager is not available.");
				}
			}
		}
		else
		{
			LogErrorMessage("Site subscription for the current tenant does not exist.");
			if (throwOnError)
			{
				throw new ArgumentNullException("siteSubscription");
			}
		}
	}

	public static void RemoveSiteSubscriptionPropertyOrThrow(SPSiteSubscription siteSubscription, string propertyName)
	{
		RemoveSiteSubscriptionProperty(siteSubscription, propertyName, throwOnError: true);
	}

	private static void LogErrorMessage(string message)
	{
		ULS.SendTraceTag(4764053u, ULSCat.msoulscat_SPS_Administration, ULSTraceLevel.Unexpected, message);
	}
}
