using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

public sealed class QueryConfiguration
{
	private static string componentName = typeof(QueryConfiguration).Name;

	private readonly QueryPipelineCacheManager _CacheManager;

	private QueryProperties _Properties;

	private ConcurrentDictionary<Guid, ISource> _Sources = new ConcurrentDictionary<Guid, ISource>();

	private ConcurrentDictionary<Guid, SearchProvider> _SearchProviders = new ConcurrentDictionary<Guid, SearchProvider>();

	private ConcurrentDictionary<Guid, QueryRule> _QueryRules = new ConcurrentDictionary<Guid, QueryRule>();

	private ConcurrentDictionary<Guid, ISource> _SourcesFromTree = new ConcurrentDictionary<Guid, ISource>();

	private ConcurrentDictionary<Guid, QueryTransform> _QueryTransforms = new ConcurrentDictionary<Guid, QueryTransform>();

	private ConcurrentDictionary<int, ResultItemType> _ResultItemTypes = new ConcurrentDictionary<int, ResultItemType>();

	private ConcurrentDictionary<Guid, RankingModelMapping> _RankingModels = new ConcurrentDictionary<Guid, RankingModelMapping>();

	private RankingModelMapping _DefaultRankingModel;

	private ConcurrentDictionary<Guid, List<ResultTypeCalculator>> _ResultTypeCalculators = new ConcurrentDictionary<Guid, List<ResultTypeCalculator>>();

	private ConcurrentDictionary<Guid, ContextConditionCalculator> _ContextConditionCalculators = new ConcurrentDictionary<Guid, ContextConditionCalculator>();

	private ConcurrentDictionary<Guid, QueryPropertyExpressionCalculator> _QueryPropertyExpressionCalculators = new ConcurrentDictionary<Guid, QueryPropertyExpressionCalculator>();

	private ConcurrentDictionary<Guid, UserSegment> _UserSegments = new ConcurrentDictionary<Guid, UserSegment>();

	private ConcurrentDictionary<Guid, DateTime> _QueryParameterLastModifiedTimestamps = new ConcurrentDictionary<Guid, DateTime>();

	private ExecutionContext _executionContext;

	public ExecutionContext UserContext
	{
		get
		{
			return _executionContext.CreateCopy();
		}
		internal set
		{
			_executionContext = value;
		}
	}

	public SPServiceContext ServiceContext { get; internal set; }

	public List<string> HitHighlightedProperties { get; set; }

	internal List<string> AlwaysSelectFieldsFromResultTypes { get; set; }

	public IEnumerable<ISource> Sources => _Sources.Values;

	public IEnumerable<SearchProvider> SearchProviders => _SearchProviders.Values;

	public IEnumerable<QueryRule> QueryRules => _QueryRules.Values;

	public IEnumerable<UserSegment> UserSegments => _UserSegments.Values;

	public IReadOnlyPropertyCollection QueryProperties => (IReadOnlyPropertyCollection)(object)_Properties;

	internal bool BypassResultTypes => _Properties.BypassResultTypes;

	internal IEnumerable<ISource> SourcesFromTree => _SourcesFromTree.Values;

	internal QueryConfiguration(QueryPipelineCacheManager cacheManager)
	{
		_CacheManager = cacheManager;
		UserContext = ExecutionContext.Capture();
	}

