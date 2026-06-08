using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001759 RID: 5977
	[ClientCallableType(ServerTypeId = "{E9A11C41-0667-4C14-A4A5-E0D6CF67F6FA}", IsBeta = true)]
	public sealed class TenantSettings
	{
		// Token: 0x0600F7BE RID: 63422 RVA: 0x0060A9B3 File Offset: 0x00608BB3
		private TenantSettings(SPSite site)
		{
			this.m_site = site;
		}

		// Token: 0x17004C90 RID: 19600
		// (get) Token: 0x0600F7BF RID: 63423 RVA: 0x0060A9C4 File Offset: 0x00608BC4
		[ClientCallable]
		public static TenantSettings Current
		{
			get
			{
				TenantSettings tenantSettings = SPThreadContext.Items["TenantSettings_Key"] as TenantSettings;
				if (tenantSettings == null)
				{
					tenantSettings = new TenantSettings(SPContext.Current.Site);
					SPThreadContext.Items["TenantSettings_Key"] = tenantSettings;
				}
				return tenantSettings;
			}
		}

		// Token: 0x17004C91 RID: 19601
		// (get) Token: 0x0600F7C0 RID: 63424 RVA: 0x0060AA0C File Offset: 0x00608C0C
		[ClientCallable]
		public string CorporateCatalogUrl
		{
			get
			{
				SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(this.m_site);
				string text = null;
				if (settings.HostSiteFullUrl != null)
				{
					text = settings.HostSiteFullUrl.ToString();
				}
				return text;
			}
		}

		// Token: 0x040099E4 RID: 39396
		private const string TenantSettings_Key = "TenantSettings_Key";

		// Token: 0x040099E5 RID: 39397
		private SPSite m_site;
	}
}
