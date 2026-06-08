using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002729 RID: 10025
	[Flags]
	public enum DiagnosticsDataCategories : long
	{
		// Token: 0x0400F5B8 RID: 62904
		SqlQueries = 1L,
		// Token: 0x0400F5B9 RID: 62905
		SPRequests = 2L,
		// Token: 0x0400F5BA RID: 62906
		ServiceCall = 4L,
		// Token: 0x0400F5BB RID: 62907
		CriticalTrace = 8L,
		// Token: 0x0400F5BC RID: 62908
		FileLevel = 16L,
		// Token: 0x0400F5BD RID: 62909
		CurrentUser = 32L,
		// Token: 0x0400F5BE RID: 62910
		WebPartEvents = 64L,
		// Token: 0x0400F5BF RID: 62911
		VerboseTrace = 128L,
		// Token: 0x0400F5C0 RID: 62912
		CPU = 256L
	}
}
