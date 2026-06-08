using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015D6 RID: 5590
	[SubsetCallableType]
	[ClientCallableType(Name = "RecycleBinOrderBy")]
	public enum SPRecycleBinOrderBy
	{
		// Token: 0x04008F9D RID: 36765
		Min,
		// Token: 0x04008F9E RID: 36766
		[ClientCallable(Name = "DefaultOrderBy")]
		Default = 0,
		// Token: 0x04008F9F RID: 36767
		Title = 0,
		// Token: 0x04008FA0 RID: 36768
		DirName,
		// Token: 0x04008FA1 RID: 36769
		Author,
		// Token: 0x04008FA2 RID: 36770
		DeletedDate,
		// Token: 0x04008FA3 RID: 36771
		Size,
		// Token: 0x04008FA4 RID: 36772
		DeletedBy,
		// Token: 0x04008FA5 RID: 36773
		None,
		// Token: 0x04008FA6 RID: 36774
		Max = 6
	}
}
