using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002771 RID: 10097
	internal enum SqlserverErrorDestination
	{
		// Token: 0x0400F8BD RID: 63677
		BUFFER = 16,
		// Token: 0x0400F8BE RID: 63678
		DEFAULT = 1,
		// Token: 0x0400F8BF RID: 63679
		ERRORLOG = 4,
		// Token: 0x0400F8C0 RID: 63680
		EVENTLOG = 8,
		// Token: 0x0400F8C1 RID: 63681
		FILE = 32,
		// Token: 0x0400F8C2 RID: 63682
		NONE = 0,
		// Token: 0x0400F8C3 RID: 63683
		USER = 2,
		// Token: 0x0400F8C4 RID: 63684
		USERWITHSDSTRANSLATION = 64
	}
}
