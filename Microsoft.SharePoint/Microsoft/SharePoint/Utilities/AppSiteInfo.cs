using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002150 RID: 8528
	internal class AppSiteInfo
	{
		// Token: 0x06014DD6 RID: 85462 RVA: 0x0080A0E5 File Offset: 0x008082E5
		internal AppSiteInfo(Guid siteId, string subscriptionName, string appSiteDomainId)
		{
			this.SiteId = siteId;
			this.SubscriptionName = subscriptionName;
			this.AppSiteDomainId = appSiteDomainId;
		}

		// Token: 0x17006417 RID: 25623
		// (get) Token: 0x06014DD7 RID: 85463 RVA: 0x0080A102 File Offset: 0x00808302
		// (set) Token: 0x06014DD8 RID: 85464 RVA: 0x0080A10A File Offset: 0x0080830A
		internal Guid SiteId { get; private set; }

		// Token: 0x17006418 RID: 25624
		// (get) Token: 0x06014DD9 RID: 85465 RVA: 0x0080A113 File Offset: 0x00808313
		// (set) Token: 0x06014DDA RID: 85466 RVA: 0x0080A11B File Offset: 0x0080831B
		internal string SubscriptionName { get; private set; }

		// Token: 0x17006419 RID: 25625
		// (get) Token: 0x06014DDB RID: 85467 RVA: 0x0080A124 File Offset: 0x00808324
		// (set) Token: 0x06014DDC RID: 85468 RVA: 0x0080A12C File Offset: 0x0080832C
		internal string AppSiteDomainId { get; private set; }
	}
}
