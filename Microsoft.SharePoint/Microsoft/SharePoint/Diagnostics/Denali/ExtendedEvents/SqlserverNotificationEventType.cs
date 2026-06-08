using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027D4 RID: 10196
	internal enum SqlserverNotificationEventType
	{
		// Token: 0x0400FDC1 RID: 64961
		xEnetAll = 65535,
		// Token: 0x0400FDC2 RID: 64962
		xEnetAssembly = 2,
		// Token: 0x0400FDC3 RID: 64963
		xEnetCreateIndex = 64,
		// Token: 0x0400FDC4 RID: 64964
		xEnetDropIndex = 16,
		// Token: 0x0400FDC5 RID: 64965
		xEnetDropStats = 8,
		// Token: 0x0400FDC6 RID: 64966
		xEnetMasterKey = 32,
		// Token: 0x0400FDC7 RID: 64967
		xEnetNotSet = 0,
		// Token: 0x0400FDC8 RID: 64968
		xEnetObject,
		// Token: 0x0400FDC9 RID: 64969
		xEnetType = 4
	}
}
