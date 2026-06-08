using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038BE RID: 14526
	internal class SPQueryableBasicAppInfo : SPComparableAppInfo, IQueryableAppRelatedInfo
	{
		// Token: 0x06021A7B RID: 137851 RVA: 0x00BBD72F File Offset: 0x00BBB92F
		public SPQueryableBasicAppInfo(string appName, DateTime appearanceDate, Guid tenantId, Guid productId)
			: base(appName, appearanceDate)
		{
			this.TenantId = tenantId;
			this.ProductId = productId;
		}

		// Token: 0x1700A909 RID: 43273
		// (get) Token: 0x06021A7C RID: 137852 RVA: 0x00BBD748 File Offset: 0x00BBB948
		// (set) Token: 0x06021A7D RID: 137853 RVA: 0x00BBD750 File Offset: 0x00BBB950
		public Guid TenantId { get; private set; }

		// Token: 0x1700A90A RID: 43274
		// (get) Token: 0x06021A7E RID: 137854 RVA: 0x00BBD759 File Offset: 0x00BBB959
		// (set) Token: 0x06021A7F RID: 137855 RVA: 0x00BBD761 File Offset: 0x00BBB961
		public Guid ProductId { get; private set; }
	}
}
