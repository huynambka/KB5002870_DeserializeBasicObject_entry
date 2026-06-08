using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class IndexSystemQueryLookup : QueryLookupBase<IndexSystemQueryResult>
{
	public IndexSystemQueryLookup(MarsQueryParameters parameters, IRefinerManager refinerHandler, IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, bool enableCompression, RequestLoadMap loadMap)
		: base(parameters, refinerHandler, cellSelector, queryExecutor, enableCompression, loadMap, new LogContext(typeof(IndexSystemQueryLookup)))
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		ExeucteQuery = base.GetIndexSystemQueryResult;
	}
}
