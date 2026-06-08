using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020038C3 RID: 14531
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPManageableAppLicense : SPAppLicenseWithAppInfo, IQueryableAppRelatedInfo
	{
		// Token: 0x06021AB1 RID: 137905 RVA: 0x00BBD9E8 File Offset: 0x00BBBBE8
		internal SPManageableAppLicense(Guid licenseId, Guid tenantId, Guid productId, SPAppLicenseType licenseType, string purchaserIdentity, string purchaserSPIdentity, int maxUserCount, int currentUserCount, DateTime expirationDate, SPLicensedAppInfo licensedAppInfo, SPAppLicenseRights appLicenseRights, OfficeMarketplaceLicenseType omexLicenseType, string assetId, string contentMarket, string billingMarket, bool isTestLicense, bool isTokenExpired, int remainingDays, bool isLicenseExpired, string rawXMLEntitlementToken)
			: base(licensedAppInfo, licenseId, tenantId, productId, licenseType, purchaserIdentity, maxUserCount, currentUserCount, expirationDate, omexLicenseType, assetId, contentMarket, billingMarket, isTestLicense, isTokenExpired, remainingDays, isLicenseExpired, rawXMLEntitlementToken)
		{
			this.AppLicenseRights = appLicenseRights;
			this.PurchaserSPIdentity = purchaserSPIdentity;
		}

		// Token: 0x1700A921 RID: 43297
		// (get) Token: 0x06021AB2 RID: 137906 RVA: 0x00BBDA2C File Offset: 0x00BBBC2C
		// (set) Token: 0x06021AB3 RID: 137907 RVA: 0x00BBDA34 File Offset: 0x00BBBC34
		public SPAppLicenseRights AppLicenseRights { get; private set; }

		// Token: 0x1700A922 RID: 43298
		// (get) Token: 0x06021AB4 RID: 137908 RVA: 0x00BBDA3D File Offset: 0x00BBBC3D
		// (set) Token: 0x06021AB5 RID: 137909 RVA: 0x00BBDA45 File Offset: 0x00BBBC45
		public string PurchaserSPIdentity { get; private set; }

		// Token: 0x1700A923 RID: 43299
		// (get) Token: 0x06021AB6 RID: 137910 RVA: 0x00BBDA4E File Offset: 0x00BBBC4E
		public new Guid TenantId
		{
			get
			{
				return this.tenantId;
			}
		}

		// Token: 0x1700A924 RID: 43300
		// (get) Token: 0x06021AB7 RID: 137911 RVA: 0x00BBDA56 File Offset: 0x00BBBC56
		public new Guid ProductId
		{
			get
			{
				return this.productId;
			}
		}
	}
}
