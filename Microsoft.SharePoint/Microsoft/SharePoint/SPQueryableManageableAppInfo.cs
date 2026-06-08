using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038C0 RID: 14528
	internal class SPQueryableManageableAppInfo : SPComparableAppInfo, IQueryableAppRelatedInfo, ILicenseExpirationMonitor
	{
		// Token: 0x06021A8D RID: 137869 RVA: 0x00BBD80D File Offset: 0x00BBBA0D
		public SPQueryableManageableAppInfo(string appName, DateTime appearanceDate, Guid tenantId, Guid productId, SPAppLicenseType licenseType, bool isLicenseExpired, bool isTokenExpired)
			: base(appName, appearanceDate)
		{
			this.TenantId = tenantId;
			this.ProductId = productId;
			this.LicenseType = licenseType;
			this.IsLicenseExpired = isLicenseExpired;
			this.IsTokenExpired = isTokenExpired;
		}

		// Token: 0x1700A911 RID: 43281
		// (get) Token: 0x06021A8E RID: 137870 RVA: 0x00BBD83E File Offset: 0x00BBBA3E
		// (set) Token: 0x06021A8F RID: 137871 RVA: 0x00BBD846 File Offset: 0x00BBBA46
		public Guid TenantId { get; private set; }

		// Token: 0x1700A912 RID: 43282
		// (get) Token: 0x06021A90 RID: 137872 RVA: 0x00BBD84F File Offset: 0x00BBBA4F
		// (set) Token: 0x06021A91 RID: 137873 RVA: 0x00BBD857 File Offset: 0x00BBBA57
		public Guid ProductId { get; private set; }

		// Token: 0x1700A913 RID: 43283
		// (get) Token: 0x06021A92 RID: 137874 RVA: 0x00BBD860 File Offset: 0x00BBBA60
		// (set) Token: 0x06021A93 RID: 137875 RVA: 0x00BBD868 File Offset: 0x00BBBA68
		public SPAppLicenseType LicenseType { get; private set; }

		// Token: 0x1700A914 RID: 43284
		// (get) Token: 0x06021A94 RID: 137876 RVA: 0x00BBD871 File Offset: 0x00BBBA71
		// (set) Token: 0x06021A95 RID: 137877 RVA: 0x00BBD879 File Offset: 0x00BBBA79
		public bool IsLicenseExpired { get; private set; }

		// Token: 0x1700A915 RID: 43285
		// (get) Token: 0x06021A96 RID: 137878 RVA: 0x00BBD882 File Offset: 0x00BBBA82
		// (set) Token: 0x06021A97 RID: 137879 RVA: 0x00BBD88A File Offset: 0x00BBBA8A
		public bool IsTokenExpired { get; private set; }
	}
}
