using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038C1 RID: 14529
	internal class SPDisplayableManageableAppInfo : SPQueryableManageableAppInfo, IAppLicenseMarketInfo
	{
		// Token: 0x06021A98 RID: 137880 RVA: 0x00BBD894 File Offset: 0x00BBBA94
		internal SPDisplayableManageableAppInfo(string appName, DateTime appearanceDate, Guid tenantId, Guid productId, SPAppLicenseType licenseType, bool isLicenseExpired, bool isTokenExpired, Uri iconUrl, string providerName, string assetId, string contentMarket, string billingMarket, string rawXMLEntitlementToken)
			: base(appName, appearanceDate, tenantId, productId, licenseType, isLicenseExpired, isTokenExpired)
		{
			this.IconUrl = iconUrl;
			this.ProviderName = providerName;
			this.AssetId = assetId;
			this.ContentMarket = contentMarket;
			this.BillingMarket = billingMarket;
			this.RawXMLEntitlementToken = rawXMLEntitlementToken;
		}

		// Token: 0x1700A916 RID: 43286
		// (get) Token: 0x06021A99 RID: 137881 RVA: 0x00BBD8E2 File Offset: 0x00BBBAE2
		// (set) Token: 0x06021A9A RID: 137882 RVA: 0x00BBD8EA File Offset: 0x00BBBAEA
		public Uri IconUrl { get; private set; }

		// Token: 0x1700A917 RID: 43287
		// (get) Token: 0x06021A9B RID: 137883 RVA: 0x00BBD8F3 File Offset: 0x00BBBAF3
		// (set) Token: 0x06021A9C RID: 137884 RVA: 0x00BBD8FB File Offset: 0x00BBBAFB
		public string ProviderName { get; private set; }

		// Token: 0x1700A918 RID: 43288
		// (get) Token: 0x06021A9D RID: 137885 RVA: 0x00BBD904 File Offset: 0x00BBBB04
		// (set) Token: 0x06021A9E RID: 137886 RVA: 0x00BBD90C File Offset: 0x00BBBB0C
		public string AssetId { get; private set; }

		// Token: 0x1700A919 RID: 43289
		// (get) Token: 0x06021A9F RID: 137887 RVA: 0x00BBD915 File Offset: 0x00BBBB15
		// (set) Token: 0x06021AA0 RID: 137888 RVA: 0x00BBD91D File Offset: 0x00BBBB1D
		public string ContentMarket { get; private set; }

		// Token: 0x1700A91A RID: 43290
		// (get) Token: 0x06021AA1 RID: 137889 RVA: 0x00BBD926 File Offset: 0x00BBBB26
		// (set) Token: 0x06021AA2 RID: 137890 RVA: 0x00BBD92E File Offset: 0x00BBBB2E
		public string BillingMarket { get; private set; }

		// Token: 0x1700A91B RID: 43291
		// (get) Token: 0x06021AA3 RID: 137891 RVA: 0x00BBD937 File Offset: 0x00BBBB37
		// (set) Token: 0x06021AA4 RID: 137892 RVA: 0x00BBD93F File Offset: 0x00BBBB3F
		public string RawXMLEntitlementToken { get; private set; }
	}
}
