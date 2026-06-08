using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal static class LicenseRenewalServiceProtocolConstants
{
	internal const int RenewalBatchSizeForDB = 1000;

	internal const int RenewalBatchSizeForWebService = 100;

	internal const int SubsequentRenewalFailureLimit = 5;

	internal const string ContentMarketAttributeName = "cm";

	internal const string BillingMarketAttributeName = "pm";

	internal const string EntitlementTokenAttributeName = "etok";

	internal const string StatusCodeAttributeName = "status";

	internal const string AssetIdAttributeName = "assetid";

	internal const string AssetElementName = "asset";

	internal static readonly HashSet<int> StatusCodesForDeleteAction = new HashSet<int>();

	internal static readonly HashSet<int> StatusCodesForPreserveAction = new HashSet<int> { 2, 4, 5, 6, 7, 8 };

	internal static readonly HashSet<int> StatusCodesForRetryAction = new HashSet<int> { 3, 9, 0 };

	internal static readonly string[] RequiredAttributesInAssetElement = new string[4] { "pm", "cm", "etok", "status" };
}
