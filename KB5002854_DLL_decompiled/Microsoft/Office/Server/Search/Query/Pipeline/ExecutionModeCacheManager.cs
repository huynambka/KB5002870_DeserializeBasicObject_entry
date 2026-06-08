using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Hashing;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal class ExecutionModeCacheManager : QueryPipelineCacheManager
{
	private class ResultTypeComparer : Comparer<ResultItemType>
	{
		public override int Compare(ResultItemType x, ResultItemType y)
		{
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			if (x.RulePriority < y.RulePriority)
			{
				return -1;
			}
			if (x.RulePriority > y.RulePriority)
			{
				return 1;
			}
			return 0;
		}
	}

	private class DeletedRecord
	{
		internal Guid RecId;

		internal SearchObjectOwner Owner;

		internal DeletedRecord(SqlDataReader reader, ExecutionModeCacheManager manager)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			RecId = reader.GetGuid(0);
			Owner = new SearchObjectOwner((IDataReader)reader);
			manager._SuspectedOwnersWithRemovedConfig.Add(Owner);
		}
	}

	private const int _UpdateAutoTimeSec = 20;

	private const int _CleanUpAutoTimeHr = 1;

	private const int _CleanUpOldAgeHr = 6;

	private static string componentName = typeof(ExecutionModeCacheManager).FullName;

	private Thread _UpdateThread;

	private AutoResetEvent _UpdateEvent;

	private DateTime _UpdateLastTime;

	private DateTime _CleanUpLastTime;

	private bool _CleanUpLastTimeInitialized;

	private TimeSpan _CleanUpInterval;

	private TimeSpan _CleanUpOldAge;

	private HashSet<SearchObjectOwner> _ConfiguredTenants;

	private HashSet<SearchObjectOwner> _ConfiguredSiteCollections;

	private HashSet<SearchObjectOwner> _ConfiguredSites;

	private bool _ConfiguredOwnersReady;

	private HashSet<SearchObjectOwner> _SuspectedOwnersWithRemovedConfig;

	internal ExecutionModeCacheManager(QueryPipelineComponent component)
		: base(component)
	{
		InitializeRefreshSettings();
	}

	private void InitializeRefreshSettings()
	{
		_UpdateLastTime = DateTime.Now.ToUniversalTime();
		_UpdateEvent = new AutoResetEvent(initialState: false);
		_UpdateThread = new Thread(UpdateCacheThread);
		_CleanUpLastTimeInitialized = false;
		_CleanUpInterval = new TimeSpan(1, 0, 0);
		_CleanUpOldAge = new TimeSpan(6, 0, 0);
		_ConfiguredTenants = new HashSet<SearchObjectOwner>();
		_ConfiguredSiteCollections = new HashSet<SearchObjectOwner>();
		_ConfiguredSites = new HashSet<SearchObjectOwner>();
		_ConfiguredOwnersReady = false;
		_SuspectedOwnersWithRemovedConfig = new HashSet<SearchObjectOwner>();
		_UpdateThread.Start();
	}

	public void StartUpdate()
	{
		_UpdateEvent.Set();
	}

	private void UpdateQueryRules(SqlDataReader reader, out Dictionary<SearchObjectOwner, CacheLevelData> affectedOwners)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SearchObjectOwner val = new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty);
		QueryRuleDatabaseManager val2 = new QueryRuleDatabaseManager(_Component.SearchApplication);
		QueryRuleCollection val3 = val2.QueryRuleCollectionBuilder(reader, val, true, (Dictionary<Guid, SearchObjectOwner>)null, true);
		affectedOwners = new Dictionary<SearchObjectOwner, CacheLevelData>();
		CacheLevelData cacheLevelData = default(CacheLevelData);
		foreach (QueryRule rule in val3)
		{
			if (!_CacheTree.GetPayloadForOwner(rule.Owner, ref cacheLevelData))
			{
				continue;
			}
			if (!affectedOwners.ContainsKey(rule.Owner))
			{
				affectedOwners.Add(rule.Owner, cacheLevelData);
			}
			if (rule.IsBestBetOnly)
			{
				_QueryRules.TryRemove(rule.Id, out var value);
				cacheLevelData.QueryRules.TryRemove(rule.Id, out value);
				continue;
			}
			_QueryRules.AddOrUpdate(rule.Id, rule, (Guid key, QueryRule oldValue) => rule);
			cacheLevelData.QueryRules.AddOrUpdate(rule.Id, rule, (Guid key, QueryRule oldValue) => rule);
		}
		reader.NextResult();
		CacheLevelData cacheLevelData2 = default(CacheLevelData);
		while (reader.Read())
		{
			DeletedRecord deletedRecord = new DeletedRecord(reader, this);
			if (_CacheTree.GetPayloadForOwner(deletedRecord.Owner, ref cacheLevelData2))
			{
				if (!affectedOwners.ContainsKey(deletedRecord.Owner))
				{
					affectedOwners.Add(deletedRecord.Owner, cacheLevelData2);
				}
				_QueryRules.TryRemove(deletedRecord.RecId, out var value2);
				cacheLevelData2.QueryRules.TryRemove(deletedRecord.RecId, out value2);
			}
		}
	}

	private void UpdateSourcesAndTransforms(SqlDataReader reader, out Dictionary<SearchObjectOwner, CacheLevelData> affectedOwners)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		Dictionary<Guid, SourceRecord> dictionary = new Dictionary<Guid, SourceRecord>();
		affectedOwners = new Dictionary<SearchObjectOwner, CacheLevelData>();
		CacheLevelData cacheLevelData = default(CacheLevelData);
		while (reader.Read())
		{
			SourceRecord val = new SourceRecord((IDataReader)reader, _Component.SearchApplication);
			ReadOnlySource source = new ReadOnlySource(val);
			if (_CacheTree.GetPayloadForOwner(source.Owner, ref cacheLevelData))
			{
				if (!affectedOwners.ContainsKey(source.Owner))
				{
					affectedOwners.Add(source.Owner, cacheLevelData);
				}
				dictionary.Add(val.Id, val);
				_SourcesForTree.AddOrUpdate(source.Id, source, (Guid key, ReadOnlySource oldValue) => source);
				cacheLevelData.Sources.AddOrUpdate(source.Id, source, (Guid key, ReadOnlySource oldValue) => source);
			}
		}
		reader.NextResult();
		QueryTransformDatabaseHelper.ReadQueryTransformTable((IDataReader)reader, dictionary, true);
		reader.NextResult();
		List<Guid> list = new List<Guid>();
		CacheLevelData cacheLevelData2 = default(CacheLevelData);
		while (reader.Read())
		{
			DeletedRecord deletedRecord = new DeletedRecord(reader, this);
			if (_CacheTree.GetPayloadForOwner(deletedRecord.Owner, ref cacheLevelData2))
			{
				if (!affectedOwners.ContainsKey(deletedRecord.Owner))
				{
					affectedOwners.Add(deletedRecord.Owner, cacheLevelData2);
				}
				_SourcesForTree.TryRemove(deletedRecord.RecId, out var value);
				cacheLevelData2.Sources.TryRemove(deletedRecord.RecId, out value);
				list.Add(deletedRecord.RecId);
			}
		}
		if (list.Count > 0)
		{
			ULS.SendTraceTag(17438408u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Removing " + list.Count + " sources: [" + string.Join(", ", list) + "]");
		}
	}

	private void UpdateResultItemTypes(SqlDataReader reader, out Dictionary<SearchObjectOwner, CacheLevelData> affectedOwners)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		affectedOwners = new Dictionary<SearchObjectOwner, CacheLevelData>();
		Dictionary<SearchObjectOwner, Dictionary<Guid, ResultItemType>> dictionary = new Dictionary<SearchObjectOwner, Dictionary<Guid, ResultItemType>>();
		CacheLevelData cacheLevelData = default(CacheLevelData);
		while (reader.Read())
		{
			ResultItemType val = new ResultItemType((IDataReader)reader);
			if (!_CacheTree.GetPayloadForOwner(val.Owner, ref cacheLevelData))
			{
				continue;
			}
			if (!affectedOwners.ContainsKey(val.Owner))
			{
				affectedOwners.Add(val.Owner, cacheLevelData);
			}
			if (!dictionary.TryGetValue(val.Owner, out var value))
			{
				value = new Dictionary<Guid, ResultItemType>();
				if (cacheLevelData.ResultTypes != null)
				{
					foreach (ResultItemType resultType in cacheLevelData.ResultTypes)
					{
						value.Add(resultType.InternalID, resultType);
					}
				}
				dictionary.Add(val.Owner, value);
			}
			if (value.ContainsKey(val.InternalID))
			{
				value.Remove(val.InternalID);
			}
			value.Add(val.InternalID, val);
		}
		reader.NextResult();
		CacheLevelData cacheLevelData2 = default(CacheLevelData);
		while (reader.Read())
		{
			DeletedRecord deletedRecord = new DeletedRecord(reader, this);
			if (!_CacheTree.GetPayloadForOwner(deletedRecord.Owner, ref cacheLevelData2))
			{
				continue;
			}
			if (!affectedOwners.ContainsKey(deletedRecord.Owner))
			{
				affectedOwners.Add(deletedRecord.Owner, cacheLevelData2);
			}
			if (!dictionary.TryGetValue(deletedRecord.Owner, out var value2))
			{
				value2 = new Dictionary<Guid, ResultItemType>();
				if (cacheLevelData2.ResultTypes != null)
				{
					foreach (ResultItemType resultType2 in cacheLevelData2.ResultTypes)
					{
						value2.Add(resultType2.InternalID, resultType2);
					}
				}
				dictionary.Add(deletedRecord.Owner, value2);
			}
			if (value2.ContainsKey(deletedRecord.RecId))
			{
				value2.Remove(deletedRecord.RecId);
			}
		}
		ResultTypeComparer comparer = new ResultTypeComparer();
		foreach (KeyValuePair<SearchObjectOwner, Dictionary<Guid, ResultItemType>> item in dictionary)
		{
			if (!affectedOwners.TryGetValue(item.Key, out var value3))
			{
				continue;
			}
			List<ResultItemType> list = new List<ResultItemType>();
			foreach (KeyValuePair<Guid, ResultItemType> item2 in item.Value)
			{
				list.Add(item2.Value);
			}
			list.Sort(comparer);
			value3.ResultTypes = list;
		}
	}

	private void UpdatePopularQueryCRCs(SqlDataReader reader, out bool updatedPopularQueryCrc)
	{
		updatedPopularQueryCrc = false;
		List<CacheLevelData> list = default(List<CacheLevelData>);
		int num2 = default(int);
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(0);
			byte[] buffer = reader.GetSqlBytes(1).Buffer;
			int num = _CacheTree.CacheIndex((SearchObjectLevel)2);
			_CacheTree.Find(guid, Guid.Empty, Guid.Empty, ref list, ref num2);
			if (num2 > num && list[num] != null)
			{
				updatedPopularQueryCrc = true;
				BloomFilter<int> popularQueryCRCs = new BloomFilter<int>(buffer);
				list[num].PopularQueryCRCs = popularQueryCRCs;
			}
		}
	}

	private void UpdateRankingModels(SqlDataReader reader, out bool rankingModelsChanged)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		rankingModelsChanged = false;
		CacheLevelData cacheLevelData = default(CacheLevelData);
		while (reader.Read())
		{
			rankingModelsChanged = true;
			RankingModelMapping rm = new RankingModelMapping((IDataReader)reader);
			if (_CacheTree.GetPayloadForOwner(rm.Owner, ref cacheLevelData))
			{
				cacheLevelData.RankingModels.AddOrUpdate(rm.ModelId, rm, (Guid key, RankingModelMapping oldValue) => (oldValue.Owner.Level < rm.Owner.Level) ? oldValue : rm);
				if (rm.IsDefault)
				{
					cacheLevelData.DefaultRankingModel = rm;
				}
				else if (cacheLevelData.DefaultRankingModel != null && cacheLevelData.DefaultRankingModel.ModelId == rm.ModelId)
				{
					cacheLevelData.DefaultRankingModel = null;
				}
			}
		}
	}

	private void UpdateOptedOutQueryRules(SqlDataReader reader, out bool optoutsFound)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		Dictionary<SearchObjectOwner, HashSet<Guid>> dictionary = new Dictionary<SearchObjectOwner, HashSet<Guid>>();
		optoutsFound = false;
		CacheLevelData cacheLevelData = default(CacheLevelData);
		while (reader.Read())
		{
			SearchObjectOwner val = new SearchObjectOwner((IDataReader)reader);
			Guid guid = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			if (_CacheTree.GetPayloadForOwner(val, ref cacheLevelData))
			{
				if (!dictionary.TryGetValue(val, out var value))
				{
					value = new HashSet<Guid>();
					dictionary.Add(val, value);
				}
				if (Guid.Empty != guid)
				{
					value.Add(guid);
				}
			}
		}
		CacheLevelData cacheLevelData2 = default(CacheLevelData);
		foreach (KeyValuePair<SearchObjectOwner, HashSet<Guid>> item in dictionary)
		{
			if (_CacheTree.GetPayloadForOwner(item.Key, ref cacheLevelData2))
			{
				optoutsFound = true;
				cacheLevelData2.OptedOutQueryRuleIds = ((item.Value.Count > 0) ? item.Value : null);
			}
		}
	}

	private void UpdateUserSegments(SqlDataReader reader, out Dictionary<SearchObjectOwner, CacheLevelData> affectedOwners)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SearchObjectOwner val = new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty);
		QueryRuleDatabaseManager val2 = new QueryRuleDatabaseManager(_Component.SearchApplication);
		UserSegmentCollection val3 = val2.UserSegmentCollectionBuilder(reader, val, false);
		affectedOwners = new Dictionary<SearchObjectOwner, CacheLevelData>();
		CacheLevelData cacheLevelData = default(CacheLevelData);
		foreach (UserSegment userSegment in val3)
		{
			if (_CacheTree.GetPayloadForOwner(userSegment.Owner, ref cacheLevelData))
			{
				if (!affectedOwners.ContainsKey(userSegment.Owner))
				{
					affectedOwners.Add(userSegment.Owner, cacheLevelData);
				}
				_UserSegments.AddOrUpdate(userSegment.Id, userSegment, (Guid key, UserSegment oldValue) => userSegment);
				cacheLevelData.UserSegments.AddOrUpdate(userSegment.Id, userSegment, (Guid key, UserSegment oldValue) => userSegment);
			}
		}
		reader.NextResult();
		CacheLevelData cacheLevelData2 = default(CacheLevelData);
		while (reader.Read())
		{
			DeletedRecord deletedRecord = new DeletedRecord(reader, this);
			if (_CacheTree.GetPayloadForOwner(deletedRecord.Owner, ref cacheLevelData2))
			{
				if (!affectedOwners.ContainsKey(deletedRecord.Owner))
				{
					affectedOwners.Add(deletedRecord.Owner, cacheLevelData2);
				}
				_UserSegments.TryRemove(deletedRecord.RecId, out var value);
				cacheLevelData2.UserSegments.TryRemove(deletedRecord.RecId, out value);
			}
		}
	}

	private void UpdateDefaultResultSources(SqlDataReader reader, out bool defaultSourcesFound)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		defaultSourcesFound = false;
		CacheLevelData cacheLevelData = default(CacheLevelData);
		while (reader.Read())
		{
			SearchObjectOwner val = new SearchObjectOwner((IDataReader)reader);
			Guid defaultResultSourceId = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			if (_CacheTree.GetPayloadForOwner(val, ref cacheLevelData))
			{
				VolatileData volatileData = new VolatileData();
				volatileData.DefaultResultSourceId = defaultResultSourceId;
				cacheLevelData.VolatileData = volatileData;
				defaultSourcesFound = true;
			}
		}
	}

	private void UpdateQueryParametersLastModified(SqlDataReader reader, out bool updatedQueryParametersFound)
	{
		updatedQueryParametersFound = false;
		CacheLevelData cacheLevelData = default(CacheLevelData);
		while (reader.Read())
		{
			SearchObjectOwner val = QueryParameterOwnerRecord.ReadOwner(reader);
			DateTime queryParametersLastModified = (reader.IsDBNull(5) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 5));
			if (_CacheTree.GetPayloadForOwner(val, ref cacheLevelData))
			{
				VolatileData volatileData = new VolatileData(cacheLevelData.VolatileData);
				volatileData.QueryParametersLastModified = queryParametersLastModified;
				cacheLevelData.VolatileData = volatileData;
				updatedQueryParametersFound = true;
			}
		}
	}

	private DateTime UpdateQueryConfiguration(DateTime LastUpdate)
	{
		_SuspectedOwnersWithRemovedConfig.Clear();
		DateTime result;
		using (SqlDataReader sqlDataReader = _Component.Database.GetQueryConfigurationModifications(LastUpdate))
		{
			sqlDataReader.Read();
			result = SPSearchUtility.ReadUtcTimeFromDb(sqlDataReader, 0);
			sqlDataReader.NextResult();
			AddConfiguredOwners(sqlDataReader);
			sqlDataReader.NextResult();
			ProcessModifiedOwners(sqlDataReader);
			sqlDataReader.NextResult();
			UpdateQueryRules(sqlDataReader, out var affectedOwners);
			sqlDataReader.NextResult();
			UpdateSourcesAndTransforms(sqlDataReader, out var affectedOwners2);
			sqlDataReader.NextResult();
			UpdateResultItemTypes(sqlDataReader, out var affectedOwners3);
			sqlDataReader.NextResult();
			UpdateRankingModels(sqlDataReader, out var rankingModelsChanged);
			sqlDataReader.NextResult();
			UpdateOptedOutQueryRules(sqlDataReader, out var optoutsFound);
			sqlDataReader.NextResult();
			UpdateUserSegments(sqlDataReader, out var affectedOwners4);
			sqlDataReader.NextResult();
			UpdateDefaultResultSources(sqlDataReader, out var defaultSourcesFound);
			sqlDataReader.NextResult();
			UpdateQueryParametersLastModified(sqlDataReader, out var _);
			sqlDataReader.NextResult();
			UpdatePopularQueryCRCs(sqlDataReader, out var updatedPopularQueryCrc);
			foreach (KeyValuePair<SearchObjectOwner, CacheLevelData> item in affectedOwners3)
			{
				SearchObjectOwner key = item.Key;
				CacheLevelData value = item.Value;
				BuildResultTypeCalculator(value, key.SPSiteSubscriptionId, key.SPSiteId);
			}
			foreach (KeyValuePair<SearchObjectOwner, CacheLevelData> item2 in affectedOwners)
			{
				BuildContextConditionCalculator(item2.Value);
				BuildQueryPropertyExpressionCalculator(item2.Value);
				item2.Value.ReBuildKeywordLookup();
			}
			try
			{
				_BlockPlacerRWLock.EnterWriteLock();
				LoadBlockPlacerModels();
			}
			finally
			{
				_BlockPlacerRWLock.ExitWriteLock();
			}
			if ((affectedOwners.Count > 0 || affectedOwners2.Count > 0 || affectedOwners3.Count > 0 || affectedOwners4.Count > 0 || optoutsFound || rankingModelsChanged || defaultSourcesFound || updatedPopularQueryCrc) && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199843u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Query Config Tree after update: " + ((object)_CacheTree).ToString());
			}
		}
		RemoveUnconfiguredOwners();
		return result;
	}

	private void CleanUpOldUpdateRecords()
	{
		if (!_CleanUpLastTimeInitialized)
		{
			_CleanUpLastTimeInitialized = true;
			_CleanUpLastTime = _UpdateLastTime;
		}
		if (_UpdateLastTime - _CleanUpLastTime > _CleanUpInterval)
		{
			_Component.Database.CleanupQueryConfigurationOldRecords(_UpdateLastTime - _CleanUpOldAge);
			_CleanUpLastTime = _UpdateLastTime;
		}
	}

	private void ProcessModifiedOwners(SqlDataReader reader)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		try
		{
			CacheLevelData cacheLevelData = default(CacheLevelData);
			while (reader.Read())
			{
				SearchObjectOwner val = new SearchObjectOwner((IDataReader)reader);
				if (_CacheTree.GetPayloadForOwner(val, ref cacheLevelData))
				{
					cacheLevelData.DisableInheritance = val.DisableInheritance;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2466522u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Exception while reading modified owners " + Logs.ExceptionInfo(ex));
		}
	}

	private void MakeSureConfiguredOwnersReady()
	{
		if (_ConfiguredOwnersReady)
		{
			return;
		}
		lock (this)
		{
			using SqlDataReader reader = _Component.Database.GetConfiguredOwners();
			AddConfiguredOwners(reader);
		}
		_ConfiguredOwnersReady = true;
	}

	private void AddConfiguredOwners(SqlDataReader reader)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		while (reader.Read())
		{
			SearchObjectOwner val = new SearchObjectOwner((IDataReader)reader);
			SearchObjectLevel level = val.Level;
			switch ((int)level)
			{
			case 2:
				_ConfiguredTenants.Add(val);
				break;
			case 1:
				_ConfiguredSiteCollections.Add(val);
				break;
			case 0:
				_ConfiguredSites.Add(val);
				break;
			}
		}
	}

	private void RemoveUnconfiguredOwners()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected I4, but got Unknown
		foreach (SearchObjectOwner item in _SuspectedOwnersWithRemovedConfig)
		{
			int num = _CacheTree.CacheTreeDepth(item.Level);
			CacheLevelData cacheLevelData = null;
			if (_CacheTree.Find(item, num, ref cacheLevelData) && cacheLevelData != null && cacheLevelData.IsEmpty())
			{
				SearchObjectLevel level = item.Level;
				switch ((int)level)
				{
				case 2:
					_ConfiguredTenants.Remove(item);
					break;
				case 1:
					_ConfiguredSiteCollections.Remove(item);
					break;
				case 0:
					_ConfiguredSites.Remove(item);
					break;
				}
			}
		}
		_SuspectedOwnersWithRemovedConfig.Clear();
	}

	protected override int NumberOfConfiguredLevelsForOwner(Guid farmId, Guid tenantId, Guid siteCollectionId, Guid siteId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		MakeSureConfiguredOwnersReady();
		SearchObjectOwner val = new SearchObjectOwner(siteId, siteCollectionId, tenantId, farmId);
		if (_ConfiguredSites.Contains(val))
		{
			return _CacheTree.CacheTreeDepth(val.Level);
		}
		SearchObjectOwner val2 = new SearchObjectOwner(Guid.Empty, siteCollectionId, tenantId, farmId);
		if (_ConfiguredSiteCollections.Contains(val2))
		{
			return _CacheTree.CacheTreeDepth(val2.Level);
		}
		SearchObjectOwner val3 = new SearchObjectOwner(Guid.Empty, Guid.Empty, tenantId, farmId);
		if (_ConfiguredTenants.Contains(val3))
		{
			return _CacheTree.CacheTreeDepth(val3.Level);
		}
		return _CacheTree.CacheTreeDepth((SearchObjectLevel)3);
	}

	internal void UpdateCacheThread()
	{
		while (true)
		{
			try
			{
				while (true)
				{
					_UpdateEvent.WaitOne(20000);
					ULS.SendTraceTag(922566u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ExecutionModeCacheManager: Updating cache");
					MakeSureConfiguredOwnersReady();
					_UpdateLastTime = UpdateQueryConfiguration(_UpdateLastTime);
					CleanUpOldUpdateRecords();
					ULS.SendTraceTag(922567u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ExecutionModeCacheManager: Finished updating cache");
				}
			}
			catch (ThreadAbortException ex)
			{
				ULS.SendTraceTag(2389854u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "An exception occurred on the ExecutionModeCacheManager UpdateCacheThread thread: {0}", Logs.ExceptionInfo((Exception)ex));
			}
			catch (OutOfMemoryException ex2)
			{
				ULS.SendTraceTag(2389855u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "An exception occurred on the ExecutionModeCacheManager UpdateCacheThread thread: {0}", Logs.ExceptionInfo((Exception)ex2));
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(922568u, ULSCat.msoulscat_SEARCH_Query, ex3);
			}
		}
	}
}
