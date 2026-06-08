using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200148F RID: 5263
	[ClientCallableType(IsBeta = true, Name = "FlowPermissionLevel", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal enum SPFlowPermissionLevel
	{
		// Token: 0x040086C1 RID: 34497
		None,
		// Token: 0x040086C2 RID: 34498
		CanInvoke,
		// Token: 0x040086C3 RID: 34499
		CanEdit
	}
}
