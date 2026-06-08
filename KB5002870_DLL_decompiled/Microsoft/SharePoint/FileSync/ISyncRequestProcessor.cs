namespace Microsoft.SharePoint.FileSync;

internal interface ISyncRequestProcessor
{
	RequestType RequestType { get; }

	bool IsRequestThrottled { get; }

	SyncResponseContext ProcessRequest(SyncRequestContext request);
}
