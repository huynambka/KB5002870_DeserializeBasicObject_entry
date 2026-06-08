using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E6 RID: 5094
	internal enum SPDataCompOp
	{
		// Token: 0x04008305 RID: 33541
		None,
		// Token: 0x04008306 RID: 33542
		BeginsWith,
		// Token: 0x04008307 RID: 33543
		Contains,
		// Token: 0x04008308 RID: 33544
		Eq = 4,
		// Token: 0x04008309 RID: 33545
		Geq = 8,
		// Token: 0x0400830A RID: 33546
		Gt = 15,
		// Token: 0x0400830B RID: 33547
		Leq,
		// Token: 0x0400830C RID: 33548
		Lt = 32,
		// Token: 0x0400830D RID: 33549
		Neq = 64,
		// Token: 0x0400830E RID: 33550
		DateRangesOverlap = 128,
		// Token: 0x0400830F RID: 33551
		IsNotNull = 240,
		// Token: 0x04008310 RID: 33552
		IsNull = 256
	}
}
