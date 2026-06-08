using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPAppLicenseWithAppInfo : SPAppLicense
{
	public SPLicensedAppInfo LicensedAppInfo { get; private set; }

	internal SPAppLicenseWithAppInfo(SPLicensedAppInfo licensedAppInfo, Guid licenseId, Guid tenantId, Guid productId, SPAppLicenseType licenseType, string purchaserIdentity, int maxUserCount, int currentUserCount, DateTime expirationDate, OfficeMarketplaceLicenseType omexLicenseType, string assetId, string contentMarket, string billingMarket, bool isTestLicense, bool isTokenExpired, int remainingDays, bool isLicenseExpired, string rawXMLEntitlementToken)
		: base(licenseId, tenantId, productId, licenseType, purchaserIdentity, maxUserCount, currentUserCount, expirationDate, omexLicenseType, assetId, contentMarket, billingMarket, isTestLicense, isTokenExpired, remainingDays, isLicenseExpired, rawXMLEntitlementToken)
	{
		LicensedAppInfo = licensedAppInfo;
	}
}