	internal void Populate(QueryProperties properties, List<CacheLevelData> levelData)
	{
		_Properties = properties;
		if (!properties.SourceId.Equals(Source.PropertyRetrievalId))
		{
			Guid sourceId = AssignSourceIdValue(properties, levelData);
			ReadOnlySource val = null;
			ISource source = GetSource(sourceId);
			val = (ReadOnlySource)(object)((source is ReadOnlySource) ? source : null);
			_Sources.TryAdd(val.Id, (ISource)(object)val);
			_SearchProviders.TryAdd(val.ProviderId, _CacheManager.GetSearchProvider(val.ProviderId));
		}
		bool flag = false;
		HashSet<Guid> hashSet = new HashSet<Guid>();
		bool flag2 = _CacheManager is EvaluationModeCacheManager;
		for (int i = 0; i < levelData.Count; i++)
		{
			CacheLevelData cacheLevelData = levelData[i];
			if (cacheLevelData != null)
			{
				if (cacheLevelData.OptedOutQueryRuleIds != null)
				{
					hashSet.UnionWith(cacheLevelData.OptedOutQueryRuleIds);
				}
				if (cacheLevelData.DisableInheritance && i == levelData.Count - 1)
				{
					flag = true;
				}
			}
		}
		for (int j = 0; j < levelData.Count; j++)
		{
			if (j == levelData.Count - 1)
			{
				flag = false;
			}
			CacheLevelData cacheLevelData2 = levelData[j];
			if (cacheLevelData2 == null)
			{
				continue;
			}
			ConcurrentDictionary<Guid, QueryRule> queryRules = cacheLevelData2.QueryRules;
			if (queryRules != null)
			{
				foreach (KeyValuePair<Guid, QueryRule> item in queryRules)
				{
					QueryRule value = item.Value;
					if (value != null && (flag2 || !hashSet.Contains(value.Id)) && (!flag || value.IsSystem))
					{
						_QueryRules.TryAdd(value.Id, value);
					}
				}
			}
			if (cacheLevelData2.Sources != null)
			{
				foreach (KeyValuePair<Guid, ReadOnlySource> source2 in cacheLevelData2.Sources)
				{
					ISource value2 = (ISource)(object)source2.Value;
					if (value2 != null && (!flag || value2.BuiltIn))
					{
						_SourcesFromTree.TryAdd(value2.Id, value2);
					}
				}
			}
			ConcurrentDictionary<Guid, QueryTransform> queryTransforms = cacheLevelData2.QueryTransforms;
			if (queryTransforms != null)
			{
				foreach (KeyValuePair<Guid, QueryTransform> item2 in queryTransforms)
				{
					QueryTransform value3 = item2.Value;
					if (value3 != null)
					{
						_QueryTransforms.TryAdd(value3.Id, value3);
					}
				}
			}
			ConcurrentDictionary<Guid, QueryPropertyExpressionCalculator> queryPropertyExpressionCalculators = cacheLevelData2.QueryPropertyExpressionCalculators;
			if (queryPropertyExpressionCalculators != null)
			{
				foreach (KeyValuePair<Guid, QueryPropertyExpressionCalculator> item3 in queryPropertyExpressionCalculators)
				{
					QueryPropertyExpressionCalculator value4 = ((ExpressionBaseCompatibleRec<object>)item3.Value).CreateWorker() as QueryPropertyExpressionCalculator;
					_QueryPropertyExpressionCalculators.TryAdd(item3.Key, value4);
				}
			}
			ConcurrentDictionary<Guid, ResultTypeCalculator> resultTypeCalculators = cacheLevelData2.ResultTypeCalculators;
			if (resultTypeCalculators != null)
			{
				foreach (KeyValuePair<Guid, ResultTypeCalculator> item4 in resultTypeCalculators)
				{
					List<ResultTypeCalculator> value5 = null;
					if (!_ResultTypeCalculators.TryGetValue(item4.Key, out value5))
					{
						value5 = new List<ResultTypeCalculator>();
						_ResultTypeCalculators.TryAdd(item4.Key, value5);
					}
					ResultTypeCalculator value6 = item4.Value;
					value5.Add(value6);
				}
			}
			ConcurrentDictionary<Guid, ContextConditionCalculator> contextConditionCalculators = cacheLevelData2.ContextConditionCalculators;
			if (contextConditionCalculators != null)
			{
				foreach (KeyValuePair<Guid, ContextConditionCalculator> item5 in contextConditionCalculators)
				{
					if (!hashSet.Contains(item5.Key))
					{
						ContextConditionCalculator value7 = ((ExpressionBaseCompatibleRec<bool?>)item5.Value).CreateWorker() as ContextConditionCalculator;
						_ContextConditionCalculators.TryAdd(item5.Key, value7);
					}
				}
			}
			List<ResultItemType> resultTypes = cacheLevelData2.ResultTypes;
			if (resultTypes != null)
			{
				foreach (ResultItemType item6 in resultTypes)
				{
					_ResultItemTypes.TryAdd(item6.ID, item6);
				}
			}
			foreach (RankingModelMapping value9 in cacheLevelData2.RankingModels.Values)
			{
				_RankingModels.TryAdd(value9.ModelId, value9);
			}
			if (_DefaultRankingModel == null)
			{
				_DefaultRankingModel = cacheLevelData2.DefaultRankingModel;
			}
			ConcurrentDictionary<Guid, UserSegment> userSegments = cacheLevelData2.UserSegments;
			if (userSegments != null)
			{
				foreach (KeyValuePair<Guid, UserSegment> item7 in userSegments)
				{
					UserSegment value8 = item7.Value;
					if (value8 != null)
					{
						_UserSegments.TryAdd(value8.Id, value8);
					}
				}
			}
			_QueryParameterLastModifiedTimestamps.TryAdd(cacheLevelData2.OwnerId, cacheLevelData2.QueryParametersLastModified);
		}
	}

