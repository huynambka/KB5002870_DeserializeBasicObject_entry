using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Hashing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.TenantMapping.Location;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.Office.Server.Search.Query.Pipeline.Processing;
using Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.TenantMapping;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal class QueryPipelineCacheManager
{
	private sealed class TenantLookupCreationLock
	{
	}

	private const int MaxAttemptsToRecreateLookup = 3;

	protected const int _OptedOutQueryRuleIdField = 0;

	protected const int _DefaultResultSourceIdField = 0;

	private readonly TenantLookupCreationLock mutex = new TenantLookupCreationLock();

	private static string componentName = typeof(QueryPipelineCacheManager).FullName;

	protected readonly QueryPipelineComponent _Component;

	private ITenantLocationLookup _TenantLookup;

	private ResultItemTypeDatabase _ResultItemTypeDatabase;

	protected ConcurrentDictionary<Guid, QueryExecutionContext> _QueryExecutionContexts = new ConcurrentDictionary<Guid, QueryExecutionContext>();

	protected ConcurrentDictionary<Guid, SearchProvider> _SearchProviders = new ConcurrentDictionary<Guid, SearchProvider>();

	protected ConcurrentDictionary<Guid, QueryRule> _QueryRules = new ConcurrentDictionary<Guid, QueryRule>();

	protected ConcurrentDictionary<Guid, ReadOnlySource> _SourcesForTree = new ConcurrentDictionary<Guid, ReadOnlySource>();

	protected ConcurrentDictionary<Guid, QueryTransform> _QueryTransforms = new ConcurrentDictionary<Guid, QueryTransform>();

	protected ConcurrentDictionary<Guid, UserSegment> _UserSegments = new ConcurrentDictionary<Guid, UserSegment>();

	protected LevelledCacheForOwner<CacheLevelData> _CacheTree = new LevelledCacheForOwner<CacheLevelData>();

	protected ConcurrentDictionary<string, ConcurrentQueue<IFlowHandle>> _DociIdIndexFlowHandles = new ConcurrentDictionary<string, ConcurrentQueue<IFlowHandle>>();

	protected BlockPredictor _BlockPlacer;

	protected ReaderWriterLockSlim _BlockPlacerRWLock = new ReaderWriterLockSlim();

	protected ResultItemTypeDatabase ResultItemTypeDatabase
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0022: Expected O, but got Unknown
			ResultItemTypeDatabase obj = _ResultItemTypeDatabase;
			if (obj == null)
			{
				ResultItemTypeDatabase val = new ResultItemTypeDatabase(_Component.SearchApplication);
				ResultItemTypeDatabase val2 = val;
				_ResultItemTypeDatabase = val;
				obj = val2;
			}
			return obj;
		}
	}

	protected QueryPipelineComponent Component => _Component;

	internal QueryPipelineCacheManager(QueryPipelineComponent component)
	{
		_Component = component;
	}

	internal virtual QueryExecutionContext PrepareQueryExecutionContext(Guid correlationId, QueryProperties properties)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			List<CacheLevelData> queryConfigData = GetQueryConfigData(properties);
			QueryConfiguration queryConfiguration = new QueryConfiguration(this);
			queryConfiguration.Populate(properties, queryConfigData);
			List<QueryRuleEvaluationRecord> list = new List<QueryRuleEvaluationRecord>();
			foreach (QueryRule queryRule in queryConfiguration.QueryRules)
			{
				list.Add(new QueryRuleEvaluationRecord(queryRule));
			}
			List<KeywordLookup> list2 = new List<KeywordLookup>();
			BloomFilter<int> tenantPopularQueryCRCs = null;
			foreach (CacheLevelData item in queryConfigData)
			{
				if (item != null)
				{
					if (item.KeywordLookup != null)
					{
						list2.Add(item.KeywordLookup);
					}
					if (item.PopularQueryCRCs != null)
					{
						tenantPopularQueryCRCs = item.PopularQueryCRCs;
					}
				}
			}
			QueryExecutionContext queryExecutionContext = new QueryExecutionContext(queryConfiguration, list, list2, tenantPopularQueryCRCs);
			if (!_QueryExecutionContexts.TryAdd(correlationId, queryExecutionContext))
			{
				throw new SearchQueryException();
			}
			return queryExecutionContext;
		}
		finally
		{
			stopwatch.Stop();
			ULS.SendTraceTag(3471451u, ULSCat.msoulscat_SEARCH_Query, (stopwatch.ElapsedMilliseconds > 100) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, componentName + " : PrepareQueryExecutionContext took {0} milliseconds.", stopwatch.ElapsedMilliseconds);
		}
	}

	internal virtual void DeleteQueryExecutionContext(Guid correlationId)
	{
		_QueryExecutionContexts.TryRemove(correlationId, out var _);
	}

	internal virtual QueryExecutionContext GetQueryExecutionContext(Guid correlationId)
	{
		_QueryExecutionContexts.TryGetValue(correlationId, out var value);
		return value;
	}

	internal bool ContainsKey(Guid correlationId)
	{
		return _QueryExecutionContexts.ContainsKey(correlationId);
	}

	internal ISource GetSource(Guid sourceId)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		ReadOnlySource value = null;
		if (!_SourcesForTree.TryGetValue(sourceId, out value))
		{
			ULS.SendTraceTag(922569u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, componentName + "QueryPipelineCacheManager:GetSource - Cannot find Source wih Id: {0}, Number of entries: {1}, Entries: [{2}], " + sourceId.ToString(), _SourcesForTree.Count, string.Join(", ", _SourcesForTree.Keys));
			throw new QueryPropertyOutOfRangeException("SourceId");
		}
		if (!value.Active)
		{
			ULS.SendTraceTag(1360349u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, componentName + "QueryPipelineCacheManager:GetSource - Cannot query an inactive Source with Id: {0}", sourceId);
			throw new InactiveSourceQueriedException();
		}
		return (ISource)(object)value;
	}

	internal SearchProvider GetSearchProvider(Guid providerId)
	{
		SearchProvider value = null;
		if (!_SearchProviders.TryGetValue(providerId, out value))
		{
			ULS.SendTraceTag(922570u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, componentName + "QueryPipelineCacheManager:GetIntent - Cannot find Search Provider wih Id: {0}", providerId.ToString());
		}
		return value;
	}

	internal QueryRule GetQueryRule(Guid queryRuleId)
	{
		QueryRule value = null;
		if (!_QueryRules.TryGetValue(queryRuleId, out value))
		{
			ULS.SendTraceTag(922571u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, componentName + "QueryPipelineCacheManager:GetQueryRule - Cannot find Query Rule wih Id: {0}", queryRuleId.ToString());
		}
		return value;
	}

	internal UserSegment GetUserSegment(Guid userSegmentId)
	{
		UserSegment value = null;
		if (!_UserSegments.TryGetValue(userSegmentId, out value))
		{
			ULS.SendTraceTag(1978388u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, componentName + "QueryPipelineCacheManager:GetUserSegment - Cannot find User Segment wih Id: {0}", userSegmentId.ToString());
		}
		return value;
	}

	internal IFlowHandle GetCachedDocIdFlowHandle(string key)
	{
		IFlowHandle result = null;
		if (!_DociIdIndexFlowHandles.TryGetValue(key, out var value))
		{
			result = null;
		}
		else if (!value.TryDequeue(out result))
		{
			result = null;
		}
		return result;
	}

	internal void CacheDocIdFlowHandle(string key, IFlowHandle handle)
	{
		if (!_DociIdIndexFlowHandles.TryGetValue(key, out var value))
		{
			value = new ConcurrentQueue<IFlowHandle>();
			value.Enqueue(handle);
			_DociIdIndexFlowHandles.AddOrUpdate(key, value, delegate(string k, ConcurrentQueue<IFlowHandle> val)
			{
				val.Enqueue(handle);
				return val;
			});
		}
		else
		{
			value.Enqueue(handle);
		}
	}

	internal IMarsLookupService GetMarsLookupService()
	{
		return _Component.GetMarsLookupService();
	}

	protected virtual List<CacheLevelData> GetQueryConfigData(QueryProperties properties)
	{
		Guid sourceId = (Guid)properties["SourceId"];
		Guid localSPFarmId = SearchObjectOwner.LocalSPFarmId;
		Guid guid = (Guid)properties["PartitionId"];
		Guid guid2 = (guid.Equals(Guid.Empty) ? SearchObjectOwner.DefaultTenantId : guid);
		Guid guid3 = (Guid)properties["SiteId"];
		Guid guid4 = (Guid)properties["WebId"];
		int num = NumberOfConfiguredLevelsForOwner(localSPFarmId, guid2, guid3, guid4);
		List<CacheLevelData> list = default(List<CacheLevelData>);
		int num2 = default(int);
		if (!_CacheTree.Find(guid2, guid3, guid4, ref list, ref num2) && num2 < num)
		{
			byte b = 0;
			b = GetRequiredLevelsFlag(num2);
			List<CacheLevelData> list2 = ReadQueryConfigDataFromDb(sourceId, localSPFarmId, guid2, guid3, guid4, b, includeInactive: true, includeBestBetsOnly: true);
			for (int i = num2; i < list.Count; i++)
			{
				list[i] = list2[i];
			}
			_CacheTree.Add(guid2, guid3, guid4, (IList<CacheLevelData>)list2);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199872u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Query Config Tree after adding new nodes: " + ((object)_CacheTree).ToString());
			}
		}
		return list;
	}

	protected static byte GetRequiredLevelsFlag(int numFoundLevels)
	{
		byte b = 0;
		byte[] array = new byte[4] { 2, 4, 8, 16 };
		for (int i = numFoundLevels; i < array.Length; i++)
		{
			b |= array[i];
		}
		return b;
	}

	protected virtual int NumberOfConfiguredLevelsForOwner(Guid farmId, Guid tenantId, Guid siteCollectionId, Guid siteId)
	{
		return 4;
	}

	protected List<CacheLevelData> ReadQueryConfigDataFromDb(Guid sourceId, Guid farmId, Guid tenantId, Guid siteCollectionId, Guid siteId, byte levels, bool includeInactive, bool includeBestBetsOnly = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Expected O, but got Unknown
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected O, but got Unknown
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Expected O, but got Unknown
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		QueryRuleDatabaseManager val = new QueryRuleDatabaseManager(_Component.SearchApplication);
		CacheLevelData[] array = new CacheLevelData[4];
		CacheLevelData[] array2 = array;
		SearchObjectOwner val2 = new SearchObjectOwner(siteId, siteCollectionId, tenantId, farmId);
		Dictionary<Guid, SearchObjectOwner> dictionary = new Dictionary<Guid, SearchObjectOwner>();
		ULS.SendTraceTag(2199873u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : " + $"Reading config for sourceId {sourceId}, farmId {farmId}, tenantId {tenantId}, siteCollectionId {siteCollectionId}, siteId {siteId}, levels {levels}");
		using (SqlDataReader sqlDataReader = _Component.Database.GetQueryConfigurationForConsumer(sourceId, farmId, tenantId, siteCollectionId, siteId, levels, includeInactive, includeBestBetsOnly))
		{
			QueryRuleCollection val3 = val.QueryRuleCollectionBuilder(sqlDataReader, val2, true, dictionary, true);
			foreach (SearchObjectOwner value in dictionary.Values)
			{
				if (value.DisableInheritance)
				{
					CacheLevelData levelData = _CacheTree.GetLevelData(array2, value.Level);
					levelData.DisableInheritance = true;
				}
			}
			foreach (QueryRule item2 in val3)
			{
				CacheLevelData levelData2 = _CacheTree.GetLevelData(array2, item2.Owner.Level);
				_QueryRules.TryAdd(item2.Id, item2);
				levelData2.QueryRules.TryAdd(item2.Id, item2);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				SearchProvider val4 = new SearchProvider((IDataReader)sqlDataReader);
				_SearchProviders.TryAdd(val4.Id, val4);
			}
			sqlDataReader.NextResult();
			Dictionary<Guid, SourceRecord> dictionary2 = new Dictionary<Guid, SourceRecord>();
			if (!sqlDataReader.HasRows)
			{
				ULS.SendTraceTag(17438409u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : No result for sources when executing GetQueryConfigurationForConsumer (connection string: " + _Component.SearchApplication.SearchSettingsDatabaseConnectionString + ")");
			}
			bool flag = false;
			Guid guid = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
			while (sqlDataReader.Read())
			{
				SourceRecord val5 = new SourceRecord((IDataReader)sqlDataReader, _Component.SearchApplication);
				ReadOnlySource val6 = new ReadOnlySource(val5);
				_SourcesForTree.TryAdd(val6.Id, val6);
				dictionary2.Add(val5.Id, val5);
				CacheLevelData levelData3 = _CacheTree.GetLevelData(array2, val6.Owner.Level);
				levelData3.Sources.TryAdd(val6.Id, val6);
				if (val6.Id == guid)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(17438410u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Did not find LocalSharePointSourceGuid in the database (connection string: " + _Component.SearchApplication.SearchSettingsDatabaseConnectionString + ")");
			}
			sqlDataReader.NextResult();
			QueryTransformDatabaseHelper.ReadQueryTransformTable((IDataReader)sqlDataReader, dictionary2, true);
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				ResultItemType val7 = new ResultItemType((IDataReader)sqlDataReader);
				CacheLevelData levelData4 = _CacheTree.GetLevelData(array2, val7.Owner.Level);
				if (levelData4.ResultTypes == null)
				{
					levelData4.ResultTypes = new List<ResultItemType>();
				}
				levelData4.ResultTypes.Add(val7);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				RankingModelMapping val8 = new RankingModelMapping((IDataReader)sqlDataReader);
				CacheLevelData levelData5 = _CacheTree.GetLevelData(array2, val8.Owner.Level);
				levelData5.RankingModels.TryAdd(val8.ModelId, val8);
				if (val8.IsDefault)
				{
					levelData5.DefaultRankingModel = val8;
				}
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				SearchObjectOwner val9 = new SearchObjectOwner((IDataReader)sqlDataReader);
				Guid item = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
				CacheLevelData levelData6 = _CacheTree.GetLevelData(array2, val9.Level);
				if (levelData6.OptedOutQueryRuleIds == null)
				{
					levelData6.OptedOutQueryRuleIds = new HashSet<Guid>();
				}
				levelData6.OptedOutQueryRuleIds.Add(item);
			}
			sqlDataReader.NextResult();
			UserSegmentCollection val10 = val.UserSegmentCollectionBuilder(sqlDataReader, val2, true);
			foreach (UserSegment item3 in val10)
			{
				CacheLevelData levelData7 = _CacheTree.GetLevelData(array2, item3.Owner.Level);
				_UserSegments.TryAdd(item3.Id, item3);
				levelData7.UserSegments.TryAdd(item3.Id, item3);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				SearchObjectOwner val11 = new SearchObjectOwner((IDataReader)sqlDataReader);
				Guid defaultResultSourceId = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
				CacheLevelData levelData8 = _CacheTree.GetLevelData(array2, val11.Level);
				VolatileData volatileData = new VolatileData(levelData8.VolatileData);
				volatileData.DefaultResultSourceId = defaultResultSourceId;
				levelData8.VolatileData = volatileData;
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				SearchObjectOwner val12 = QueryParameterOwnerRecord.ReadOwner(sqlDataReader);
				DateTime queryParametersLastModified = (sqlDataReader.IsDBNull(5) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(sqlDataReader, 5));
				CacheLevelData levelData9 = _CacheTree.GetLevelData(array2, val12.Level);
				VolatileData volatileData2 = new VolatileData(levelData9.VolatileData);
				volatileData2.QueryParametersLastModified = queryParametersLastModified;
				levelData9.VolatileData = volatileData2;
			}
		}
		if ((levels & 4) == 4)
		{
			CacheLevelData levelData10 = _CacheTree.GetLevelData(array2, (SearchObjectLevel)2);
			levelData10.PopularQueryCRCs = _Component.Database.GetPopularQueriesBloomFilterForTenant(tenantId);
		}
		Guid tenantId2 = Guid.Empty;
		Guid siteCollectionId2 = Guid.Empty;
		for (int i = 0; i < array2.Length; i++)
		{
			if (i == _CacheTree.CacheIndex((SearchObjectLevel)2))
			{
				tenantId2 = tenantId;
			}
			else if (i == _CacheTree.CacheIndex((SearchObjectLevel)1))
			{
				siteCollectionId2 = siteCollectionId;
			}
			CacheLevelData cacheLevelData = array2[i];
			BuildResultTypeCalculator(cacheLevelData, tenantId2, siteCollectionId2);
			BuildContextConditionCalculator(cacheLevelData);
			BuildQueryPropertyExpressionCalculator(cacheLevelData);
			cacheLevelData?.ReBuildKeywordLookup();
		}
		foreach (SearchObjectOwner value2 in dictionary.Values)
		{
			CacheLevelData cacheLevelData2 = array2[_CacheTree.CacheIndex(value2.Level)];
			if (cacheLevelData2 != null)
			{
				cacheLevelData2.OwnerId = value2.DatabaseId;
			}
		}
		List<CacheLevelData> list = new List<CacheLevelData>(array2);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199874u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format("Query configuration loaded:\r\n*  SSA:\r\n{0}\r\n*  Tenant:\r\n{1}\r\n*  Site Collection:\r\n{2}\r\n*  Site:\r\n{3}", (array2[0] == null) ? "\r\n" : array2[0].ToString(), (array2[1] == null) ? "\r\n" : array2[1].ToString(), (array2[2] == null) ? "\r\n" : array2[2].ToString(), (array2[3] == null) ? "\r\n" : array2[3].ToString()));
		}
		if (list.TrueForAll((CacheLevelData x) => x == null))
		{
			ULS.SendTraceTag(17438411u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : All level data is null! Please check the content of the dbo.MSSSources table in the Search_Service_Application DB (connection string: " + _Component.SearchApplication.SearchSettingsDatabaseConnectionString + ")");
		}
		return list;
	}

	protected void BuildContextConditionCalculator(CacheLevelData data)
	{
		if (data == null)
		{
			return;
		}
		ConcurrentDictionary<Guid, QueryRule> queryRules = data.QueryRules;
		if (queryRules == null)
		{
			return;
		}
		ConcurrentDictionary<Guid, ContextConditionCalculator> concurrentDictionary = null;
		foreach (KeyValuePair<Guid, QueryRule> item in queryRules)
		{
			QueryRule value = item.Value;
			if (((OrderedCollectionBase<ContextCondition>)(object)value.ContextConditions).Count != 0)
			{
				ContextConditionCalculator contextConditionCalculator = new ContextConditionCalculator(this);
				contextConditionCalculator.Compile(value);
				if (concurrentDictionary == null)
				{
					concurrentDictionary = new ConcurrentDictionary<Guid, ContextConditionCalculator>();
				}
				concurrentDictionary.TryAdd(value.Id, contextConditionCalculator);
			}
		}
		data.ContextConditionCalculators = concurrentDictionary;
	}

	protected void BuildQueryPropertyExpressionCalculator(CacheLevelData data)
	{
		if (data == null)
		{
			return;
		}
		ConcurrentDictionary<Guid, QueryPropertyExpressionCalculator> concurrentDictionary = new ConcurrentDictionary<Guid, QueryPropertyExpressionCalculator>();
		foreach (KeyValuePair<Guid, QueryRule> queryRule in data.QueryRules)
		{
			QueryRule value = queryRule.Value;
			if (value.ChangeQueryAction != null && value.ChangeQueryAction.QueryTransform != null && ((OrderedCollectionBase<QueryPropertyExpression>)(object)value.ChangeQueryAction.QueryTransform.QueryPropertyExpressions).Count > 0)
			{
				QueryPropertyExpressionCalculator queryPropertyExpressionCalculator = new QueryPropertyExpressionCalculator(this);
				queryPropertyExpressionCalculator.Compile(value.ChangeQueryAction.QueryTransform, value.IsSystem);
				concurrentDictionary.TryAdd(value.ChangeQueryAction.QueryTransform.Id, queryPropertyExpressionCalculator);
			}
			foreach (CreateResultBlockAction item in (OrderedCollectionBase<CreateResultBlockAction>)(object)value.CreateResultBlockActions)
			{
				if (item.QueryTransform != null && ((OrderedCollectionBase<QueryPropertyExpression>)(object)item.QueryTransform.QueryPropertyExpressions).Count > 0)
				{
					QueryPropertyExpressionCalculator queryPropertyExpressionCalculator2 = new QueryPropertyExpressionCalculator(this);
					queryPropertyExpressionCalculator2.Compile(item.QueryTransform, value.IsSystem);
					concurrentDictionary.TryAdd(item.QueryTransform.Id, queryPropertyExpressionCalculator2);
				}
			}
		}
		foreach (KeyValuePair<Guid, ReadOnlySource> source in data.Sources)
		{
			ReadOnlySource value2 = source.Value;
			if (value2.QueryTransform != null && ((OrderedCollectionBase<QueryPropertyExpression>)(object)value2.QueryTransform.QueryPropertyExpressions).Count > 0)
			{
				QueryPropertyExpressionCalculator queryPropertyExpressionCalculator3 = new QueryPropertyExpressionCalculator(this);
				queryPropertyExpressionCalculator3.Compile(value2.QueryTransform, value2.BuiltIn);
				concurrentDictionary.TryAdd(value2.QueryTransform.Id, queryPropertyExpressionCalculator3);
			}
		}
		data.QueryPropertyExpressionCalculators = concurrentDictionary;
	}

	protected void BuildResultTypeCalculator(CacheLevelData data, Guid tenantId, Guid siteCollectionId)
	{
		if (data == null)
		{
			return;
		}
		List<ResultItemType> resultTypes = data.ResultTypes;
		if (resultTypes == null)
		{
			return;
		}
		ConcurrentDictionary<Guid, ResultTypeCalculator> concurrentDictionary = null;
		Dictionary<Guid, List<ResultItemType>> dictionary = new Dictionary<Guid, List<ResultItemType>>();
		foreach (ResultItemType item2 in resultTypes)
		{
			if (!item2.IsDeleted)
			{
				List<ResultItemType> list;
				if (dictionary.ContainsKey(item2.SourceID))
				{
					list = dictionary[item2.SourceID];
				}
				else
				{
					list = new List<ResultItemType>();
					dictionary[item2.SourceID] = list;
				}
				list.Add(item2);
			}
		}
		if (dictionary.Count > 0)
		{
			concurrentDictionary = new ConcurrentDictionary<Guid, ResultTypeCalculator>();
			foreach (KeyValuePair<Guid, List<ResultItemType>> item3 in dictionary)
			{
				if (item3.Key != Guid.Empty && dictionary.ContainsKey(Guid.Empty))
				{
					List<ResultItemType> list2 = dictionary[Guid.Empty];
					foreach (ResultItemType item4 in list2)
					{
						item3.Value.Add(item4);
					}
				}
				item3.Value.Sort((ResultItemType x, ResultItemType y) => x.RulePriority - y.RulePriority);
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				List<ResultTypeCalculator.RuleItemRec> list3 = new List<ResultTypeCalculator.RuleItemRec>();
				foreach (ResultItemType item5 in item3.Value)
				{
					List<string> list4 = new List<string>();
					if (item5.DisplayProperties != null)
					{
						string[] array = item5.DisplayProperties.Split(',');
						string[] array2 = array;
						foreach (string text in array2)
						{
							string text2 = text.Trim();
							if (text2.Length > 0)
							{
								list4.Add(text2);
								if (item5.OptimizeForFrequentUse)
								{
									hashSet.Add(text2);
								}
							}
						}
					}
					string text3 = item5.Rules.ToExpression();
					ResultTypeCalculator.RuleItemRec item = new ResultTypeCalculator.RuleItemRec(item5.ID, list4, text3, item5.LogForQueryRules);
					list3.Add(item);
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2389409u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : New ResultType rule: type {0}, rule {1} ", new object[2] { item5.ID, text3 });
					}
				}
				ResultTypeCalculator resultTypeCalculator = new ResultTypeCalculator((string name) => GetFieldType(name, tenantId, siteCollectionId));
				resultTypeCalculator.AlwaysSelectFields = hashSet.ToList();
				try
				{
					resultTypeCalculator.Compile(list3);
				}
				catch (Exception ex)
				{
					resultTypeCalculator = null;
					ULS.SendTraceTag(922574u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + "Exception while compiling result type rules: {0}", new object[1] { Logs.ExceptionInfo(ex) });
				}
				if (resultTypeCalculator != null)
				{
					concurrentDictionary.TryAdd(item3.Key, resultTypeCalculator);
				}
			}
		}
		data.ResultTypeCalculators = concurrentDictionary;
	}

	private ITenantLocationLookup CreateLookup(IndexSystemIndexType type)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		string text = Component.NodeLocal.NodeProperties["Managed.SystemManager.ConstellationName"] as string;
		SearchServiceApplicationAccessor val = new SearchServiceApplicationAccessor(SsaUtil.GetSearchServiceApplication(QueryPipelineEvaluatorBinder.LocalNode));
		IIndexSystemRepository indexSystems = DatabaseHelper.GetIndexSystems((ISearchServiceApplicationAccessor)(object)val, text, (ITopologyConfiguration)null);
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository((ISearchServiceApplicationAccessor)(object)val, text, (ITopologyConfiguration)null);
		ITopologyConfiguration settings = SearchTopology.GetSettings((ISearchServiceApplicationAccessor)(object)val);
		return TenantLookupFactory.CreateForQuery(indexSystems, type, tenantRepository, settings);
	}

	private string GetIndexSystemForTenant(Guid tenantId)
	{
		int num = 0;
		while (true)
		{
			lock (mutex)
			{
				if (_TenantLookup == null)
				{
					_TenantLookup = CreateLookup((IndexSystemIndexType)1);
				}
				try
				{
					TenantLocation tenantLocation = _TenantLookup.GetTenantLocation(tenantId);
					return tenantLocation.IndexSystem.IndexSystemName;
				}
				catch (SqlException ex)
				{
					_TenantLookup = null;
					if (++num >= 3)
					{
						throw Extensions.PreserveStackTrace((Exception)ex);
					}
					ULS.SendTraceTag(9052819u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, $"GetTenantLocation failed for {tenantId}, will recreate the tenant tookup and try again (attempt {num} out of {3}); details: {Logs.ExceptionInfo((Exception)ex)}");
				}
			}
		}
	}

	internal ITypeDescriptor GetFieldType(string field, Guid tenantId, Guid siteCollectionId)
	{
		string indexSystemForTenant = GetIndexSystemForTenant(tenantId);
		ISchemaCatalogLookup schemaLookup = _Component.GetSchemaLookup();
		if (schemaLookup == null)
		{
			ULS.SendTraceTag(2209440u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + "SchemaCatalogLookup is null");
			return null;
		}
		if (!QueryPipelineComponent.GetPropertyType(schemaLookup, field, tenantId, siteCollectionId, indexSystemForTenant, logMissingField: false, out var type, out var _))
		{
			return null;
		}
		ITypeDescriptor result = null;
		if (type == typeof(string))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.StringType;
		}
		else if (type == typeof(int))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.Int32Type;
		}
		else if (type == typeof(long))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.Int64Type;
		}
		else if (type == typeof(DateTime))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.DateTimeType;
		}
		else if (type == typeof(double))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.DoubleType;
		}
		else if (type == typeof(decimal))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.DecimalType;
		}
		else if (type == typeof(bool))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.BooleanType;
		}
		else if (type == typeof(List<string>))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType);
		}
		else if (type == typeof(List<int>))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int32Type);
		}
		else if (type == typeof(List<DateTime>))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.DateTimeType);
		}
		else if (type == typeof(List<double>))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.DoubleType);
		}
		else if (type == typeof(List<decimal>))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.DecimalType);
		}
		else if (type == typeof(List<bool>))
		{
			result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.BooleanType);
		}
		else
		{
			ULS.SendTraceTag(2404996u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + $"Field {field} is of unsupported type {type.FullName}");
		}
		return result;
	}

	internal void LoadBlockPlacerModels()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (_BlockPlacer == null)
		{
			ULS.SendTraceTag(1980489u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, componentName + "BlockRanking: Setting up OOB model");
			_BlockPlacer = new BlockPredictor();
		}
		ResultBlockRankingModelUpdate val = new ResultBlockRankingModelUpdate();
		_BlockPlacer = val.ReadUpdatedTenantModels(_Component.SearchApplication, _BlockPlacer);
	}

	public double PredictClickProbability(ResultTable rt, string userQuery, Guid tenantId, int lcid)
	{
		QueryLogPageImpressionBlock blockFeatures = QueryLogProcessor.GetBlockFeatures(rt, userQuery, 0, false, lcid);
		blockFeatures.TenantId = tenantId;
		double result = BlockClickPredictModel.ErrorPClick;
		bool flag = false;
		try
		{
			flag = _BlockPlacerRWLock.TryEnterReadLock(1000);
			if (_BlockPlacer != null)
			{
				result = _BlockPlacer.Predict(blockFeatures.TenantId, blockFeatures);
			}
			else
			{
				ULS.SendTraceTag(1980490u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, componentName + "BlockRanking: OOB model not set");
			}
		}
		catch (Exception ex)
		{
			if (ex is ApplicationException)
			{
				ULS.SendTraceTag(2199877u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + $"Timeout while trying to evaluate pClick for blockId '{blockFeatures.BlockId}': {Logs.ExceptionInfo(ex)}");
				result = _BlockPlacer.Prior.Predict(blockFeatures);
			}
			else
			{
				ULS.SendTraceTag(2199878u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + $"Exception while trying to evaluate pClick for blockId '{blockFeatures.BlockId}': {Logs.ExceptionInfo(ex)}");
			}
		}
		finally
		{
			if (flag)
			{
				_BlockPlacerRWLock.ExitReadLock();
			}
		}
		return result;
	}
}
