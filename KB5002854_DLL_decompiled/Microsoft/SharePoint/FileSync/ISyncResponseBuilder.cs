namespace Microsoft.SharePoint.FileSync;

internal interface ISyncResponseBuilder<T>
{
	SyncResponseContext BuildResponse(T responseData);
}
