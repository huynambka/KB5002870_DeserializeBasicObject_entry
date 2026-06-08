using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001652 RID: 5714
	[Flags]
	internal enum SPAddWorkItemFlags
	{
		// Token: 0x04009225 RID: 37413
		None = 0,
		// Token: 0x04009226 RID: 37414
		UniqueByItemGuid = 1,
		// Token: 0x04009227 RID: 37415
		UniqueByUserId = 2
	}
}
