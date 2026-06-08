using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.REST;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class SearchRequestHelper
{
	private const string QueryPropertyValueTypeIndexPropertyName = "QueryPropertyValueTypeIndex";

	internal static JObject ConvertQueryPropertiesToJObject(QueryProperties properties)
	{
		return ConvertQueryPropertiesToJObject(properties, new string[0]);
	}

	internal static JObject ConvertQueryPropertiesToJObject(QueryProperties properties, string[] propertiesToSkip)
	{
		return SerializeToJson(ConvertToSearchRequest(properties, propertiesToSkip));
	}

	private static SearchRequest ConvertToSearchRequest(QueryProperties properties, string[] propertiesToSkip)
	{
		SearchRequest searchRequest = new SearchRequest();
		searchRequest.Querytext = properties.QueryText;
		searchRequest.QueryTemplate = properties.QueryTemplate;
		searchRequest.EnableInterleaving = properties.EnableInterleaving;
		searchRequest.EnableQueryRules = properties.EnableQueryRules;
		searchRequest.SourceId = properties.SourceId;
		searchRequest.RankingModelId = properties.RankingModelId;
		searchRequest.StartRow = properties.StartRow;
		searchRequest.RowLimit = properties.RowLimit;
		searchRequest.RowsPerPage = properties.RowsPerPage;
		searchRequest.Culture = ((properties.Culture != null) ? properties.Culture.LCID : (-1));
		searchRequest.EnableStemming = properties.EnableStemming;
		searchRequest.TrimDuplicates = properties.TrimDuplicates;
		searchRequest.Timeout = properties.Timeout;
		searchRequest.EnableNicknames = properties.EnableNicknames;
		searchRequest.EnablePhonetic = properties.EnablePhonetic;
		searchRequest.HitHighlightedProperties = ((properties.HitHighlightedProperties != null) ? properties.HitHighlightedProperties.ToArray() : null);
		searchRequest.EnableOrderingHitHighlightedProperty = properties.EnableOrderingHitHighlightedProperty;
		searchRequest.HitHighlightedMultivaluePropertyLimit = properties.HitHighlightedMultivaluePropertyLimit;
		searchRequest.BypassResultTypes = properties.BypassResultTypes;
		searchRequest.ProcessBestBets = properties.ProcessBestBets;
		searchRequest.ProcessPersonalFavorites = properties.ProcessPersonalFavorites;
		searchRequest.ClientType = properties.ClientType;
		searchRequest.PersonalizationData = ((properties.PersonalizationData != null) ? properties.PersonalizationData.UserId : Guid.Empty);
		searchRequest.ResultsUrl = properties.ResultsUrl;
		searchRequest.QueryTag = properties.QueryTag;
		searchRequest.TotalRowsExactMinimum = properties.TotalRowsExactMinimum;
		searchRequest.ImpressionId = properties.ImpressionID;
		searchRequest.Properties = ((properties._Properties != null) ? ConvertQueryProperties(properties._Properties, propertiesToSkip) : null);
		searchRequest.SummaryLength = properties.SummaryLength;
		searchRequest.MaxSnippetLength = properties.MaxSnippetLength;
		searchRequest.DesiredSnippetLength = properties.DesiredSnippetLength;
		searchRequest.UILanguage = properties.UILanguage;
		searchRequest.BlockDedupeMode = properties.BlockDedupeMode;
		searchRequest.GenerateBlockRankLog = properties.GenerateBlockRankLog;
		searchRequest.TimeZoneId = properties.TimeZoneID;
		searchRequest.UseOLSQuery = properties.UseOLSQuery;
		searchRequest.OLSQuerySession = properties.OLSQuerySession;
		SearchRequest searchRequest2 = searchRequest;
		if (properties is KeywordQueryProperties keywordQueryProperties)
		{
			searchRequest2.SelectProperties = ((keywordQueryProperties.SelectProperties != null) ? keywordQueryProperties.SelectProperties.ToArray() : null);
			searchRequest2.RefinementFilters = ((keywordQueryProperties.RefinementFilters != null) ? keywordQueryProperties.RefinementFilters.ToArray() : null);
			searchRequest2.Refiners = keywordQueryProperties.Refiners;
			searchRequest2.HiddenConstraints = keywordQueryProperties.HiddenConstraints;
			if (keywordQueryProperties.SortList != null)
			{
				searchRequest2.SortList = new Sort[keywordQueryProperties.SortList.Count];
				keywordQueryProperties.SortList.CopyTo(searchRequest2.SortList, 0);
			}
			searchRequest2.EnableFQL = keywordQueryProperties.EnableFQL;
			if (keywordQueryProperties.ReorderingRules != null)
			{
				searchRequest2.ReorderingRules = new ReorderingRule[keywordQueryProperties.ReorderingRules.Count];
				keywordQueryProperties.ReorderingRules.CopyTo(searchRequest2.ReorderingRules, 0);
			}
			searchRequest2.TrimDuplicatesIncludeId = keywordQueryProperties.TrimDuplicatesIncludeId;
			searchRequest2.EnableSorting = keywordQueryProperties.EnableSorting;
			searchRequest2.CollapseSpecification = keywordQueryProperties.CollapseSpecification;
		}
		return searchRequest2;
	}

	private static bool IsValidRankingModel(string rankingModelId)
	{
		Guid result;
		if (!KillSwitchControl.SubstrateSearchValidateRankingModel)
		{
			return Guid.TryParse(rankingModelId, out result);
		}
		return true;
	}

	private static QueryProperty[] ConvertQueryProperties(PropertyBag properties, string[] propertiesToSkip)
	{
		List<QueryProperty> list = new List<QueryProperty>();
		List<string> list2 = new List<string>();
		foreach (KeyValuePair<string, object> item in properties.InternalStorage)
		{
			if (!propertiesToSkip.Contains(item.Key))
			{
				QueryProperty queryProperty = new QueryProperty();
				queryProperty.Name = item.Key;
				queryProperty.Value = ConvertQueryProperty(item.Value);
				QueryProperty queryProperty2 = queryProperty;
				if (queryProperty2.Value == null)
				{
					list2.Add($"{item.Key} of type {item.Value.GetType()}");
				}
				else
				{
					list.Add(queryProperty2);
				}
			}
		}
		if (list2.Count > 0 && ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(25041098u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Cannot convert following query properties - {0}", string.Join(", ", list2));
		}
		return list.ToArray();
	}

	private static QueryPropertyValue ConvertQueryProperty(object value)
	{
		if (value == null)
		{
			QueryPropertyValue queryPropertyValue = new QueryPropertyValue();
			queryPropertyValue.QueryPropertyValueTypeIndex = 0;
			return queryPropertyValue;
		}
		if (value is string)
		{
			QueryPropertyValue queryPropertyValue2 = new QueryPropertyValue();
			queryPropertyValue2.StrVal = (string)value;
			queryPropertyValue2.QueryPropertyValueTypeIndex = 1;
			return queryPropertyValue2;
		}
		if (value is int)
		{
			QueryPropertyValue queryPropertyValue3 = new QueryPropertyValue();
			queryPropertyValue3.IntVal = (int)value;
			queryPropertyValue3.QueryPropertyValueTypeIndex = 2;
			return queryPropertyValue3;
		}
		if (value is bool)
		{
			QueryPropertyValue queryPropertyValue4 = new QueryPropertyValue();
			queryPropertyValue4.BoolVal = (bool)value;
			queryPropertyValue4.QueryPropertyValueTypeIndex = 3;
			return queryPropertyValue4;
		}
		if (value is string[])
		{
			QueryPropertyValue queryPropertyValue5 = new QueryPropertyValue();
			queryPropertyValue5.StrArray = (string[])value;
			queryPropertyValue5.QueryPropertyValueTypeIndex = 4;
			return queryPropertyValue5;
		}
		return null;
	}

	private static string[] ToArray(this StringCollection col)
	{
		string[] array = new string[col.Count];
		col.CopyTo(array, 0);
		return array;
	}

	private static JObject SerializeToJson(SearchRequest searchRequest)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected O, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected O, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected O, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected O, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected O, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected O, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected O, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected O, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Expected O, but got Unknown
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected O, but got Unknown
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Expected O, but got Unknown
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Expected O, but got Unknown
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected O, but got Unknown
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Expected O, but got Unknown
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected O, but got Unknown
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Expected O, but got Unknown
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Expected O, but got Unknown
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Expected O, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Expected O, but got Unknown
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Expected O, but got Unknown
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Expected O, but got Unknown
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Expected O, but got Unknown
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Expected O, but got Unknown
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Expected O, but got Unknown
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Expected O, but got Unknown
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Expected O, but got Unknown
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Expected O, but got Unknown
		JObject val = new JObject(new object[47]
		{
			(object)new JProperty("Querytext", (object)searchRequest.Querytext),
			(object)new JProperty("QueryTemplate", (object)searchRequest.QueryTemplate),
			(object)new JProperty("EnableInterleaving", (object)searchRequest.EnableInterleaving),
			(object)new JProperty("EnableQueryRules", (object)searchRequest.EnableQueryRules),
			(object)new JProperty("SourceId", (object)searchRequest.SourceId),
			(object)new JProperty("StartRow", (object)searchRequest.StartRow),
			(object)new JProperty("RowLimit", (object)searchRequest.RowLimit),
			(object)new JProperty("RowsPerPage", (object)searchRequest.RowsPerPage),
			(object)new JProperty("SelectProperties", (object)SerliazlieArrayToJson(searchRequest.SelectProperties, (string x) => x)),
			(object)new JProperty("Culture", (object)searchRequest.Culture),
			(object)new JProperty("RefinementFilters", (object)SerliazlieArrayToJson(searchRequest.RefinementFilters, (string x) => x)),
			(object)new JProperty("Refiners", (object)searchRequest.Refiners),
			(object)new JProperty("HiddenConstraints", (object)searchRequest.HiddenConstraints),
			(object)new JProperty("SortList", (object)SerliazlieArrayToJson(searchRequest.SortList, SerializeSort)),
			(object)new JProperty("EnableStemming", (object)searchRequest.EnableStemming),
			(object)new JProperty("TrimDuplicates", (object)searchRequest.TrimDuplicates),
			(object)new JProperty("Timeout", (object)searchRequest.Timeout),
			(object)new JProperty("EnableNicknames", (object)searchRequest.EnableNicknames),
			(object)new JProperty("EnablePhonetic", (object)searchRequest.EnablePhonetic),
			(object)new JProperty("EnableFQL", (object)searchRequest.EnableFQL),
			(object)new JProperty("HitHighlightedProperties", (object)SerliazlieArrayToJson(searchRequest.HitHighlightedProperties, (string x) => x)),
			(object)new JProperty("EnableOrderingHitHighlightedProperty", (object)searchRequest.EnableOrderingHitHighlightedProperty),
			(object)new JProperty("HitHighlightedMultivaluePropertyLimit", (object)searchRequest.HitHighlightedMultivaluePropertyLimit),
			(object)new JProperty("BypassResultTypes", (object)searchRequest.BypassResultTypes),
			(object)new JProperty("ProcessBestBets", (object)searchRequest.ProcessBestBets),
			(object)new JProperty("ProcessPersonalFavorites", (object)searchRequest.ProcessPersonalFavorites),
			(object)new JProperty("ClientType", (object)searchRequest.ClientType),
			(object)new JProperty("PersonalizationData", (object)searchRequest.PersonalizationData),
			(object)new JProperty("ResultsUrl", (object)searchRequest.ResultsUrl),
			(object)new JProperty("QueryTag", (object)searchRequest.QueryTag),
			(object)new JProperty("ReorderingRules", (object)SerliazlieArrayToJson(searchRequest.ReorderingRules, SerializeReorderingRule)),
			(object)new JProperty("TrimDuplicatesIncludeId", (object)searchRequest.TrimDuplicatesIncludeId.ToString()),
			(object)new JProperty("TotalRowsExactMinimum", (object)searchRequest.TotalRowsExactMinimum),
			(object)new JProperty("ImpressionId", (object)searchRequest.ImpressionId),
			(object)new JProperty("Properties", (object)SerliazlieArrayToJson(searchRequest.Properties, SerializeQueryPropertyValue)),
			(object)new JProperty("SummaryLength", (object)searchRequest.SummaryLength),
			(object)new JProperty("MaxSnippetLength", (object)searchRequest.MaxSnippetLength),
			(object)new JProperty("DesiredSnippetLength", (object)searchRequest.DesiredSnippetLength),
			(object)new JProperty("UILanguage", (object)searchRequest.UILanguage),
			(object)new JProperty("BlockDedupeMode", (object)searchRequest.BlockDedupeMode),
			(object)new JProperty("GenerateBlockRankLog", (object)searchRequest.GenerateBlockRankLog),
			(object)new JProperty("EnableSorting", (object)searchRequest.EnableSorting),
			(object)new JProperty("CollapseSpecification", (object)searchRequest.CollapseSpecification),
			(object)new JProperty("QueryTemplatePropertiesUrl", (object)searchRequest.QueryTemplatePropertiesUrl),
			(object)new JProperty("TimeZoneId", (object)searchRequest.TimeZoneId),
			(object)new JProperty("UseOLSQuery", (object)searchRequest.UseOLSQuery),
			(object)new JProperty("OLSQuerySession", (object)searchRequest.OLSQuerySession)
		});
		if (IsValidRankingModel(searchRequest.RankingModelId))
		{
			((JContainer)val).Add((object)new JProperty("RankingModelId", (object)searchRequest.RankingModelId));
		}
		return val;
	}

	private static object SerializeSort(Sort sort)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		return (object)new JObject(new object[2]
		{
			(object)new JProperty("Direction", (object)((int)sort.Direction).ToString()),
			(object)new JProperty("Property", (object)sort.Property)
		});
	}

	private static object SerializeReorderingRule(ReorderingRule rule)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		return (object)new JObject(new object[3]
		{
			(object)new JProperty("MatchType", (object)rule.MatchType),
			(object)new JProperty("MatchValue", (object)rule.MatchValue),
			(object)new JProperty("Boost", (object)rule.Boost)
		});
	}

	private static object SerializeQueryPropertyValue(QueryProperty value)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		JObject val = (JObject)(value.Value.QueryPropertyValueTypeIndex switch
		{
			0 => (object)new JObject((object)new JProperty("QueryPropertyValueTypeIndex", (object)0)), 
			1 => (object)new JObject(new object[2]
			{
				(object)new JProperty("QueryPropertyValueTypeIndex", (object)1),
				(object)new JProperty("StrVal", (object)value.Value.StrVal)
			}), 
			2 => (object)new JObject(new object[2]
			{
				(object)new JProperty("QueryPropertyValueTypeIndex", (object)2),
				(object)new JProperty("IntVal", (object)value.Value.IntVal)
			}), 
			3 => (object)new JObject(new object[2]
			{
				(object)new JProperty("QueryPropertyValueTypeIndex", (object)3),
				(object)new JProperty("BoolVal", (object)value.Value.BoolVal)
			}), 
			4 => (object)new JObject(new object[2]
			{
				(object)new JProperty("QueryPropertyValueTypeIndex", (object)4),
				(object)new JProperty("StrArray", (object)SerliazlieArrayToJson(value.Value.StrArray, (string x) => x))
			}), 
			_ => (object)new JObject((object)new JProperty("QueryPropertyValueTypeIndex", (object)5)), 
		});
		return (object)new JObject(new object[2]
		{
			(object)new JProperty("Name", (object)value.Name),
			(object)new JProperty("Value", (object)val)
		});
	}

	private static JArray SerliazlieArrayToJson<T>(IEnumerable<T> arr, Func<T, object> elementSerializer)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		return new JArray((object)arr.Select((T value) => elementSerializer(value)));
	}
}
