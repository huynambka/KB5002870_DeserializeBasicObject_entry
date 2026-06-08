using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020038B9 RID: 14521
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPAppLicenseWithAppInfo : SPAppLicense
	{
		// Token: 0x06021A6D RID: 137837 RVA: 0x00BBD5CC File Offset: 0x00BBB7CC
		internal SPAppLicenseWithAppInfo(SPLicensedAppInfo licensedAppInfo, Guid licenseId, Guid tenantId, Guid productId, SPAppLicenseType licenseType, string purchaserIdentity, int maxUserCount, int currentUserCount, DateTime expirationDate, OfficeMarketplaceLicenseType omexLicenseType, string assetId, string contentMarket, string billingMarket, bool isTestLicense, bool isTokenExpired, int remainingDays, bool isLicenseExpired, string rawXMLEntitlementToken)
			: base(licenseId, tenantId, productId, licenseType, purchaserIdentity, maxUserCount, currentUserCount, expirationDate, omexLicenseType, assetId, contentMarket, billingMarket, isTestLicense, isTokenExpired, remainingDays, isLicenseExpired, rawXMLEntitlementToken)
		{
			this.LicensedAppInfo = licensedAppInfo;
		}

		// Token: 0x1700A906 RID: 43270
		// (get) Token: 0x06021A6E RID: 137838 RVA: 0x00BBD606 File Offset: 0x00BBB806
		// (set) Token: 0x06021A6F RID: 137839 RVA: 0x00BBD60E File Offset: 0x00BBB80E
		public SPLicensedAppInfo LicensedAppInfo { get; private set; }
	}
}
