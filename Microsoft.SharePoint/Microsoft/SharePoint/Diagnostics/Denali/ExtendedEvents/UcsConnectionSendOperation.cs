using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002752 RID: 10066
	internal enum UcsConnectionSendOperation
	{
		// Token: 0x0400F76A RID: 63338
		BoxcarAdd = 4,
		// Token: 0x0400F76B RID: 63339
		ProcessBoxcar = 2,
		// Token: 0x0400F76C RID: 63340
		SendBegin = 0,
		// Token: 0x0400F76D RID: 63341
		SendComplete,
		// Token: 0x0400F76E RID: 63342
		SendNotify = 3
	}
}
