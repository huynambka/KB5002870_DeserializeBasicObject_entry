using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011D6 RID: 4566
	[ClientCallableType(ServerTypeId = "E7D01AE2-75DB-4CA6-87A3-B8A22CB85FBB", ValueObject = true, IsBeta = true, Name = "VisualizationAppSynchronizationStatus")]
	internal enum SPVisualizationAppSynchronizationStatus
	{
		// Token: 0x04006B21 RID: 27425
		Success,
		// Token: 0x04006B22 RID: 27426
		NotFound,
		// Token: 0x04006B23 RID: 27427
		Forbidden,
		// Token: 0x04006B24 RID: 27428
		TimeOut,
		// Token: 0x04006B25 RID: 27429
		UnexpectedError,
		// Token: 0x04006B26 RID: 27430
		BadRequest
	}
}
