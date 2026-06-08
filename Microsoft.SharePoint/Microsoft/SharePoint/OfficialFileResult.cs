using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001554 RID: 5460
	[SubsetCallableType]
	public enum OfficialFileResult
	{
		// Token: 0x04008CCA RID: 36042
		Success,
		// Token: 0x04008CCB RID: 36043
		MoreInformation,
		// Token: 0x04008CCC RID: 36044
		InvalidConfiguration,
		// Token: 0x04008CCD RID: 36045
		NotFound,
		// Token: 0x04008CCE RID: 36046
		FileRejected,
		// Token: 0x04008CCF RID: 36047
		FileCheckedOut,
		// Token: 0x04008CD0 RID: 36048
		UnknownError,
		// Token: 0x04008CD1 RID: 36049
		InvalidArgument,
		// Token: 0x04008CD2 RID: 36050
		InvalidRouterConfiguration,
		// Token: 0x04008CD3 RID: 36051
		InvalidUser,
		// Token: 0x04008CD4 RID: 36052
		FileMoveFailed,
		// Token: 0x04008CD5 RID: 36053
		FileDeleteAccessDenied,
		// Token: 0x04008CD6 RID: 36054
		ReplaceLinkFailed,
		// Token: 0x04008CD7 RID: 36055
		RepositoryNotFound,
		// Token: 0x04008CD8 RID: 36056
		FileExists
	}
}
