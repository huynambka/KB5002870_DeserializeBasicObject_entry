using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D0 RID: 5072
	internal enum SPFeatureDependencyErrorBehavior
	{
		// Token: 0x040082B9 RID: 33465
		Uninitialized,
		// Token: 0x040082BA RID: 33466
		ThrowOnFirstError,
		// Token: 0x040082BB RID: 33467
		CollectAllErrorsAndWarn,
		// Token: 0x040082BC RID: 33468
		IgnoreAllErrors
	}
}
