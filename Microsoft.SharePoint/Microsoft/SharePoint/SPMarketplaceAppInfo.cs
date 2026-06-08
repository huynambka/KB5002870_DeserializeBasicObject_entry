using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038C5 RID: 14533
	internal sealed class SPMarketplaceAppInfo
	{
		// Token: 0x06021AB8 RID: 137912 RVA: 0x00BBDA5E File Offset: 0x00BBBC5E
		internal SPMarketplaceAppInfo(Guid tenantId, Guid productId, string appName, string assetId, string contentMarket)
		{
			this.TenantId = tenantId;
			this.ProductId = productId;
			this.AppName = appName;
			this.AssetId = assetId;
			this.ContentMarket = contentMarket;
		}

		// Token: 0x1700A925 RID: 43301
		// (get) Token: 0x06021AB9 RID: 137913 RVA: 0x00BBDA8B File Offset: 0x00BBBC8B
		// (set) Token: 0x06021ABA RID: 137914 RVA: 0x00BBDA93 File Offset: 0x00BBBC93
		internal Guid TenantId { get; private set; }

		// Token: 0x1700A926 RID: 43302
		// (get) Token: 0x06021ABB RID: 137915 RVA: 0x00BBDA9C File Offset: 0x00BBBC9C
		// (set) Token: 0x06021ABC RID: 137916 RVA: 0x00BBDAA4 File Offset: 0x00BBBCA4
		internal Guid ProductId { get; private set; }

		// Token: 0x1700A927 RID: 43303
		// (get) Token: 0x06021ABD RID: 137917 RVA: 0x00BBDAAD File Offset: 0x00BBBCAD
		// (set) Token: 0x06021ABE RID: 137918 RVA: 0x00BBDAB5 File Offset: 0x00BBBCB5
		internal string AppName { get; private set; }

		// Token: 0x1700A928 RID: 43304
		// (get) Token: 0x06021ABF RID: 137919 RVA: 0x00BBDABE File Offset: 0x00BBBCBE
		// (set) Token: 0x06021AC0 RID: 137920 RVA: 0x00BBDAC6 File Offset: 0x00BBBCC6
		internal string AssetId { get; private set; }

		// Token: 0x1700A929 RID: 43305
		// (get) Token: 0x06021AC1 RID: 137921 RVA: 0x00BBDACF File Offset: 0x00BBBCCF
		// (set) Token: 0x06021AC2 RID: 137922 RVA: 0x00BBDAD7 File Offset: 0x00BBBCD7
		internal string ContentMarket { get; private set; }
	}
}
