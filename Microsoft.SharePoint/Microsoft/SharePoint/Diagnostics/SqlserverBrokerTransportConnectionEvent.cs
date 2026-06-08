using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A9D RID: 10909
	internal enum SqlserverBrokerTransportConnectionEvent
	{
		// Token: 0x040112ED RID: 70381
		InitHandshake,
		// Token: 0x040112EE RID: 70382
		RecvLNM,
		// Token: 0x040112EF RID: 70383
		RecvSSPI,
		// Token: 0x040112F0 RID: 70384
		RecvPMS,
		// Token: 0x040112F1 RID: 70385
		RecvValidation,
		// Token: 0x040112F2 RID: 70386
		RecvArbReq,
		// Token: 0x040112F3 RID: 70387
		RecvArbResp,
		// Token: 0x040112F4 RID: 70388
		AuthComplete,
		// Token: 0x040112F5 RID: 70389
		AuthError,
		// Token: 0x040112F6 RID: 70390
		AuthSuccess,
		// Token: 0x040112F7 RID: 70391
		RecvSSPIConfirm,
		// Token: 0x040112F8 RID: 70392
		RecvSSPIReject,
		// Token: 0x040112F9 RID: 70393
		StartAuth,
		// Token: 0x040112FA RID: 70394
		StartAuthTwo,
		// Token: 0x040112FB RID: 70395
		SkipAuth,
		// Token: 0x040112FC RID: 70396
		SkipAuthAndArb,
		// Token: 0x040112FD RID: 70397
		StartArbitration,
		// Token: 0x040112FE RID: 70398
		SkipArbitration,
		// Token: 0x040112FF RID: 70399
		ProtocolError,
		// Token: 0x04011300 RID: 70400
		Dispatch,
		// Token: 0x04011301 RID: 70401
		MaxEvent
	}
}
