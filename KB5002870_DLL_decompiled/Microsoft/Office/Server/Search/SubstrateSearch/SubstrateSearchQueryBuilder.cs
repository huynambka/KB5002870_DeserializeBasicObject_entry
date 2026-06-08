using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Flighting;
using Microsoft.SubstrateSearch.Api.PublicSchema;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class SubstrateSearchQueryBuilder
{
	private static readonly List<string> EmptyStringList = Enumerable.Empty<string>().ToList();

	public static JObject Build(SearchRequestConfig searchRequestConfig)
	{
		SearchEvaluationMode evaluationMode = ((searchRequestConfig.RoutingConfig != null) ? searchRequestConfig.RoutingConfig.EvaluationMode : SearchEvaluationMode.QueryForwarding);
		SearchOperationType operationType = ((searchRequestConfig.RoutingConfig != null) ? searchRequestConfig.RoutingConfig.OperationType : SearchOperationType.UnifiedOneDriveSearch);
		SearchRequest searchRequest = Convert(searchRequestConfig.QueryProperties as KeywordQueryProperties, evaluationMode, operationType);
		JObject val = JObject.FromObject((object)searchRequest);
		if (FlightHelper.IsFeatureEnabled(searchRequestConfig.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchDebugLogging, searchRequestConfig, throwOnEmptyContext: false))
		{
			string text = ((object)val).ToString();
			ULS.SendTraceTag(26038874u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "3S Debug Request Logging : <name>{0}</name>", text);
		}
		return val;
	}

	public static SearchRequest Convert(KeywordQueryProperties properties, SearchEvaluationMode evaluationMode, SearchOperationType operationType)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		EntityRequest entityRequest = new EntityRequest();
		entityRequest.EntityType = EntityType.File;
		entityRequest.Provenances = GetProvenances(operationType);
		entityRequest.From = (uint)properties.StartRow;
		entityRequest.Size = (uint)properties.RowLimit;
		entityRequest.Fields = GetFields(properties);
		entityRequest.Query = GetQuery(properties.QueryText);
		entityRequest.Sort = GetSortProperties(properties.SortList, operationType);
		entityRequest.PropertySet = PropertySet.ProvenanceOptimized;
		EntityRequest entityRequest2 = entityRequest;
		if (operationType == SearchOperationType.SpHomeSearch)
		{
			entityRequest2.ExtendedQueries = new List<ExtendedQuery>
			{
				new ExtendedQuery
				{
					SearchProvider = SearchProviderType.SharePoint,
					Query = SearchRequestHelper.ConvertQueryPropertiesToJObject(properties, new string[1] { "ListItemId" })
				}
			};
		}
		SearchRequest searchRequest = new SearchRequest();
		searchRequest.EntityRequests = new List<EntityRequest> { entityRequest2 };
		searchRequest.Cvid = GetCvid(properties);
		searchRequest.Scenario = GetScenario(properties, evaluationMode, operationType);
		SearchRequest result = searchRequest;
		LogUnhandledProperties(properties);
		return result;
	}

	private static List<Provenance> GetProvenances(SearchOperationType operationType)
	{
		if (operationType != SearchOperationType.UnifiedOneDriveSearch)
		{
			List<Provenance> list = new List<Provenance>();
			list.Add(Provenance.OneDriveBusiness);
			list.Add(Provenance.SharePoint);
			return list;
		}
		List<Provenance> list2 = new List<Provenance>();
		list2.Add(Provenance.OneDriveBusiness);
		return list2;
	}

	private static List<string> GetFields(KeywordQueryProperties properties)
	{
		if (!KillSwitchControl.SubstrateSearchDisableFieldsParameter)
		{
			return ToList(properties.SelectProperties);
		}
		return EmptyStringList;
	}

	private static Scenario GetScenario(KeywordQueryProperties properties, SearchEvaluationMode evaluationMode, SearchOperationType operationType)
	{
		Scenario scenario = new Scenario();
		switch (operationType)
		{
		case SearchOperationType.UnifiedOneDriveSearch:
			scenario.Name = ((evaluationMode == SearchEvaluationMode.QueryForwarding) ? "OnedriveWeb" : "OnedriveWebEcho");
			scenario.Dimensions = GetOneDriveDimensions(properties);
			break;
		case SearchOperationType.SpHomeSearch:
			scenario.Name = ((evaluationMode == SearchEvaluationMode.QueryForwarding) ? "SpHome" : "SpHomeEcho");
			scenario.Dimensions = GetSpHomeDimensions(properties);
			break;
		case SearchOperationType.EnterpriseSearchCenter:
			scenario.Name = ((evaluationMode == SearchEvaluationMode.QueryForwarding) ? "EnterpriseSearchCenter" : "EnterpriseSearchCenterEcho");
			scenario.Dimensions = GetEnterpriseSearchCenterDimensions(properties);
			break;
		case SearchOperationType.SpoClient:
			scenario.Name = ((evaluationMode == SearchEvaluationMode.QueryForwarding) ? "SpoClient" : "SpoClientEcho");
			break;
		}
		return scenario;
	}

	private static List<ScenarioDimension> GetOneDriveDimensions(KeywordQueryProperties properties)
	{
		List<ScenarioDimension> list = new List<ScenarioDimension>(2);
		string clientFunction = GetClientFunction(properties);
		if (!string.IsNullOrWhiteSpace(clientFunction))
		{
			if (!SubstrateAppConstants.OdbSearch.ClientTypeMap.TryGetValue(clientFunction, out var value))
			{
				value = "Unknown";
			}
			if (!SubstrateAppConstants.OdbSearch.FormFactorMap.TryGetValue(properties.ClientType ?? string.Empty, out var value2))
			{
				value2 = "Unknown";
			}
			list.Add(new ScenarioDimension
			{
				DimensionName = SubstrateAppConstants.SubstrateSearch.QueryTypeDimensionName,
				DimensionValue = value
			});
			list.Add(new ScenarioDimension
			{
				DimensionName = SubstrateAppConstants.SubstrateSearch.FormFactorDimensionName,
				DimensionValue = value2
			});
		}
		return list;
	}

	private static List<ScenarioDimension> GetSpHomeDimensions(KeywordQueryProperties properties)
	{
		List<ScenarioDimension> list = new List<ScenarioDimension>(2);
		string clientFunction = GetClientFunction(properties);
		if (!string.IsNullOrWhiteSpace(clientFunction))
		{
			if (!SubstrateAppConstants.SpHomeSearch.ClientTypeMap.TryGetValue(clientFunction, out var value))
			{
				value = "Unknown";
			}
			if (!SubstrateAppConstants.SpHomeSearch.FormFactorMap.TryGetValue(properties.ClientType ?? string.Empty, out var value2))
			{
				value2 = "Unknown";
			}
			list.Add(new ScenarioDimension
			{
				DimensionName = SubstrateAppConstants.SubstrateSearch.QueryTypeDimensionName,
				DimensionValue = value
			});
			list.Add(new ScenarioDimension
			{
				DimensionName = SubstrateAppConstants.SubstrateSearch.FormFactorDimensionName,
				DimensionValue = value2
			});
		}
		return list;
	}

	private static List<ScenarioDimension> GetEnterpriseSearchCenterDimensions(KeywordQueryProperties properties)
	{
		List<ScenarioDimension> list = new List<ScenarioDimension>(2);
		string clientFunction = GetClientFunction(properties);
		if (!string.IsNullOrWhiteSpace(clientFunction))
		{
			if (!SubstrateAppConstants.EnterpriseSearchCenter.ClientTypeMap.TryGetValue(clientFunction, out var value))
			{
				value = "Unknown";
			}
			list.Add(new ScenarioDimension
			{
				DimensionName = SubstrateAppConstants.SubstrateSearch.QueryTypeDimensionName,
				DimensionValue = value
			});
			list.Add(new ScenarioDimension
			{
				DimensionName = SubstrateAppConstants.SubstrateSearch.FormFactorDimensionName,
				DimensionValue = "Web"
			});
		}
		return list;
	}

	private static string GetClientFunction(KeywordQueryProperties properties)
	{
		string result = string.Empty;
		if (properties.ContainsKey("ClientFunction"))
		{
			result = properties["ClientFunction"] as string;
		}
		return result;
	}

	private static string GetCvid(KeywordQueryProperties properties)
	{
		if (!string.IsNullOrWhiteSpace(properties.OLSQuerySession))
		{
			return properties.OLSQuerySession;
		}
		return Guid.NewGuid().ToString();
	}

	private static void LogUnhandledProperties(KeywordQueryProperties properties)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrWhiteSpace(properties.QueryTemplate))
		{
			stringBuilder.Append(",QueryTemplate");
		}
		AppendIfNonDefault(stringBuilder, properties.EnableInterleaving, "EnableInterleaving");
		AppendIfNonDefault(stringBuilder, properties.EnableQueryRules, "EnableQueryRules");
		AppendIfNonDefault(stringBuilder, properties.SourceId, "SourceId");
		AppendIfNonDefault(stringBuilder, properties.RankingModelId, "RankingModelId");
		AppendIfNonDefault(stringBuilder, properties.RowsPerPage, "RowsPerPage");
		AppendIfNonDefault(stringBuilder, properties.Culture, "Culture");
		AppendIfNonDefault(stringBuilder, properties.HiddenConstraints, "HiddenConstraints");
		AppendIfNonDefault(stringBuilder, properties.EnableStemming, "EnableStemming");
		AppendIfNonDefault(stringBuilder, properties.TrimDuplicates, "TrimDuplicates");
		AppendIfNonDefault(stringBuilder, properties.Timeout, "Timeout");
		AppendIfNonDefault(stringBuilder, properties.EnableNicknames, "EnableNicknames");
		AppendIfNonDefault(stringBuilder, properties.EnablePhonetic, "EnablePhonetic");
		AppendIfNonDefault(stringBuilder, properties.EnableFQL, "EnableFQL");
		AppendIfNonDefault(stringBuilder, properties.HitHighlightedProperties, "HitHighlightedProperties");
		AppendIfNonDefault(stringBuilder, properties.EnableOrderingHitHighlightedProperty, "EnableOrderingHitHighlightedProperty");
		AppendIfNonDefault(stringBuilder, properties.HitHighlightedMultivaluePropertyLimit, "HitHighlightedMultivaluePropertyLimit");
		AppendIfNonDefault(stringBuilder, properties.BypassResultTypes, "BypassResultTypes");
		AppendIfNonDefault(stringBuilder, properties.ProcessBestBets, "ProcessBestBets");
		AppendIfNonDefault(stringBuilder, properties.ProcessPersonalFavorites, "ProcessPersonalFavorites");
		AppendIfNonDefault(stringBuilder, properties.ClientType, "ClientType");
		AppendIfNonDefault(stringBuilder, properties.PersonalizationData, "PersonalizationData");
		AppendIfNonDefault(stringBuilder, properties.ResultsUrl, "ResultsUrl");
		AppendIfNonDefault(stringBuilder, properties.QueryTag, "QueryTag");
		AppendIfNonDefault(stringBuilder, properties.ReorderingRules, "ReorderingRules");
		AppendIfNonDefault(stringBuilder, properties.TrimDuplicatesIncludeId, "TrimDuplicatesIncludeId");
		AppendIfNonDefault(stringBuilder, properties.TotalRowsExactMinimum, "TotalRowsExactMinimum");
		AppendIfNonDefault(stringBuilder, properties.ImpressionID, "ImpressionID");
		AppendIfNonDefault(stringBuilder, properties.SummaryLength, "SummaryLength");
		AppendIfNonDefault(stringBuilder, properties.MaxSnippetLength, "MaxSnippetLength");
		AppendIfNonDefault(stringBuilder, properties.DesiredSnippetLength, "DesiredSnippetLength");
		AppendIfNonDefault(stringBuilder, properties.UILanguage, "UILanguage");
		AppendIfNonDefault(stringBuilder, properties.BlockDedupeMode, "BlockDedupeMode");
		AppendIfNonDefault(stringBuilder, properties.GenerateBlockRankLog, "GenerateBlockRankLog");
		AppendIfNonDefault(stringBuilder, properties.EnableSorting, "EnableSorting");
		AppendIfNonDefault(stringBuilder, properties.CollapseSpecification, "CollapseSpecification");
		AppendIfNonDefault(stringBuilder, properties.TimeZoneID, "TimeZoneID");
		if (stringBuilder.Length > 0)
		{
			ULS.SendTraceTag(25211157u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "The following properties where received, but is currently not supported: {0}", stringBuilder.ToString(1, stringBuilder.Length - 1));
		}
	}

	private static void AppendIfNonDefault<T>(StringBuilder unhandledProperties, T propertyValue, string propertyName)
	{
		if (propertyValue != null && !propertyValue.Equals(default(T)))
		{
			unhandledProperties.Append(",").Append(propertyName);
		}
	}

	private static void LogUnhandledProperty(string propertyName)
	{
		ULS.SendTraceTag(25211158u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "'{0}' received but is currently not supported", propertyName);
	}

	private static List<SortRequest> GetSortProperties(SortCollection sortList, SearchOperationType operationType)
	{
		if (operationType == SearchOperationType.SpHomeSearch && sortList != null && sortList.Count > 0)
		{
			LogUnhandledProperty("sortList");
		}
		if (!KillSwitchControl.SubstrateSearchDisableSetDefaultSortProperty)
		{
			List<SortRequest> list = new List<SortRequest>();
			list.Add(new SortRequest
			{
				Field = SortableField.Score,
				SortDirection = Microsoft.SubstrateSearch.Api.PublicSchema.SortDirection.Desc
			});
			return list;
		}
		return null;
	}

	private static List<RefiningQuery> GetRefiningQueries(StringCollection refinementFilters)
	{
		if (refinementFilters == null || refinementFilters.Count == 0)
		{
			return null;
		}
		List<RefiningQuery> list = new List<RefiningQuery>();
		StringEnumerator enumerator = refinementFilters.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				list.Add(ConvertRefinementFilter(current));
			}
			return list;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static RefiningQuery ConvertRefinementFilter(string refinementFilter)
	{
		RefiningQuery refiningQuery = new RefiningQuery();
		refiningQuery.RefinerString = refinementFilter;
		return refiningQuery;
	}

	private static Microsoft.SubstrateSearch.Api.PublicSchema.Query GetQuery(string queryText)
	{
		Microsoft.SubstrateSearch.Api.PublicSchema.Query query = new Microsoft.SubstrateSearch.Api.PublicSchema.Query();
		query.QueryString = queryText;
		return query;
	}

	private static FilterContainer ConvertFilters(KeywordQueryProperties properties)
	{
		return null;
	}

	private static Dictionary<string, AggregationRequest> ConvertRefinerSpecification(string refiners)
	{
		if (string.IsNullOrWhiteSpace(refiners))
		{
			return null;
		}
		return null;
	}

	private static List<string> ToList(StringCollection stringCollection)
	{
		if (stringCollection == null)
		{
			return null;
		}
		return new List<string>(stringCollection.Cast<string>().Select(SubstrateSearchSchemaHelper.ToOutOfTheBoxCasing));
	}
}
