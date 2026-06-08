using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200274C RID: 10060
	internal enum UcsConnectionAction
	{
		// Token: 0x0400F721 RID: 63265
		AcceptSSPI = 5,
		// Token: 0x0400F722 RID: 63266
		Arbitrate = 23,
		// Token: 0x0400F723 RID: 63267
		CreateArbitrator = 18,
		// Token: 0x0400F724 RID: 63268
		Dispatch = 26,
		// Token: 0x0400F725 RID: 63269
		Error = 25,
		// Token: 0x0400F726 RID: 63270
		FinishSSPI = 11,
		// Token: 0x0400F727 RID: 63271
		HandleArbReq = 21,
		// Token: 0x0400F728 RID: 63272
		HandleArbResp,
		// Token: 0x0400F729 RID: 63273
		HashMessage = 12,
		// Token: 0x0400F72A RID: 63274
		InitiateSSPI = 4,
		// Token: 0x0400F72B RID: 63275
		MaxAction = 28,
		// Token: 0x0400F72C RID: 63276
		Negotiate = 3,
		// Token: 0x0400F72D RID: 63277
		NextSSPI = 8,
		// Token: 0x0400F72E RID: 63278
		Null = 0,
		// Token: 0x0400F72F RID: 63279
		Online = 24,
		// Token: 0x0400F730 RID: 63280
		ReadConfig = 1,
		// Token: 0x0400F731 RID: 63281
		ReceivePMS = 14,
		// Token: 0x0400F732 RID: 63282
		RecvConfirmSSPI = 7,
		// Token: 0x0400F733 RID: 63283
		RejectSSPI = 9,
		// Token: 0x0400F734 RID: 63284
		SendArbReq = 19,
		// Token: 0x0400F735 RID: 63285
		SendArbResponse,
		// Token: 0x0400F736 RID: 63286
		SendConfirmSSPI = 10,
		// Token: 0x0400F737 RID: 63287
		SendLNM = 2,
		// Token: 0x0400F738 RID: 63288
		SendPMS = 13,
		// Token: 0x0400F739 RID: 63289
		SendValidation = 15,
		// Token: 0x0400F73A RID: 63290
		StartArbitration = 17,
		// Token: 0x0400F73B RID: 63291
		StopEncryption = 27,
		// Token: 0x0400F73C RID: 63292
		ValidateHandshake = 16,
		// Token: 0x0400F73D RID: 63293
		VerifySSPI = 6
	}
}
