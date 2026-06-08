using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027AF RID: 10159
	internal enum SqlserverHadrThreadPoolTaskType
	{
		// Token: 0x0400FA86 RID: 64134
		ArMgrDbOp = 8,
		// Token: 0x0400FA87 RID: 64135
		ArMgrDbSerializedAccess = 10,
		// Token: 0x0400FA88 RID: 64136
		Base = 0,
		// Token: 0x0400FA89 RID: 64137
		BuildMsgAndSend = 4,
		// Token: 0x0400FA8A RID: 64138
		Conversation = 3,
		// Token: 0x0400FA8B RID: 64139
		DbMsg = 2,
		// Token: 0x0400FA8C RID: 64140
		DbRedo = 13,
		// Token: 0x0400FA8D RID: 64141
		DbRestart = 12,
		// Token: 0x0400FA8E RID: 64142
		EndpointChange = 7,
		// Token: 0x0400FA8F RID: 64143
		EvalReadonlyRoutingInfo = 14,
		// Token: 0x0400FA90 RID: 64144
		LogPoolTrunc,
		// Token: 0x0400FA91 RID: 64145
		MaxTask = 18,
		// Token: 0x0400FA92 RID: 64146
		NewLogReady = 16,
		// Token: 0x0400FA93 RID: 64147
		SyncProgress = 11,
		// Token: 0x0400FA94 RID: 64148
		Test = 17,
		// Token: 0x0400FA95 RID: 64149
		Timer = 6,
		// Token: 0x0400FA96 RID: 64150
		TransportNotification = 5,
		// Token: 0x0400FA97 RID: 64151
		TransportRouting = 1,
		// Token: 0x0400FA98 RID: 64152
		TransportVersioned = 9
	}
}