	private Guid AssignSourceIdValue(QueryProperties properties, List<CacheLevelData> levelData)
	{
		Guid guid = Guid.Empty;
		Guid empty = Guid.Empty;
		if (properties.ContainsKey("SourceId"))
		{
			guid = (Guid)properties["SourceId"];
		}
		if (guid != Guid.Empty && IsValidSource(guid, levelData))
		{
			return guid;
		}
		empty = GetSourceByName(properties, levelData);
		if (empty != Guid.Empty)
		{
			ULS.SendTraceTag(2478930u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0}: AssignSourceIdValue: SourceId is either not specified or invalid.  Assigning result source by the specified name and level. Original SourceId is {1}. New SourceId is {2}, PartitionId={3}, SiteId={4}, WebId={5}", new object[6] { componentName, guid, empty, properties.PartitionId, properties.SiteId, properties.WebId });
		}
		if (empty == Guid.Empty)
		{
			empty = GetDefaultSourceId(properties, levelData);
			if (empty != Guid.Empty)
			{
				ULS.SendTraceTag(2478931u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "{0}: AssignSourceIdValue: SourceId is either not specified or invalid.  Assigning default result source. Original SourceId is {1}. New SourceId is {2}, PartitionId={3}, SiteId={4}, WebId={5}", new object[6] { componentName, guid, empty, properties.PartitionId, properties.SiteId, properties.WebId });
			}
		}
		if (empty != Guid.Empty)
		{
			properties["SourceId"] = empty;
			guid = empty;
		}
		return guid;
	}

