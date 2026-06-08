using System;

namespace Microsoft.SharePoint;

internal class SPQueryableManageableAppInfo : SPComparableAppInfo, IQueryableAppRelatedInfo, ILicenseExpirationMonitor
{
	public Guid TenantId { get; private set; }

	public Guid ProductId { get; private set; }

	public SPAppLicenseType LicenseType { get; private set; }

	public bool IsLicenseExpired { get; private set; }

	public bool IsTokenExpired { get; private set; }

	public SPQueryableManageableAppInfo(string appName, DateTime appearanceDate, Guid tenantId, Guid productId, SPAppLicenseType licenseType, bool isLicenseExpired, bool isTokenExpired)
		: base(appName, appearanceDate)
	{
		TenantId = tenantId;
		ProductId = productId;
		LicenseType = licenseType;
		IsLicenseExpired = isLicenseExpired;
		IsTokenExpired = isTokenExpired;
	}
}
