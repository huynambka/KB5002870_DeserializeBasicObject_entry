using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001431 RID: 5169
	[ClientCallableType(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[Flags]
	public enum SPOpenBinaryOptions
	{
		// Token: 0x04008484 RID: 33924
		None = 0,
		// Token: 0x04008485 RID: 33925
		Unprotected = 2,
		// Token: 0x04008486 RID: 33926
		SkipVirusScan = 4,
		// Token: 0x04008487 RID: 33927
		MinimizeProcessing = 1
	}
}
