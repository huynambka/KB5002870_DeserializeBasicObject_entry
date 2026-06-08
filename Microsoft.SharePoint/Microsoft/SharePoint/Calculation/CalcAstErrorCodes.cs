using System;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026E2 RID: 9954
	internal enum CalcAstErrorCodes
	{
		// Token: 0x0400F3D1 RID: 62417
		Unknown = -1,
		// Token: 0x0400F3D2 RID: 62418
		Ok,
		// Token: 0x0400F3D3 RID: 62419
		ParseMissingFirstEqualSign,
		// Token: 0x0400F3D4 RID: 62420
		ParseFmlaTooLong,
		// Token: 0x0400F3D5 RID: 62421
		ParseExpectedToken,
		// Token: 0x0400F3D6 RID: 62422
		ParseUnexpectedToken,
		// Token: 0x0400F3D7 RID: 62423
		ParseIllegalToken,
		// Token: 0x0400F3D8 RID: 62424
		ParseNoInput,
		// Token: 0x0400F3D9 RID: 62425
		ParseTooMuchInput,
		// Token: 0x0400F3DA RID: 62426
		ParseTooFewArgs,
		// Token: 0x0400F3DB RID: 62427
		ParseTooManyArgs,
		// Token: 0x0400F3DC RID: 62428
		ParseUnterminatedString,
		// Token: 0x0400F3DD RID: 62429
		ParseInvalidName,
		// Token: 0x0400F3DE RID: 62430
		ParseInvalidError,
		// Token: 0x0400F3DF RID: 62431
		ParseTooManyTerms,
		// Token: 0x0400F3E0 RID: 62432
		ParseTooManyNestedFuncs,
		// Token: 0x0400F3E1 RID: 62433
		ParseConstArray,
		// Token: 0x0400F3E2 RID: 62434
		ParseInvalidCustomFunctionName,
		// Token: 0x0400F3E3 RID: 62435
		ParseCustomFunctionNotEnoughArguments,
		// Token: 0x0400F3E4 RID: 62436
		ParseCustomFunctionTooManyArguments,
		// Token: 0x0400F3E5 RID: 62437
		ParseFailedUnknownError,
		// Token: 0x0400F3E6 RID: 62438
		TreeCreateError,
		// Token: 0x0400F3E7 RID: 62439
		EvaluateError,
		// Token: 0x0400F3E8 RID: 62440
		EvaluatePropertyError,
		// Token: 0x0400F3E9 RID: 62441
		EvaluateFunctionError,
		// Token: 0x0400F3EA RID: 62442
		EvaluateDiv0,
		// Token: 0x0400F3EB RID: 62443
		EvaluateValue,
		// Token: 0x0400F3EC RID: 62444
		EvaluateRef,
		// Token: 0x0400F3ED RID: 62445
		EvaluateName,
		// Token: 0x0400F3EE RID: 62446
		EvaluateNum,
		// Token: 0x0400F3EF RID: 62447
		EvaluateNA,
		// Token: 0x0400F3F0 RID: 62448
		EvaluateNull,
		// Token: 0x0400F3F1 RID: 62449
		EvaluateCircular,
		// Token: 0x0400F3F2 RID: 62450
		EvaluateLastError,
		// Token: 0x0400F3F3 RID: 62451
		Other = 4096
	}
}
