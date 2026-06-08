using System;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026E6 RID: 9958
	internal enum AstValueTypeInformation
	{
		// Token: 0x0400F417 RID: 62487
		Undefined,
		// Token: 0x0400F418 RID: 62488
		Number,
		// Token: 0x0400F419 RID: 62489
		String,
		// Token: 0x0400F41A RID: 62490
		Boolean = 4,
		// Token: 0x0400F41B RID: 62491
		Error = 8,
		// Token: 0x0400F41C RID: 62492
		Date = 16,
		// Token: 0x0400F41D RID: 62493
		TypeMask = 31,
		// Token: 0x0400F41E RID: 62494
		MultipleTypes = 32768,
		// Token: 0x0400F41F RID: 62495
		MultipleTypesMask = 32799
	}
}
