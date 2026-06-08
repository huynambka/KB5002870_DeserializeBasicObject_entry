using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038BF RID: 14527
	internal class SPDisplayableEntitledAppInfo : SPQueryableBasicAppInfo, IAppLicenseMarketInfo
	{
		// Token: 0x06021A80 RID: 137856 RVA: 0x00BBD76A File Offset: 0x00BBB96A
		internal SPDisplayableEntitledAppInfo(string appName, DateTime appearanceDate, Guid tenantId, Guid productId, Uri iconUrl, string providerName, string assetId, string contentMarket, string billingMarket, string rawXMLEntitlementToken)
			: base(appName, appearanceDate, tenantId, productId)
		{
			this.IconUrl = iconUrl;
			this.ProviderName = providerName;
			this.AssetId = assetId;
			this.ContentMarket = contentMarket;
			this.BillingMarket = billingMarket;
			this.RawXMLEntitlementToken = rawXMLEntitlementToken;
		}

		// Token: 0x1700A90B RID: 43275
		// (get) Token: 0x06021A81 RID: 137857 RVA: 0x00BBD7A7 File Offset: 0x00BBB9A7
		// (set) Token: 0x06021A82 RID: 137858 RVA: 0x00BBD7AF File Offset: 0x00BBB9AF
		public Uri IconUrl { get; private set; }

		// Token: 0x1700A90C RID: 43276
		// (get) Token: 0x06021A83 RID: 137859 RVA: 0x00BBD7B8 File Offset: 0x00BBB9B8
		// (set) Token: 0x06021A84 RID: 137860 RVA: 0x00BBD7C0 File Offset: 0x00BBB9C0
		public string ProviderName { get; private set; }

		// Token: 0x1700A90D RID: 43277
		// (get) Token: 0x06021A85 RID: 137861 RVA: 0x00BBD7C9 File Offset: 0x00BBB9C9
		// (set) Token: 0x06021A86 RID: 137862 RVA: 0x00BBD7D1 File Offset: 0x00BBB9D1
		public string AssetId { get; private set; }

		// Token: 0x1700A90E RID: 43278
		// (get) Token: 0x06021A87 RID: 137863 RVA: 0x00BBD7DA File Offset: 0x00BBB9DA
		// (set) Token: 0x06021A88 RID: 137864 RVA: 0x00BBD7E2 File Offset: 0x00BBB9E2
		public string ContentMarket { get; private set; }

		// Token: 0x1700A90F RID: 43279
		// (get) Token: 0x06021A89 RID: 137865 RVA: 0x00BBD7EB File Offset: 0x00BBB9EB
		// (set) Token: 0x06021A8A RID: 137866 RVA: 0x00BBD7F3 File Offset: 0x00BBB9F3
		public string BillingMarket { get; private set; }

		// Token: 0x1700A910 RID: 43280
		// (get) Token: 0x06021A8B RID: 137867 RVA: 0x00BBD7FC File Offset: 0x00BBB9FC
		// (set) Token: 0x06021A8C RID: 137868 RVA: 0x00BBD804 File Offset: 0x00BBBA04
		public string RawXMLEntitlementToken { get; private set; }
	}
}
