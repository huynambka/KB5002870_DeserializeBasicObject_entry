using System;

namespace Microsoft.SharePoint;

internal class SPDisplayableManageableAppInfo : SPQueryableManageableAppInfo, IAppLicenseMarketInfo
{
	public Uri IconUrl { get; private set; }

	public string ProviderName { get; private set; }

	public string AssetId { get; private set; }

	public string ContentMarket { get; private set; }

	public string BillingMarket { get; private set; }

	public string RawXMLEntitlementToken { get; private set; }

	internal SPDisplayableManageableAppInfo(string appName, DateTime appearanceDate, Guid tenantId, Guid productId, SPAppLicenseType licenseType, bool isLicenseExpired, bool isTokenExpired, Uri iconUrl, string providerName, string assetId, string contentMarket, string billingMarket, string rawXMLEntitlementToken)
		: base(appName, appearanceDate, tenantId, productId, licenseType, isLicenseExpired, isTokenExpired)
	{
		IconUrl = iconUrl;
		ProviderName = providerName;
		AssetId = assetId;
		ContentMarket = contentMarket;
		BillingMarket = billingMarket;
		RawXMLEntitlementToken = rawXMLEntitlementToken;
	}
}
