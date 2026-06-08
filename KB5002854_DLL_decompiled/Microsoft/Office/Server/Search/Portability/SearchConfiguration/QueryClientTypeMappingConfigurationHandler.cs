using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

internal sealed class QueryClientTypeMappingConfigurationHandler : ISearchConfigurationHandler
{
	private readonly IQueryClientTypeOperations queryClientTypeOperations;

	public QueryClientTypeMappingConfigurationHandler(IQueryClientTypeOperations queryClientTypeOperations)
	{
		this.queryClientTypeOperations = queryClientTypeOperations;
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		QueryClientTypeMappingConfiguration result = null;
		if (configurationOwner.Level == SearchObjectLevel.SPSiteSubscription)
		{
			List<QueryClientTypeMapping> queryClientTypeMappings = queryClientTypeOperations.GetQueryClientTypeMappings(configurationOwner);
			List<QueryClientTypeMapping> list = (from queryClientTypeMapping in queryClientTypeMappings
				where !queryClientTypeMapping.IsSystem
				select PrepareClientTypeMappingForExport(queryClientTypeMapping)).ToList();
			if (list.Count > 0)
			{
				result = new QueryClientTypeMappingConfiguration(list);
			}
		}
		return result;
	}

	private static QueryClientTypeMapping PrepareClientTypeMappingForExport(QueryClientTypeMapping queryClientTypeMapping)
	{
		queryClientTypeMapping.IsStoredInSql = false;
		return queryClientTypeMapping;
	}

	public Type GetConfigurationType()
	{
		return typeof(QueryClientTypeMappingConfiguration);
	}
}
