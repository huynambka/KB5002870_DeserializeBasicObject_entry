using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E46 RID: 7750
	[ClientCallableType(IsBeta = true)]
	internal enum SharingOperationStatusCode
	{
		// Token: 0x0400C829 RID: 51241
		CompletedSuccessfully,
		// Token: 0x0400C82A RID: 51242
		AccessRequestsQueued,
		// Token: 0x0400C82B RID: 51243
		NoResolvedUsers = -1,
		// Token: 0x0400C82C RID: 51244
		AccessDenied = -2,
		// Token: 0x0400C82D RID: 51245
		CrossSiteRequestNotSupported = -3,
		// Token: 0x0400C82E RID: 51246
		UnknowError = -4,
		// Token: 0x0400C82F RID: 51247
		EmailBodyTooLong = -5,
		// Token: 0x0400C830 RID: 51248
		ListUniqueScopesExceeded = -6,
		// Token: 0x0400C831 RID: 51249
		CapabilityDisabled = -7,
		// Token: 0x0400C832 RID: 51250
		ObjectNotSupported = -8,
		// Token: 0x0400C833 RID: 51251
		NestedGroupsNotSupported = -9,
		// Token: 0x0400C834 RID: 51252
		QuotaExceeded = -10,
		// Token: 0x0400C835 RID: 51253
		InvalidValue = -11,
		// Token: 0x0400C836 RID: 51254
		UserDoesNotExist = -12,
		// Token: 0x0400C837 RID: 51255
		TooManyChildItemsWithUniqueScopes = -13
	}
}
