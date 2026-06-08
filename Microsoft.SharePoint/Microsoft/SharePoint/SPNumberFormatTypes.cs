using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020013EA RID: 5098
	[SubsetCallableType]
	public enum SPNumberFormatTypes
	{
		// Token: 0x04008317 RID: 33559
		Automatic = -1,
		// Token: 0x04008318 RID: 33560
		NoDecimal,
		// Token: 0x04008319 RID: 33561
		OneDecimal,
		// Token: 0x0400831A RID: 33562
		TwoDecimals,
		// Token: 0x0400831B RID: 33563
		ThreeDecimals,
		// Token: 0x0400831C RID: 33564
		FourDecimals,
		// Token: 0x0400831D RID: 33565
		FiveDecimals
	}
}
