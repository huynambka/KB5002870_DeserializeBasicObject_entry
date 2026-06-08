using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002036 RID: 8246
	internal enum SandboxMessageType
	{
		// Token: 0x0400D494 RID: 54420
		ExecuteCellStorageRequest,
		// Token: 0x0400D495 RID: 54421
		ServerStorageBridge_GetFileAndMetaDataReadStreams,
		// Token: 0x0400D496 RID: 54422
		ServerStorageBridge_PutStreams,
		// Token: 0x0400D497 RID: 54423
		ServerStorageBridge_PutMetaDataStream,
		// Token: 0x0400D498 RID: 54424
		ServerStorageBridge_GetExpectedAccess,
		// Token: 0x0400D499 RID: 54425
		ServerStorageBridge_ReleaseSystemExclusiveLock,
		// Token: 0x0400D49A RID: 54426
		ServerStorageBridge_GetEtag,
		// Token: 0x0400D49B RID: 54427
		ServerStorageBridge_GetContentTagAndDirtyState,
		// Token: 0x0400D49C RID: 54428
		ServerStorageBridge_GetNextContentTag,
		// Token: 0x0400D49D RID: 54429
		ServerStorageBridge_CompareContentTags,
		// Token: 0x0400D49E RID: 54430
		ServerStorageBridge_CompareEtags,
		// Token: 0x0400D49F RID: 54431
		ServerStorageBridge_GetMaximumFileSize,
		// Token: 0x0400D4A0 RID: 54432
		ServerStorageBridge_GetFileID,
		// Token: 0x0400D4A1 RID: 54433
		ServerStorageBridge_MarkFileDirty,
		// Token: 0x0400D4A2 RID: 54434
		ServerStorageBridge_ExecuteHotStorageRequest,
		// Token: 0x0400D4A3 RID: 54435
		ServerStorageBridge_ExecuteColdStorageRequest,
		// Token: 0x0400D4A4 RID: 54436
		StreamBridge_Read,
		// Token: 0x0400D4A5 RID: 54437
		StreamBridge_Size,
		// Token: 0x0400D4A6 RID: 54438
		StreamBridge_CanSeek,
		// Token: 0x0400D4A7 RID: 54439
		StreamBridge_Seek,
		// Token: 0x0400D4A8 RID: 54440
		StreamBridge_PrefetchRange,
		// Token: 0x0400D4A9 RID: 54441
		StreamBridge_Close,
		// Token: 0x0400D4AA RID: 54442
		SandboxIsAlive,
		// Token: 0x0400D4AB RID: 54443
		SandboxLogVerbose
	}
}
