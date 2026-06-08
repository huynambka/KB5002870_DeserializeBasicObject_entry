using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

[DataContract]
internal sealed class QueryClientTypeMappingConfiguration : ISearchConfiguration
{
	private sealed class QueryClientTypeMappingComparator : IEqualityComparer<QueryClientTypeMapping>
	{
		public bool Equals(QueryClientTypeMapping x, QueryClientTypeMapping y)
		{
			if (x.ClientTypeId == y.ClientTypeId && x.ClientType == y.ClientType && x.Owner.Equals(y.Owner))
			{
				return x.LastModifiedTime == y.LastModifiedTime;
			}
			return false;
		}

		public int GetHashCode(QueryClientTypeMapping obj)
		{
			return obj.ClientTypeId.GetHashCode();
		}
	}

	[DataMember]
	private List<QueryClientTypeMapping> QueryClientTypeMappings { get; set; }

	public QueryClientTypeMappingConfiguration(List<QueryClientTypeMapping> queryClientTypeMappings)
	{
		QueryClientTypeMappings = queryClientTypeMappings;
	}

	public void Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner)
	{
		foreach (QueryClientTypeMapping queryClientTypeMapping in QueryClientTypeMappings)
		{
			try
			{
				searchConfigurationPortabilityContext.QueryClientTpeClientTypeOperations.CommitQueryClientTypeMapping(queryClientTypeMapping);
			}
			catch (FaultException<ExceptionDetail> ex)
			{
				if (ex.Detail.Type == typeof(SearchObjectDuplicateNameException).FullName)
				{
					LogIgnoredException(queryClientTypeMapping);
					continue;
				}
				throw;
			}
			catch (SearchObjectDuplicateNameException)
			{
				LogIgnoredException(queryClientTypeMapping);
			}
		}
	}

	private static void LogIgnoredException(QueryClientTypeMapping queryClientTypeMapping)
	{
		ULS.SendTraceTag(7673628u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchPlatformServices, (ULSTraceLevel)50, "Ignoring import of query client type mapping setting {0} because it already exists", new object[1] { queryClientTypeMapping.ClientTypeId });
	}

	public bool IsEquivalentConfiguration(ISearchConfiguration other)
	{
		if (other is QueryClientTypeMappingConfiguration queryClientTypeMappingConfiguration)
		{
			return !QueryClientTypeMappings.Except(queryClientTypeMappingConfiguration.QueryClientTypeMappings, new QueryClientTypeMappingComparator()).Any();
		}
		return false;
	}

	public int GetConfigurationEqivalenceConsistentHash()
	{
		return QueryClientTypeMappings.Aggregate(0, (int current, QueryClientTypeMapping clientMapping) => current ^ clientMapping.ClientTypeId);
	}
}
