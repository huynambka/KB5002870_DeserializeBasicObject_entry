using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002765 RID: 10085
	internal enum SqlserverDbccCheckScaleoutRequestType
	{
		// Token: 0x0400F855 RID: 63573
		xERequestCheckAllocPhaseBegin = 3,
		// Token: 0x0400F856 RID: 63574
		xERequestCheckTablesPhaseBegin,
		// Token: 0x0400F857 RID: 63575
		xERequestExtendedIndex = 7,
		// Token: 0x0400F858 RID: 63576
		xERequestGetNextCrossRowsetFact = 6,
		// Token: 0x0400F859 RID: 63577
		xERequestGetNextResultSetRow = 5,
		// Token: 0x0400F85A RID: 63578
		xERequestInstallDbccTLS = 1,
		// Token: 0x0400F85B RID: 63579
		xERequestShutdownRemote = 8,
		// Token: 0x0400F85C RID: 63580
		xERequestSysTablesPhaseBegin = 2,
		// Token: 0x0400F85D RID: 63581
		xERequestUnknownType = 0
	}
}
