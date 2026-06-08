using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200275C RID: 10076
	internal enum SqlserverCursorType
	{
		// Token: 0x0400F7BE RID: 63422
		AutoClose = 16384,
		// Token: 0x0400F7BF RID: 63423
		AutoFetch = 8192,
		// Token: 0x0400F7C0 RID: 63424
		CheckAcceptedTypes = 32768,
		// Token: 0x0400F7C1 RID: 63425
		Dynamic = 2,
		// Token: 0x0400F7C2 RID: 63426
		ForwardOnly = 4,
		// Token: 0x0400F7C3 RID: 63427
		Insensitive = 8,
		// Token: 0x0400F7C4 RID: 63428
		Keyset = 1,
		// Token: 0x0400F7C5 RID: 63429
		ParameterizeStmt = 4096,
		// Token: 0x0400F7C6 RID: 63430
		UnInitialized = 0
	}
}
