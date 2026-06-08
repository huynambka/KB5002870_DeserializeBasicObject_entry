using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038C6 RID: 14534
	internal sealed class SPSiteSubscriptionAutoHostedAppLicenseInfo
	{
		// Token: 0x1700A92A RID: 43306
		// (get) Token: 0x06021AC3 RID: 137923 RVA: 0x00BBDAE0 File Offset: 0x00BBBCE0
		// (set) Token: 0x06021AC4 RID: 137924 RVA: 0x00BBDAE8 File Offset: 0x00BBBCE8
		public Guid SiteSubscriptionId { get; set; }

		// Token: 0x1700A92B RID: 43307
		// (get) Token: 0x06021AC5 RID: 137925 RVA: 0x00BBDAF1 File Offset: 0x00BBBCF1
		// (set) Token: 0x06021AC6 RID: 137926 RVA: 0x00BBDAF9 File Offset: 0x00BBBCF9
		public double AppHostingLicenseQuota { get; set; }

		// Token: 0x1700A92C RID: 43308
		// (get) Token: 0x06021AC7 RID: 137927 RVA: 0x00BBDB02 File Offset: 0x00BBBD02
		// (set) Token: 0x06021AC8 RID: 137928 RVA: 0x00BBDB0A File Offset: 0x00BBBD0A
		public double AutohostedAppInstanceCountQuota { get; set; }

		// Token: 0x1700A92D RID: 43309
		// (get) Token: 0x06021AC9 RID: 137929 RVA: 0x00BBDB13 File Offset: 0x00BBBD13
		// (set) Token: 0x06021ACA RID: 137930 RVA: 0x00BBDB1B File Offset: 0x00BBBD1B
		public int CurrentAutohostedAppInstanceCount { get; set; }

		// Token: 0x06021ACB RID: 137931 RVA: 0x00BBDB24 File Offset: 0x00BBBD24
		internal SPSiteSubscriptionAutoHostedAppLicenseInfo(Guid siteSubscriptionId, double apphostingLicenseQuota, double autohostedAppInstanceCountQuota, int currentAutohostedAppInstanceCount)
		{
			this.SiteSubscriptionId = siteSubscriptionId;
			this.AppHostingLicenseQuota = apphostingLicenseQuota;
			this.AutohostedAppInstanceCountQuota = autohostedAppInstanceCountQuota;
			this.CurrentAutohostedAppInstanceCount = ((currentAutohostedAppInstanceCount < 0) ? 0 : currentAutohostedAppInstanceCount);
		}
	}
}
