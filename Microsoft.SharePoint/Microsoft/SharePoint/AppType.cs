using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001283 RID: 4739
	[ClientCallableType]
	internal enum AppType
	{
		// Token: 0x04006EB1 RID: 28337
		Doclib,
		// Token: 0x04006EB2 RID: 28338
		List,
		// Token: 0x04006EB3 RID: 28339
		Tenant,
		// Token: 0x04006EB4 RID: 28340
		Instance,
		// Token: 0x04006EB5 RID: 28341
		Feature,
		// Token: 0x04006EB6 RID: 28342
		CommonList
	}
}
