namespace Microsoft.SharePoint.FileSync;

internal enum RequestType
{
	None,
	SPFileSync,
	SyncScope,
	Policy,
	RootFolderInfo,
	Items,
	ItemResource,
	SubscriptionPost,
	SubscriptionDelete,
	SubscriptionGet,
	Stats,
	Telemetry,
	BitsUpload,
	ChangeBatch,
	FullSync,
	IncSync,
	UnknownSync,
	FileManifest,
	CollabVectorClock
}
