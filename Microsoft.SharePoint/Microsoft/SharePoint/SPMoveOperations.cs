using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200142E RID: 5166
	[SubsetCallableType]
	[Flags]
	[ClientCallableType(Name = "MoveOperations")]
	public enum SPMoveOperations
	{
		// Token: 0x04008473 RID: 33907
		None = 0,
		// Token: 0x04008474 RID: 33908
		Overwrite = 1,
		// Token: 0x04008475 RID: 33909
		AllowBrokenThickets = 8,
		// Token: 0x04008476 RID: 33910
		BypassApprovePermission = 64
	}
}
