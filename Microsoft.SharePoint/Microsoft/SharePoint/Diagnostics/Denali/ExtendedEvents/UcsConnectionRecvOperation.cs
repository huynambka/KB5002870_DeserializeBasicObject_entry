using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002750 RID: 10064
	internal enum UcsConnectionRecvOperation
	{
		// Token: 0x0400F75F RID: 63327
		DelimitMessage = 3,
		// Token: 0x0400F760 RID: 63328
		DispatchBegin,
		// Token: 0x0400F761 RID: 63329
		DispatchEnd,
		// Token: 0x0400F762 RID: 63330
		ProcessRecv = 2,
		// Token: 0x0400F763 RID: 63331
		RecvBegin = 0,
		// Token: 0x0400F764 RID: 63332
		RecvComplete
	}
}
