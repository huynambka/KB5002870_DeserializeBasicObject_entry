using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPTenantCorporateCuratedGallerySettings : SPCorporateCuratedGallerySettingsBase
{
	private SPSiteSubscription siteSubscription;

	private SPSiteSubscriptionSettings siteSubscriptionSettings;

	private SPSiteSubscriptionPropertyCollection properties;

	internal override bool PrerequisitesSatisfied => SPSiteSubscriptionSettingsManager.Local != null;

	internal SPSiteSubscriptionSettings SiteSubscriptionSettings
	{
		get
		{
			if (siteSubscriptionSettings == null)
			{
				siteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			}
			return siteSubscriptionSettings;
		}
	}

	protected SPSiteSubscription SiteSubscription => siteSubscription;

	private SPSiteSubscriptionPropertyCollection Properties
	{
		get
		{
			if (properties == null)
			{
				SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
				properties = localOrThrow.GetProperties(siteSubscription);
			}
			return properties;
		}
	}

	internal SPTenantCorporateCuratedGallerySettings(SPSiteSubscription siteSubscription)
		: base(useSPSiteAdministration: false)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		this.siteSubscription = siteSubscription;
	}

	internal SPTenantCorporateCuratedGallerySettings(SPSite site)
		: base(useSPSiteAdministration: false)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.SiteSubscription == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_SiteSubScriptionIsNull"));
		}
		siteSubscription = site.SiteSubscription;
		base.UrlZone = site.Zone;
	}

	internal SPTenantCorporateCuratedGallerySettings(Guid siteSubscriptionId)
		: base(useSPSiteAdministration: false)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1975813u, ULSCat.msoulscat_WSS_AppMarketplace, "siteSubscriptionId", typeof(ArgumentOutOfRangeException));
		}
		siteSubscription = new SPSiteSubscription(null, siteSubscriptionId, SPFarm.Local);
	}

	internal override void SetProperty(string propertyName, Guid guid)
	{
		if (Properties.ContainsKey(propertyName))
		{
			Properties.SetValue(propertyName, guid);
		}
		else
		{
			Properties.Add(propertyName, guid);
		}
		Properties.Update();
	}

	internal override void SetProperty(string propertyName, string propertyString)
	{
		if (Properties.ContainsKey(propertyName))
		{
			Properties.SetValue(propertyName, propertyString);
		}
		else
		{
			Properties.Add(propertyName, propertyString);
		}
		Properties.Update();
	}

	internal override void RemoveProperty(string propertyName)
	{
		if (Properties.ContainsKey(propertyName))
		{
			Properties.Remove(propertyName);
		}
		Properties.Update();
	}

	internal override Guid GetGuidProperty(string propertyName)
	{
		if (SiteSubscriptionSettings != null && SiteSubscriptionSettings.TryGetProperty(propertyName, out Guid value))
		{
			return value;
		}
		return Guid.Empty;
	}

	internal override string GetStringProperty(string propertyName)
	{
		if (SiteSubscriptionSettings != null && SiteSubscriptionSettings.TryGetProperty(propertyName, out string value))
		{
			return value;
		}
		return string.Empty;
	}

	internal override void OnSettingsUpdated()
	{
		ULS.SendTraceTag(1843679u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery settings for tenant {0} has been updated: {1} = {2}, {3} = {4}.", siteSubscription.ToString(), "__AppCatSiteId", base.HostSiteId, "__AppCatListId", base.CorporateCatalogId);
	}

	internal override void OnSettingsCleaned()
	{
		ULS.SendTraceTag(1843680u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery settings for tenant {0} has been cleaned.", SiteSubscription.ToString());
	}

	internal override bool ValidHostSiteScope(SPSite site, out string errorMessage)
	{
		if (site.SiteSubscription == null || site.SiteSubscription.Id != SiteSubscription.Id)
		{
			ULS.SendTraceTag(2131874u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Site {0} does not belong to the tenant {1}.", site.Url, SiteSubscription.ToString());
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_HostSiteNotInTheCurrentTenant", site.Url);
			return false;
		}
		errorMessage = null;
		return true;
	}

	internal void SetProperty(string propertyName, int value)
	{
		if (Properties.ContainsKey(propertyName))
		{
			Properties.SetValue(propertyName, value);
		}
		else
		{
			Properties.Add(propertyName, value);
		}
		Properties.Update();
	}

	internal int? GetIntegerProperty(string propertyName)
	{
		if (SiteSubscriptionSettings != null && SiteSubscriptionSettings.TryGetProperty(propertyName, out int value))
		{
			return value;
		}
		return null;
	}
}
