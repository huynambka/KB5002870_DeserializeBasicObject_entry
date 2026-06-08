using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Hashing;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal class CacheLevelData
{
	public ConcurrentDictionary<Guid, QueryRule> QueryRules;

	public ConcurrentDictionary<Guid, ReadOnlySource> Sources;

	public volatile List<ResultItemType> ResultTypes;

	public ConcurrentDictionary<Guid, QueryTransform> QueryTransforms;

	public ConcurrentDictionary<Guid, RankingModelMapping> RankingModels;

	public RankingModelMapping DefaultRankingModel;

	public volatile HashSet<Guid> OptedOutQueryRuleIds;

	public ConcurrentDictionary<Guid, UserSegment> UserSegments;

	public volatile BloomFilter<int> PopularQueryCRCs;

	public volatile ConcurrentDictionary<Guid, ResultTypeCalculator> ResultTypeCalculators;

	public volatile ConcurrentDictionary<Guid, ContextConditionCalculator> ContextConditionCalculators;

	public volatile KeywordLookup KeywordLookup;

	public volatile ConcurrentDictionary<Guid, QueryPropertyExpressionCalculator> QueryPropertyExpressionCalculators;

	internal volatile VolatileData VolatileData;

	public bool DisableInheritance;

	public Guid OwnerId { get; set; }

	public Guid DefaultResultSourceId
	{
		get
		{
			return VolatileData.DefaultResultSourceId;
		}
		set
		{
			VolatileData.DefaultResultSourceId = value;
		}
	}

	public DateTime QueryParametersLastModified
	{
		get
		{
			return VolatileData.QueryParametersLastModified;
		}
		set
		{
			VolatileData.QueryParametersLastModified = value;
		}
	}

	public CacheLevelData()
	{
		QueryRules = new ConcurrentDictionary<Guid, QueryRule>();
		Sources = new ConcurrentDictionary<Guid, ReadOnlySource>();
		ResultTypes = null;
		RankingModels = new ConcurrentDictionary<Guid, RankingModelMapping>();
		DefaultRankingModel = null;
		QueryTransforms = new ConcurrentDictionary<Guid, QueryTransform>();
		OptedOutQueryRuleIds = null;
		UserSegments = new ConcurrentDictionary<Guid, UserSegment>();
		ResultTypeCalculators = null;
		ContextConditionCalculators = null;
		KeywordLookup = null;
		QueryPropertyExpressionCalculators = null;
		VolatileData = new VolatileData();
		DisableInheritance = false;
	}

	public bool IsEmpty()
	{
		if (QueryRules.Count == 0 && Sources.Count == 0 && (ResultTypes == null || ResultTypes.Count == 0) && RankingModels.Count == 0 && QueryTransforms.Count == 0 && (OptedOutQueryRuleIds == null || OptedOutQueryRuleIds.Count == 0))
		{
			return UserSegments.Count == 0;
		}
		return false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("  QueryRuleIds: ");
		ConcurrentDictionary<Guid, QueryRule> queryRules = QueryRules;
		foreach (Guid key in queryRules.Keys)
		{
			stringBuilder.AppendFormat("{0}, ", key);
		}
		stringBuilder.Append("  SourceIds: ");
		ConcurrentDictionary<Guid, ReadOnlySource> sources = Sources;
		foreach (Guid key2 in sources.Keys)
		{
			stringBuilder.AppendFormat("{0}, ", key2);
		}
		stringBuilder.Append("  ResultItemTypeIds: ");
		List<ResultItemType> resultTypes = ResultTypes;
		if (resultTypes != null)
		{
			foreach (ResultItemType item in resultTypes)
			{
				stringBuilder.AppendFormat("{0}, ", item.ID);
			}
		}
		stringBuilder.Append("  RankingModels: ");
		foreach (Guid key3 in RankingModels.Keys)
		{
			stringBuilder.AppendFormat("{0}, ", key3.ToString());
		}
		stringBuilder.Append(" Opted out QueryRule Ids: ");
		HashSet<Guid> optedOutQueryRuleIds = OptedOutQueryRuleIds;
		if (optedOutQueryRuleIds != null)
		{
			foreach (Guid item2 in optedOutQueryRuleIds)
			{
				stringBuilder.AppendFormat("{0}, ", item2);
			}
		}
		stringBuilder.Append("  UserSegmentIds: ");
		ConcurrentDictionary<Guid, UserSegment> userSegments = UserSegments;
		foreach (Guid key4 in userSegments.Keys)
		{
			stringBuilder.AppendFormat("{0}, ", key4);
		}
		stringBuilder.AppendFormat("{0}, ", DefaultResultSourceId);
		stringBuilder.AppendFormat("{0}", QueryParametersLastModified);
		if (PopularQueryCRCs != null)
		{
			stringBuilder.AppendFormat(" Popular Queries Bloom Filter: m={0}, n={1}, false positive p={2}%", PopularQueryCRCs.M, PopularQueryCRCs.N, 100.0 * PopularQueryCRCs.FalsePositiveProbability());
		}
		return stringBuilder.ToString();
	}

	internal void ReBuildKeywordLookup()
	{
		if (QueryRules.Count < 1)
		{
			KeywordLookup = null;
			return;
		}
		KeywordLookupBuilder keywordLookupBuilder = new KeywordLookupBuilder();
		ConcurrentDictionary<Guid, QueryRule> queryRules = QueryRules;
		foreach (KeyValuePair<Guid, QueryRule> item in queryRules)
		{
			QueryRule value = item.Value;
			foreach (QueryCondition item2 in (OrderedCollectionBase<QueryCondition>)(object)value.QueryConditions)
			{
				item2.Accept((IQueryConditionVisitor)(object)keywordLookupBuilder);
			}
		}
		KeywordLookup lookup = keywordLookupBuilder.GetLookup();
		KeywordLookup = ((!lookup.IsEmpty) ? lookup : null);
	}
}
