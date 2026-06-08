using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A93 RID: 10899
	internal enum SqlserverBrokerTransmissionObjectState
	{
		// Token: 0x0401128C RID: 70284
		None,
		// Token: 0x0401128D RID: 70285
		InitializeException,
		// Token: 0x0401128E RID: 70286
		Active,
		// Token: 0x0401128F RID: 70287
		Shutdown,
		// Token: 0x04011290 RID: 70288
		Defunct,
		// Token: 0x04011291 RID: 70289
		xNumTransmissionObjectState
	}
}
