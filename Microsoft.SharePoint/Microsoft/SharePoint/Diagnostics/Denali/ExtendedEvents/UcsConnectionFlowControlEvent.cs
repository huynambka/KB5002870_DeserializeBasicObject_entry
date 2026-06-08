using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200274E RID: 10062
	internal enum UcsConnectionFlowControlEvent
	{
		// Token: 0x0400F755 RID: 63317
		EnterRecvFlowCtrl = 2,
		// Token: 0x0400F756 RID: 63318
		EnterSendFlowCtrl = 0,
		// Token: 0x0400F757 RID: 63319
		ExitRecvFlowCtrl = 3,
		// Token: 0x0400F758 RID: 63320
		ExitSendFlowCtrl = 1
	}
}
