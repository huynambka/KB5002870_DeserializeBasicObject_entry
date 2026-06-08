using System;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class CacheWarmupLookup : AbstractCacheWarmupLookup<QueryResult>
{
	private static readonly LogContext logContext = new LogContext(typeof(CacheWarmupLookup));

	public CacheWarmupLookup(WarmupQueryParameters parameters, IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, bool enableCompression, RequestLoadMap loadMap)
		: base(parameters, cellSelector, queryExecutor, enableCompression, loadMap, logContext)
	{
	}

	protected override QueryResult ExecuteWarmupQuery(IQueryExecutor queryExecutor, ExecuteWarmupQueryParameters executeWarmupQueryParameters, IIndexCellSelection cellSelection, TimeSpan timeout, EventTimer timer, RequestLoadMap loadMap, long newGenerationId)
	{
		QueryResult val = queryExecutor.ExecuteWarmupQuery(executeWarmupQueryParameters, cellSelection, timeout, timer, loadMap);
		if (val == null)
		{
			ULS.SendTraceTag(5014496u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, logContext.Format("CacheWarmupLookup Results from queryexecutor were NULL.", new object[0]));
		}
		else
		{
			val.GenerationIdUsed = newGenerationId;
		}
		return val;
	}
}
