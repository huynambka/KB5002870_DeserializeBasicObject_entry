using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002796 RID: 10134
	internal enum SqlserverHadrConfigurationState
	{
		// Token: 0x0400F99C RID: 63900
		ConfigRequest = 1,
		// Token: 0x0400F99D RID: 63901
		Configured = 6,
		// Token: 0x0400F99E RID: 63902
		Failure,
		// Token: 0x0400F99F RID: 63903
		LastInitState = 3,
		// Token: 0x0400F9A0 RID: 63904
		LastRecvState = 5,
		// Token: 0x0400F9A1 RID: 63905
		ReceivedSyn = 4,
		// Token: 0x0400F9A2 RID: 63906
		Unconfigured = 0,
		// Token: 0x0400F9A3 RID: 63907
		WaitingSynAck = 2,
		// Token: 0x0400F9A4 RID: 63908
		eStateCount = 8
	}
}
