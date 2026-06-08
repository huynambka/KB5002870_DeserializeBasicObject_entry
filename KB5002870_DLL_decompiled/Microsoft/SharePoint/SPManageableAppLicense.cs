using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPManageableAppLicense : SPAppLicenseWithAppInfo, IQueryableAppRelatedInfo
{
	public SPAppLicenseRights AppLicenseRights { get; private set; }

	public string PurchaserSPIdentity { get; private set; }

	public new Guid TenantId => tenantId;

	public new Guid ProductId => productId;

	internal SPManageableAppLicense(Guid licenseId, Guid tenantId, Guid productId, SPAppLicenseType licenseType, string purchaserIdentity, string purchaserSPIdentity, int maxUserCount, int currentUserCount, DateTime expirationDate, SPLicensedAppInfo licensedAppInfo, SPAppLicenseRights appLicenseRights, OfficeMarketplaceLicenseType omexLicenseType, string assetId, string contentMarket, string billingMarket, bool isTestLicense, bool isTokenExpired, int remainingDays, bool isLicenseExpired, string rawXMLEntitlementToken)
		: base(licensedAppInfo, licenseId, tenantId, productId, licenseType, purchaserIdentity, maxUserCount, currentUserCount, expirationDate, omexLicenseType, assetId, contentMarket, billingMarket, isTestLicense, isTokenExpired, remainingDays, isLicenseExpired, rawXMLEntitlementToken)
	{
		AppLicenseRights = appLicenseRights;
		PurchaserSPIdentity = purchaserSPIdentity;
	}
}
