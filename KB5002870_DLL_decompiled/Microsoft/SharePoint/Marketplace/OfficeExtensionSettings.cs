using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.Marketplace;

internal class OfficeExtensionSettings : OfficeExtensionSettingsBase
{
	private SPWebApplication webApplication;

	private SPFeature settingsFeature;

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

	internal OfficeExtensionSettings(SPWebApplication webApp)
	{
		webApplication = webApp;
	}

	protected override bool GetBooleanProperty(string propertyName, bool defaultValue)
	{
		bool result = defaultValue;
		if (SettingsFeature != null)
		{
			SPFeatureProperty sPFeatureProperty = SettingsFeature.Properties[propertyName];
			if (sPFeatureProperty != null && !string.IsNullOrWhiteSpace(sPFeatureProperty.Value) && !bool.TryParse(sPFeatureProperty.Value, out result))
			{
				result = defaultValue;
			}
		}
		return result;
	}

	protected override void SetProperty(string propertyName, bool value)
	{
		settingsFeature = SPCorporateCuratedGalleryHelper.EnsureSettingsFeature(webApplication);
		SPFeaturePropertyCollection properties = SettingsFeature.Properties;
		SPFeatureProperty sPFeatureProperty = properties[propertyName];
		if (sPFeatureProperty != null)
		{
			properties.Remove(propertyName);
			ULS.SendTraceTag(2213471u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Removed property {0} from the Corporate Curated Gallery feature.", propertyName);
		}
		sPFeatureProperty = new SPFeatureProperty(propertyName, value.ToString());
		properties.Add(sPFeatureProperty);
		ULS.SendTraceTag(2213472u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Added property {0} with value {1} to the property bag of the Corporate Curated Gallery feature.", propertyName, value);
		properties.Update();
	}
}
