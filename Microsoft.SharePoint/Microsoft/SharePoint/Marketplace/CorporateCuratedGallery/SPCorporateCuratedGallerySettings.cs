using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CAC RID: 7340
	internal class SPCorporateCuratedGallerySettings : SPCorporateCuratedGallerySettingsBase
	{
		// Token: 0x060122F2 RID: 74482 RVA: 0x006FDE6C File Offset: 0x006FC06C
		internal SPCorporateCuratedGallerySettings(Guid webApplicationId)
			: this(SPConfigurationDatabase.Local.GetObject(webApplicationId) as SPWebApplication)
		{
		}

		// Token: 0x060122F3 RID: 74483 RVA: 0x006FDE84 File Offset: 0x006FC084
		internal SPCorporateCuratedGallerySettings(SPWebApplication webApp)
			: this(webApp, false)
		{
		}

		// Token: 0x060122F4 RID: 74484 RVA: 0x006FDE8E File Offset: 0x006FC08E
		internal SPCorporateCuratedGallerySettings(SPWebApplication webApp, bool useSPSiteAdministration)
			: base(useSPSiteAdministration)
		{
			if (webApp == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1975812U, ULSCat.msoulscat_WSS_AppMarketplace, "webApp", typeof(ArgumentNullException));
			}
			this.webApplication = webApp;
		}

		// Token: 0x17005869 RID: 22633
		// (get) Token: 0x060122F5 RID: 74485 RVA: 0x006FDEC5 File Offset: 0x006FC0C5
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

		// Token: 0x060122F6 RID: 74486 RVA: 0x006FDEF0 File Offset: 0x006FC0F0
		internal override void SetProperty(string propertyName, Guid propertyValue)
		{
			this.SetProperty(propertyName, propertyValue.ToString());
		}

		// Token: 0x060122F7 RID: 74487 RVA: 0x006FDF08 File Offset: 0x006FC108
		internal override void SetProperty(string propertyName, string propertyValue)
		{
			if (this.SettingsFeature != null)
			{
				SPFeaturePropertyCollection properties = this.SettingsFeature.Properties;
				SPFeatureProperty spfeatureProperty = properties[propertyName];
				if (spfeatureProperty != null)
				{
					properties.Remove(propertyName);
				}
				spfeatureProperty = new SPFeatureProperty(propertyName, propertyValue);
				properties.Add(spfeatureProperty);
				properties.Update();
				return;
			}
			ULS.SendTraceTag(407689U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The Corporate Curated Gallery Settings feature is not activated on web application {0}.", new object[] { this.webApplication.GetResponseUri(SPUrlZone.Default) });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_SettingsFeatureNotActivated", new object[] { this.webApplication.Name }));
		}

		// Token: 0x060122F8 RID: 74488 RVA: 0x006FDFA8 File Offset: 0x006FC1A8
		internal override void RemoveProperty(string propertyName)
		{
			if (this.SettingsFeature != null)
			{
				SPFeaturePropertyCollection properties = this.SettingsFeature.Properties;
				SPFeatureProperty spfeatureProperty = properties[propertyName];
				if (spfeatureProperty != null)
				{
					properties.Remove(propertyName);
					properties.Update();
				}
			}
		}

		// Token: 0x060122F9 RID: 74489 RVA: 0x006FDFE4 File Offset: 0x006FC1E4
		internal override Guid GetGuidProperty(string propertyName)
		{
			string stringProperty = this.GetStringProperty(propertyName);
			Guid guid;
			if (Guid.TryParse(stringProperty, out guid))
			{
				return guid;
			}
			return Guid.Empty;
		}

		// Token: 0x060122FA RID: 74490 RVA: 0x006FE00C File Offset: 0x006FC20C
		internal override string GetStringProperty(string propertyName)
		{
			if (this.SettingsFeature == null)
			{
				ULS.SendTraceTag(407690U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The Corporate Curated Gallery Settings feature is not activated on current web application {0}.", new object[] { this.webApplication.Name });
				return string.Empty;
			}
			SPFeatureProperty spfeatureProperty = this.SettingsFeature.Properties[propertyName];
			if (spfeatureProperty != null)
			{
				return spfeatureProperty.Value;
			}
			return string.Empty;
		}

		// Token: 0x1700586A RID: 22634
		// (get) Token: 0x060122FB RID: 74491 RVA: 0x006FE074 File Offset: 0x006FC274
		internal override bool PrerequisitesSatisfied
		{
			get
			{
				return this.SettingsFeature != null;
			}
		}

		// Token: 0x060122FC RID: 74492 RVA: 0x006FE084 File Offset: 0x006FC284
		internal override void OnSettingsUpdated()
		{
			ULS.SendTraceTag(1843676U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery settings for web application {0} has been updated: {1} = {2}, {3} = {4}.", new object[]
			{
				this.webApplication.Name,
				"__AppCatSiteId",
				base.HostSiteId,
				"__AppCatListId",
				base.CorporateCatalogId
			});
		}

		// Token: 0x060122FD RID: 74493 RVA: 0x006FE0EC File Offset: 0x006FC2EC
		internal override void OnSettingsCleaned()
		{
			ULS.SendTraceTag(1843677U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery settings for web application {0} has been cleaned.", new object[] { this.webApplication.Name });
		}

		// Token: 0x060122FE RID: 74494 RVA: 0x006FE128 File Offset: 0x006FC328
		internal override bool ValidHostSiteScope(SPSite site, out string errorMessage)
		{
			if (site.WebApplication.Id != this.webApplication.Id)
			{
				ULS.SendTraceTag(2131873U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Site {0} does not belong to the web application {1}.", new object[]
				{
					site.Url,
					this.webApplication.Name
				});
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_HostSiteNotInTheCurrentWebApplication", new object[]
				{
					site.Url,
					this.webApplication.Name
				});
				return false;
			}
			errorMessage = null;
			return true;
		}

		// Token: 0x0400BD20 RID: 48416
		private SPFeature settingsFeature;

		// Token: 0x0400BD21 RID: 48417
		private SPWebApplication webApplication;
	}
}
