namespace Microsoft.SharePoint.Utilities;

internal enum SandboxMessageType
{
	ExecuteCellStorageRequest,
	ServerStorageBridge_GetFileAndMetaDataReadStreams,
	ServerStorageBridge_PutStreams,
	ServerStorageBridge_PutMetaDataStream,
	ServerStorageBridge_GetExpectedAccess,
	ServerStorageBridge_ReleaseSystemExclusiveLock,
	ServerStorageBridge_GetEtag,
	ServerStorageBridge_GetContentTagAndDirtyState,
	ServerStorageBridge_GetNextContentTag,
	ServerStorageBridge_CompareContentTags,
	ServerStorageBridge_CompareEtags,
	ServerStorageBridge_GetMaximumFileSize,
	ServerStorageBridge_GetFileID,
	ServerStorageBridge_MarkFileDirty,
	ServerStorageBridge_ExecuteHotStorageRequest,
	ServerStorageBridge_ExecuteColdStorageRequest,
	StreamBridge_Read,
	StreamBridge_Size,
	StreamBridge_CanSeek,
	StreamBridge_Seek,
	StreamBridge_PrefetchRange,
	StreamBridge_Close,
	SandboxIsAlive,
	SandboxLogVerbose
}
