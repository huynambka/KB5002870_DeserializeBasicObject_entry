using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002092 RID: 8338
	[ClientCallableType(Name = "SpotlightResultCode", ServerTypeId = "467a3c1c-934b-4d8b-a493-890a3b8d1ca2", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal enum SPSpotlightResultCode
	{
		// Token: 0x0400D635 RID: 54837
		Success,
		// Token: 0x0400D636 RID: 54838
		FolderDoesNotExist,
		// Token: 0x0400D637 RID: 54839
		ItemDoesNotExist,
		// Token: 0x0400D638 RID: 54840
		TooManyItems,
		// Token: 0x0400D639 RID: 54841
		ItemNotInSpotlight,
		// Token: 0x0400D63A RID: 54842
		InvalidArgument,
		// Token: 0x0400D63B RID: 54843
		ServerError
	}
}
