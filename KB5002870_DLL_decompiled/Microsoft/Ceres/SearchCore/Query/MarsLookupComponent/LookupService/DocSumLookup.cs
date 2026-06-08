using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class DocSumLookup : AbstractDocSumLookup<QueryResult>
{
	public DocSumLookup(IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, IList<long> documentIds, IList<FieldSpec> docSumFields, long generationId, Guid tenantId, Guid correlationId, string routingId, byte[] serializedQuery, bool enableCompression, RequestLoadMap loadMap, IDictionary<string, object> extendedPropertyBag)
		: base(cellSelector, queryExecutor, documentIds, docSumFields, generationId, tenantId, correlationId, routingId, serializedQuery, enableCompression, loadMap, extendedPropertyBag, new LogContext(typeof(DocSumLookup)))
	{
	}//IL_0020: Unknown result type (might be due to invalid IL or missing references)
	//IL_002a: Expected O, but got Unknown


	protected override QueryResult ExecuteDescribeResults(IQueryExecutor queryExecutor, DescribeResultsParameters parameters, ISecondPassDescription mergedescription, TimeSpan timeout, EventTimer timer, IIndexCellSelection selection, RequestLoadMap loadmap, long generationid)
	{
		QueryResult val = queryExecutor.DescribeResults(parameters, mergedescription, timeout, timer, selection, loadmap);
		val.GenerationIdUsed = generationid;
		return val;
	}
}
