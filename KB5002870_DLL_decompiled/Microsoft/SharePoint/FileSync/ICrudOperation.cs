namespace Microsoft.SharePoint.FileSync;

internal interface ICrudOperation
{
	WriteMode WriteMode { get; set; }

	SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientSyncChange, SyncRequestContext requestContext);
}
