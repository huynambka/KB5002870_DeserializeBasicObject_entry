using System;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026E1 RID: 9953
	internal enum ErrorType
	{
		// Token: 0x0400F3C8 RID: 62408
		None,
		// Token: 0x0400F3C9 RID: 62409
		ParseError,
		// Token: 0x0400F3CA RID: 62410
		FunctionNotFoundError,
		// Token: 0x0400F3CB RID: 62411
		PropertyNotFoundError,
		// Token: 0x0400F3CC RID: 62412
		FunctionReturnTypeError,
		// Token: 0x0400F3CD RID: 62413
		TreeCreateError,
		// Token: 0x0400F3CE RID: 62414
		EvaluationError,
		// Token: 0x0400F3CF RID: 62415
		Unexpected = 256
	}
}
