namespace Microsoft.SharePoint.FileSync;

internal class UnsupportedSyncTokenQueryExecutor : QueryExecutorBase
{
	public override SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext)
	{
		throw new SyncUnableToProcessQueryResultsException(4017);
	}
}
