using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CC1 RID: 7361
	internal class OfficeExtensionSettings : OfficeExtensionSettingsBase
	{
		// Token: 0x060123A7 RID: 74663 RVA: 0x007019C6 File Offset: 0x006FFBC6
		internal OfficeExtensionSettings(SPWebApplication webApp)
		{
			this.webApplication = webApp;
		}

		// Token: 0x17005893 RID: 22675
		// (get) Token: 0x060123A8 RID: 74664 RVA: 0x007019D5 File Offset: 0x006FFBD5
		internal SPFeature SettingsFeature
		{
			get
			{
				if (this.settingsFeature == null)
				{
					this.settingsFeature = this.webApplication.Features[GuidConstants.CorporateCuratedGallerySettingsFeatureID];
				}
				return this.settingsFeature;
			}
		}

		// Token: 0x060123A9 RID: 74665 RVA: 0x00701A00 File Offset: 0x006FFC00
		protected override bool GetBooleanProperty(string propertyName, bool defaultValue)
		{
			bool flag = defaultValue;
			if (this.SettingsFeature != null)
			{
				SPFeatureProperty spfeatureProperty = this.SettingsFeature.Properties[propertyName];
				if (spfeatureProperty != null && !string.IsNullOrWhiteSpace(spfeatureProperty.Value) && !bool.TryParse(spfeatureProperty.Value, out flag))
				{
					flag = defaultValue;
				}
			}
			return flag;
		}

		// Token: 0x060123AA RID: 74666 RVA: 0x00701A4C File Offset: 0x006FFC4C
		protected override void SetProperty(string propertyName, bool value)
		{
			this.settingsFeature = SPCorporateCuratedGalleryHelper.EnsureSettingsFeature(this.webApplication);
			SPFeaturePropertyCollection properties = this.SettingsFeature.Properties;
			SPFeatureProperty spfeatureProperty = properties[propertyName];
			if (spfeatureProperty != null)
			{
				properties.Remove(propertyName);
				ULS.SendTraceTag(2213471U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Removed property {0} from the Corporate Curated Gallery feature.", new object[] { propertyName });
			}
			spfeatureProperty = new SPFeatureProperty(propertyName, value.ToString());
			properties.Add(spfeatureProperty);
			ULS.SendTraceTag(2213472U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Added property {0} with value {1} to the property bag of the Corporate Curated Gallery feature.", new object[] { propertyName, value });
			properties.Update();
		}

		// Token: 0x0400BD81 RID: 48513
		private SPWebApplication webApplication;

		// Token: 0x0400BD82 RID: 48514
		private SPFeature settingsFeature;
	}
}
