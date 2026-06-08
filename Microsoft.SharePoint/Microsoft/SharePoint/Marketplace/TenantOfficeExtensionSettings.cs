using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CC2 RID: 7362
	internal class TenantOfficeExtensionSettings : OfficeExtensionSettingsBase
	{
		// Token: 0x060123AB RID: 74667 RVA: 0x00701AF0 File Offset: 0x006FFCF0
		internal TenantOfficeExtensionSettings(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			this.siteSubscription = siteSubscription;
		}

		// Token: 0x17005894 RID: 22676
		// (get) Token: 0x060123AC RID: 74668 RVA: 0x00701B10 File Offset: 0x006FFD10
		internal SPSiteSubscriptionSettings SiteSubscriptionSettings
		{
			get
			{
				if (this.siteSubscriptionSettings == null)
				{
					this.siteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(this.siteSubscription);
				}
				if (this.siteSubscriptionSettings == null)
				{
					ULS.SendTraceTag(2213473U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot get site subscription settings for the tenant {0}", new object[] { this.siteSubscription.ToString() });
				}
				return this.siteSubscriptionSettings;
			}
		}

		// Token: 0x060123AD RID: 74669 RVA: 0x00701B70 File Offset: 0x006FFD70
		protected override bool GetBooleanProperty(string propertyName, bool defaultValue)
		{
			bool flag = defaultValue;
			if (this.SiteSubscriptionSettings != null && !this.SiteSubscriptionSettings.TryGetProperty(propertyName, out flag))
			{
				flag = defaultValue;
			}
			return flag;
		}

		// Token: 0x060123AE RID: 74670 RVA: 0x00701B9C File Offset: 0x006FFD9C
		protected override void SetProperty(string propertyName, bool value)
		{
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(this.siteSubscription);
			if (properties.ContainsKey(propertyName))
			{
				ULS.SendTraceTag(2213474U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Changed the value of property {0} to {1}", new object[] { propertyName, value });
				properties.SetValue(propertyName, value);
			}
			else
			{
				ULS.SendTraceTag(2213475U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Added a new property {0} with value {1}", new object[] { propertyName, value });
				properties.Add(propertyName, value);
			}
			properties.Update();
		}

		// Token: 0x0400BD83 RID: 48515
		private SPSiteSubscription siteSubscription;

		// Token: 0x0400BD84 RID: 48516
		private SPSiteSubscriptionSettings siteSubscriptionSettings;
	}
}
