using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E30 RID: 7728
	[ClientCallableType(IsBeta = true, Internal = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public enum SharingStatus
	{
		// Token: 0x0400C7B8 RID: 51128
		Unavailable = -1,
		// Token: 0x0400C7B9 RID: 51129
		Private = 1,
		// Token: 0x0400C7BA RID: 51130
		Shared
	}
}
