using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class MarsQueryParameters
{
	public byte[] QueryTree { get; private set; }

	public long GenerationId { get; internal set; }

	public int TrimHits { get; private set; }

	public int TrimOffset { get; private set; }

	public string RankingModelId { get; private set; }

	public bool RetrieveRankLog { get; set; }

	public IList<FieldSpec> DocSumFields { get; private set; }

	public string SortSpec { get; private set; }

	public IEnumerable<string> RefinerSpecs { get; private set; }

	public string CollapseSpecification { get; private set; }

	public int TotalRowsExactMinimum { get; private set; }

	public Guid TenantId { get; private set; }

	public Guid CorrelationId { get; private set; }

	public string RoutingId { get; private set; }

	public string IndexScope { get; private set; }

	public QueryHints Hints { get; private set; }

	public bool AllowPartialResults { get; private set; }

	public IDictionary<string, object> ExtendedPropertyBag { get; private set; }

	public MarsQueryParameters(byte[] queryTree, long generationId, string routingId, int trimHits, int trimOffset, string rankingModelId, bool retrieveRankLog, IList<FieldSpec> docSumFields, string sortSpec, IEnumerable<string> refinerSpecs, Guid tenantId, Guid correlationId, string collapseSpecification, int totalRowsExactMinimum, string indexScope, bool allowPartialResults, QueryHints hints = (QueryHints)0, IDictionary<string, object> extendedPropertyBag = null)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		QueryTree = queryTree;
		GenerationId = generationId;
		TrimHits = trimHits;
		TrimOffset = trimOffset;
		RankingModelId = rankingModelId;
		RetrieveRankLog = retrieveRankLog;
		DocSumFields = docSumFields;
		SortSpec = sortSpec;
		RefinerSpecs = refinerSpecs;
		TenantId = tenantId;
		CorrelationId = correlationId;
		CollapseSpecification = collapseSpecification;
		TotalRowsExactMinimum = totalRowsExactMinimum;
		RoutingId = routingId;
		IndexScope = indexScope;
		Hints = hints;
		AllowPartialResults = allowPartialResults;
		ExtendedPropertyBag = extendedPropertyBag;
	}
}
