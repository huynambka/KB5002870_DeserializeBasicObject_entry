using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A99 RID: 10905
	internal enum SqlserverBrokerTransportConnectionAction
	{
		// Token: 0x040112BE RID: 70334
		Null,
		// Token: 0x040112BF RID: 70335
		ReadConfig,
		// Token: 0x040112C0 RID: 70336
		SendLNM,
		// Token: 0x040112C1 RID: 70337
		Negotiate,
		// Token: 0x040112C2 RID: 70338
		InitiateSSPI,
		// Token: 0x040112C3 RID: 70339
		AcceptSSPI,
		// Token: 0x040112C4 RID: 70340
		VerifySSPI,
		// Token: 0x040112C5 RID: 70341
		RecvConfirmSSPI,
		// Token: 0x040112C6 RID: 70342
		NextSSPI,
		// Token: 0x040112C7 RID: 70343
		RejectSSPI,
		// Token: 0x040112C8 RID: 70344
		SendConfirmSSPI,
		// Token: 0x040112C9 RID: 70345
		FinishSSPI,
		// Token: 0x040112CA RID: 70346
		HashMessage,
		// Token: 0x040112CB RID: 70347
		SendPMS,
		// Token: 0x040112CC RID: 70348
		ReceivePMS,
		// Token: 0x040112CD RID: 70349
		SendValidation,
		// Token: 0x040112CE RID: 70350
		ValidateHandshake,
		// Token: 0x040112CF RID: 70351
		StartArbitration,
		// Token: 0x040112D0 RID: 70352
		CreateArbitrator,
		// Token: 0x040112D1 RID: 70353
		SendArbReq,
		// Token: 0x040112D2 RID: 70354
		SendArbResponse,
		// Token: 0x040112D3 RID: 70355
		HandleArbReq,
		// Token: 0x040112D4 RID: 70356
		HandleArbResp,
		// Token: 0x040112D5 RID: 70357
		Arbitrate,
		// Token: 0x040112D6 RID: 70358
		Online,
		// Token: 0x040112D7 RID: 70359
		Error,
		// Token: 0x040112D8 RID: 70360
		Dispatch,
		// Token: 0x040112D9 RID: 70361
		StopEncryption,
		// Token: 0x040112DA RID: 70362
		MaxAction
	}
}
