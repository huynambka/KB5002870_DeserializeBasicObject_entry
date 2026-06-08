using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200347F RID: 13439
	internal interface IQueryExecutor
	{
		// Token: 0x0601F5CD RID: 128461
		SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext);
	}
}
