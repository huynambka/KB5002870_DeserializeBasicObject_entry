using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011DB RID: 4571
	[ClientCallableType(ServerTypeId = "9ADF95C7-EC7A-4EA9-B8EE-E75065690B0B", ValueObject = true, IsBeta = true, Name = "FlowSynchronizationStatus")]
	internal enum SPFlowSynchronizationStatus
	{
		// Token: 0x04006B32 RID: 27442
		Success,
		// Token: 0x04006B33 RID: 27443
		NotFound,
		// Token: 0x04006B34 RID: 27444
		Forbidden,
		// Token: 0x04006B35 RID: 27445
		TimeOut,
		// Token: 0x04006B36 RID: 27446
		UnexpectedError,
		// Token: 0x04006B37 RID: 27447
		BadRequest
	}
}
