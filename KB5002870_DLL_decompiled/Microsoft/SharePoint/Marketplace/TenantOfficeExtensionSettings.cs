using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace;

internal class TenantOfficeExtensionSettings : OfficeExtensionSettingsBase
{
	private SPSiteSubscription siteSubscription;

	private SPSiteSubscriptionSettings siteSubscriptionSettings;

	internal SPSiteSubscriptionSettings SiteSubscriptionSettings
	{
		get
		{
			if (siteSubscriptionSettings == null)
			{
				siteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			}
			if (siteSubscriptionSettings == null)
			{
				ULS.SendTraceTag(2213473u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot get site subscription settings for the tenant {0}", siteSubscription.ToString());
			}
			return siteSubscriptionSettings;
		}
	}

	internal TenantOfficeExtensionSettings(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		this.siteSubscription = siteSubscription;
	}

	protected override bool GetBooleanProperty(string propertyName, bool defaultValue)
	{
		bool value = defaultValue;
		if (SiteSubscriptionSettings != null && !SiteSubscriptionSettings.TryGetProperty(propertyName, out value))
		{
			value = defaultValue;
		}
		return value;
	}

	protected override void SetProperty(string propertyName, bool value)
	{
		SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
		SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(siteSubscription);
		if (properties.ContainsKey(propertyName))
		{
			ULS.SendTraceTag(2213474u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Changed the value of property {0} to {1}", propertyName, value);
			properties.SetValue(propertyName, value);
		}
		else
		{
			ULS.SendTraceTag(2213475u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Added a new property {0} with value {1}", propertyName, value);
			properties.Add(propertyName, value);
		}
		properties.Update();
	}
}
