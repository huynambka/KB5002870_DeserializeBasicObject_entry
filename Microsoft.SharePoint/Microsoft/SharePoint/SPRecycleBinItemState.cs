using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015D3 RID: 5587
	[SubsetCallableType]
	[ClientCallableType(Name = "RecycleBinItemState")]
	public enum SPRecycleBinItemState
	{
		// Token: 0x04008F6D RID: 36717
		[ClientCallable(Name = "None")]
		InvalidStage,
		// Token: 0x04008F6E RID: 36718
		FirstStageRecycleBin,
		// Token: 0x04008F6F RID: 36719
		SecondStageRecycleBin
	}
}
