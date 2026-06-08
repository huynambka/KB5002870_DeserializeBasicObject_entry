using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003481 RID: 13441
	internal class UnsupportedSyncTokenQueryExecutor : QueryExecutorBase
	{
		// Token: 0x0601F5D8 RID: 128472 RVA: 0x00AC4E10 File Offset: 0x00AC3010
		public override SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext)
		{
			throw new SyncUnableToProcessQueryResultsException(4017);
		}
	}
}
