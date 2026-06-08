using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal class EvaluationModeCacheManager : QueryPipelineCacheManager
{
	internal EvaluationModeCacheManager(QueryPipelineComponent component)
		: base(component)
	{
	}

	internal override QueryExecutionContext PrepareQueryExecutionContext(Guid correlationId, QueryProperties properties)
	{
		QueryExecutionContext queryExecutionContext = base.PrepareQueryExecutionContext(correlationId, properties);
		if (queryExecutionContext != null)
		{
			queryExecutionContext.EvaluationOnly = true;
		}
		return queryExecutionContext;
	}

	protected override List<CacheLevelData> GetQueryConfigData(QueryProperties properties)
	{
		Guid sourceId = (Guid)properties["SourceId"];
		Guid localSPFarmId = SearchObjectOwner.LocalSPFarmId;
		Guid guid = (Guid)properties["PartitionId"];
		Guid tenantId = (guid.Equals(Guid.Empty) ? SearchObjectOwner.DefaultTenantId : guid);
		Guid siteCollectionId = (Guid)properties["SiteId"];
		Guid siteId = (Guid)properties["WebId"];
		int numFoundLevels = 0;
		byte b = 0;
		b = QueryPipelineCacheManager.GetRequiredLevelsFlag(numFoundLevels);
		return ReadQueryConfigDataFromDb(sourceId, localSPFarmId, tenantId, siteCollectionId, siteId, b, includeInactive: true, includeBestBetsOnly: true);
	}
}