	private bool IsValidSource(Guid sourceId, List<CacheLevelData> levelData)
	{
		bool result = false;
		for (int num = levelData.Count - 1; num >= 0; num--)
		{
			if (levelData[num] != null && levelData[num].Sources != null && levelData[num].Sources.ContainsKey(sourceId))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private Guid GetSourceByName(QueryProperties properties, List<CacheLevelData> levelData)
	{
		Guid result = Guid.Empty;
		string sourceName = (properties.ContainsKey("SourceName") ? (properties["SourceName"] as string) : null);
		string text = (properties.ContainsKey("SourceLevel") ? (properties["SourceLevel"] as string) : null);
		if (!string.IsNullOrEmpty(sourceName) && !string.IsNullOrEmpty(text))
		{
			List<Tuple<int, ReadOnlySource>> list = new List<Tuple<int, ReadOnlySource>>();
			for (int num = levelData.Count - 1; num >= 0; num--)
			{
				if (levelData[num] != null && levelData[num].Sources != null)
				{
					ReadOnlySource val = levelData[num].Sources.Values.Where((ReadOnlySource s) => string.Compare(s.Name, sourceName, StringComparison.OrdinalIgnoreCase) == 0).FirstOrDefault();
					if (val != null)
					{
						list.Add(Tuple.Create<int, ReadOnlySource>(num, val));
					}
				}
			}
			if (list.Count == 1)
			{
				result = list[0].Item2.Id;
			}
			else if (list.Count > 0)
			{
				int wantedSourceIndex = 3;
				string[] names = Enum.GetNames(typeof(SearchObjectLevel));
				for (int num2 = 0; num2 < names.Length; num2++)
				{
					if (string.Compare(names[num2], text, StringComparison.OrdinalIgnoreCase) == 0)
					{
						wantedSourceIndex = 3 - num2;
						break;
					}
				}
				result = ((!list.Exists((Tuple<int, ReadOnlySource> t) => t.Item1 == wantedSourceIndex)) ? list[0].Item2.Id : list.Where((Tuple<int, ReadOnlySource> t) => t.Item1 == wantedSourceIndex).FirstOrDefault().Item2.Id);
			}
		}
		return result;
	}

	private Guid GetDefaultSourceId(QueryProperties properties, List<CacheLevelData> levelData)
	{
		Guid guid = GetDefaultSourceIdForLevel(levelData, (SearchObjectLevel)0);
		if (guid == Guid.Empty)
		{
			guid = GetDefaultSourceIdForLevel(levelData, (SearchObjectLevel)1);
		}
		if (guid == Guid.Empty)
		{
			guid = GetDefaultSourceIdForLevel(levelData, (SearchObjectLevel)2);
		}
		if (guid == Guid.Empty)
		{
			guid = GetDefaultSourceIdForLevel(levelData, (SearchObjectLevel)3);
		}
		if (guid == Guid.Empty)
		{
			guid = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		}
		return guid;
	}

	private Guid GetDefaultSourceIdForLevel(List<CacheLevelData> levelData, SearchObjectLevel level)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected I4, but got Unknown
		Guid result = Guid.Empty;
		CacheLevelData cacheLevelData = levelData[3 - level];
		if (cacheLevelData != null)
		{
			result = cacheLevelData.DefaultResultSourceId;
		}
		return result;
	}

	public ISource GetSource(Guid sourceId)
	{
		ISource value = null;
		if (!_SourcesFromTree.TryGetValue(sourceId, out value))
		{
			value = _CacheManager.GetSource(sourceId);
		}
		return value;
	}

	public SearchProvider GetSearchProvider(Guid providerId)
	{
		SearchProvider value = null;
		if (!_SearchProviders.TryGetValue(providerId, out value))
		{
			value = _CacheManager.GetSearchProvider(providerId);
		}
		return value;
	}

	public QueryRule GetQueryRule(Guid queryRuleId)
	{
		QueryRule value = null;
		if (!_QueryRules.TryGetValue(queryRuleId, out value))
		{
			value = _CacheManager.GetQueryRule(queryRuleId);
		}
		return value;
	}

	internal UserSegment GetUserSegment(Guid userSegmentId)
	{
		UserSegment value = null;
		if (!_UserSegments.TryGetValue(userSegmentId, out value))
		{
			value = _CacheManager.GetUserSegment(userSegmentId);
		}
		return value;
	}

	internal IList<ResultTypeCalculator> GetResultTypeCalculators(Guid SourceId)
	{
		List<ResultTypeCalculator> value = null;
		if (!_ResultTypeCalculators.TryGetValue(SourceId, out value) && !_ResultTypeCalculators.TryGetValue(Guid.Empty, out value))
		{
			return null;
		}
		if (value == null)
		{
			return null;
		}
		List<ResultTypeCalculator> list = new List<ResultTypeCalculator>();
		foreach (ResultTypeCalculator item2 in value)
		{
			ResultTypeCalculator item = ((ExpressionBaseCompatibleRec<int>)(object)item2).CreateWorker() as ResultTypeCalculator;
			list.Add(item);
		}
		return list;
	}

	internal ContextConditionCalculator GetContextConditionCalculator(Guid QueryRuleId)
	{
		ContextConditionCalculator value = null;
		if (!_ContextConditionCalculators.TryGetValue(QueryRuleId, out value))
		{
			value = null;
		}
		return value;
	}

	internal QueryPropertyExpressionCalculator GetQueryPropertyExpressionCalculator(Guid queryTransformId)
	{
		QueryPropertyExpressionCalculator value = null;
		if (!_QueryPropertyExpressionCalculators.TryGetValue(queryTransformId, out value))
		{
			value = null;
		}
		return value;
	}

	public ResultItemType GetResultItemType(int Id)
	{
		if (!_ResultItemTypes.TryGetValue(Id, out var value))
		{
			return null;
		}
		return value;
	}

	internal RankingModelMapping GetRankingModelMapping(Guid modelId)
	{
		if (!_RankingModels.TryGetValue(modelId, out var value))
		{
			return null;
		}
		return value;
	}

	internal RankingModelMapping GetDefaultRankingModelMapping()
	{
		return _DefaultRankingModel;
	}

	internal IFlowHandle GetCachedDocIdFlowHandle(string key)
	{
		return _CacheManager.GetCachedDocIdFlowHandle(key);
	}

	internal void CacheDocIdFlowHandle(string key, IFlowHandle handle)
	{
		_CacheManager.CacheDocIdFlowHandle(key, handle);
	}

	public double PredictClickProbability(ResultTable rt, string userQuery, int lcid)
	{
		Guid tenantId = ((!(_Properties.PartitionId == Guid.Empty)) ? _Properties.PartitionId : SearchObjectOwner.DefaultTenantId);
		return _CacheManager.PredictClickProbability(rt, userQuery, tenantId, lcid);
	}

	internal IMarsLookupService GetMarsLookupService()
	{
		return _CacheManager.GetMarsLookupService();
	}

	internal Dictionary<string, string> GetQueryParameterLastModifiedTimestamps()
	{
		return _QueryParameterLastModifiedTimestamps.ToDictionary((KeyValuePair<Guid, DateTime> pair) => pair.Key.ToString(), (KeyValuePair<Guid, DateTime> pair) => pair.Value.ToString());
	}

	internal void AddCalculator(List<ResultTypeCalculator> calculators)
	{
		_ResultTypeCalculators.TryAdd(Guid.Empty, calculators);
	}
}
