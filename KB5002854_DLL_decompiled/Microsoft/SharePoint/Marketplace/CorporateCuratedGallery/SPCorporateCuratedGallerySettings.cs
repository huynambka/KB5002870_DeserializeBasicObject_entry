using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPCorporateCuratedGallerySettings : SPCorporateCuratedGallerySettingsBase
{
	private SPFeature settingsFeature;

	private SPWebApplication webApplication;

	internal SPFeature SettingsFeature
	{
		get
		{
			if (settingsFeature == null)
			{
				settingsFeature = webApplication.Features[GuidConstants.CorporateCuratedGallerySettingsFeatureID];
			}
			return settingsFeature;
		}
	}

	internal override bool PrerequisitesSatisfied => SettingsFeature != null;

	internal SPCorporateCuratedGallerySettings(Guid webApplicationId)
		: this(SPConfigurationDatabase.Local.GetObject(webApplicationId) as SPWebApplication)
	{
	}

	internal SPCorporateCuratedGallerySettings(SPWebApplication webApp)
		: this(webApp, useSPSiteAdministration: false)
	{
	}

	internal SPCorporateCuratedGallerySettings(SPWebApplication webApp, bool useSPSiteAdministration)
		: base(useSPSiteAdministration)
	{
		if (webApp == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1975812u, ULSCat.msoulscat_WSS_AppMarketplace, "webApp", typeof(ArgumentNullException));
		}
		webApplication = webApp;
	}

	internal override void SetProperty(string propertyName, Guid propertyValue)
	{
		SetProperty(propertyName, propertyValue.ToString());
	}

	internal override void SetProperty(string propertyName, string propertyValue)
	{
		if (SettingsFeature != null)
		{
			SPFeaturePropertyCollection properties = SettingsFeature.Properties;
			SPFeatureProperty sPFeatureProperty = properties[propertyName];
			if (sPFeatureProperty != null)
			{
				properties.Remove(propertyName);
			}
			sPFeatureProperty = new SPFeatureProperty(propertyName, propertyValue);
			properties.Add(sPFeatureProperty);
			properties.Update();
			return;
		}
		ULS.SendTraceTag(407689u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The Corporate Curated Gallery Settings feature is not activated on web application {0}.", webApplication.GetResponseUri(SPUrlZone.Default));
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_SettingsFeatureNotActivated", webApplication.Name));
	}

	internal override void RemoveProperty(string propertyName)
	{
		if (SettingsFeature != null)
		{
			SPFeaturePropertyCollection properties = SettingsFeature.Properties;
			SPFeatureProperty sPFeatureProperty = properties[propertyName];
			if (sPFeatureProperty != null)
			{
				properties.Remove(propertyName);
				properties.Update();
			}
		}
	}

	internal override Guid GetGuidProperty(string propertyName)
	{
		string stringProperty = GetStringProperty(propertyName);
		if (Guid.TryParse(stringProperty, out var result))
		{
			return result;
		}
		return Guid.Empty;
	}

	internal override string GetStringProperty(string propertyName)
	{
		if (SettingsFeature != null)
		{
			SPFeatureProperty sPFeatureProperty = SettingsFeature.Properties[propertyName];
			if (sPFeatureProperty != null)
			{
				return sPFeatureProperty.Value;
			}
			return string.Empty;
		}
		ULS.SendTraceTag(407690u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The Corporate Curated Gallery Settings feature is not activated on current web application {0}.", webApplication.Name);
		return string.Empty;
	}

	internal override void OnSettingsUpdated()
	{
		ULS.SendTraceTag(1843676u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery settings for web application {0} has been updated: {1} = {2}, {3} = {4}.", webApplication.Name, "__AppCatSiteId", base.HostSiteId, "__AppCatListId", base.CorporateCatalogId);
	}

	internal override void OnSettingsCleaned()
	{
		ULS.SendTraceTag(1843677u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery settings for web application {0} has been cleaned.", webApplication.Name);
	}

	internal override bool ValidHostSiteScope(SPSite site, out string errorMessage)
	{
		if (site.WebApplication.Id != webApplication.Id)
		{
			ULS.SendTraceTag(2131873u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Site {0} does not belong to the web application {1}.", site.Url, webApplication.Name);
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_HostSiteNotInTheCurrentWebApplication", site.Url, webApplication.Name);
			return false;
		}
		errorMessage = null;
		return true;
	}
}
