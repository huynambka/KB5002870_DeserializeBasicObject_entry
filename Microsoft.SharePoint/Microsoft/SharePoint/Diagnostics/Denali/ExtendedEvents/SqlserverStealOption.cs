using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002807 RID: 10247
	internal enum SqlserverStealOption
	{
		// Token: 0x0401013C RID: 65852
		ColdBuffer = 1,
		// Token: 0x0401013D RID: 65853
		DecommitPage = 16,
		// Token: 0x0401013E RID: 65854
		ForShortTermUse = 4,
		// Token: 0x0401013F RID: 65855
		NoStealOption = 0,
		// Token: 0x04010140 RID: 65856
		NoZeroing = 8,
		// Token: 0x04010141 RID: 65857
		PartOfReservation = 2
	}
}
