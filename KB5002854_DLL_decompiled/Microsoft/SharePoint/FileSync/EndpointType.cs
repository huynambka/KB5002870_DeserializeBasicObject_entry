namespace Microsoft.SharePoint.FileSync;

internal enum EndpointType
{
	None,
	NotSupported,
	SPFileSync,
	Sync,
	Policy,
	RootFolder,
	Items,
	ItemResource,
	Subscription,
	SubscriptionId,
	Stats,
	Telemetry,
	FileManifest,
	CollabVectorClock
}
