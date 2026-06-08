using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000641 RID: 1601
	internal interface ISPSiteLookupInfo
	{
		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06003F3F RID: 16191
		// (set) Token: 0x06003F40 RID: 16192
		string Path { get; set; }

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06003F41 RID: 16193
		// (set) Token: 0x06003F42 RID: 16194
		Guid SiteId { get; set; }

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06003F43 RID: 16195
		// (set) Token: 0x06003F44 RID: 16196
		Guid DatabaseId { get; set; }

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06003F45 RID: 16197
		// (set) Token: 0x06003F46 RID: 16198
		Guid ApplicationId { get; set; }

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06003F47 RID: 16199
		// (set) Token: 0x06003F48 RID: 16200
		Guid SiteSubscriptionId { get; set; }

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06003F49 RID: 16201
		// (set) Token: 0x06003F4A RID: 16202
		bool HostHeaderIsSiteName { get; set; }

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06003F4B RID: 16203
		// (set) Token: 0x06003F4C RID: 16204
		SPHostHeaderSiteUriScheme HostHeaderSiteUriScheme { get; set; }

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06003F4D RID: 16205
		SPSiteCollectionPropertyCache Cache { get; }

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06003F4E RID: 16206
		// (set) Token: 0x06003F4F RID: 16207
		string AppSiteDomainId { get; set; }

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06003F50 RID: 16208
		// (set) Token: 0x06003F51 RID: 16209
		string SubscriptionName { get; set; }

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06003F52 RID: 16210
		// (set) Token: 0x06003F53 RID: 16211
		string AppSiteDomainPrefix { get; set; }

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06003F54 RID: 16212
		// (set) Token: 0x06003F55 RID: 16213
		List<SPSiteUrl> SiteUrls { get; set; }

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06003F56 RID: 16214
		// (set) Token: 0x06003F57 RID: 16215
		string RedirectUrl { get; set; }
	}
}
