using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200215C RID: 8540
	internal enum WikiParseState
	{
		// Token: 0x0400D969 RID: 55657
		Outside,
		// Token: 0x0400D96A RID: 55658
		OutsideOneBracket,
		// Token: 0x0400D96B RID: 55659
		Inside,
		// Token: 0x0400D96C RID: 55660
		InsideOneBracket,
		// Token: 0x0400D96D RID: 55661
		Target,
		// Token: 0x0400D96E RID: 55662
		TargetOneBracket,
		// Token: 0x0400D96F RID: 55663
		Display,
		// Token: 0x0400D970 RID: 55664
		DisplayOneBracket
	}
}
