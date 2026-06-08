using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class QueryExecutor
{
	private static Dictionary<QueryType, IQueryExecutor> s_queryExecutorMap = new Dictionary<QueryType, IQueryExecutor>();

	internal static void RegisterQueryExecutor(QueryType type, IQueryExecutor queryExecutor)
	{
		lock (s_queryExecutorMap)
		{
			s_queryExecutorMap[type] = queryExecutor;
		}
	}

	public static SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext = null)
	{
		if (s_queryExecutorMap.TryGetValue(query.QueryType, out var value))
		{
			using (new SPMonitoredScope("QueryExecutor.ExecuteQuery"))
			{
				ULS.SendTraceTag(5837657u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "QueryExecutor.ExecuteQuery: type={0} QueryType:{1} View:{2}", query.GetType().FullName, query.QueryType, query.View.Name);
				query.PageKnowledge?.InitializePageKnowledge(list);
				return value.ExecuteQuery(list, query, syncRequestContext);
			}
		}
		ULS.SendTraceTag(4485393u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "QueryExecutor.ExecuteQuery: No IQueryExecutor registered for type {0} with QueryType: {1}", query.GetType().FullName, query.QueryType);
		throw new SyncNotSupportedException();
	}
}
