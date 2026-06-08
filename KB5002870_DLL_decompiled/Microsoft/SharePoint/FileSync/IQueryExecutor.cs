namespace Microsoft.SharePoint.FileSync;

internal interface IQueryExecutor
{
	SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext);
}
