using System;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019A0 RID: 6560
	[Flags]
	internal enum TraceEventKeyword : long
	{
		// Token: 0x0400A962 RID: 43362
		None = 0L,
		// Token: 0x0400A963 RID: 43363
		AuditFailure = 4503599627370496L,
		// Token: 0x0400A964 RID: 43364
		AuditSuccess = 9007199254740992L,
		// Token: 0x0400A965 RID: 43365
		CorrelationHint = 4503599627370496L,
		// Token: 0x0400A966 RID: 43366
		EventLogClassic = 36028797018963968L,
		// Token: 0x0400A967 RID: 43367
		Sqm = 2251799813685248L,
		// Token: 0x0400A968 RID: 43368
		WdiContext = 562949953421312L,
		// Token: 0x0400A969 RID: 43369
		WdiDiagnostic = 1125899906842624L
	}
}
