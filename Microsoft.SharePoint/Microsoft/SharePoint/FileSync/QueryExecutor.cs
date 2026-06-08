using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003489 RID: 13449
	internal class QueryExecutor
	{
		// Token: 0x0601F604 RID: 128516 RVA: 0x00AC7730 File Offset: 0x00AC5930
		internal static void RegisterQueryExecutor(QueryType type, IQueryExecutor queryExecutor)
		{
			lock (QueryExecutor.s_queryExecutorMap)
			{
				QueryExecutor.s_queryExecutorMap[type] = queryExecutor;
			}
		}

		// Token: 0x0601F605 RID: 128517 RVA: 0x00AC7778 File Offset: 0x00AC5978
		public static SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext = null)
		{
			IQueryExecutor queryExecutor;
			if (QueryExecutor.s_queryExecutorMap.TryGetValue(query.QueryType, out queryExecutor))
			{
				using (new SPMonitoredScope("QueryExecutor.ExecuteQuery"))
				{
					ULS.SendTraceTag(5837657U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "QueryExecutor.ExecuteQuery: type={0} QueryType:{1} View:{2}", new object[]
					{
						query.GetType().FullName,
						query.QueryType,
						query.View.Name
					});
					IPagingKnowledge pageKnowledge = query.PageKnowledge;
					if (pageKnowledge != null)
					{
						pageKnowledge.InitializePageKnowledge(list);
					}
					return queryExecutor.ExecuteQuery(list, query, syncRequestContext);
				}
			}
			ULS.SendTraceTag(4485393U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "QueryExecutor.ExecuteQuery: No IQueryExecutor registered for type {0} with QueryType: {1}", new object[]
			{
				query.GetType().FullName,
				query.QueryType
			});
			throw new SyncNotSupportedException();
		}

		// Token: 0x04019C52 RID: 105554
		private static Dictionary<QueryType, IQueryExecutor> s_queryExecutorMap = new Dictionary<QueryType, IQueryExecutor>();
	}
}
