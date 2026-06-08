using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ExportImportOperations : ISearchQueryConfigurationPortabilityHandler
{
	private enum ImportAction
	{
		Insert,
		Update,
		Skip
	}

	private SearchServiceApplication _searchApp;

	private ExportImportDatabase _database;

	private SearchQueryConfigurationSettings _data;

	private SearchQueryConfigurationSettings _existingData;

	private List<QueryRule> _parentQueryRules;

	private Dictionary<Guid, SourceRecord> _parentSources;

	private Dictionary<Guid, SourceRecord> _levelSources;

	private Dictionary<Guid, ResultItemType> _parentResultTypes;

	private Dictionary<Guid, ResultItemType> _levelResultTypes;

	private SearchObjectOwner _owner;

	private Guid _packageId;

	private bool _includeBuiltIn;

	private ImportMap _availablePackageMap;

	private ImportMap _currentPackageMap;

	private HashSet<Guid> _existingIds;

	private Dictionary<string, object> _queryTemplateParameters;

	private HashSet<Guid> _inputSourceIds;

	private HashSet<Guid> _inputQueryRuleIds;

	private HashSet<Guid> _inputResultTypeIds;

	private HashSet<Guid> _inputBestBetIds;

	public ExportImportOperations(SearchServiceApplication searchApp)
	{
		_searchApp = searchApp;
		_database = new ExportImportDatabase(_searchApp);
	}

	private void Clear()
	{
		_data = null;
		_existingData = null;
		_parentQueryRules = null;
		_parentSources = null;
		_levelSources = null;
		_parentResultTypes = null;
		_levelResultTypes = null;
		_owner = null;
		_packageId = Guid.Empty;
		_includeBuiltIn = false;
		_queryTemplateParameters = null;
		_inputSourceIds = null;
		_inputQueryRuleIds = null;
		_inputResultTypeIds = null;
		_inputBestBetIds = null;
	}

	public void ExportQueryConfiguration(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage)
	{
		outPackage = new SearchQueryConfigurationSettings();
		Export(owningScope, outPackage, resolveDependencies: true);
	}

	public bool ExportQueryConfigurationChunk(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage, int chunkNo, int chunkSize)
	{
		ExportQueryConfiguration(owningScope, out var outPackage2);
		List<SearchQueryConfigurationSettings> list = outPackage2.Split(chunkSize);
		if (chunkNo < list.Count)
		{
			outPackage = list[chunkNo];
		}
		else
		{
			outPackage = new SearchQueryConfigurationSettings();
		}
		return chunkNo < list.Count - 1;
	}

	public void ImportQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters)
	{
		Import(Guid.Empty, owningScope, package, queryTemplateParameters, isFullTenantImport: false);
	}

	public void ImportQueryConfigurationFull(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters, bool isFullTenantImport)
	{
		Import(Guid.Empty, owningScope, package, queryTemplateParameters, isFullTenantImport);
	}

	public void DeleteQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package)
	{
		Delete(Guid.Empty, owningScope, package);
	}

	public void Export(SearchObjectOwner consumer, SearchQueryConfigurationSettings outData, bool resolveDependencies, IEnumerable<Guid> sourceIds = null, IEnumerable<Guid> queryRuleIds = null, IEnumerable<Guid> resultTypeIds = null, IEnumerable<Guid> bestBetIds = null)
	{
		ULS.SendTraceTag(1974687u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportOperations: Starting Export");
		try
		{
			Clear();
			_inputSourceIds = ((sourceIds == null) ? null : new HashSet<Guid>(sourceIds));
			_inputQueryRuleIds = ((queryRuleIds == null) ? null : new HashSet<Guid>(queryRuleIds));
			_inputResultTypeIds = ((resultTypeIds == null) ? null : new HashSet<Guid>(resultTypeIds));
			_inputBestBetIds = ((bestBetIds == null) ? null : new HashSet<Guid>(bestBetIds));
			SearchQueryConfigurationSettings item = LoadQueryConfigurationFromDb(consumer, resolveDependencies, includeBuiltIn: false);
			List<SearchQueryConfigurationSettings> list = new List<SearchQueryConfigurationSettings>();
			list.Add(item);
			outData.AssembleFrom(list);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1974688u, ULSCat.msoulscat_SEARCH_Admin, ex, "Exception while exporting search query configuration");
			throw;
		}
		ULS.SendTraceTag(1974689u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportOperations: Done with Export");
	}

	public void Import(Guid packageId, SearchObjectOwner owner, SearchQueryConfigurationSettings data, Dictionary<string, string> queryTemplateParameters)
	{
		Import(packageId, owner, data, queryTemplateParameters, isFullTenantImport: false);
	}

	public void Import(Guid packageId, SearchObjectOwner owner, SearchQueryConfigurationSettings data, Dictionary<string, string> queryTemplateParameters, bool isFullTenantImport)
	{
		ULS.SendTraceTag(1974690u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportOperations: Starting Import");
		Clear();
		if (data.DisableInheritanceOnImport && owner.Level != SearchObjectLevel.SPWeb)
		{
			throw new QueryConfigurationImportException(StringResourceManager.GetString(LocStringId.QueryConfigImport_DisableInheritanceBadLevel));
		}
		_data = data;
		if (queryTemplateParameters != null && queryTemplateParameters.Count > 0)
		{
			_queryTemplateParameters = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, string> queryTemplateParameter in queryTemplateParameters)
			{
				_queryTemplateParameters[queryTemplateParameter.Key] = queryTemplateParameter.Value;
			}
		}
		_existingData = LoadQueryConfigurationFromDb(owner, resolveDependencies: false, includeBuiltIn: true);
		AppendParentConfiguration(_existingData);
		_owner = owner;
		_packageId = packageId;
		_availablePackageMap = _database.GetImportMapForOwner(_owner, ConfigLevelsForOwner(_owner));
		_currentPackageMap = new ImportMap();
		_existingIds = new HashSet<Guid>();
		SavePackageToDb(deleting: false, isFullTenantImport);
		ULS.SendTraceTag(1974691u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportOperations: Done with Import");
	}

	public void Delete(Guid packageId, SearchObjectOwner owner, SearchQueryConfigurationSettings data)
	{
		ULS.SendTraceTag(2466595u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportOperations: Staring Delete");
		Clear();
		_data = data;
		_existingData = LoadQueryConfigurationFromDb(owner, resolveDependencies: false, includeBuiltIn: true);
		_owner = owner;
		_packageId = packageId;
		_availablePackageMap = _database.GetImportMapForOwner(_owner, ConfigLevelsForOwner(_owner));
		_currentPackageMap = new ImportMap();
		_existingIds = new HashSet<Guid>();
		SavePackageToDb(deleting: true, isFullTenantImport: false);
		ULS.SendTraceTag(2466624u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportOperations: Done with Delete");
	}

	private void DeleteSources(List<SourceRecord> sources)
	{
		QueryPipelineDatabase queryPipelineDatabase = new QueryPipelineDatabase(_searchApp);
		int num = 0;
		foreach (SourceRecord source in sources)
		{
			if (_existingData.DefaultSourceId == source.Id)
			{
				queryPipelineDatabase.DeleteDefaultResultSource(_owner);
			}
			queryPipelineDatabase.DeleteResultSource(source.Name, source.Owner);
			num++;
		}
		ULS.SendTraceTag(2466625u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Sources: Deleted {num}");
	}

	private void DeleteResultTypes(List<ResultItemType> types)
	{
		ResultItemTypeDatabase database = new ResultItemTypeDatabase(_searchApp);
		int num = 0;
		foreach (ResultItemType type in types)
		{
			if (type.ID > 0)
			{
				num++;
				type.DropFromDatabase(database);
			}
		}
		ULS.SendTraceTag(2466626u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: ResultItemTypes: Deleted {num}");
	}

	private void DeleteQueryRules(List<QueryRule> rules)
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		int num = 0;
		foreach (QueryRule rule in rules)
		{
			if (rule.IsStoredInSql)
			{
				num++;
				queryRuleDatabaseManager.RemoveQueryRule(rule);
			}
		}
		ULS.SendTraceTag(2466627u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: QueryRules: Deleted {num}");
	}

	private void DeleteQueryRuleGroups(List<QueryRuleGroup> groups)
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		int num = 0;
		foreach (QueryRuleGroup group in groups)
		{
			if (group.IsStoredInSql)
			{
				num++;
				queryRuleDatabaseManager.RemoveQueryRuleGroup(group);
			}
		}
		ULS.SendTraceTag(2466628u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: QueryRulesGroups: Deleted {num}");
	}

	private void DeleteUserSegments(List<UserSegment> segments)
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		int num = 0;
		foreach (UserSegment segment in segments)
		{
			if (segment.IsStoredInSql)
			{
				num++;
				queryRuleDatabaseManager.RemoveUserSegment(segment);
			}
		}
		ULS.SendTraceTag(2466629u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: UserSegments: Deleted {num}");
	}

	private void DeleteBestBets(List<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestbets)
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		int num = 0;
		foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet bestbet in bestbets)
		{
			if (bestbet.IsStoredInSql)
			{
				num++;
				queryRuleDatabaseManager.RemoveBestBet(bestbet);
			}
		}
		ULS.SendTraceTag(2466630u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: BestBets: Deleted {num}");
	}

	private byte ConfigLevelsForOwner(SearchObjectOwner owner)
	{
		return owner.Level switch
		{
			SearchObjectLevel.Ssa => 2, 
			SearchObjectLevel.SPSiteSubscription => 6, 
			SearchObjectLevel.SPSite => 14, 
			_ => 30, 
		};
	}

	private void AppendParentConfiguration(SearchQueryConfigurationSettings data)
	{
		foreach (QueryRule parentQueryRule in _parentQueryRules)
		{
			data.QueryRules.Add(parentQueryRule);
		}
		foreach (SourceRecord value in _parentSources.Values)
		{
			data.Sources.Add(value);
		}
		foreach (ResultItemType value2 in _parentResultTypes.Values)
		{
			data.ResultTypes.Add(value2);
		}
	}

	private SearchQueryConfigurationSettings LoadQueryConfigurationFromDb(SearchObjectOwner consumer, bool resolveDependencies, bool includeBuiltIn)
	{
		SearchQueryConfigurationSettings searchQueryConfigurationSettings = new SearchQueryConfigurationSettings();
		_parentQueryRules = new List<QueryRule>();
		_parentSources = new Dictionary<Guid, SourceRecord>();
		_levelSources = new Dictionary<Guid, SourceRecord>();
		_parentResultTypes = new Dictionary<Guid, ResultItemType>();
		_levelResultTypes = new Dictionary<Guid, ResultItemType>();
		_includeBuiltIn = includeBuiltIn;
		QueryRuleDatabaseManager ruleDbManager = new QueryRuleDatabaseManager(_searchApp);
		QueryPipelineDatabase database = new QueryPipelineDatabase(_searchApp);
		LoadQueryRuleGroups(consumer, searchQueryConfigurationSettings, ruleDbManager);
		LoadRegularQueryConfiguration(consumer, searchQueryConfigurationSettings, ruleDbManager, database);
		LoadBestBets(consumer, searchQueryConfigurationSettings, ruleDbManager);
		LoadUserSegments(consumer, searchQueryConfigurationSettings, ruleDbManager);
		if (resolveDependencies)
		{
			ResolveResultTypesOnExport(searchQueryConfigurationSettings);
			ResolveSourcesOnExport(searchQueryConfigurationSettings);
		}
		return searchQueryConfigurationSettings;
	}

	private void LoadRegularQueryConfiguration(SearchObjectOwner consumer, SearchQueryConfigurationSettings data, QueryRuleDatabaseManager ruleDbManager, QueryPipelineDatabase database)
	{
		bool includeInactive = true;
		bool includeBestBetsOnly = true;
		byte levels = ConfigLevelsForOwner(consumer);
		using SqlDataReader sqlDataReader = database.GetQueryConfigurationForConsumer(Guid.Empty, consumer.SPFarmId, consumer.SPSiteSubscriptionId, consumer.SPSiteId, consumer.SPWebId, levels, includeInactive, includeBestBetsOnly);
		QueryRuleCollection queryRuleCollection = ruleDbManager.QueryRuleCollectionBuilder(sqlDataReader, consumer, isReadOnly: false);
		foreach (QueryRule item in queryRuleCollection)
		{
			if (item.Owner.Level == consumer.Level)
			{
				if ((!item.IsSystem || _includeBuiltIn) && (_inputQueryRuleIds == null || _inputQueryRuleIds.Contains(item.Id)) && !QueryRuleIsInExportedGroups(data, item.Id))
				{
					data.QueryRules.Add(item);
				}
			}
			else if (item.Owner.Level > consumer.Level)
			{
				_parentQueryRules.Add(item);
			}
		}
		sqlDataReader.NextResult();
		sqlDataReader.NextResult();
		Dictionary<Guid, SourceRecord> dictionary = new Dictionary<Guid, SourceRecord>();
		while (sqlDataReader.Read())
		{
			SourceRecord sourceRecord = new SourceRecord(sqlDataReader, _searchApp);
			sourceRecord.AuthInfo = null;
			if (sourceRecord.Owner.Level == consumer.Level)
			{
				if ((!sourceRecord.BuiltIn || _includeBuiltIn) && (_inputSourceIds == null || _inputSourceIds.Contains(sourceRecord.Id)))
				{
					data.Sources.Add(sourceRecord);
					_levelSources[sourceRecord.Id] = sourceRecord;
					dictionary[sourceRecord.Id] = sourceRecord;
				}
			}
			else if (sourceRecord.Owner.Level > consumer.Level)
			{
				_parentSources[sourceRecord.Id] = sourceRecord;
				dictionary[sourceRecord.Id] = sourceRecord;
			}
		}
		sqlDataReader.NextResult();
		QueryTransformDatabaseHelper.ReadQueryTransformTable(sqlDataReader, dictionary, readOnlyMode: true);
		sqlDataReader.NextResult();
		while (sqlDataReader.Read())
		{
			ResultItemType resultItemType = new ResultItemType(sqlDataReader);
			if (resultItemType.Owner.Level == consumer.Level)
			{
				if ((!resultItemType.BuiltIn || _includeBuiltIn) && (_inputResultTypeIds == null || _inputResultTypeIds.Contains(resultItemType.InternalID)))
				{
					data.ResultTypes.Add(resultItemType);
					_levelResultTypes[resultItemType.InternalID] = resultItemType;
				}
			}
			else if (resultItemType.Owner.Level > consumer.Level)
			{
				_parentResultTypes[resultItemType.InternalID] = resultItemType;
			}
		}
		sqlDataReader.NextResult();
		sqlDataReader.NextResult();
		sqlDataReader.NextResult();
		sqlDataReader.NextResult();
		sqlDataReader.NextResult();
		data.DefaultSourceId = Guid.Empty;
		data.DefaultSourceIdSet = true;
		while (sqlDataReader.Read())
		{
			SearchObjectOwner searchObjectOwner = new SearchObjectOwner(sqlDataReader);
			if (searchObjectOwner.Level == consumer.Level)
			{
				data.DefaultSourceId = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
			}
		}
	}

	private static void ClearSourceAuthData(SourceRecord record)
	{
		if (record.AuthInfo != null && record.AuthInfo.Data != null && record.AuthInfo.Data is AccountAuthCredentials)
		{
			((AccountAuthCredentials)record.AuthInfo.Data).Password = "";
		}
	}

	private bool QueryRuleIsInExportedGroups(SearchQueryConfigurationSettings data, Guid ruleId)
	{
		foreach (QueryRuleGroup queryRuleGroup in data.QueryRuleGroups)
		{
			if (queryRuleGroup.QueryRules.Contains(ruleId))
			{
				return true;
			}
		}
		return false;
	}

	private void LoadQueryRuleGroups(SearchObjectOwner owner, SearchQueryConfigurationSettings data, QueryRuleDatabaseManager ruleDbManager)
	{
		SearchObjectFilter searchObjectFilter = new SearchObjectFilter(owner);
		searchObjectFilter.IncludeHigherLevel = false;
		QueryRuleGroupCollection queryRuleGroups = ruleDbManager.GetQueryRuleGroups(searchObjectFilter);
		foreach (QueryRuleGroup item in queryRuleGroups)
		{
			if (item.Owner.Level != owner.Level)
			{
				continue;
			}
			if (!_includeBuiltIn)
			{
				List<QueryRule> list = new List<QueryRule>();
				foreach (QueryRule queryRule in item.QueryRules)
				{
					if (queryRule.IsSystem)
					{
						list.Add(queryRule);
					}
				}
				foreach (QueryRule item2 in list)
				{
					item2.IsStoredInSql = false;
					item2.IsSystem = false;
					item.QueryRules.Remove(item2);
					item2.IsStoredInSql = true;
					item2.IsSystem = true;
				}
			}
			if (item.QueryRules.Count > 0)
			{
				data.QueryRuleGroups.Add(item);
			}
		}
	}

	private void LoadBestBets(SearchObjectOwner owner, SearchQueryConfigurationSettings data, QueryRuleDatabaseManager ruleDbManager)
	{
		SearchObjectFilter searchObjectFilter = new SearchObjectFilter(owner);
		searchObjectFilter.IncludeHigherLevel = false;
		Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBets = ruleDbManager.GetBestBets(searchObjectFilter);
		foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet item in bestBets)
		{
			if (item.Owner.Level == owner.Level)
			{
				data.BestBets.Add(item);
			}
		}
	}

	private void LoadUserSegments(SearchObjectOwner owner, SearchQueryConfigurationSettings data, QueryRuleDatabaseManager ruleDbManager)
	{
		SearchObjectFilter searchObjectFilter = new SearchObjectFilter(owner);
		searchObjectFilter.IncludeHigherLevel = false;
		UserSegmentCollection userSegments = ruleDbManager.GetUserSegments(searchObjectFilter);
		foreach (UserSegment item in userSegments)
		{
			if (item.Owner.Level == owner.Level)
			{
				data.UserSegments.Add(item);
			}
		}
	}

	private void ResolveResultTypesOnExport(SearchQueryConfigurationSettings data)
	{
		foreach (QueryRule qr in data.QueryRules)
		{
			IEnumerable<QueryCondition> enumerable = qr.QueryConditions.Where((QueryCondition cond) => cond.Type == QueryConditionType.CommonlyClickedProperty);
			foreach (QueryCondition item in enumerable)
			{
				CommonlyClickedPropertyCondition commonlyClickedPropertyCondition = item as CommonlyClickedPropertyCondition;
				new HashSet<Guid>();
				foreach (string propertyValue in commonlyClickedPropertyCondition.PropertyValues)
				{
					if (Guid.TryParse(propertyValue, out var result))
					{
						ResolveExportResultTypeId(data, result, () => $"CommonlyClickedPropertyCondition of QueryRule with id {qr.Id}");
					}
				}
			}
		}
	}

	private void ResolveExportResultTypeId(SearchQueryConfigurationSettings data, Guid resultTypeId, Func<string> msgPrinter)
	{
		if (_levelResultTypes.ContainsKey(resultTypeId))
		{
			return;
		}
		if (_parentResultTypes.TryGetValue(resultTypeId, out var value))
		{
			if (_includeBuiltIn || !value.BuiltIn)
			{
				data.ResultTypes.Add(value);
			}
			_levelResultTypes[value.InternalID] = value;
		}
		else
		{
			ULS.SendTraceTag(1974720u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Cannot export ResultType with id {resultTypeId} referenced by {msgPrinter()}, perhaps it was deleted?");
		}
	}

	private bool ResolveExportSourceId(SearchQueryConfigurationSettings data, Guid sourceId, Func<string> msgPrinter)
	{
		bool result = true;
		if (!_levelSources.ContainsKey(sourceId))
		{
			if (_parentSources.TryGetValue(sourceId, out var value))
			{
				if (_includeBuiltIn || !value.BuiltIn)
				{
					data.Sources.Add(value);
				}
				_levelSources[value.Id] = value;
			}
			else
			{
				ULS.SendTraceTag(1974721u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Cannot export source with id {sourceId} referenced by {msgPrinter()}, perhaps it was deleted?");
				result = false;
			}
		}
		return result;
	}

	private void ResolveSourcesOnExport(SearchQueryConfigurationSettings data)
	{
		foreach (QueryRule queryRule in data.QueryRules)
		{
			ResolveQueryRuleSourcesOnExport(data, queryRule);
		}
		foreach (QueryRuleGroup queryRuleGroup in data.QueryRuleGroups)
		{
			foreach (QueryRule queryRule2 in queryRuleGroup.QueryRules)
			{
				ResolveQueryRuleSourcesOnExport(data, queryRule2);
			}
		}
		foreach (ResultItemType type in data.ResultTypes)
		{
			SearchQueryConfigurationSettings data2 = data;
			Guid sourceID = type.SourceID;
			Func<string> msgPrinter = () => $"ResultItemType with Id {type.InternalID}";
			ResolveExportSourceId(data2, sourceID, msgPrinter);
		}
		if (data.DefaultSourceId != Guid.Empty)
		{
			data.DefaultSourceIdSet = ResolveExportSourceId(data, data.DefaultSourceId, () => $"DefaultSourceId {data.DefaultSourceId}");
		}
	}

	private void ResolveQueryRuleSourcesOnExport(SearchQueryConfigurationSettings data, QueryRule qr)
	{
		IEnumerable<ContextCondition> enumerable = qr.ContextConditions.Where((ContextCondition cond) => cond.Type == ContextConditionType.Source);
		foreach (ContextCondition item in enumerable)
		{
			SourceContextCondition sourceContextCondition = item as SourceContextCondition;
			ResolveExportSourceId(data, sourceContextCondition.SourceId, () => $"SourceContextCondition of QueryRule with Id {qr.Id}");
		}
		if (qr.ChangeQueryAction != null && qr.ChangeQueryAction.QueryTransform != null && (qr.ChangeQueryAction.QueryTransform.SourceId ?? Guid.Empty) != Guid.Empty)
		{
			ResolveExportSourceId(data, qr.ChangeQueryAction.QueryTransform.SourceId ?? Guid.Empty, () => $"QueryTransform of QueryRule with id {qr.Id}");
		}
		IEnumerable<QueryCondition> enumerable2 = qr.QueryConditions.Where((QueryCondition cond) => cond.Type == QueryConditionType.CommonQuery);
		foreach (QueryCondition item2 in enumerable2)
		{
			CommonQueryCondition commonQueryCondition = item2 as CommonQueryCondition;
			ResolveExportSourceId(data, commonQueryCondition.SourceId, () => $"CommonQueryCondition of QueryRule with id {qr.Id}");
		}
		foreach (CreateResultBlockAction createResultBlockAction in qr.CreateResultBlockActions)
		{
			if (createResultBlockAction.QueryTransform != null && (createResultBlockAction.QueryTransform.SourceId ?? Guid.Empty) != Guid.Empty)
			{
				ResolveExportSourceId(data, createResultBlockAction.QueryTransform.SourceId ?? Guid.Empty, () => $"ResultBlockAction of QueryRule with id {qr.Id}");
			}
		}
	}

	private Guid GetImportIdForRecord(Guid originalId, ImportMapRecordType recordType, bool createIfNotExists, out ImportAction action)
	{
		return GetImportIdForRecord(originalId, recordType, createIfNotExists, preserveImportId: false, out action);
	}

	private Guid GetImportIdForRecord(Guid originalId, ImportMapRecordType recordType, bool createIfNotExists, bool preserveImportId, out ImportAction action)
	{
		if (originalId == Guid.Empty)
		{
			ULS.SendTraceTag(1974722u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {Enum.GetName(typeof(ImportMapRecordType), recordType)} record has empty id, we will use it as is");
			action = ImportAction.Skip;
			return originalId;
		}
		if (_existingIds.Contains(originalId))
		{
			ULS.SendTraceTag(1974723u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {Enum.GetName(typeof(ImportMapRecordType), recordType)} record with id {originalId} already known as existing");
			action = ImportAction.Skip;
			return originalId;
		}
		ImportMapRecord original = _currentPackageMap.GetOriginal(originalId);
		if (original != null)
		{
			ULS.SendTraceTag(1974724u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {Enum.GetName(typeof(ImportMapRecordType), recordType)} record with id {originalId} was already included in the current import");
			action = ImportAction.Skip;
			return original.ImportedId;
		}
		original = _availablePackageMap.GetOriginal(originalId);
		if (original != null)
		{
			ULS.SendTraceTag(1974725u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {Enum.GetName(typeof(ImportMapRecordType), recordType)} record with id {originalId} was imported before, we will update it");
			action = ImportAction.Update;
			return original.ImportedId;
		}
		Guid guid = Guid.Empty;
		switch (recordType)
		{
		case ImportMapRecordType.QueryRule:
		{
			QueryRule queryRule = _existingData.QueryRules.Where((QueryRule rule) => rule.Id == originalId).FirstOrDefault();
			if (queryRule != null)
			{
				guid = originalId;
				break;
			}
			foreach (QueryRuleGroup queryRuleGroup2 in _existingData.QueryRuleGroups)
			{
				if (queryRuleGroup2.QueryRules.Contains(originalId))
				{
					guid = originalId;
					break;
				}
			}
			break;
		}
		case ImportMapRecordType.Source:
		{
			SourceRecord sourceRecord = _existingData.Sources.Where((SourceRecord source) => source.Id == originalId).FirstOrDefault();
			if (sourceRecord != null)
			{
				guid = originalId;
			}
			break;
		}
		case ImportMapRecordType.ResultType:
		{
			ResultItemType resultItemType = _existingData.ResultTypes.Where((ResultItemType type) => type.InternalID == originalId).FirstOrDefault();
			if (resultItemType != null)
			{
				guid = originalId;
			}
			break;
		}
		case ImportMapRecordType.QueryRuleGroup:
		{
			QueryRuleGroup queryRuleGroup = _existingData.QueryRuleGroups.Where((QueryRuleGroup g) => g.Id == originalId).FirstOrDefault();
			if (queryRuleGroup != null)
			{
				guid = originalId;
			}
			break;
		}
		case ImportMapRecordType.BestBet:
		{
			Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet = _existingData.BestBets.Where((Microsoft.Office.Server.Search.Query.Rules.BestBet g) => g.Id == originalId).FirstOrDefault();
			if (bestBet != null)
			{
				guid = originalId;
			}
			break;
		}
		case ImportMapRecordType.UserSegment:
		{
			UserSegment userSegment = _existingData.UserSegments.Where((UserSegment g) => g.Id == originalId).FirstOrDefault();
			if (userSegment != null)
			{
				guid = originalId;
			}
			break;
		}
		default:
		{
			string text = $"ExportImportOperations: GetImportIdForRecord() - Invalid record type : {recordType}";
			ULS.SendTraceTag(1974726u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
			throw new InvalidCastException(text);
		}
		}
		if (guid == Guid.Empty)
		{
			if (preserveImportId)
			{
				guid = originalId;
				ULS.SendTraceTag(20529224u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {Enum.GetName(typeof(ImportMapRecordType), recordType)} record with id {originalId} is new, we will insert with same id");
			}
			else
			{
				guid = Guid.NewGuid();
				if (createIfNotExists)
				{
					ULS.SendTraceTag(1974727u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {Enum.GetName(typeof(ImportMapRecordType), recordType)} record with id {originalId} is new, we will assign it id {guid} and insert");
				}
				else
				{
					ULS.SendTraceTag(1974728u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {Enum.GetName(typeof(ImportMapRecordType), recordType)} record with id {originalId} is is referenced, but it does not exist, we will have invalid reference");
				}
			}
			action = ImportAction.Insert;
			original = new ImportMapRecord(_packageId, originalId, guid, recordType, Guid.Empty, createIfNotExists);
			_currentPackageMap.Add(original);
		}
		else
		{
			ULS.SendTraceTag(1974729u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {Enum.GetName(typeof(ImportMapRecordType), recordType)} record with id {originalId} exists, we will not update it");
			action = ImportAction.Skip;
			_existingIds.Add(guid);
		}
		return guid;
	}

	private Guid GetUserSegmentId(Guid oldId, Func<string> msgPrinter)
	{
		ImportAction action;
		Guid importIdForRecord = GetImportIdForRecord(oldId, ImportMapRecordType.UserSegment, createIfNotExists: false, out action);
		if (action == ImportAction.Insert)
		{
			ULS.SendTraceTag(2143316u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {msgPrinter()} references UserSegment with id {oldId} which is not available");
		}
		return importIdForRecord;
	}

	private Guid GetSourceId(Guid oldId, Func<string> msgPrinter)
	{
		ImportAction action;
		Guid importIdForRecord = GetImportIdForRecord(oldId, ImportMapRecordType.Source, createIfNotExists: false, out action);
		if (action == ImportAction.Insert)
		{
			ULS.SendTraceTag(1974730u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {msgPrinter()} references Source with id {oldId} which is not available");
		}
		return importIdForRecord;
	}

	private Guid GetResultTypeId(Guid oldId, Func<string> msgPrinter)
	{
		ImportAction action;
		Guid importIdForRecord = GetImportIdForRecord(oldId, ImportMapRecordType.ResultType, createIfNotExists: false, out action);
		if (action == ImportAction.Insert)
		{
			ULS.SendTraceTag(1974731u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {msgPrinter()} references ResultItemType with id {oldId} which is not available");
		}
		return importIdForRecord;
	}

	private void SavePackageToDb(bool deleting, bool isFullTenantImport)
	{
		List<SourceRecord> sourcesInsert = new List<SourceRecord>();
		List<SourceRecord> list = new List<SourceRecord>();
		List<QueryRule> rules = new List<QueryRule>();
		List<ResultItemType> types = new List<ResultItemType>();
		List<QueryRuleGroup> groups = new List<QueryRuleGroup>();
		List<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestbets = new List<Microsoft.Office.Server.Search.Query.Rules.BestBet>();
		List<UserSegment> segments = new List<UserSegment>();
		CollectBestBets(bestbets);
		CollectUserSegments(segments);
		CollectSources(sourcesInsert, list, isFullTenantImport, out var defaultSourceId, out var defaultSourceIdSet);
		CollectResultTypes(types);
		CollectQueryRules(rules);
		CollectQueryRuleGroups(groups, rules);
		if (deleting)
		{
			DeleteUserSegments(segments);
			DeleteBestBets(bestbets);
			DeleteQueryRuleGroups(groups);
			DeleteQueryRules(rules);
			DeleteResultTypes(types);
			DeleteSources(list);
		}
		else
		{
			CheckNameConflicts(sourcesInsert, list, groups, rules, types);
			SaveImportMap();
			SaveSources(sourcesInsert, list, defaultSourceId, defaultSourceIdSet);
			SaveResultTypes(types);
			SaveQueryRules(rules);
			SaveQueryRuleGroups(groups);
			SaveBestBets(bestbets);
			SaveUserSegments(segments);
			SaveOwner();
		}
	}

	private void ThrowDuplicateNameException(string what, string name)
	{
		ULS.SendTraceTag(1974732u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: {what} record with name {name} already exists");
		string message = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.QueryConfigImport_DuplicateName), new object[2] { what, name });
		throw new QueryConfigurationImportException(message);
	}

	private void CheckNameConflicts(List<SourceRecord> sourcesInsert, List<SourceRecord> sourcesUpdate, List<QueryRuleGroup> groups, List<QueryRule> rules, List<ResultItemType> types)
	{
		HashSet<string> source = new HashSet<string>(_existingData.Sources.Select((SourceRecord r) => r.Name), StringComparer.OrdinalIgnoreCase);
		foreach (SourceRecord sr in sourcesInsert)
		{
			if (source.Contains(sr.Name, StringComparer.OrdinalIgnoreCase))
			{
				SourceRecord sourceRecord = _existingData.Sources.Where((SourceRecord x) => string.Compare(x.Name, sr.Name, StringComparison.OrdinalIgnoreCase) == 0 && x.Owner.Level == sr.Owner.Level).FirstOrDefault();
				if (sourceRecord != null)
				{
					ThrowDuplicateNameException("Source", sourceRecord.Name);
				}
			}
		}
		foreach (SourceRecord sr2 in sourcesUpdate)
		{
			if (source.Contains(sr2.Name, StringComparer.OrdinalIgnoreCase))
			{
				SourceRecord sourceRecord2 = _existingData.Sources.Where((SourceRecord x) => x.Id != sr2.Id && string.Compare(x.Name, sr2.Name, StringComparison.OrdinalIgnoreCase) == 0 && x.Owner.Level == sr2.Owner.Level).FirstOrDefault();
				if (sourceRecord2 != null)
				{
					ThrowDuplicateNameException("Source", sourceRecord2.Name);
				}
			}
		}
		source = new HashSet<string>(_existingData.QueryRuleGroups.Select((QueryRuleGroup r) => r.Name), StringComparer.OrdinalIgnoreCase);
		foreach (QueryRuleGroup gr in groups)
		{
			if (source.Contains(gr.Name, StringComparer.OrdinalIgnoreCase))
			{
				QueryRuleGroup queryRuleGroup = _existingData.QueryRuleGroups.Where((QueryRuleGroup x) => x.Id != gr.Id && string.Compare(x.Name, gr.Name, StringComparison.OrdinalIgnoreCase) == 0 && x.Owner.Level == gr.Owner.Level).FirstOrDefault();
				if (queryRuleGroup != null)
				{
					ThrowDuplicateNameException("QueryRuleGroup", queryRuleGroup.Name);
				}
			}
		}
		source = new HashSet<string>(_existingData.QueryRules.Select((QueryRule r) => r.DisplayName), StringComparer.OrdinalIgnoreCase);
		foreach (QueryRule rule in rules)
		{
			if (source.Contains(rule.DisplayName, StringComparer.OrdinalIgnoreCase))
			{
				QueryRule queryRule = _existingData.QueryRules.Where((QueryRule x) => x.Id != rule.Id && string.Compare(x.DisplayName, rule.DisplayName, StringComparison.OrdinalIgnoreCase) == 0 && x.Owner.Level == rule.Owner.Level).FirstOrDefault();
				if (queryRule != null)
				{
					ThrowDuplicateNameException("QueryRule", queryRule.DisplayName);
				}
			}
		}
	}

	private void SaveImportMap()
	{
		ExportImportDatabase exportImportDatabase = new ExportImportDatabase(_searchApp);
		exportImportDatabase.SaveImportMapForOwner(_owner, _currentPackageMap);
	}

	private void SaveQueryRules(List<QueryRule> rules)
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		int num = 0;
		int num2 = 0;
		foreach (QueryRule rule in rules)
		{
			if (rule.IsStoredInSql)
			{
				num2++;
			}
			else
			{
				num++;
			}
			QueryRule queryRule = rule;
			queryRuleDatabaseManager.CommitQueryRule(ref queryRule);
		}
		ULS.SendTraceTag(1974733u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: QueryRules: Inserted {num}, Updated {num2}");
	}

	private void SaveQueryRuleGroups(List<QueryRuleGroup> groups)
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		int num = 0;
		int num2 = 0;
		foreach (QueryRuleGroup group in groups)
		{
			if (group.IsStoredInSql)
			{
				num2++;
			}
			else
			{
				num++;
			}
			QueryRuleGroup queryRuleGroup = group;
			queryRuleDatabaseManager.CommitQueryRuleGroup(ref queryRuleGroup);
		}
		ULS.SendTraceTag(1974734u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: QueryRulesGroups: Inserted {num}, Updated {num2}");
	}

	private void SaveSources(List<SourceRecord> sourcesInsert, List<SourceRecord> sourcesUpdate, Guid defaultSourceId, bool defaultSourceIdSet)
	{
		QueryPipelineDatabase queryPipelineDatabase = new QueryPipelineDatabase(_searchApp);
		foreach (SourceRecord item in sourcesInsert)
		{
			queryPipelineDatabase.AddResultSource(item);
		}
		foreach (SourceRecord item2 in sourcesUpdate)
		{
			queryPipelineDatabase.UpdateResultSource(item2);
		}
		if (defaultSourceIdSet && _existingData.DefaultSourceId != defaultSourceId)
		{
			if (defaultSourceId == Guid.Empty)
			{
				queryPipelineDatabase.DeleteDefaultResultSource(_owner);
			}
			else
			{
				queryPipelineDatabase.UpdateDefaultResultSource(defaultSourceId, _owner);
			}
		}
		ULS.SendTraceTag(1974735u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Sources: Inserted {sourcesInsert.Count}, Updated {sourcesUpdate.Count}");
	}

	private void SaveResultTypes(List<ResultItemType> types)
	{
		ResultItemTypeDatabase database = new ResultItemTypeDatabase(_searchApp);
		int num = 0;
		int num2 = 0;
		foreach (ResultItemType type in types)
		{
			if (type.ID <= 0)
			{
				num++;
			}
			else
			{
				num2++;
			}
			type.SaveToDatabase(database);
		}
		ULS.SendTraceTag(1974736u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: ResultItemTypes: Inserted {num}, Updated {num2}");
	}

	private void SaveBestBets(List<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestbets)
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		int num = 0;
		int num2 = 0;
		foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet bestbet in bestbets)
		{
			if (bestbet.IsStoredInSql)
			{
				num2++;
			}
			else
			{
				num++;
			}
			Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet = bestbet;
			queryRuleDatabaseManager.CommitBestBet(ref bestBet);
		}
		ULS.SendTraceTag(2143317u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: BestBets: Inserted {num}, Updated {num2}");
	}

	private void SaveUserSegments(List<UserSegment> segments)
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		int num = 0;
		int num2 = 0;
		foreach (UserSegment segment in segments)
		{
			if (segment.IsStoredInSql)
			{
				num2++;
			}
			else
			{
				num++;
			}
			UserSegment userSegment = segment;
			queryRuleDatabaseManager.CommitUserSegment(ref userSegment);
		}
		ULS.SendTraceTag(2143318u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: UserSegments: Inserted {num}, Updated {num2}");
	}

	private void SaveOwner()
	{
		QueryRuleDatabaseManager queryRuleDatabaseManager = new QueryRuleDatabaseManager(_searchApp);
		queryRuleDatabaseManager.UpdateOwner(_owner, _data.DisableInheritanceOnImport);
	}

	private void CollectQueryRuleGroups(List<QueryRuleGroup> groups, List<QueryRule> rules)
	{
		if (_data.QueryRuleGroups == null)
		{
			return;
		}
		foreach (QueryRuleGroup queryRuleGroup2 in _data.QueryRuleGroups)
		{
			ImportAction action;
			Guid importId = GetImportIdForRecord(queryRuleGroup2.Id, ImportMapRecordType.QueryRuleGroup, createIfNotExists: true, out action);
			if (action == ImportAction.Skip)
			{
				continue;
			}
			queryRuleGroup2.IsStoredInSql = false;
			QueryRuleGroup queryRuleGroup = null;
			if (action == ImportAction.Update)
			{
				queryRuleGroup = _existingData.QueryRuleGroups.Where((QueryRuleGroup x) => x.Id == importId).FirstOrDefault();
				if (queryRuleGroup == null)
				{
					ULS.SendTraceTag(1974737u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Cannot update Query Rule Group with id {importId} - looks like it was deleted");
					continue;
				}
				queryRuleGroup2.LastModified = queryRuleGroup.LastModified;
				queryRuleGroup2.Owner = queryRuleGroup.Owner;
			}
			else
			{
				queryRuleGroup2.Owner = _owner;
			}
			foreach (QueryRule queryRule in queryRuleGroup2.QueryRules)
			{
				if (RemapQueryRuleOnImport(queryRule, queryRuleGroup))
				{
					queryRule.GroupId = importId;
					rules.Add(queryRule);
				}
			}
			queryRuleGroup2.Id = importId;
			queryRuleGroup2.IsStoredInSql = action == ImportAction.Update;
			groups.Add(queryRuleGroup2);
		}
	}

	private void CollectQueryRules(List<QueryRule> rules)
	{
		if (_data.QueryRules == null)
		{
			return;
		}
		foreach (QueryRule queryRule in _data.QueryRules)
		{
			if (RemapQueryRuleOnImport(queryRule, null))
			{
				rules.Add(queryRule);
			}
		}
	}

	private bool RemapQueryRuleOnImport(QueryRule qr, QueryRuleGroup groupExists)
	{
		ImportAction action;
		Guid importId = GetImportIdForRecord(qr.Id, ImportMapRecordType.QueryRule, createIfNotExists: true, out action);
		if (action == ImportAction.Skip)
		{
			return false;
		}
		qr.IsStoredInSql = false;
		qr.IsReadOnly = false;
		if (action == ImportAction.Update)
		{
			QueryRule queryRule = null;
			if (groupExists != null)
			{
				queryRule = groupExists.QueryRules.Where((QueryRule rule) => rule.Id == importId).FirstOrDefault();
			}
			if (queryRule == null)
			{
				queryRule = _existingData.QueryRules.Where((QueryRule rule) => rule.Id == importId).FirstOrDefault();
			}
			if (queryRule == null)
			{
				ULS.SendTraceTag(1974738u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Cannot update Query Rule with id {importId} - looks like it was deleted");
				return false;
			}
			qr.Owner = queryRule.Owner;
			qr.LastModified = queryRule.LastModified;
		}
		else
		{
			qr.Owner = _owner;
		}
		qr.Id = importId;
		qr.IsStoredInSql = action == ImportAction.Update;
		if (qr.QueryConditions != null)
		{
			foreach (QueryCondition queryCondition in qr.QueryConditions)
			{
				queryCondition.RemapIdsForImport();
			}
		}
		if (qr.CreateResultBlockActions != null)
		{
			foreach (CreateResultBlockAction createResultBlockAction in qr.CreateResultBlockActions)
			{
				createResultBlockAction.Id = Guid.NewGuid();
				if (createResultBlockAction.QueryTransform != null)
				{
					createResultBlockAction.QueryTransform.IsReadOnly = false;
					createResultBlockAction.QueryTransform.Id = Guid.NewGuid();
					if ((createResultBlockAction.QueryTransform.SourceId ?? Guid.Empty) != Guid.Empty)
					{
						createResultBlockAction.QueryTransform.SourceId = GetSourceId(createResultBlockAction.QueryTransform.SourceId ?? Guid.Empty, () => $"ResultBlockAction for QueryRule with id {qr.Id}");
					}
				}
				createResultBlockAction.GroupTemplateId = ReplaceTemplateParameters(createResultBlockAction.GroupTemplateId);
				createResultBlockAction.ItemTemplateId = ReplaceTemplateParameters(createResultBlockAction.ItemTemplateId);
			}
		}
		if (qr.AssignBestBetsAction != null)
		{
			qr.AssignBestBetsAction.Id = Guid.NewGuid();
			RemapBestBetIdsOnImport(qr);
		}
		if (qr.ChangeQueryAction != null)
		{
			qr.ChangeQueryAction.Id = Guid.NewGuid();
			if (qr.ChangeQueryAction.QueryTransform != null)
			{
				qr.ChangeQueryAction.QueryTransform.IsReadOnly = false;
				qr.ChangeQueryAction.QueryTransform.Id = Guid.NewGuid();
				if ((qr.ChangeQueryAction.QueryTransform.SourceId ?? Guid.Empty) != Guid.Empty)
				{
					qr.ChangeQueryAction.QueryTransform.SourceId = GetSourceId(qr.ChangeQueryAction.QueryTransform.SourceId ?? Guid.Empty, () => $"QueryTransform for QueryRule with id {qr.Id}");
				}
			}
		}
		if (qr.ContextConditions != null)
		{
			foreach (ContextCondition contextCondition in qr.ContextConditions)
			{
				contextCondition.Id = Guid.NewGuid();
				switch (contextCondition.Type)
				{
				case ContextConditionType.Source:
				{
					SourceContextCondition sourceContextCondition = contextCondition as SourceContextCondition;
					sourceContextCondition.SourceId = GetSourceId(sourceContextCondition.SourceId, () => $"SourceContextCondition for QueryRule with id {qr.Id}");
					break;
				}
				case ContextConditionType.UserSegment:
				{
					UserSegmentContextCondition userSegmentContextCondition = contextCondition as UserSegmentContextCondition;
					userSegmentContextCondition.UserSegmentId = GetUserSegmentId(userSegmentContextCondition.UserSegmentId, () => $"UserSegmentContextCondition for QueryRule with id {qr.Id}");
					break;
				}
				}
			}
		}
		IEnumerable<QueryCondition> enumerable = qr.QueryConditions.Where((QueryCondition cond) => cond.Type == QueryConditionType.CommonQuery);
		foreach (QueryCondition item in enumerable)
		{
			CommonQueryCondition commonQueryCondition = item as CommonQueryCondition;
			commonQueryCondition.SourceId = GetSourceId(commonQueryCondition.SourceId, () => $"CommonQueryCondition for QueryRule with id {qr.Id}");
		}
		IEnumerable<QueryCondition> enumerable2 = qr.QueryConditions.Where((QueryCondition cond) => cond.Type == QueryConditionType.CommonlyClickedProperty);
		foreach (QueryCondition item2 in enumerable2)
		{
			CommonlyClickedPropertyCondition commonlyClickedPropertyCondition = item2 as CommonlyClickedPropertyCondition;
			List<Guid> list = new List<Guid>();
			foreach (string propertyValue in commonlyClickedPropertyCondition.PropertyValues)
			{
				if (Guid.TryParse(propertyValue, out var result))
				{
					result = GetResultTypeId(result, () => $"CommonlyClickedPropertyCondition for QueryRule with id {qr.Id}");
					list.Add(result);
				}
			}
			commonlyClickedPropertyCondition.PropertyValues = list.Select((Guid rt) => rt.ToString(null));
		}
		return true;
	}

	private string ReplaceTemplateParameters(string template)
	{
		if (_queryTemplateParameters == null)
		{
			return template;
		}
		Dictionary<string, bool> templateParameters = QueryTemplateHelper.GetTemplateParameters(template);
		if (templateParameters.Count == 0)
		{
			return template;
		}
		string result = QueryTemplateHelper.ReplaceParametersInTemplate(template, _queryTemplateParameters, null, encodeVariables: false);
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2466631u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, $"ExportImportOperations: template transformed into");
		}
		return result;
	}

	private void RemapBestBetIdsOnImport(QueryRule qr)
	{
		if (qr.AssignBestBetsAction == null || qr.AssignBestBetsAction.BestBetIds == null)
		{
			return;
		}
		List<Guid> list = new List<Guid>();
		foreach (Guid bestBetId in qr.AssignBestBetsAction.BestBetIds)
		{
			ImportAction action;
			Guid importIdForRecord = GetImportIdForRecord(bestBetId, ImportMapRecordType.BestBet, createIfNotExists: false, out action);
			if (action == ImportAction.Insert)
			{
				ULS.SendTraceTag(2143319u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Query Rule with id {qr.Id} uses Best Bet with id {bestBetId}, but this best bet is missing from the import file, skipping");
			}
			else
			{
				list.Add(importIdForRecord);
			}
		}
		qr.AssignBestBetsAction.BestBetIds.Clear();
		foreach (Guid item in list)
		{
			qr.AssignBestBetsAction.BestBetIds.Add(item);
		}
	}

	private void CollectSources(List<SourceRecord> sourcesInsert, List<SourceRecord> sourcesUpdate, bool isFullTenantImport, out Guid defaultSourceId, out bool defaultSourceIdSet)
	{
		ImportAction action;
		if (_data.Sources != null)
		{
			foreach (SourceRecord sr in _data.Sources)
			{
				Guid importIdForRecord = GetImportIdForRecord(sr.Id, ImportMapRecordType.Source, createIfNotExists: true, isFullTenantImport, out action);
				if (action == ImportAction.Skip)
				{
					continue;
				}
				sr.Owner = _owner;
				sr.Id = importIdForRecord;
				if (action == ImportAction.Update)
				{
					SourceRecord sourceRecord = _existingData.Sources.Where((SourceRecord source) => source.Id == sr.Id).FirstOrDefault();
					if (sourceRecord == null)
					{
						ULS.SendTraceTag(1974739u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Cannot update Source with id {sr.Id} - looks like it was deleted");
						continue;
					}
					sr.Owner = sourceRecord.Owner;
					sr.LastModifiedDate = sourceRecord.LastModifiedDate;
					sourcesUpdate.Add(sr);
				}
				else
				{
					sr.LastModifiedDate = DateTime.UtcNow;
					sourcesInsert.Add(sr);
				}
				if (sr.QueryTransform != null)
				{
					sr.QueryTransform.IsReadOnly = false;
					sr.QueryTransform.Id = Guid.NewGuid();
					sr.QueryTransform.SourceId = sr.Id;
				}
			}
		}
		if (_data.DefaultSourceIdSet)
		{
			defaultSourceId = GetImportIdForRecord(_data.DefaultSourceId, ImportMapRecordType.Source, createIfNotExists: true, out action);
			defaultSourceIdSet = true;
			if (action == ImportAction.Insert)
			{
				defaultSourceId = Guid.Empty;
				defaultSourceIdSet = false;
				ULS.SendTraceTag(2389400u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, $"ExportImportOperations: DefaultSourceId {_data.DefaultSourceId} points to a source record which does not exist either in the import file or in db");
			}
		}
		else
		{
			defaultSourceId = Guid.Empty;
			defaultSourceIdSet = false;
		}
	}

	private void CollectBestBets(List<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestbets)
	{
		if (_data.BestBets == null)
		{
			return;
		}
		foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet bet in _data.BestBets)
		{
			ImportAction action;
			Guid importIdForRecord = GetImportIdForRecord(bet.Id, ImportMapRecordType.BestBet, createIfNotExists: true, out action);
			if (action == ImportAction.Skip)
			{
				continue;
			}
			bet.IsStoredInSql = false;
			bet.Owner = _owner;
			bet.Id = importIdForRecord;
			if (action == ImportAction.Update)
			{
				Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet = _existingData.BestBets.Where((Microsoft.Office.Server.Search.Query.Rules.BestBet b) => b.Id == bet.Id).FirstOrDefault();
				if (bestBet == null)
				{
					ULS.SendTraceTag(2143320u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Cannot update BestBet with id {bet.Id} - looks like it was deleted");
					continue;
				}
				bet.Consumer = bestBet.Owner;
				bet.Owner = bestBet.Owner;
				bet.LastModified = bestBet.LastModified;
			}
			bet.IsStoredInSql = action == ImportAction.Update;
			bestbets.Add(bet);
		}
	}

	private void CollectUserSegments(List<UserSegment> segments)
	{
		if (_data.UserSegments == null)
		{
			return;
		}
		foreach (UserSegment seg in _data.UserSegments)
		{
			ImportAction action;
			Guid importIdForRecord = GetImportIdForRecord(seg.Id, ImportMapRecordType.UserSegment, createIfNotExists: true, out action);
			if (action == ImportAction.Skip)
			{
				continue;
			}
			seg.IsStoredInSql = false;
			seg.Owner = _owner;
			seg.Id = importIdForRecord;
			if (action == ImportAction.Update)
			{
				UserSegment userSegment = _existingData.UserSegments.Where((UserSegment b) => b.Id == seg.Id).FirstOrDefault();
				if (userSegment == null)
				{
					ULS.SendTraceTag(2143321u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Cannot update UserSegment with id {seg.Id} - looks like it was deleted");
					continue;
				}
				seg.Consumer = userSegment.Owner;
				seg.Owner = userSegment.Owner;
				seg.LastModified = userSegment.LastModified;
			}
			seg.IsStoredInSql = action == ImportAction.Update;
			segments.Add(seg);
		}
	}

	private void CopyResultItemTypeProperties(ResultItemType dest, ResultItemType source)
	{
		dest.Name = source.Name;
		dest.Rules = source.Rules;
		dest.RulePriority = source.RulePriority;
		dest.DisplayProperties = source.DisplayProperties;
		dest.BuiltIn = source.BuiltIn;
		dest.SourceID = source.SourceID;
		dest.DisplayTemplateUrl = ReplaceTemplateParameters(source.DisplayTemplateUrl);
		dest.OptimizeForFrequentUse = source.OptimizeForFrequentUse;
	}

	private void CollectResultTypes(List<ResultItemType> types)
	{
		if (_data.ResultTypes == null)
		{
			return;
		}
		foreach (ResultItemType resultType in _data.ResultTypes)
		{
			ResultItemType type = resultType;
			ImportAction action;
			Guid id = GetImportIdForRecord(type.InternalID, ImportMapRecordType.ResultType, createIfNotExists: true, out action);
			if (action == ImportAction.Skip)
			{
				continue;
			}
			if (action == ImportAction.Update)
			{
				ResultItemType resultItemType = _existingData.ResultTypes.Where((ResultItemType t) => t.InternalID == id).FirstOrDefault();
				if (resultItemType == null)
				{
					ULS.SendTraceTag(1974740u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportOperations: Cannot update ResultType with id {id} - looks like it was deleted");
					continue;
				}
				CopyResultItemTypeProperties(resultItemType, type);
				type = resultItemType;
			}
			else
			{
				ResultItemType resultItemType2 = new ResultItemType(_owner);
				CopyResultItemTypeProperties(resultItemType2, type);
				resultItemType2.InternalID = id;
				type = resultItemType2;
			}
			type.SourceID = GetSourceId(type.SourceID, () => $"ResultItemType with id {type.InternalID}");
			types.Add(type);
		}
	}

	private void WriteToStream(Stream stream)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(SearchQueryConfigurationSettings));
		dataContractSerializer.WriteObject(stream, _data);
	}

	private void ReadFromStream(Stream stream)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(SearchQueryConfigurationSettings));
		_data = dataContractSerializer.ReadObject(stream) as SearchQueryConfigurationSettings;
	}
}
