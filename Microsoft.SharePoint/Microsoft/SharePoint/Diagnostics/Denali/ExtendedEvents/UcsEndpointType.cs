using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200276F RID: 10095
	internal enum UcsEndpointType
	{
		// Token: 0x0400F8AC RID: 63660
		eUepAny = 5,
		// Token: 0x0400F8AD RID: 63661
		eUepAsyncTransport = 2,
		// Token: 0x0400F8AE RID: 63662
		eUepAsyncTransportFwd,
		// Token: 0x0400F8AF RID: 63663
		eUepBroker = 0,
		// Token: 0x0400F8B0 RID: 63664
		eUepCount = 4,
		// Token: 0x0400F8B1 RID: 63665
		eUepDbMirroring = 1,
		// Token: 0x0400F8B2 RID: 63666
		eUepInvalid = -1
	}
}
