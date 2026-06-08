using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CBB RID: 7355
	internal class SPTenantCorporateCuratedGallerySettings : SPCorporateCuratedGallerySettingsBase
	{
		// Token: 0x06012380 RID: 74624 RVA: 0x00700F4C File Offset: 0x006FF14C
		internal SPTenantCorporateCuratedGallerySettings(SPSiteSubscription siteSubscription)
			: base(false)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			this.siteSubscription = siteSubscription;
		}

		// Token: 0x06012381 RID: 74625 RVA: 0x00700F6C File Offset: 0x006FF16C
		internal SPTenantCorporateCuratedGallerySettings(SPSite site)
			: base(false)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (site.SiteSubscription == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_SiteSubScriptionIsNull", new object[0]));
			}
			this.siteSubscription = site.SiteSubscription;
			base.UrlZone = site.Zone;
		}

		// Token: 0x06012382 RID: 74626 RVA: 0x00700FCC File Offset: 0x006FF1CC
		internal SPTenantCorporateCuratedGallerySettings(Guid siteSubscriptionId)
			: base(false)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1975813U, ULSCat.msoulscat_WSS_AppMarketplace, "siteSubscriptionId", typeof(ArgumentOutOfRangeException));
			}
			this.siteSubscription = new SPSiteSubscription(null, siteSubscriptionId, SPFarm.Local);
		}

		// Token: 0x06012383 RID: 74627 RVA: 0x0070101D File Offset: 0x006FF21D
		internal override void SetProperty(string propertyName, Guid guid)
		{
			if (this.Properties.ContainsKey(propertyName))
			{
				this.Properties.SetValue(propertyName, guid);
			}
			else
			{
				this.Properties.Add(propertyName, guid);
			}
			this.Properties.Update();
		}

		// Token: 0x06012384 RID: 74628 RVA: 0x00701054 File Offset: 0x006FF254
		internal override void SetProperty(string propertyName, string propertyString)
		{
			if (this.Properties.ContainsKey(propertyName))
			{
				this.Properties.SetValue(propertyName, propertyString);
			}
			else
			{
				this.Properties.Add(propertyName, propertyString);
			}
			this.Properties.Update();
		}

		// Token: 0x06012385 RID: 74629 RVA: 0x0070108B File Offset: 0x006FF28B
		internal override void RemoveProperty(string propertyName)
		{
			if (this.Properties.ContainsKey(propertyName))
			{
				this.Properties.Remove(propertyName);
			}
			this.Properties.Update();
		}

		// Token: 0x06012386 RID: 74630 RVA: 0x007010B4 File Offset: 0x006FF2B4
		internal override Guid GetGuidProperty(string propertyName)
		{
			Guid guid;
			if (this.SiteSubscriptionSettings != null && this.SiteSubscriptionSettings.TryGetProperty(propertyName, out guid))
			{
				return guid;
			}
			return Guid.Empty;
		}

		// Token: 0x06012387 RID: 74631 RVA: 0x007010E0 File Offset: 0x006FF2E0
		internal override string GetStringProperty(string propertyName)
		{
			string text;
			if (this.SiteSubscriptionSettings != null && this.SiteSubscriptionSettings.TryGetProperty(propertyName, out text))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x1700588B RID: 22667
		// (get) Token: 0x06012388 RID: 74632 RVA: 0x0070110C File Offset: 0x006FF30C
		internal override bool PrerequisitesSatisfied
		{
			get
			{
				return SPSiteSubscriptionSettingsManager.Local != null;
			}
		}

		// Token: 0x06012389 RID: 74633 RVA: 0x0070111C File Offset: 0x006FF31C
		internal override void OnSettingsUpdated()
		{
			ULS.SendTraceTag(1843679U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery settings for tenant {0} has been updated: {1} = {2}, {3} = {4}.", new object[]
			{
				this.siteSubscription.ToString(),
				"__AppCatSiteId",
				base.HostSiteId,
				"__AppCatListId",
				base.CorporateCatalogId
			});
		}

		// Token: 0x0601238A RID: 74634 RVA: 0x00701184 File Offset: 0x006FF384
		internal override void OnSettingsCleaned()
		{
			ULS.SendTraceTag(1843680U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Corporate Curated Gallery settings for tenant {0} has been cleaned.", new object[] { this.SiteSubscription.ToString() });
		}

		// Token: 0x0601238B RID: 74635 RVA: 0x007011C0 File Offset: 0x006FF3C0
		internal override bool ValidHostSiteScope(SPSite site, out string errorMessage)
		{
			if (site.SiteSubscription == null || site.SiteSubscription.Id != this.SiteSubscription.Id)
			{
				ULS.SendTraceTag(2131874U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Site {0} does not belong to the tenant {1}.", new object[]
				{
					site.Url,
					this.SiteSubscription.ToString()
				});
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_HostSiteNotInTheCurrentTenant", new object[] { site.Url });
				return false;
			}
			errorMessage = null;
			return true;
		}

		// Token: 0x0601238C RID: 74636 RVA: 0x0070124F File Offset: 0x006FF44F
		internal void SetProperty(string propertyName, int value)
		{
			if (this.Properties.ContainsKey(propertyName))
			{
				this.Properties.SetValue(propertyName, value);
			}
			else
			{
				this.Properties.Add(propertyName, value);
			}
			this.Properties.Update();
		}

		// Token: 0x0601238D RID: 74637 RVA: 0x00701288 File Offset: 0x006FF488
		internal int? GetIntegerProperty(string propertyName)
		{
			int num;
			if (this.SiteSubscriptionSettings != null && this.SiteSubscriptionSettings.TryGetProperty(propertyName, out num))
			{
				return new int?(num);
			}
			return null;
		}

		// Token: 0x1700588C RID: 22668
		// (get) Token: 0x0601238E RID: 74638 RVA: 0x007012BD File Offset: 0x006FF4BD
		internal SPSiteSubscriptionSettings SiteSubscriptionSettings
		{
			get
			{
				if (this.siteSubscriptionSettings == null)
				{
					this.siteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(this.siteSubscription);
				}
				return this.siteSubscriptionSettings;
			}
		}

		// Token: 0x1700588D RID: 22669
		// (get) Token: 0x0601238F RID: 74639 RVA: 0x007012DE File Offset: 0x006FF4DE
		protected SPSiteSubscription SiteSubscription
		{
			get
			{
				return this.siteSubscription;
			}
		}

		// Token: 0x1700588E RID: 22670
		// (get) Token: 0x06012390 RID: 74640 RVA: 0x007012E8 File Offset: 0x006FF4E8
		private SPSiteSubscriptionPropertyCollection Properties
		{
			get
			{
				if (this.properties == null)
				{
					SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
					this.properties = localOrThrow.GetProperties(this.siteSubscription);
				}
				return this.properties;
			}
		}

		// Token: 0x0400BD77 RID: 48503
		private SPSiteSubscription siteSubscription;

		// Token: 0x0400BD78 RID: 48504
		private SPSiteSubscriptionSettings siteSubscriptionSettings;

		// Token: 0x0400BD79 RID: 48505
		private SPSiteSubscriptionPropertyCollection properties;
	}
}
