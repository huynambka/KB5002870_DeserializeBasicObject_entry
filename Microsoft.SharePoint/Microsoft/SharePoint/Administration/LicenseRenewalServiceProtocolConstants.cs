using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200065D RID: 1629
	internal static class LicenseRenewalServiceProtocolConstants
	{
		// Token: 0x040027C4 RID: 10180
		internal const int RenewalBatchSizeForDB = 1000;

		// Token: 0x040027C5 RID: 10181
		internal const int RenewalBatchSizeForWebService = 100;

		// Token: 0x040027C6 RID: 10182
		internal const int SubsequentRenewalFailureLimit = 5;

		// Token: 0x040027C7 RID: 10183
		internal const string ContentMarketAttributeName = "cm";

		// Token: 0x040027C8 RID: 10184
		internal const string BillingMarketAttributeName = "pm";

		// Token: 0x040027C9 RID: 10185
		internal const string EntitlementTokenAttributeName = "etok";

		// Token: 0x040027CA RID: 10186
		internal const string StatusCodeAttributeName = "status";

		// Token: 0x040027CB RID: 10187
		internal const string AssetIdAttributeName = "assetid";

		// Token: 0x040027CC RID: 10188
		internal const string AssetElementName = "asset";

		// Token: 0x040027CD RID: 10189
		internal static readonly HashSet<int> StatusCodesForDeleteAction = new HashSet<int>();

		// Token: 0x040027CE RID: 10190
		internal static readonly HashSet<int> StatusCodesForPreserveAction = new HashSet<int> { 2, 4, 5, 6, 7, 8 };

		// Token: 0x040027CF RID: 10191
		internal static readonly HashSet<int> StatusCodesForRetryAction = new HashSet<int> { 3, 9, 0 };

		// Token: 0x040027D0 RID: 10192
		internal static readonly string[] RequiredAttributesInAssetElement = new string[] { "pm", "cm", "etok", "status" };
	}
}
