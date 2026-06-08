using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200274D RID: 10061
	internal enum UcsConnectionEvent
	{
		// Token: 0x0400F73F RID: 63295
		AuthComplete = 7,
		// Token: 0x0400F740 RID: 63296
		AuthError,
		// Token: 0x0400F741 RID: 63297
		AuthSuccess,
		// Token: 0x0400F742 RID: 63298
		Dispatch = 19,
		// Token: 0x0400F743 RID: 63299
		InitHandshake = 0,
		// Token: 0x0400F744 RID: 63300
		MaxEvent = 20,
		// Token: 0x0400F745 RID: 63301
		ProtocolError = 18,
		// Token: 0x0400F746 RID: 63302
		RecvArbReq = 5,
		// Token: 0x0400F747 RID: 63303
		RecvArbResp,
		// Token: 0x0400F748 RID: 63304
		RecvLNM = 1,
		// Token: 0x0400F749 RID: 63305
		RecvPMS = 3,
		// Token: 0x0400F74A RID: 63306
		RecvSSPI = 2,
		// Token: 0x0400F74B RID: 63307
		RecvSSPIConfirm = 10,
		// Token: 0x0400F74C RID: 63308
		RecvSSPIReject,
		// Token: 0x0400F74D RID: 63309
		RecvValidation = 4,
		// Token: 0x0400F74E RID: 63310
		SkipArbitration = 17,
		// Token: 0x0400F74F RID: 63311
		SkipAuth = 14,
		// Token: 0x0400F750 RID: 63312
		SkipAuthAndArb,
		// Token: 0x0400F751 RID: 63313
		StartArbitration,
		// Token: 0x0400F752 RID: 63314
		StartAuth = 12,
		// Token: 0x0400F753 RID: 63315
		StartAuthTwo
	}
}
