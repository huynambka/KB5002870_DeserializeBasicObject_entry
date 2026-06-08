using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002758 RID: 10072
	internal enum SqlserverConnectivityRecordTdsFlag
	{
		// Token: 0x0400F7A9 RID: 63401
		PhysicalConnectionIsKilled = 1,
		// Token: 0x0400F7AA RID: 63402
		DisconnectDueToReadError,
		// Token: 0x0400F7AB RID: 63403
		NetworkErrorFoundInInputStream = 4,
		// Token: 0x0400F7AC RID: 63404
		ErrorFoundBeforeLogin = 8,
		// Token: 0x0400F7AD RID: 63405
		SessionIsKilled = 16,
		// Token: 0x0400F7AE RID: 63406
		NormalDisconnect = 32,
		// Token: 0x0400F7AF RID: 63407
		NormalLogout = 64,
		// Token: 0x0400F7B0 RID: 63408
		RoutingCompleted = 128
	}
}
