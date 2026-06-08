using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A9E RID: 10910
	internal enum SqlserverBrokerTransportConnectionState
	{
		// Token: 0x04011303 RID: 70403
		None,
		// Token: 0x04011304 RID: 70404
		WaitLN,
		// Token: 0x04011305 RID: 70405
		OneISC,
		// Token: 0x04011306 RID: 70406
		OneASC,
		// Token: 0x04011307 RID: 70407
		TwoISC,
		// Token: 0x04011308 RID: 70408
		TwoASC,
		// Token: 0x04011309 RID: 70409
		WaitISCConf,
		// Token: 0x0401130A RID: 70410
		WaitASCConf,
		// Token: 0x0401130B RID: 70411
		WaitReject,
		// Token: 0x0401130C RID: 70412
		WaitPMS,
		// Token: 0x0401130D RID: 70413
		WaitValidation,
		// Token: 0x0401130E RID: 70414
		WaitArb,
		// Token: 0x0401130F RID: 70415
		Online,
		// Token: 0x04011310 RID: 70416
		Error,
		// Token: 0x04011311 RID: 70417
		MaxState
	}
}
