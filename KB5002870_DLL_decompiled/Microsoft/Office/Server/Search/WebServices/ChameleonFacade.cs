using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.EmailDigest;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.ContentPush;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.WebServices;

public class ChameleonFacade : ISearchServiceApplication, ISearchQueryServiceApplication, ISearchSiteAdministrationServiceApplication, IQuerypipelineManager, IDiscoveryServiceApplication, IAnalyticsServiceApplication, IQueryRuleOperations, ISearchHealthMonitoringServiceApplication, IRankingTunerServiceApplication, ISchemaOperations, ISearchAdminServiceApplication, ISearchQueryConfigurationPortabilityHandler, IQueryClientTypeOperations, IPromotedResultsOperations, ISearchSubscriptionSettingsOperations, ISearchTaxonomyOperations
{
	private Uri uri;

	private int timeout;

	private ClientRedirectionHandler clientRedirectionHandler;

	public int Timeout
	{
		get
		{
			return timeout;
		}
		set
		{
			timeout = value;
		}
	}

	public void AddAuthorityPage(SearchObjectOwner owner, string url, int level)
	{
		ExecuteRemotely<object>("AddAuthorityPage", new object[3] { owner, url, level });
	}

	public void AddBestBetLink(Microsoft.Office.Server.Search.Administration.BestBet bestBet, Keyword parentSpecialTerm, int order)
	{
		ExecuteRemotely<object>("AddBestBetLink", new object[3] { bestBet, parentSpecialTerm, order });
	}

	public int AddConsumer(string consumerName)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddConsumer", new object[1] { consumerName });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int AddContextValueFromIdForTuningQuery(SearchObjectOwner owner, int QueryId, int ContextId, string ContextVal)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddContextValueFromIdForTuningQuery", new object[4] { owner, QueryId, ContextId, ContextVal });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int AddContextValueFromKeyForTuningQuery(SearchObjectOwner owner, int QueryId, string ContextKey, string ContextVal)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddContextValueFromKeyForTuningQuery", new object[4] { owner, QueryId, ContextKey, ContextVal });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void AddDemotedSite(SearchObjectOwner owner, string url)
	{
		ExecuteRemotely<object>("AddDemotedSite", new object[2] { owner, url });
	}

	public int AddDisplayGroup(DisplayGroupInfo displayGroupInfo, out int statusCode)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddDisplayGroup", new object[2] { displayGroupInfo, null });
		statusCode = (int)chameleonResponse.Parameters[1];
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int AddJudgementsForQuery(SearchObjectOwner owner, TuningQuery queryWithJudgements)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddJudgementsForQuery", new object[2] { owner, queryWithJudgements });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void AddLanguageResourcePhrase(SearchObjectOwner owner, LanguageResourcePhrase languageResourcePhrase)
	{
		ExecuteRemotely<object>("AddLanguageResourcePhrase", new object[2] { owner, languageResourcePhrase });
	}

	public void AddNewBestBet(ref Microsoft.Office.Server.Search.Administration.BestBet bestBet, Keyword specialTerm, int order, string consumerGpId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<object>("AddNewBestBet", new object[4] { bestBet, specialTerm, order, consumerGpId });
		bestBet = (Microsoft.Office.Server.Search.Administration.BestBet)chameleonResponse.Parameters[0];
	}

	public void AddNewLocationConfiguration(LocationConfiguration configuration)
	{
		ExecuteRemotely<object>("AddNewLocationConfiguration", new object[1] { configuration });
	}

	public int AddQueryToQuerySet(SearchObjectOwner owner, int querySetId, string userQuery)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddQueryToQuerySet", new object[3] { owner, querySetId, userQuery });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void AddRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		ExecuteRemotely<object>("AddRankingModel", new object[2] { owner, model });
	}

	public ResultItemType AddResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ResultItemType>("AddResultItemType", new object[2] { type, WrapExceptionsForProxy });
		return (ResultItemType)chameleonResponse.ReturnObject.GetParameter();
	}

	public void AddResultSource(SourceRecord source)
	{
		ExecuteRemotely<object>("AddResultSource", new object[1] { source });
	}

	public int AddRule(RuleInfo ruleInfo, int scopeId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddRule", new object[2] { ruleInfo, scopeId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int AddScope(ScopeInfo scopeInfo, out int statusCode)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddScope", new object[2] { scopeInfo, null });
		statusCode = (int)chameleonResponse.Parameters[1];
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void AddSearchSubscriptionSettings_Tenant(Guid routingTenantId, Guid tenantId, IDictionary<string, object> settings)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "AddSearchSubscriptionSettings", new object[2] { tenantId, settings });
	}

	public QuerySet AddSetForClicksOnHeadQueries(SearchObjectOwner owner, Guid rankingModelId, Guid sourceId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QuerySet>("AddSetForClicksOnHeadQueries", new object[3] { owner, rankingModelId, sourceId });
		return (QuerySet)chameleonResponse.ReturnObject.GetParameter();
	}

	public int AddSingleJudgementForQuery(SearchObjectOwner owner, string userQuery, string Url, short labelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddSingleJudgementForQuery", new object[4] { owner, userQuery, Url, labelId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int AddSingleJudgementForTuningQuery(SearchObjectOwner owner, int queryId, int docId, short labelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddSingleJudgementForTuningQuery", new object[4] { owner, queryId, docId, labelId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void AddSpecialTerm(ref Keyword term, string consumerGroupId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<object>("AddSpecialTerm", new object[2] { term, consumerGroupId });
		term = (Keyword)chameleonResponse.Parameters[0];
	}

	public void AddSynonym(Synonym syn, Keyword parentSpecialTerm)
	{
		ExecuteRemotely<object>("AddSynonym", new object[2] { syn, parentSpecialTerm });
	}

	public int AddTuningDocument(SearchObjectOwner owner, string Url)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("AddTuningDocument", new object[2] { owner, Url });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int BeginTuningSession(SearchObjectOwner searchObjectOwner, Guid draftModelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("BeginTuningSession", new object[2] { searchObjectOwner, draftModelId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<int> CheckIfItemsRemoved_Tenant(Guid routingTenantId, Guid tenantID, List<int> itemsToRemove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<int>>(routingTenantId, "CheckIfItemsRemoved", new object[2] { tenantID, itemsToRemove });
		return (List<int>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> CheckURLsToRemove_Tenant(Guid routingTenantId, Guid tenantID, List<string> urlsToRemove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<string>>(routingTenantId, "CheckURLsToRemove", new object[2] { tenantID, urlsToRemove });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public void ClearDiscoveryActions_Tenant(Guid routingTenantId, Guid discoveryConsoleId, Guid rawPartitionId, Guid[] actionIds)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "ClearDiscoveryActions", new object[3] { discoveryConsoleId, rawPartitionId, actionIds });
	}

	public void ClearOldDiscoveryActions_Tenant(Guid routingTenantId)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "ClearOldDiscoveryActions", new object[0]);
	}

	public int ClearUserClickHistory(Guid tenantId, byte[] userID, string strUserName, UserPreferenceSerializeHelper preference)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("ClearUserClickHistory", new object[4] { tenantId, userID, strUserName, preference });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void CommitBestBet(ref Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<object>("CommitBestBet", new object[1] { bestBet });
		bestBet = (Microsoft.Office.Server.Search.Query.Rules.BestBet)chameleonResponse.Parameters[0];
	}

	public void CommitQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		ExecuteRemotely<object>("CommitQueryClientTypeMapping", new object[1] { clientTypeMapping });
	}

	public void CommitQueryRule_Tenant(Guid routingTenantId, ref QueryRule queryRule)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "CommitQueryRule", new object[1] { queryRule });
		queryRule = (QueryRule)chameleonResponse.Parameters[0];
	}

	public void CommitQueryRuleGroup(ref QueryRuleGroup queryRuleGroup)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<object>("CommitQueryRuleGroup", new object[1] { queryRuleGroup });
		queryRuleGroup = (QueryRuleGroup)chameleonResponse.Parameters[0];
	}

	public void CommitUserSegment(ref UserSegment userSegment)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<object>("CommitUserSegment", new object[1] { userSegment });
		userSegment = (UserSegment)chameleonResponse.Parameters[0];
	}

	public int CopyModelForTuning(SearchObjectOwner owner, Guid baseModelId, Guid newModelId, Guid newDraftModelId, Guid sourceId, string newModelName, bool restrictToLinear)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("CopyModelForTuning", new object[7] { owner, baseModelId, newModelId, newDraftModelId, sourceId, newModelName, restrictToLinear });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int CreateDraftModelForTuning(SearchObjectOwner owner, Guid rankingModelId, Guid newDraftModelId, bool restrictToLinear)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("CreateDraftModelForTuning", new object[4] { owner, rankingModelId, newDraftModelId, restrictToLinear });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public ManagedPropertyInfo CreateManagedProperty(string managedPropertyName, ManagedDataType type, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfo>("CreateManagedProperty", new object[3] { managedPropertyName, type, owner });
		return (ManagedPropertyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public int CreateModel(SearchObjectOwner owner, Guid rankingModelId, Guid modelSource, string modelName, string modelDescription, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures, List<double> secondLayerWeights, List<double> secondLayerThresholds, double defaultWeight)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("CreateModel", new object[10] { owner, rankingModelId, modelSource, modelName, modelDescription, staticFeatures, dynamicFeatures, secondLayerWeights, secondLayerThresholds, defaultWeight });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int CreateOrUpdateQuerySet(SearchObjectOwner owner, int querySetId, string querySetName, Guid rankingModelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("CreateOrUpdateQuerySet", new object[4] { owner, querySetId, querySetName, rankingModelId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public long DeleteAllHybridContentForTenant(Guid tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<long>("DeleteAllHybridContentForTenant", new object[1] { tenantId });
		return (long)chameleonResponse.ReturnObject.GetParameter();
	}

	public void DeleteAllUsageDataForTenant(Guid tenantId)
	{
		ExecuteRemotely<object>("DeleteAllUsageDataForTenant", new object[1] { tenantId });
	}

	public void DeleteAuthorityPage(SearchObjectOwner owner, string url)
	{
		ExecuteRemotely<object>("DeleteAuthorityPage", new object[2] { owner, url });
	}

	public void DeleteCategory(CategoryInfo category, SearchObjectOwner owner)
	{
		ExecuteRemotely<object>("DeleteCategory", new object[2] { category, owner });
	}

	public void DeleteConsumer(string consumerName)
	{
		ExecuteRemotely<object>("DeleteConsumer", new object[1] { consumerName });
	}

	public void DeleteCustomEventUsageDataForSite(Guid tenantId, Guid siteId, Guid appEventTypeId)
	{
		ExecuteRemotely<object>("DeleteCustomEventUsageDataForSite", new object[3] { tenantId, siteId, appEventTypeId });
	}

	public void DeleteCustomEventUsageDataForTenant(Guid tenantId, Guid appEventTypeId)
	{
		ExecuteRemotely<object>("DeleteCustomEventUsageDataForTenant", new object[2] { tenantId, appEventTypeId });
	}

	public void DeleteCustomSensitiveTypeDefinition_Tenant(Guid routingTenantId, Guid tenantId)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "DeleteCustomSensitiveTypeDefinition", new object[1] { tenantId });
	}

	public void DeleteDemotedSite(SearchObjectOwner owner, string url)
	{
		ExecuteRemotely<object>("DeleteDemotedSite", new object[2] { owner, url });
	}

	public int DeleteDraftTuningModel(SearchObjectOwner owner, Guid rankingModelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("DeleteDraftTuningModel", new object[2] { owner, rankingModelId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public bool DeleteLocationConfiguration(int id)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<bool>("DeleteLocationConfiguration", new object[1] { id });
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public void DeleteManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		ExecuteRemotely<object>("DeleteManagedProperty", new object[2] { managedProperty, owner });
	}

	public void DeleteQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		ExecuteRemotely<object>("DeleteQueryClientTypeMapping", new object[1] { clientTypeMapping });
	}

	public void DeleteQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package)
	{
		ExecuteRemotely<object>("DeleteQueryConfiguration", new object[2] { owningScope, package });
	}

	public int DeleteQueryFromSet(SearchObjectOwner owner, int querySetId, string userQuery)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("DeleteQueryFromSet", new object[3] { owner, querySetId, userQuery });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int DeleteQuerySet(SearchObjectOwner owner, int querySetId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("DeleteQuerySet", new object[2] { owner, querySetId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void DeleteRecommendationsDataForTenant(Guid tenantId)
	{
		ExecuteRemotely<object>("DeleteRecommendationsDataForTenant", new object[1] { tenantId });
	}

	public void DeleteResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false)
	{
		ExecuteRemotely<object>("DeleteResultItemType", new object[2] { type, WrapExceptionsForProxy });
	}

	public void DeleteResultSource(string sourceName, SearchObjectOwner owner)
	{
		ExecuteRemotely<object>("DeleteResultSource", new object[2] { sourceName, owner });
	}

	public void DeleteSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		ExecuteRemotely<object>("DeleteSearchSubscriptionSettings", new object[1] { owningScope });
	}

	public void DeleteStandardEventUsageDataForSite(Guid tenantId, Guid siteId, int eventType)
	{
		ExecuteRemotely<object>("DeleteStandardEventUsageDataForSite", new object[3] { tenantId, siteId, eventType });
	}

	public void DeleteStandardEventUsageDataForTenant(Guid tenantId, int eventType)
	{
		ExecuteRemotely<object>("DeleteStandardEventUsageDataForTenant", new object[2] { tenantId, eventType });
	}

	public int DeleteTuningModel(SearchObjectOwner owner, Guid rankingModelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("DeleteTuningModel", new object[2] { owner, rankingModelId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void DeleteUnmappedProperties(CategoryInfo category, SearchObjectOwner owner)
	{
		ExecuteRemotely<object>("DeleteUnmappedProperties", new object[2] { category, owner });
	}

	public void DropDisplayGroup(int displayGroupId)
	{
		ExecuteRemotely<object>("DropDisplayGroup", new object[1] { displayGroupId });
	}

	public void DropRule(int ruleId)
	{
		ExecuteRemotely<object>("DropRule", new object[1] { ruleId });
	}

	public void DropScope(int scopeId)
	{
		ExecuteRemotely<object>("DropScope", new object[1] { scopeId });
	}

	public void DropSpecialTerm(Keyword term)
	{
		ExecuteRemotely<object>("DropSpecialTerm", new object[1] { term });
	}

	public void DropSynonym(Synonym syn, Keyword parentSpecialTerm)
	{
		ExecuteRemotely<object>("DropSynonym", new object[2] { syn, parentSpecialTerm });
	}

	public ResultTableCollection Execute(QueryProperties properties)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ResultTableCollection>("Execute", new object[1] { properties });
		return (ResultTableCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public void ExportQueryConfiguration(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<object>("ExportQueryConfiguration", new object[2] { owningScope, null });
		outPackage = (SearchQueryConfigurationSettings)chameleonResponse.Parameters[1];
	}

	public bool ExportQueryConfigurationChunk(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage, int chunkNo, int chunkSize)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<bool>("ExportQueryConfigurationChunk", new object[4] { owningScope, null, chunkNo, chunkSize });
		outPackage = (SearchQueryConfigurationSettings)chameleonResponse.Parameters[1];
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public SearchSchemaConfigurationSettings ExportSchema(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SearchSchemaConfigurationSettings>("ExportSchema", new object[1] { owner });
		return (SearchSchemaConfigurationSettings)chameleonResponse.ReturnObject.GetParameter();
	}

	public SearchSubscriptionSettingsConfigurationSettings ExportSearchSubscriptionSettings(SearchObjectOwner owningScope)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SearchSubscriptionSettingsConfigurationSettings>("ExportSearchSubscriptionSettings", new object[1] { owningScope });
		return (SearchSubscriptionSettingsConfigurationSettings)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<string, int> FriendlyNameToPidMap(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<string, int>>("FriendlyNameToPidMap", new object[1] { owner });
		return (Dictionary<string, int>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<int, double> GetAggregateMetricsForModel(SearchObjectOwner owner, Guid rankingModelId, DisplayMetrics MetricType)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<int, double>>("GetAggregateMetricsForModel", new object[3] { owner, rankingModelId, MetricType });
		return (Dictionary<int, double>)chameleonResponse.ReturnObject.GetParameter();
	}

	public AliasInfoCollection GetAllAliases(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<AliasInfoCollection>("GetAllAliases", new object[1] { owner });
		return (AliasInfoCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public CategoryInfoCollection GetAllCategories(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<CategoryInfoCollection>("GetAllCategories", new object[1] { owner });
		return (CategoryInfoCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<CrawledPropertyInfo> GetAllCrawledProperties(string filterValue, string categoryName, int numManagedPropertyMapping, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<CrawledPropertyInfo>>("GetAllCrawledProperties", new object[4] { filterValue, categoryName, numManagedPropertyMapping, owner });
		return (List<CrawledPropertyInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public IEnumerable<string> GetAllFullTextIndexes(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IEnumerable<string>>("GetAllFullTextIndexes", new object[1] { owner });
		return (IEnumerable<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<QuerySet> GetAllQuerySets(SearchObjectOwner owner, Guid rankingModelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<QuerySet>>("GetAllQuerySets", new object[2] { owner, rankingModelId });
		return (List<QuerySet>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<RankingModel> GetAllRankingModels(SearchObjectOwner owner, bool includeDrafts)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<RankingModel>>("GetAllRankingModels", new object[2] { owner, includeDrafts });
		return (List<RankingModel>)chameleonResponse.ReturnObject.GetParameter();
	}

	public DiscoveryActionStatus[] GetAllStatus(Guid rawPartitionId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<DiscoveryActionStatus[]>("GetAllStatus", new object[1] { rawPartitionId });
		return (DiscoveryActionStatus[])chameleonResponse.ReturnObject.GetParameter();
	}

	public AnalyticsEventTypeDefinition GetAnalyticsEventTypeDefinition(Guid tenantId, int eventType)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<AnalyticsEventTypeDefinition>("GetAnalyticsEventTypeDefinition", new object[2] { tenantId, eventType });
		return (AnalyticsEventTypeDefinition)chameleonResponse.ReturnObject.GetParameter();
	}

	public IList<AnalyticsEventTypeDefinition> GetAnalyticsEventTypeDefinitions(Guid tenantId, AnalyticsEventTypes filter)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IList<AnalyticsEventTypeDefinition>>("GetAnalyticsEventTypeDefinitions", new object[2] { tenantId, filter });
		return (IList<AnalyticsEventTypeDefinition>)chameleonResponse.ReturnObject.GetParameter();
	}

	public AnalyticsItemData GetAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, string itemId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<AnalyticsItemData>("GetAnalyticsItemData", new object[4] { eventType, tenantId, siteId, itemId });
		return (AnalyticsItemData)chameleonResponse.ReturnObject.GetParameter();
	}

	public IList<AnalyticsItemData> GetAnalyticsItemsData(int eventType, Guid tenantId, Guid siteId, IList<string> itemIds)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IList<AnalyticsItemData>>("GetAnalyticsItemsData", new object[4] { eventType, tenantId, siteId, itemIds });
		return (IList<AnalyticsItemData>)chameleonResponse.ReturnObject.GetParameter();
	}

	public AnalyticsTenantConfig GetAnalyticsTenantConfiguration(Guid tenantId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<AnalyticsTenantConfig>("GetAnalyticsTenantConfiguration", new object[1] { tenantId });
		return (AnalyticsTenantConfig)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<AuthorityPage> GetAuthorityPages(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<AuthorityPage>>("GetAuthorityPages", new object[1] { owner });
		return (List<AuthorityPage>)chameleonResponse.ReturnObject.GetParameter();
	}

	public IAzureApiConfiguration GetAzureApiConfiguration()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<IAzureApiConfiguration>("GetAzureApiConfiguration", new object[0]);
		return (IAzureApiConfiguration)chameleonResponse.ReturnObject.GetParameter();
	}

	public Microsoft.Office.Server.Search.Administration.BestBet GetBestBet(Uri url, string consumerGpId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Microsoft.Office.Server.Search.Administration.BestBet>("GetBestBet", new object[2] { url, consumerGpId });
		return (Microsoft.Office.Server.Search.Administration.BestBet)chameleonResponse.ReturnObject.GetParameter();
	}

	public Microsoft.Office.Server.Search.Administration.BestBet GetBestBetForSpecialTerm(Uri url, Keyword parentSpecialTerm, string consumerGpId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Microsoft.Office.Server.Search.Administration.BestBet>("GetBestBetForSpecialTerm", new object[3] { url, parentSpecialTerm, consumerGpId });
		return (Microsoft.Office.Server.Search.Administration.BestBet)chameleonResponse.ReturnObject.GetParameter();
	}

	public Microsoft.Office.Server.Search.Query.Rules.BestBetCollection GetBestBets(SearchObjectFilter bestBetFilter)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Microsoft.Office.Server.Search.Query.Rules.BestBetCollection>("GetBestBets", new object[1] { bestBetFilter });
		return (Microsoft.Office.Server.Search.Query.Rules.BestBetCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetBestBetsCount(BestBetFilter filter, string value, string consumerGpId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetBestBetsCount", new object[3] { filter, value, consumerGpId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetBestBetsCountForSpecialTerm(Keyword st)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetBestBetsCountForSpecialTerm", new object[1] { st });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<Uri, Microsoft.Office.Server.Search.Administration.BestBet> GetBestBetsInfo(BestBetFilter filter, string value, string consumerGpId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<Uri, Microsoft.Office.Server.Search.Administration.BestBet>>("GetBestBetsInfo", new object[3] { filter, value, consumerGpId });
		return (Dictionary<Uri, Microsoft.Office.Server.Search.Administration.BestBet>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<Uri, Microsoft.Office.Server.Search.Administration.BestBet> GetBestBetsInfoForSpecialTerm(Keyword st, ref ArrayList bestBetIds)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<Uri, Microsoft.Office.Server.Search.Administration.BestBet>>("GetBestBetsInfoForSpecialTerm", new object[2] { st, bestBetIds });
		bestBetIds = (ArrayList)chameleonResponse.Parameters[1];
		return (Dictionary<Uri, Microsoft.Office.Server.Search.Administration.BestBet>)chameleonResponse.ReturnObject.GetParameter();
	}

	public ArrayList GetBestBetsOrderInfoForSpecialTerm(Keyword st)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ArrayList>("GetBestBetsOrderInfoForSpecialTerm", new object[1] { st });
		return (ArrayList)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> GetChangedConsumers_Tenant(Guid routingTenantId, ref long lastChangeTimeStamp)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<string>>(routingTenantId, "GetChangedConsumers", new object[1] { lastChangeTimeStamp });
		lastChangeTimeStamp = (long)chameleonResponse.Parameters[0];
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public int[] GetClickFrequenciesForUrl(string url, DateTime referenceDate)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int[]>("GetClickFrequenciesForUrl", new object[2] { url, referenceDate });
		return (int[])chameleonResponse.ReturnObject.GetParameter();
	}

	public ConsumerInfo GetConsumerInformation_Tenant(Guid routingTenantId, string consumerName)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<ConsumerInfo>(routingTenantId, "GetConsumerInformation", new object[1] { consumerName });
		return (ConsumerInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> GetConsumers()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<string>>("GetConsumers", new object[0]);
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<int> GetContainingDisplayGroups(int scopeId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<int>>("GetContainingDisplayGroups", new object[1] { scopeId });
		return (List<int>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> GetContentSourceNames()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<string>>("GetContentSourceNames", new object[0]);
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<TuningQueryContext> GetContextValuesForTuningQuery(SearchObjectOwner owner, int QueryId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<TuningQueryContext>>("GetContextValuesForTuningQuery", new object[2] { owner, QueryId });
		return (List<TuningQueryContext>)chameleonResponse.ReturnObject.GetParameter();
	}

	public CrawledPropertyInfo GetCrawledProperty(Guid propertySet, string name, int includeNumSamples, bool includeManagedMappedProperties, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<CrawledPropertyInfo>("GetCrawledProperty", new object[5] { propertySet, name, includeNumSamples, includeManagedMappedProperties, owner });
		return (CrawledPropertyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public DataTable GetCrawledUrls_Tenant(Guid routingTenantId, Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<DataTable>(routingTenantId, "GetCrawledUrls", new object[10] { tenantId, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime });
		return (DataTable)chameleonResponse.ReturnObject.GetParameter();
	}

	public DataTable GetCrawledUrlsEx_Tenant(Guid routingTenantId, Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime, bool appOnlyRequest)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<DataTable>(routingTenantId, "GetCrawledUrlsEx", new object[14]
		{
			tenantId, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime,
			logLevel, isDeleted, orderByLastRepositoryModifiedTime, appOnlyRequest
		});
		return (DataTable)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> GetCrawlLogPrincipal_Tenant(Guid routingTenantId, Guid tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<string>>(routingTenantId, "GetCrawlLogPrincipal", new object[1] { tenantId });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> GetCrawlLogPrincipalEx_Tenant(Guid routingTenantId, Guid tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<string>>(routingTenantId, "GetCrawlLogPrincipalEx", new object[1] { tenantId });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<Uri> GetCtsEndpointAddresses()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<Uri>>("GetCtsEndpointAddresses", new object[0]);
		return (List<Uri>)chameleonResponse.ReturnObject.GetParameter();
	}

	public SourceRecord GetDefaultResultSource(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SourceRecord>("GetDefaultResultSource", new object[1] { owner });
		return (SourceRecord)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<DemotedSite> GetDemotedSites(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<DemotedSite>>("GetDemotedSites", new object[1] { owner });
		return (List<DemotedSite>)chameleonResponse.ReturnObject.GetParameter();
	}

	public DiscoveryAction[] GetDiscoveryActions(Guid rawPartitionId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<DiscoveryAction[]>("GetDiscoveryActions", new object[1] { rawPartitionId });
		return (DiscoveryAction[])chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetDisplayGroupIDFromName(string consumerName, string name)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetDisplayGroupIDFromName", new object[2] { consumerName, name });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public DisplayGroupInfo GetDisplayGroupInfo(int displayGroupId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<DisplayGroupInfo>("GetDisplayGroupInfo", new object[1] { displayGroupId });
		return (DisplayGroupInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<int> GetDisplayGroupListInfo(int displayGroupId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<int>>("GetDisplayGroupListInfo", new object[1] { displayGroupId });
		return (List<int>)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetDisplayGroupsCount()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetDisplayGroupsCount", new object[0]);
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<DisplayGroupInfo> GetDisplayGroupsForConsumer(string consumerName)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<DisplayGroupInfo>>("GetDisplayGroupsForConsumer", new object[1] { consumerName });
		return (List<DisplayGroupInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<DisplayGroupInfo> GetDisplayGroupsInfo()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<DisplayGroupInfo>>("GetDisplayGroupsInfo", new object[0]);
		return (List<DisplayGroupInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<int, string> GetDocIDsToRemove_Tenant(Guid routingTenantId, Guid tenantID, List<string> urlsToRemove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<Dictionary<int, string>>(routingTenantId, "GetDocIDsToRemove", new object[2] { tenantID, urlsToRemove });
		return (Dictionary<int, string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<int, double> GetDynamicFeaturesForQDoc(SearchObjectOwner owner, int QueryId, int DocId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<int, double>>("GetDynamicFeaturesForQDoc", new object[3] { owner, QueryId, DocId });
		return (Dictionary<int, double>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> GetEmailDigestRecipients(Guid? tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<string>>("GetEmailDigestRecipients", new object[1] { tenantId });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public IEnumerable<string> GetExistingResultTableTypes(SearchObjectFilter queryRuleFilter)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IEnumerable<string>>("GetExistingResultTableTypes", new object[1] { queryRuleFilter });
		return (IEnumerable<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Features GetFeaturesFromDB(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Features>("GetFeaturesFromDB", new object[1] { owner });
		return (Features)chameleonResponse.ReturnObject.GetParameter();
	}

	public long GetHybridRefeedStatus(long taskId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<long>("GetHybridRefeedStatus", new object[1] { taskId });
		return (long)chameleonResponse.ReturnObject.GetParameter();
	}

	public Fields GetFieldsFromDB(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Fields>("GetFieldsFromDB", new object[1] { owner });
		return (Fields)chameleonResponse.ReturnObject.GetParameter();
	}

	public AnalyticsItemDataBatch GetGlobalAnalyticsItemDataBatch(int eventType, DateTime since, int batchSize, ContinuationTokenItemData token)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<AnalyticsItemDataBatch>("GetGlobalAnalyticsItemDataBatch", new object[4] { eventType, since, batchSize, token });
		return (AnalyticsItemDataBatch)chameleonResponse.ReturnObject.GetParameter();
	}

	public DiscoverySource[] GetHoldStatus_Tenant(Guid routingTenantId, Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, Guid holdId, Dictionary<string, string> properties)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<DiscoverySource[]>(routingTenantId, "GetHoldStatus", new object[5] { discoveryConsoleId, rawPartitionId, sourceType, holdId, properties });
		return (DiscoverySource[])chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetIdForContextKey(SearchObjectOwner owner, string ContextName)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetIdForContextKey", new object[2] { owner, ContextName });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<Uri> GetImsEndpointAddresses()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<Uri>>("GetImsEndpointAddresses", new object[0]);
		return (List<Uri>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<JudgedDocument> GetJudgementsForQuery(SearchObjectOwner owner, string userQuery)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<JudgedDocument>>("GetJudgementsForQuery", new object[2] { owner, userQuery });
		return (List<JudgedDocument>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<JudgedDocument> GetJudgementsForTuningQuery(SearchObjectOwner owner, int queryId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<JudgedDocument>>("GetJudgementsForTuningQuery", new object[2] { owner, queryId });
		return (List<JudgedDocument>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<LanguageResourcePhrase> GetLanguagePhrases(SearchObjectOwner owner, LanguageResourceType type, CultureInfo culture)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<LanguageResourcePhrase>>("GetLanguagePhrases", new object[3] { owner, type, culture });
		return (List<LanguageResourcePhrase>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<int> GetLanguageResources(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<int>>("GetLanguageResources", new object[1] { owner });
		return (List<int>)chameleonResponse.ReturnObject.GetParameter();
	}

	public long GetLastLocationConfigurationUpdate_Tenant(Guid routingTenantId, long oldUpdateStamp)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<long>(routingTenantId, "GetLastLocationConfigurationUpdate", new object[1] { oldUpdateStamp });
		return (long)chameleonResponse.ReturnObject.GetParameter();
	}

	public DataTable GetListCrawlInfo_Tenant(Guid routingTenantId, Guid tenantId, string listUrl)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<DataTable>(routingTenantId, "GetListCrawlInfo", new object[2] { tenantId, listUrl });
		return (DataTable)chameleonResponse.ReturnObject.GetParameter();
	}

	public LocationConfiguration[] GetLocationConfigurations_Tenant(Guid routingTenantId, out long lastUpdate, out bool useCrawlProxy)
	{
		object[] parameters = new object[2];
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<LocationConfiguration[]>(routingTenantId, "GetLocationConfigurations", parameters);
		lastUpdate = (long)chameleonResponse.Parameters[0];
		useCrawlProxy = (bool)chameleonResponse.Parameters[1];
		return (LocationConfiguration[])chameleonResponse.ReturnObject.GetParameter();
	}

	public string GetLocationDescription(int id)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<string>("GetLocationDescription", new object[1] { id });
		return (string)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<string, Visualization> GetLocationVisualizations(int id)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<string, Visualization>>("GetLocationVisualizations", new object[1] { id });
		return (Dictionary<string, Visualization>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<ManagedPropertyInfo> GetManagedProperties()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<ManagedPropertyInfo>>("GetManagedProperties", new object[0]);
		return (List<ManagedPropertyInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterTerm, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfoCollection>("GetManagedProperties", new object[3] { filterTerm, includeMappedCrawledPropertiesNum, owner });
		return (ManagedPropertyInfoCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterTerm, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner, bool useFilterOnAliases)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfoCollection>("GetManagedProperties", new object[4] { filterTerm, includeMappedCrawledPropertiesNum, owner, useFilterOnAliases });
		return (ManagedPropertyInfoCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public ManagedPropertyInfoCollection GetManagedProperties(SearchObjectOwner owner, bool refinableManagedProperties)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfoCollection>("GetManagedProperties", new object[2] { owner, refinableManagedProperties });
		return (ManagedPropertyInfoCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public ManagedPropertyInfo GetManagedProperty(string managedPropertyName, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfo>("GetManagedProperty", new object[2] { managedPropertyName, owner });
		return (ManagedPropertyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public string[] GetManagedPropertyAliases(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<string[]>("GetManagedPropertyAliases", new object[2] { managedProperty, owner });
		return (string[])chameleonResponse.ReturnObject.GetParameter();
	}

	public List<MappingInfo> GetManagedPropertyMappings(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<MappingInfo>>("GetManagedPropertyMappings", new object[2] { managedProperty, owner });
		return (List<MappingInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<CrawledPropertyInfo> GetMappedCrawledProperties(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<CrawledPropertyInfo>>("GetMappedCrawledProperties", new object[2] { managedProperty, owner });
		return (List<CrawledPropertyInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public ManagedPropertyInfoCollection GetMappedManagedProperties(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfoCollection>("GetMappedManagedProperties", new object[2] { crawledProperty, owner });
		return (ManagedPropertyInfoCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public void GetMaxNumberRefinersLimits(out int warningLimit, out int errorLimit)
	{
		object[] parameters = new object[2];
		ChameleonResponse chameleonResponse = ExecuteRemotely<object>("GetMaxNumberRefinersLimits", parameters);
		warningLimit = (int)chameleonResponse.Parameters[0];
		errorLimit = (int)chameleonResponse.Parameters[1];
	}

	public Dictionary<string, long> GetNonIndexableItemStatistics(Guid partitionId, Guid discoveryConsoleId, string[] mailboxes, Dictionary<string, string> federationSettings)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<string, long>>("GetNonIndexableItemStatistics", new object[4] { partitionId, discoveryConsoleId, mailboxes, federationSettings });
		return (Dictionary<string, long>)chameleonResponse.ReturnObject.GetParameter();
	}

	public PopularQueriesExportResults GetPopularQueries(int startQuery, int batchSize, SearchObjectOwner webOwner, SourceRecord source, DateTime timeStamp)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<PopularQueriesExportResults>("GetPopularQueries", new object[5] { startQuery, batchSize, webOwner, source, timeStamp });
		return (PopularQueriesExportResults)chameleonResponse.ReturnObject.GetParameter();
	}

	public PromotedResultsOperationsResult GetPromotedResultQueryRules(SearchObjectOwner searchObjectOwner, int offset, int numberOfRules)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<PromotedResultsOperationsResult>("GetPromotedResultQueryRules", new object[3] { searchObjectOwner, offset, numberOfRules });
		return (PromotedResultsOperationsResult)chameleonResponse.ReturnObject.GetParameter();
	}

	public PropertyInformation[] GetProperties(QueryProperties properties)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<PropertyInformation[]>("GetProperties", new object[1] { properties });
		return (PropertyInformation[])chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetPropertyQueryRuleCount(string propertyName, string propertyValue)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetPropertyQueryRuleCount", new object[2] { propertyName, propertyValue });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public SearchProxyInfo GetProxyInfo_Tenant(Guid routingTenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<SearchProxyInfo>(routingTenantId, "GetProxyInfo", new object[0]);
		return (SearchProxyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public PushTenantServiceInfo GetPushServiceInfoServiceTenant()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<PushTenantServiceInfo>("GetPushServiceInfoServiceTenant", new object[0]);
		return (PushTenantServiceInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public PushTenantServiceInfo GetPushServiceInfo(Guid siteSubscriptionId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<PushTenantServiceInfo>("GetPushServiceInfo", new object[1] { siteSubscriptionId });
		return (PushTenantServiceInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public PushTenantInformation GetPushTenantInfo(Guid siteSubscriptionId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<PushTenantInformation>("GetPushTenantInfo", new object[1] { siteSubscriptionId });
		return (PushTenantInformation)chameleonResponse.ReturnObject.GetParameter();
	}

	public HybridOnboardingInformation GetHybridOnboardingInformation(Guid siteSubscriptionId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<HybridOnboardingInformation>("GetHybridOnboardingInformation", new object[1] { siteSubscriptionId });
		return (HybridOnboardingInformation)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<TuningQuery> GetQueriesInQuerySet(SearchObjectOwner owner, int querySetId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<TuningQuery>>("GetQueriesInQuerySet", new object[2] { owner, querySetId });
		return (List<TuningQuery>)chameleonResponse.ReturnObject.GetParameter();
	}

	public QueryClientTypeMapping GetQueryClientTypeMappingById(int clientTypeId, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QueryClientTypeMapping>("GetQueryClientTypeMappingById", new object[2] { clientTypeId, owner });
		return (QueryClientTypeMapping)chameleonResponse.ReturnObject.GetParameter();
	}

	public QueryClientTypeMapping GetQueryClientTypeMappingByName(string clientType, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QueryClientTypeMapping>("GetQueryClientTypeMappingByName", new object[2] { clientType, owner });
		return (QueryClientTypeMapping)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappings(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<QueryClientTypeMapping>>("GetQueryClientTypeMappings", new object[1] { owner });
		return (List<QueryClientTypeMapping>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappingsByThrottlingTier(QueryThrottlingTier tier, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<QueryClientTypeMapping>>("GetQueryClientTypeMappingsByThrottlingTier", new object[2] { tier, owner });
		return (List<QueryClientTypeMapping>)chameleonResponse.ReturnObject.GetParameter();
	}

	public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QueryAutoCompletionResults>("GetQueryCompletions", new object[4] { properties, numberOfCompletions, sources, cursorPosition });
		return (QueryAutoCompletionResults)chameleonResponse.ReturnObject.GetParameter();
	}

	public QueryHealthMonitoringSettings GetQueryHealthMonitoringSettings(string component)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QueryHealthMonitoringSettings>("GetQueryHealthMonitoringSettings", new object[1] { component });
		return (QueryHealthMonitoringSettings)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<string, QueryHealthMonitoringSettings> GetQueryHealthMonitoringSettingsForComponents(string[] components)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<string, QueryHealthMonitoringSettings>>("GetQueryHealthMonitoringSettingsForComponents", new object[1] { components });
		return (Dictionary<string, QueryHealthMonitoringSettings>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<int, double> GetQueryLevelMetricsForModel(SearchObjectOwner owner, Guid rankingModelId, int querySetId, DisplayMetrics MetricType)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<int, double>>("GetQueryLevelMetricsForModel", new object[4] { owner, rankingModelId, querySetId, MetricType });
		return (Dictionary<int, double>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification_Tenant(Guid routingTenantId, SearchObjectFilter filter)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<QueryParameterSpecification>>(routingTenantId, "GetQueryParameterSpecification", new object[1] { filter });
		return (List<QueryParameterSpecification>)chameleonResponse.ReturnObject.GetParameter();
	}

	public QueryRuleGroupCollection GetQueryRuleGroups(SearchObjectFilter queryRuleGroupFilter)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QueryRuleGroupCollection>("GetQueryRuleGroups", new object[1] { queryRuleGroupFilter });
		return (QueryRuleGroupCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public QueryRuleGroupCollection GetQueryRuleGroupsBatched(SearchObjectFilter queryRuleGroupFilter, int batchSize, int start, out int totalRuleGroups)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QueryRuleGroupCollection>("GetQueryRuleGroupsBatched", new object[4] { queryRuleGroupFilter, batchSize, start, null });
		totalRuleGroups = (int)chameleonResponse.Parameters[3];
		return (QueryRuleGroupCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public QueryRuleCollection GetQueryRules(SearchObjectFilter querRuleFilter)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QueryRuleCollection>("GetQueryRules", new object[1] { querRuleFilter });
		return (QueryRuleCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public QueryRuleCollection GetQueryRulesBatched_Tenant(Guid routingTenantId, SearchObjectFilter queryRuleFilter, int batchSize, int start, out int totalRules)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<QueryRuleCollection>(routingTenantId, "GetQueryRulesBatched", new object[4] { queryRuleFilter, batchSize, start, null });
		totalRules = (int)chameleonResponse.Parameters[3];
		return (QueryRuleCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> GetQuerySuggestionCandidates(SearchObjectOwner owner, Guid sourceId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<string>>("GetQuerySuggestionCandidates", new object[2] { owner, sourceId });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public StringCollection GetQuerySuggestions(QueryProperties properties, int iNumberOfSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<StringCollection>("GetQuerySuggestions", new object[5] { properties, iNumberOfSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters });
		return (StringCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QuerySuggestionResults>("GetQuerySuggestionsWithResults", new object[7] { properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms });
		return (QuerySuggestionResults)chameleonResponse.ReturnObject.GetParameter();
	}

	public string GetQueryTermsForUser(string userName, Guid tenantId, DateTime startTime)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<string>("GetQueryTermsForUser", new object[3] { userName, tenantId, startTime });
		return (string)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<RankingModel> GetRankingModels(SearchObjectOwner owner, RankingFilter rankingFilter)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<RankingModel>>("GetRankingModels", new object[2] { owner, rankingFilter });
		return (List<RankingModel>)chameleonResponse.ReturnObject.GetParameter();
	}

	public AnalyticsTenantSettingsDataBatch GetRawAnalyticsTenantSettingsBatch(int batchSize, Guid lastTenantId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<AnalyticsTenantSettingsDataBatch>("GetRawAnalyticsTenantSettingsBatch", new object[2] { batchSize, lastTenantId });
		return (AnalyticsTenantSettingsDataBatch)chameleonResponse.ReturnObject.GetParameter();
	}

	public AnalyticsTenantSettingsData GetRawAnayticsTenantSettings(Guid tenantId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<AnalyticsTenantSettingsData>("GetRawAnayticsTenantSettings", new object[1] { tenantId });
		return (AnalyticsTenantSettingsData)chameleonResponse.ReturnObject.GetParameter();
	}

	public ICollection<ResultItemType> GetResultItemTypes_Tenant(Guid routingTenantId, int? id, Guid? internalID, SearchObjectOwner owner, bool IncludeHigherLevel, bool WrapExceptionsForProxy = false)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<ICollection<ResultItemType>>(routingTenantId, "GetResultItemTypes", new object[5] { id, internalID, owner, IncludeHigherLevel, WrapExceptionsForProxy });
		return (ICollection<ResultItemType>)chameleonResponse.ReturnObject.GetParameter();
	}

	public SourceRecord GetResultSourceById_Tenant(Guid routingTenantId, Guid sourceId, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<SourceRecord>(routingTenantId, "GetResultSourceById", new object[2] { sourceId, owner });
		return (SourceRecord)chameleonResponse.ReturnObject.GetParameter();
	}

	public SourceRecord GetResultSourceByName(string name, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SourceRecord>("GetResultSourceByName", new object[2] { name, owner });
		return (SourceRecord)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<SourceRecord> GetResultSourceList(SearchObjectFilter filter, bool includeInactive)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<SourceRecord>>("GetResultSourceList", new object[2] { filter, includeInactive });
		return (List<SourceRecord>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<SourceRecord> GetResultSourceListWithDefault(SearchObjectFilter filter, bool includeInactive, out SourceRecord defaultSource)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<SourceRecord>>("GetResultSourceListWithDefault", new object[3] { filter, includeInactive, null });
		defaultSource = (SourceRecord)chameleonResponse.Parameters[2];
		return (List<SourceRecord>)chameleonResponse.ReturnObject.GetParameter();
	}

	public IDictionary<Guid, string> GetResultSourceNamesByIds(IEnumerable<Guid> sourceIds)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IDictionary<Guid, string>>("GetResultSourceNamesByIds", new object[1] { sourceIds });
		return (IDictionary<Guid, string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public AnalyticsItemData GetRollupAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, Guid scopeId)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<AnalyticsItemData>("GetRollupAnalyticsItemData", new object[4] { eventType, tenantId, siteId, scopeId });
		return (AnalyticsItemData)chameleonResponse.ReturnObject.GetParameter();
	}

	public RuleInfo GetRuleInfo(int ruleId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<RuleInfo>("GetRuleInfo", new object[1] { ruleId });
		return (RuleInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetRulesCount(int scopeId, out int statusCode)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetRulesCount", new object[2] { scopeId, null });
		statusCode = (int)chameleonResponse.Parameters[1];
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<RuleInfo> GetRulesInfo(int scopeId, out int statusCode)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<RuleInfo>>("GetRulesInfo", new object[2] { scopeId, null });
		statusCode = (int)chameleonResponse.Parameters[1];
		return (List<RuleInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetScopeIDFromName(string consumerName, string name)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetScopeIDFromName", new object[2] { consumerName, name });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public ScopeInfo GetScopeInfo(int scopeId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ScopeInfo>("GetScopeInfo", new object[1] { scopeId });
		return (ScopeInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetScopeRowCount(string scopeName, Guid consumerId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetScopeRowCount", new object[2] { scopeName, consumerId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public ScopeInformation[] GetScopes(QueryProperties properties)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ScopeInformation[]>("GetScopes", new object[1] { properties });
		return (ScopeInformation[])chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetScopesCount()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetScopesCount", new object[0]);
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<ScopeInfo> GetScopesForConsumer(string consumerName)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<ScopeInfo>>("GetScopesForConsumer", new object[1] { consumerName });
		return (List<ScopeInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<ScopeInfo> GetScopesInfo()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<ScopeInfo>>("GetScopesInfo", new object[0]);
		return (List<ScopeInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public ScopesManagerInfo GetScopesManagerInfo()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ScopesManagerInfo>("GetScopesManagerInfo", new object[0]);
		return (ScopesManagerInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public ArrayList GetScsEndPointInfo_Tenant(Guid routingTenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<ArrayList>(routingTenantId, "GetScsEndPointInfo", new object[0]);
		return (ArrayList)chameleonResponse.ReturnObject.GetParameter();
	}

	public AlertManagerInfo GetSearchAlertManagerInfo()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<AlertManagerInfo>("GetSearchAlertManagerInfo", new object[0]);
		return (AlertManagerInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public string GetSearchAlertNotificationFormat()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<string>("GetSearchAlertNotificationFormat", new object[0]);
		return (string)chameleonResponse.ReturnObject.GetParameter();
	}

	public string GetSearchApplicationDisplayName()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<string>("GetSearchApplicationDisplayName", new object[0]);
		return (string)chameleonResponse.ReturnObject.GetParameter();
	}

	public string GetSearchApplicationName()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<string>("GetSearchApplicationName", new object[0]);
		return (string)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<Microsoft.Office.Server.Search.Administration.Query.SearchProvider> GetSearchProviderList()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<Microsoft.Office.Server.Search.Administration.Query.SearchProvider>>("GetSearchProviderList", new object[0]);
		return (List<Microsoft.Office.Server.Search.Administration.Query.SearchProvider>)chameleonResponse.ReturnObject.GetParameter();
	}

	public IList<QueryReportData> GetSearchReport(int reportType, Guid tenantId, Guid siteId, DateTime reportDate, bool bDaily, uint maxRows)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IList<QueryReportData>>("GetSearchReport", new object[6] { reportType, tenantId, siteId, reportDate, bDaily, maxRows });
		return (IList<QueryReportData>)chameleonResponse.ReturnObject.GetParameter();
	}

	public SearchServiceApplicationInfo GetSearchServiceApplicationInfo()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SearchServiceApplicationInfo>("GetSearchServiceApplicationInfo", new object[0]);
		return (SearchServiceApplicationInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public SearchTaxonomySets GetSearchTaxonomySets_Tenant(Guid routingTenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<SearchTaxonomySets>(routingTenantId, "GetSearchTaxonomySets", new object[0]);
		return (SearchTaxonomySets)chameleonResponse.ReturnObject.GetParameter();
	}

	public string GetSearchTerms(KeywordQueryProperties properties)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<string>("GetSearchTerms", new object[1] { properties });
		return (string)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<int> GetSharePointContentSources_Tenant(Guid routingTenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<int>>(routingTenantId, "GetSharePointContentSources", new object[0]);
		return (List<int>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<string, Visualization> GetSharepointLocationVisualizations(int id)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<string, Visualization>>("GetSharepointLocationVisualizations", new object[1] { id });
		return (Dictionary<string, Visualization>)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetSiteCollectionUpgradeStatus_Tenant(Guid routingTenantId, Guid tenantId, Guid spSiteId, out SiteSettingsUpgradeStatus status)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<int>(routingTenantId, "GetSiteCollectionUpgradeStatus", new object[3] { tenantId, spSiteId, null });
		status = (SiteSettingsUpgradeStatus)chameleonResponse.Parameters[2];
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public Keyword GetSpecialTerm(string term, string consumerGroupId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Keyword>("GetSpecialTerm", new object[2] { term, consumerGroupId });
		return (Keyword)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetSpecialTermsCount(KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetSpecialTermsCount", new object[4] { view, filter, value, consumerGpId });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetSpecialTermsCountForBestBet(Microsoft.Office.Server.Search.Administration.BestBet parentBestBet)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetSpecialTermsCountForBestBet", new object[1] { parentBestBet });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<string, Keyword> GetSpecialTermsInfo_Tenant(Guid routingTenantId, KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<Dictionary<string, Keyword>>(routingTenantId, "GetSpecialTermsInfo", new object[4] { view, filter, value, consumerGpId });
		return (Dictionary<string, Keyword>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<string, Keyword> GetSpecialTermsInfoForBestBet(Microsoft.Office.Server.Search.Administration.BestBet parentBestBet)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<string, Keyword>>("GetSpecialTermsInfoForBestBet", new object[1] { parentBestBet });
		return (Dictionary<string, Keyword>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<int, double> GetStaticFeaturesForDoc(SearchObjectOwner owner, int DocId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<int, double>>("GetStaticFeaturesForDoc", new object[2] { owner, DocId });
		return (Dictionary<int, double>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Synonym GetSynonym(string term, Keyword parentSpecialTerm)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Synonym>("GetSynonym", new object[2] { term, parentSpecialTerm });
		return (Synonym)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetSynonymsCountForSpecialTerm(Keyword parentSpecialTerm)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetSynonymsCountForSpecialTerm", new object[1] { parentSpecialTerm });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<string, Synonym> GetSynonymsInfoSpecialTerm(Keyword parentSpecialTerm)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<string, Synonym>>("GetSynonymsInfoSpecialTerm", new object[1] { parentSpecialTerm });
		return (Dictionary<string, Synonym>)chameleonResponse.ReturnObject.GetParameter();
	}

	public AnalyticsItemData GetTenantAnalyticsItemData(int eventType, Guid tenantId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		ChameleonResponse chameleonResponse = ExecuteRemotely<AnalyticsItemData>("GetTenantAnalyticsItemData", new object[2] { eventType, tenantId });
		return (AnalyticsItemData)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<RefeedTenantInformation> GetTenantsWithHybridContent(Guid? siteSubscriptionId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<RefeedTenantInformation>>("GetTenantsWithHybridContent", new object[1] { siteSubscriptionId });
		return (List<RefeedTenantInformation>)chameleonResponse.ReturnObject.GetParameter();
	}

	public TenantClassificationConfiguration GetTenantClassificationConfiguration(Guid tenantId, Guid siteSubscriptionId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<TenantClassificationConfiguration>("GetTenantClassificationConfiguration", new object[2] { tenantId, siteSubscriptionId });
		return (TenantClassificationConfiguration)chameleonResponse.ReturnObject.GetParameter();
	}

	public string[] GetTopQueryStringsForUrl(string url, int topCount)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<string[]>("GetTopQueryStringsForUrl", new object[2] { url, topCount });
		return (string[])chameleonResponse.ReturnObject.GetParameter();
	}

	public TunableRankingModel GetTunableModelDetails(SearchObjectOwner owner, Guid rankingModelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<TunableRankingModel>("GetTunableModelDetails", new object[2] { owner, rankingModelId });
		return (TunableRankingModel)chameleonResponse.ReturnObject.GetParameter();
	}

	public JudgedDocument GetTuningDocument(SearchObjectOwner owner, int DocId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<JudgedDocument>("GetTuningDocument", new object[2] { owner, DocId });
		return (JudgedDocument)chameleonResponse.ReturnObject.GetParameter();
	}

	public TuningQuery GetTuningQuery(SearchObjectOwner owner, int QueryId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<TuningQuery>("GetTuningQuery", new object[2] { owner, QueryId });
		return (TuningQuery)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<ScopeInfo> GetUnusedScopesForConsumer(string consumerName)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<ScopeInfo>>("GetUnusedScopesForConsumer", new object[1] { consumerName });
		return (List<ScopeInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<QueryParameterSpecification> GetUpdatedQueryParameterSpecifications_Tenant(Guid routingTenantId, List<Guid> owners, DateTime fromTimestamp)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<QueryParameterSpecification>>(routingTenantId, "GetUpdatedQueryParameterSpecifications", new object[2] { owners, fromTimestamp });
		return (List<QueryParameterSpecification>)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetUrlRuleCount(string matchString)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetUrlRuleCount", new object[1] { matchString });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public UserPreferenceSerializeHelper GetUserPreferenceSerializeHelper(byte[] userID)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<UserPreferenceSerializeHelper>("GetUserPreferenceSerializeHelper", new object[1] { userID });
		return (UserPreferenceSerializeHelper)chameleonResponse.ReturnObject.GetParameter();
	}

	public UserPreferenceSerializeHelper GetUserPreferenceSerializeHelperForTenant(Guid tenantId, byte[] userID)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<UserPreferenceSerializeHelper>("GetUserPreferenceSerializeHelperForTenant", new object[2] { tenantId, userID });
		return (UserPreferenceSerializeHelper)chameleonResponse.ReturnObject.GetParameter();
	}

	public UserSegmentCollection GetUserSegments(SearchObjectFilter userSegmentFilter)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<UserSegmentCollection>("GetUserSegments", new object[1] { userSegmentFilter });
		return (UserSegmentCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<ViralNotificationRecipient> GetViralNotificationRecipients(Guid? tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<ViralNotificationRecipient>>("GetViralNotificationRecipients", new object[1] { tenantId });
		return (List<ViralNotificationRecipient>)chameleonResponse.ReturnObject.GetParameter();
	}

	public int GetVisibleScopesCount()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("GetVisibleScopesCount", new object[0]);
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public ScopeInfo GetVolatileScopeInfo(int scopeId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ScopeInfo>("GetVolatileScopeInfo", new object[1] { scopeId });
		return (ScopeInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public VolatileScopesManagerInfo GetVolatileScopesManagerInfo()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<VolatileScopesManagerInfo>("GetVolatileScopesManagerInfo", new object[0]);
		return (VolatileScopesManagerInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public HighlightedString HighlightStringValue(QueryProperties properties, string strValue, bool fLastTermByPrefix)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<HighlightedString>("HighlightStringValue", new object[3] { properties, strValue, fLastTermByPrefix });
		return (HighlightedString)chameleonResponse.ReturnObject.GetParameter();
	}

	public HighlightedString HighlightStringValueQuerySuggestions(QueryProperties properties, string strValue, bool fLastTermByPrefix)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<HighlightedString>("HighlightStringValueQuerySuggestions", new object[3] { properties, strValue, fLastTermByPrefix });
		return (HighlightedString)chameleonResponse.ReturnObject.GetParameter();
	}

	public int ImportPopularQueries(SearchObjectOwner webOwner, SourceRecord source, List<PopularQuery> queries, int ownerVolume)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("ImportPopularQueries", new object[4] { webOwner, source, queries, ownerVolume });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void ImportQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters)
	{
		ExecuteRemotely<object>("ImportQueryConfiguration", new object[3] { owningScope, package, queryTemplateParameters });
	}

	public void ImportQueryConfigurationFull(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters, bool isFullTenantImport)
	{
		ExecuteRemotely<object>("ImportQueryConfigurationFull", new object[4] { owningScope, package, queryTemplateParameters, isFullTenantImport });
	}

	public IEnumerable<string> ImportSchema(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IEnumerable<string>>("ImportSchema", new object[2] { owner, importSchema });
		return (IEnumerable<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public IEnumerable<string> ImportSchemaWithRestrictions(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IEnumerable<string>>("ImportSchemaWithRestrictions", new object[2] { owner, importSchema });
		return (IEnumerable<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public IEnumerable<string> ImportSchemaMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IEnumerable<string>>("ImportSchemaMigration", new object[3] { owner, importSchema, isTenantMove });
		return (IEnumerable<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public IEnumerable<string> ImportSchemaWithRestrictionsMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IEnumerable<string>>("ImportSchemaWithRestrictionsMigration", new object[3] { owner, importSchema, isTenantMove });
		return (IEnumerable<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public void ImportSearchSubscriptionSettings(SearchObjectOwner owningScope, SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings)
	{
		ExecuteRemotely<object>("ImportSearchSubscriptionSettings", new object[2] { owningScope, searchSubscriptionSettingsConfigurationSettings });
	}

	public DiscoveryActionStatus[] InvokeDiscoveryActions_Tenant(Guid routingTenantId, Guid discoveryConsoleId, Guid rawPartitionId, DiscoveryAction[] actions, bool userInitiated)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<DiscoveryActionStatus[]>(routingTenantId, "InvokeDiscoveryActions", new object[4] { discoveryConsoleId, rawPartitionId, actions, userInitiated });
		return (DiscoveryActionStatus[])chameleonResponse.ReturnObject.GetParameter();
	}

	public bool IsManuallyTunableModel(SearchObjectOwner owner, Guid rankingModelId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<bool>("IsManuallyTunableModel", new object[2] { owner, rankingModelId });
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public bool IsQuerySuggestionEnabled(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<bool>("IsQuerySuggestionEnabled", new object[1] { owner });
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public bool IsQueryThrottlingEnabled()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<bool>("IsQueryThrottlingEnabled", new object[0]);
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public int IsUrlMappingCached(Guid subscriptionId, SPUrlZone zone)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("IsUrlMappingCached", new object[2] { subscriptionId, zone });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int IsUrlMappingCachedWithHash(Guid subscriptionId, SPUrlZone zone, string siteCollectionHash)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("IsUrlMappingCachedWithHash", new object[3] { subscriptionId, zone, siteCollectionHash });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int LogEvaluation(SearchObjectOwner owner, Guid rankingModelId, int queryId, DisplayMetrics MetricType, double Value)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("LogEvaluation", new object[5] { owner, rankingModelId, queryId, MetricType, Value });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int LogEvaluationRun(SearchObjectOwner owner, Guid rankingModelId, int querySetId, DisplayMetrics MetricType, double Value)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("LogEvaluationRun", new object[5] { owner, rankingModelId, querySetId, MetricType, Value });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int LogFeatureVectorForQDoc(SearchObjectOwner owner, int QueryId, int DocId, string rankLogXML, List<StaticFeature> staticFeaturesBeingExtracted, List<DynamicFeature> dynamicFeaturesBeingExtracted)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("LogFeatureVectorForQDoc", new object[6] { owner, QueryId, DocId, rankLogXML, staticFeaturesBeingExtracted, dynamicFeaturesBeingExtracted });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void MakeDefaultRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		ExecuteRemotely<object>("MakeDefaultRankingModel", new object[2] { owner, model });
	}

	public void OnboardCloudHybridSearchTenant_Tenant(Guid routingTenantId, HybridOnboardingInformation onboardingInfo)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "OnboardCloudHybridSearchTenant", new object[1] { onboardingInfo });
	}

	public List<TuningQueryContext> PickContextValuesForQuery(SearchObjectOwner owner, string UserQuery)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<TuningQueryContext>>("PickContextValuesForQuery", new object[2] { owner, UserQuery });
		return (List<TuningQueryContext>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<int, string> PidToFriendlyNameMap(SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Dictionary<int, string>>("PidToFriendlyNameMap", new object[1] { owner });
		return (Dictionary<int, string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public void PreparePushTenant(PushTenantInformation tenantInfo)
	{
		ExecuteRemotely<object>("PreparePushTenant", new object[1] { tenantInfo });
	}

	public CrawledPropertyInfo PromoteImplicitCrawledProperty(CrawledPropertyInfo implicitCrawledProperty, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<CrawledPropertyInfo>("PromoteImplicitCrawledProperty", new object[2] { implicitCrawledProperty, owner });
		return (CrawledPropertyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public void PushSearchTaxonomyUpdate_Tenant(Guid routingTenantId, IEnumerable<SearchTaxonomyUpdate> updates)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "PushSearchTaxonomyUpdate", new object[1] { updates });
	}

	public void RemoveOldTaxonomyTerms_Tenant(Guid routingTenantId)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "RemoveOldTaxonomyTerms", new object[0]);
	}

	public void PutLocationVisualization(int id, Visualization visualization, bool shouldFirstDeleteAllVisualisations)
	{
		ExecuteRemotely<object>("PutLocationVisualization", new object[3] { id, visualization, shouldFirstDeleteAllVisualisations });
	}

	public List<CrawledPropertyInfo> QueryCrawledProperties(CategoryInfo category, string findValue, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeManagedMappedProperties, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<CrawledPropertyInfo>>("QueryCrawledProperties", new object[8] { category, findValue, count, lastPropset, lastPropertyName, forward, includeManagedMappedProperties, owner });
		return (List<CrawledPropertyInfo>)chameleonResponse.ReturnObject.GetParameter();
	}

	public ManagedPropertyInfoCollection QueryManagedProperties(string filterString, int count, string lastPropertyName, bool forward, int includeMappedCrawledPropertiesNum, bool useFilterOnAliases, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfoCollection>("QueryManagedProperties", new object[7] { filterString, count, lastPropertyName, forward, includeMappedCrawledPropertiesNum, useFilterOnAliases, owner });
		return (ManagedPropertyInfoCollection)chameleonResponse.ReturnObject.GetParameter();
	}

	public void RecordClick(QueryInfo Info)
	{
		ExecuteRemotely<object>("RecordClick", new object[1] { Info });
	}

	public bool RecordOMQueryDoneEvent_Tenant(Guid routingTenantId, OMQueryLatencyDataBuffer buffer)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<bool>(routingTenantId, "RecordOMQueryDoneEvent", new object[1] { buffer });
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public void RecordPageClick(QueryLogPageClick click, QueryLogImmediacyInfo immediacy)
	{
		ExecuteRemotely<object>("RecordPageClick", new object[2] { click, immediacy });
	}

	public bool RecordQueryErrorEvent(QueryErrorDataBuffer buffer)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<bool>("RecordQueryErrorEvent", new object[1] { buffer });
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public bool RecordUIQueryDoneEvent_Tenant(Guid routingTenantId, UIQueryLatencyDataBuffer buffer)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<bool>(routingTenantId, "RecordUIQueryDoneEvent", new object[1] { buffer });
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public bool RecordWebPartQueryDoneEvent(WebPartQueryLatencyDataBuffer buffer)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<bool>("RecordWebPartQueryDoneEvent", new object[1] { buffer });
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public HybridTenantInformation RefeedAllHybridContentForTenants(List<Guid> siteSubscriptionIds)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<HybridTenantInformation>("RefeedAllHybridContentForTenants", new object[1] { siteSubscriptionIds });
		return (HybridTenantInformation)chameleonResponse.ReturnObject.GetParameter();
	}

	public void RemoveBestBet(Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet)
	{
		ExecuteRemotely<object>("RemoveBestBet", new object[1] { bestBet });
	}

	public void RemoveBestBetLink(Keyword parentSpecialTerm, Microsoft.Office.Server.Search.Administration.BestBet bestBet)
	{
		ExecuteRemotely<object>("RemoveBestBetLink", new object[2] { parentSpecialTerm, bestBet });
	}

	public List<string> RemoveDocumentsFromSearchResults_Tenant(Guid routingTenantId, Guid tenantID, List<string> urlsToRemove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<List<string>>(routingTenantId, "RemoveDocumentsFromSearchResults", new object[2] { tenantID, urlsToRemove });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public void RemoveLanguageResourcePhrase(SearchObjectOwner owner, LanguageResourcePhrase languageResourcePhrase)
	{
		ExecuteRemotely<object>("RemoveLanguageResourcePhrase", new object[2] { owner, languageResourcePhrase });
	}

	public void RemoveQueryRule(QueryRule queryRule)
	{
		ExecuteRemotely<object>("RemoveQueryRule", new object[1] { queryRule });
	}

	public void RemoveQueryRuleGroup(QueryRuleGroup queryRuleGroup)
	{
		ExecuteRemotely<object>("RemoveQueryRuleGroup", new object[1] { queryRuleGroup });
	}

	public void RemoveRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		ExecuteRemotely<object>("RemoveRankingModel", new object[2] { owner, model });
	}

	public void RemoveSearchSubscriptionSettings_Tenant(Guid routingTenantId, Guid tenantId, bool forceRemove = false)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "RemoveSearchSubscriptionSettings", new object[2] { tenantId, forceRemove });
	}

	public void RemoveUserSegment(UserSegment userSegment)
	{
		ExecuteRemotely<object>("RemoveUserSegment", new object[1] { userSegment });
	}

	public void ReportDiscoveryActionStatus_Tenant(Guid routingTenantId, Guid rawPartitionId, DiscoveryActionStatus[] status)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "ReportDiscoveryActionStatus", new object[2] { rawPartitionId, status });
	}

	public List<TuningQuery> SampleQueriesForTuning(SearchObjectOwner owner, QuerySetConstructionMethods samplingMethod, int numQueries, Guid sourceId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<TuningQuery>>("SampleQueriesForTuning", new object[4] { owner, samplingMethod, numQueries, sourceId });
		return (List<TuningQuery>)chameleonResponse.ReturnObject.GetParameter();
	}

	public void SaveCustomSensitiveTypeDefinition_Tenant(Guid routingTenantId, Guid tenantId, string definition)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "SaveCustomSensitiveTypeDefinition", new object[2] { tenantId, definition });
	}

	public int SaveTuningModel(SearchObjectOwner owner, Guid rankingModelId, Guid draftModelId, string modelName, bool restrictToLinear)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("SaveTuningModel", new object[5] { owner, rankingModelId, draftModelId, modelName, restrictToLinear });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void SendAnalyticsSignals(IList<AnalyticsSignal> signals)
	{
		ExecuteRemotely<object>("SendAnalyticsSignals", new object[1] { signals });
	}

	public SignalStoreResult SendAnalyticsSignals(IList<AnalyticsSignal> signals, SignalStoreArguments arguments)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SignalStoreResult>("SendAnalyticsSignals", new object[2] { signals, arguments });
		return (SignalStoreResult)chameleonResponse.ReturnObject.GetParameter();
	}

	public void SendAnalyticsUsageEvents(IList<AnalyticsUsageEvent> entriesList)
	{
		ExecuteRemotely<object>("SendAnalyticsUsageEvents", new object[1] { entriesList });
	}

	public void SendAnalyticsUsageEventsToEventStore(IList<AnalyticsUsageEvent> entriesList)
	{
		ExecuteRemotely<object>("SendAnalyticsUsageEventsToEventStore", new object[1] { entriesList });
	}

	public void SetBestBetInfo(Microsoft.Office.Server.Search.Administration.BestBet bestBet, string consumerGpId)
	{
		ExecuteRemotely<object>("SetBestBetInfo", new object[2] { bestBet, consumerGpId });
	}

	public void SetDisplayGroupInfo(DisplayGroupInfo displayGroupInfo)
	{
		ExecuteRemotely<object>("SetDisplayGroupInfo", new object[1] { displayGroupInfo });
	}

	public void SetDisplayGroupListInfo(int displayGroupId, List<int> scopeIds)
	{
		ExecuteRemotely<object>("SetDisplayGroupListInfo", new object[2] { displayGroupId, scopeIds });
	}

	public void SetManagedPropertyAliases(ManagedPropertyInfo managedProperty, string[] aliases, SearchObjectOwner owner)
	{
		ExecuteRemotely<object>("SetManagedPropertyAliases", new object[3] { managedProperty, aliases, owner });
	}

	public ManagedPropertyInfo SetManagedPropertyMappings(ManagedPropertyInfo managedProperty, IEnumerable<MappingInfo> mappingCollection, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfo>("SetManagedPropertyMappings", new object[3] { managedProperty, mappingCollection, owner });
		return (ManagedPropertyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public void SetQuerySuggestionEnabled(SearchObjectOwner owner, bool fEnabled)
	{
		ExecuteRemotely<object>("SetQuerySuggestionEnabled", new object[2] { owner, fEnabled });
	}

	public void SetRuleInfo(RuleInfo ruleInfo)
	{
		ExecuteRemotely<object>("SetRuleInfo", new object[1] { ruleInfo });
	}

	public void SetScopeInfo(ScopeInfo scopeInfo)
	{
		ExecuteRemotely<object>("SetScopeInfo", new object[1] { scopeInfo });
	}

	public void SetScopesManagerInfo(ScopesManagerInfo scopesManagerInfo)
	{
		ExecuteRemotely<object>("SetScopesManagerInfo", new object[1] { scopesManagerInfo });
	}

	public int SetSiteCollectionUpgradeStatus(Guid tenantId, Guid spSiteId, SiteSettingsUpgradeStatus status, int statusChangeSequence, out SiteSettingsUpgradeStatus originalStatus, out int newStatusChangeSequence)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("SetSiteCollectionUpgradeStatus", new object[6] { tenantId, spSiteId, status, statusChangeSequence, null, null });
		originalStatus = (SiteSettingsUpgradeStatus)chameleonResponse.Parameters[4];
		newStatusChangeSequence = (int)chameleonResponse.Parameters[5];
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void SetSpecialTermInfo(Keyword term, string consumerGpId)
	{
		ExecuteRemotely<object>("SetSpecialTermInfo", new object[2] { term, consumerGpId });
	}

	public int SetTunableModelDetails(SearchObjectOwner owner, TunableRankingModel trm)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("SetTunableModelDetails", new object[2] { owner, trm });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public Features SetupRequiredTuningFeatures(SearchObjectOwner owner, List<StaticFeature> staticFeatures, List<DynamicFeature> dynamicFeatures)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Features>("SetupRequiredTuningFeatures", new object[3] { owner, staticFeatures, dynamicFeatures });
		return (Features)chameleonResponse.ReturnObject.GetParameter();
	}

	public Fields SetupRequiredTuningFields(SearchObjectOwner owner, List<DynamicFeature> dynamicFeatures)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<Fields>("SetupRequiredTuningFields", new object[2] { owner, dynamicFeatures });
		return (Fields)chameleonResponse.ReturnObject.GetParameter();
	}

	public int SetUserPreferenceSerializeHelper(byte[] userID, UserPreferenceSerializeHelper preference)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("SetUserPreferenceSerializeHelper", new object[2] { userID, preference });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public int SetUserPreferenceSerializeHelperSuggestionSettings(Guid tenantId, byte[] userID, string strUserName, bool fEnableQuerySuggestions, bool fEnablePersonalSuggestions, UserPreferenceSerializeHelper preference)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<int>("SetUserPreferenceSerializeHelperSuggestionSettings", new object[6] { tenantId, userID, strUserName, fEnableQuerySuggestions, fEnablePersonalSuggestions, preference });
		return (int)chameleonResponse.ReturnObject.GetParameter();
	}

	public void StartScopesCompilation()
	{
		ExecuteRemotely<object>("StartScopesCompilation", new object[0]);
	}

	public void SubmitDocumentPreviewMetadata(Guid tenantId, Guid documentId, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
	{
		ExecuteRemotely<object>("SubmitDocumentPreviewMetadata", new object[4] { tenantId, documentId, searchDocumentId, previewMetadataInfo });
	}

	public void SubmitDocumentPreviewMetadataEx(Guid tenantId, Guid documentId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
	{
		ExecuteRemotely<object>("SubmitDocumentPreviewMetadataEx", new object[8] { tenantId, documentId, webId, siteId, listId, crawlUrl, searchDocumentId, previewMetadataInfo });
	}

	public List<DynamicFeature> TunableDynamicFeaturesInDB(SearchObjectOwner owner, bool includeExotic)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<DynamicFeature>>("TunableDynamicFeaturesInDB", new object[2] { owner, includeExotic });
		return (List<DynamicFeature>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<DynamicFeature> TunableDynamicFeaturesInModel(SearchObjectOwner owner, Guid rankingModelId, bool restrictToLinear)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<DynamicFeature>>("TunableDynamicFeaturesInModel", new object[3] { owner, rankingModelId, restrictToLinear });
		return (List<DynamicFeature>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<StaticFeature> TunableStaticFeaturesInDB(SearchObjectOwner owner, bool includeExotic)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<StaticFeature>>("TunableStaticFeaturesInDB", new object[2] { owner, includeExotic });
		return (List<StaticFeature>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<StaticFeature> TunableStaticFeaturesInModel(SearchObjectOwner owner, Guid rankingModelId, bool restrictToLinear)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<StaticFeature>>("TunableStaticFeaturesInModel", new object[3] { owner, rankingModelId, restrictToLinear });
		return (List<StaticFeature>)chameleonResponse.ReturnObject.GetParameter();
	}

	public void UpdateAuthorityPageUrl(SearchObjectOwner owner, string oldUrl, string newUrl)
	{
		ExecuteRemotely<object>("UpdateAuthorityPageUrl", new object[3] { owner, oldUrl, newUrl });
	}

	public void UpdateBestBetsOrder(Keyword parentSpecialTerm, ArrayList bestBetIds)
	{
		ExecuteRemotely<object>("UpdateBestBetsOrder", new object[2] { parentSpecialTerm, bestBetIds });
	}

	public CategoryInfo UpdateCategory(string categoryName, CategoryInfo category, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<CategoryInfo>("UpdateCategory", new object[3] { categoryName, category, owner });
		return (CategoryInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public CrawledPropertyInfo UpdateCrawledProperty(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<CrawledPropertyInfo>("UpdateCrawledProperty", new object[2] { crawledProperty, owner });
		return (CrawledPropertyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public void UpdateCrawlLogPrincipal_Tenant(Guid routingTenantId, Guid tenantId, List<string> newUsers, List<string> deletedUsers)
	{
		ExecuteRemotelyForSpecifiedTenant<object>(routingTenantId, "UpdateCrawlLogPrincipal", new object[3] { tenantId, newUsers, deletedUsers });
	}

	public SourceRecord UpdateDefaultResultSource(Guid sourceId, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SourceRecord>("UpdateDefaultResultSource", new object[2] { sourceId, owner });
		return (SourceRecord)chameleonResponse.ReturnObject.GetParameter();
	}

	public void UpdateEmailDigestSentTime(List<string> updatedPeople, Guid? tenantId)
	{
		ExecuteRemotely<object>("UpdateEmailDigestSentTime", new object[2] { updatedPeople, tenantId });
	}

	public void UpdateLocationConfiguration(LocationConfiguration configuration)
	{
		ExecuteRemotely<object>("UpdateLocationConfiguration", new object[1] { configuration });
	}

	public ManagedPropertyInfo UpdateManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<ManagedPropertyInfo>("UpdateManagedProperty", new object[2] { managedProperty, owner });
		return (ManagedPropertyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public void UpdateQueryRuleActiveStatus(QueryRule queryRule)
	{
		ExecuteRemotely<object>("UpdateQueryRuleActiveStatus", new object[1] { queryRule });
	}

	public void UpdateRankingModel(SearchObjectOwner owner, RankingModel model)
	{
		ExecuteRemotely<object>("UpdateRankingModel", new object[2] { owner, model });
	}

	public ResultItemType UpdateResultItemType_Tenant(Guid routingTenantId, ResultItemType type, bool WrapExceptionsForProxy = false)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyForSpecifiedTenant<ResultItemType>(routingTenantId, "UpdateResultItemType", new object[2] { type, WrapExceptionsForProxy });
		return (ResultItemType)chameleonResponse.ReturnObject.GetParameter();
	}

	public SourceRecord UpdateResultSource(SourceRecord source)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SourceRecord>("UpdateResultSource", new object[1] { source });
		return (SourceRecord)chameleonResponse.ReturnObject.GetParameter();
	}

	public DateTime? UpdateResultSourceActiveValue(Guid sourceId, SearchObjectOwner owner, bool active)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<DateTime?>("UpdateResultSourceActiveValue", new object[3] { sourceId, owner, active });
		return (DateTime?)chameleonResponse.ReturnObject.GetParameter();
	}

	public void UpdateTenantClassification(TenantClassificationConfiguration classificationConfig)
	{
		ExecuteRemotely<object>("UpdateTenantClassification", new object[1] { classificationConfig });
	}

	public void UpdateViralNotificationSentTime(List<string> updatedPeople, Guid? tenantId)
	{
		ExecuteRemotely<object>("UpdateViralNotificationSentTime", new object[2] { updatedPeople, tenantId });
	}

	public void UpsertRawAnalyticsTenantSettings(AnalyticsTenantSettingsData ts)
	{
		ExecuteRemotely<object>("UpsertRawAnalyticsTenantSettings", new object[1] { ts });
	}

	public DiscoverySource[] ValidateSources(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, string filter, Dictionary<string, string> federationSettings)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<DiscoverySource[]>("ValidateSources", new object[5] { discoveryConsoleId, rawPartitionId, sourceType, filter, federationSettings });
		return (DiscoverySource[])chameleonResponse.ReturnObject.GetParameter();
	}

	public IEnumerable<byte[]> ValidContentEncryptionCertificates(Guid tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<IEnumerable<byte[]>>("ValidContentEncryptionCertificates", new object[1] { tenantId });
		return (IEnumerable<byte[]>)chameleonResponse.ReturnObject.GetParameter();
	}

	public bool VerifyTuningSession(SearchObjectOwner searchObjectOwner, Guid draftModelId, int sessionId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<bool>("VerifyTuningSession", new object[3] { searchObjectOwner, draftModelId, sessionId });
		return (bool)chameleonResponse.ReturnObject.GetParameter();
	}

	public void SetSearchTenantActive(Guid tenantId)
	{
		ExecuteRemotely<object>("SetSearchTenantActive", new object[1] { tenantId });
	}

	public void SetSearchTenantInactive(Guid tenantId)
	{
		ExecuteRemotely<object>("SetSearchTenantInactive", new object[1] { tenantId });
	}

	public void SetSearchTenantReadonly(Guid tenantId)
	{
		ExecuteRemotely<object>("SetSearchTenantReadonly", new object[1] { tenantId });
	}

	public void SetSearchTenantReadWrite(Guid tenantId)
	{
		ExecuteRemotely<object>("SetSearchTenantReadWrite", new object[1] { tenantId });
	}

	public void RemoveSearchTenantSettingsProperties(Guid tenantId, IEnumerable<string> properties)
	{
		ExecuteRemotely<object>("RemoveSearchTenantSettingsProperties", new object[2] { tenantId, properties });
	}

	public void ImportSearchTenantSettings(SearchTenantSettings settings)
	{
		ExecuteRemotely<object>("ImportSearchTenantSettings", new object[1] { settings });
	}

	public void UpsertSearchTenantSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		ExecuteRemotely<object>("UpsertSearchTenantSettings", new object[2] { tenantId, settings });
	}

	public void InitializeTenant(Guid tenantId, Guid realmId)
	{
		ExecuteRemotely<object>("InitializeTenant", new object[2] { tenantId, realmId });
	}

	public SearchTenantSettings ExportSearchTenantSettings(Guid tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<SearchTenantSettings>("ExportSearchTenantSettings", new object[1] { tenantId });
		return (SearchTenantSettings)chameleonResponse.ReturnObject.GetParameter();
	}

	public void SetTenantRoutingSettings(Guid tenantId, TenantRoutingSettings tenantRoutingSettings, bool realmIdInsteadOfTenantId = false)
	{
		ExecuteRemotely<object>("SetTenantRoutingSettings", new object[3] { tenantId, tenantRoutingSettings, realmIdInsteadOfTenantId });
	}

	public TenantRoutingSettings GetTenantRoutingSettings(Guid tenantId, bool realmIdInsteadOfTenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<TenantRoutingSettings>("GetTenantRoutingSettings", new object[2] { tenantId, realmIdInsteadOfTenantId });
		return (TenantRoutingSettings)chameleonResponse.ReturnObject.GetParameter();
	}

	public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotely<QuerySuggestionResults>("GetZeroTermsQuerySuggestionsWithResults", new object[4] { properties, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters });
		return (QuerySuggestionResults)chameleonResponse.ReturnObject.GetParameter();
	}

	public void CatchAndLogExceptions(Guid tenantId, Action call)
	{
		try
		{
			call();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36979473u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Chameleon: Unexpected excpetion when performing call for tenant [{0}]: [{1}]", tenantId, ex.Message);
			ULS.SendTraceTag(36979474u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, ex.StackTrace);
			ULS.SendTraceTag(36979475u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Continuing execution as this call was one of several in this method invocation");
		}
	}

	public bool RecordQueryDoneEvent<T, U, V>(T buffer, Func<U, string> tenantAccessor, Func<Guid, T, bool> returnFunc) where T : QueryDataBufferBase<U, V>, new() where U : DataBuffer, new() where V : DataBuffer, new()
	{
		List<string> list = buffer.AggregatedQueryTimings.Values.Select((U timing) => tenantAccessor(timing)).Distinct().ToList();
		ULS.SendTraceTag(36979476u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Starting RecordQueryDone for [{0}] tenants", list.Count);
		foreach (string tenantId in list)
		{
			if (!Guid.TryParse(tenantId, out var tenantGuid))
			{
				continue;
			}
			T tenantBuffer = new T();
			IEnumerable<KeyValuePair<string, U>> enumerable = buffer.AggregatedQueryTimings.Where((KeyValuePair<string, U> at) => tenantAccessor(at.Value) == tenantId);
			foreach (KeyValuePair<string, U> item in enumerable)
			{
				tenantBuffer.AggregatedQueryTimings.Add(item.Key, item.Value);
			}
			CatchAndLogExceptions(tenantGuid, delegate
			{
				returnFunc(tenantGuid, tenantBuffer);
			});
		}
		ULS.SendTraceTag(36979477u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: RecordQueryDone done");
		return false;
	}

	public bool RecordUIQueryDoneEvent(UIQueryLatencyDataBuffer buffer)
	{
		return RecordQueryDoneEvent<UIQueryLatencyDataBuffer, AggregatedUIQueryLatencyDataBuffer, VerboseUIQueryLatencyDataBuffer>(buffer, (AggregatedUIQueryLatencyDataBuffer timing) => timing.TenantId, RecordUIQueryDoneEvent_Tenant);
	}

	public bool RecordOMQueryDoneEvent(OMQueryLatencyDataBuffer buffer)
	{
		return RecordQueryDoneEvent<OMQueryLatencyDataBuffer, AggregatedOMQueryLatencyDataBuffer, VerboseOMQueryLatencyDataBuffer>(buffer, (AggregatedOMQueryLatencyDataBuffer timing) => timing.TenantId, RecordOMQueryDoneEvent_Tenant);
	}

	public List<QueryParameterSpecification> GetUpdatedQueryParameterSpecifications(List<Guid> owners, DateTime fromTimestamp)
	{
		List<QueryParameterSpecification> result = new List<QueryParameterSpecification>();
		foreach (Guid owner in owners)
		{
			Guid tenantId = owner;
			Action call = delegate
			{
				List<QueryParameterSpecification> updatedQueryParameterSpecifications_Tenant = GetUpdatedQueryParameterSpecifications_Tenant(owner, new List<Guid> { owner }, fromTimestamp);
				result.AddRange(updatedQueryParameterSpecifications_Tenant);
			};
			CatchAndLogExceptions(tenantId, call);
		}
		return result;
	}

	public void PushSearchTaxonomyUpdate(IEnumerable<SearchTaxonomyUpdate> updates)
	{
		IEnumerable<IGrouping<Guid, SearchTaxonomyUpdate>> enumerable = from update in updates
			group update by update.PartitionId;
		ULS.SendTraceTag(36979478u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Starting PushSearchTaxonomyUpdates");
		foreach (IGrouping<Guid, SearchTaxonomyUpdate> group in enumerable)
		{
			Guid tenantId = group.Key;
			CatchAndLogExceptions(tenantId, delegate
			{
				PushSearchTaxonomyUpdate_Tenant(tenantId, group);
			});
		}
		ULS.SendTraceTag(36979479u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: PushSearchTaxonomyUpdates finished");
	}

	public void CommitQueryRule(ref QueryRule queryRule)
	{
		Guid sPSiteSubscriptionId = queryRule.Consumer.SPSiteSubscriptionId;
		CommitQueryRule_Tenant(sPSiteSubscriptionId, ref queryRule);
	}

	public void DeleteCustomSensitiveTypeDefinition(Guid tenantId)
	{
		DeleteCustomSensitiveTypeDefinition_Tenant(tenantId, tenantId);
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
	{
		Guid sPSiteSubscriptionId = filter.Owner.SPSiteSubscriptionId;
		return GetQueryParameterSpecification_Tenant(sPSiteSubscriptionId, filter);
	}

	public QueryRuleCollection GetQueryRulesBatched(SearchObjectFilter queryRuleFilter, int batchSize, int start, out int totalRules)
	{
		Guid sPSiteSubscriptionId = queryRuleFilter.Owner.SPSiteSubscriptionId;
		return GetQueryRulesBatched_Tenant(sPSiteSubscriptionId, queryRuleFilter, batchSize, start, out totalRules);
	}

	public ICollection<ResultItemType> GetResultItemTypes(int? id, Guid? internalID, SearchObjectOwner owner, bool IncludeHigherLevel, bool WrapExceptionsForProxy = false)
	{
		Guid sPSiteSubscriptionId = owner.SPSiteSubscriptionId;
		return GetResultItemTypes_Tenant(sPSiteSubscriptionId, id, internalID, owner, IncludeHigherLevel, WrapExceptionsForProxy);
	}

	public SourceRecord GetResultSourceById(Guid sourceId, SearchObjectOwner owner)
	{
		Guid sPSiteSubscriptionId = owner.SPSiteSubscriptionId;
		return GetResultSourceById_Tenant(sPSiteSubscriptionId, sourceId, owner);
	}

	public ResultItemType UpdateResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false)
	{
		Guid sPSiteSubscriptionId = type.Owner.SPSiteSubscriptionId;
		return UpdateResultItemType_Tenant(sPSiteSubscriptionId, type, WrapExceptionsForProxy);
	}

	public int GetSiteCollectionUpgradeStatus(Guid tenantId, Guid spSiteId, out SiteSettingsUpgradeStatus status)
	{
		return GetSiteCollectionUpgradeStatus_Tenant(tenantId, tenantId, spSiteId, out status);
	}

	public void OnboardCloudHybridSearchTenant(HybridOnboardingInformation onboardingInfo)
	{
		Guid spSiteSubscription = onboardingInfo.SpSiteSubscription;
		OnboardCloudHybridSearchTenant_Tenant(spSiteSubscription, onboardingInfo);
	}

	public void SaveCustomSensitiveTypeDefinition(Guid tenantId, string definition)
	{
		SaveCustomSensitiveTypeDefinition_Tenant(tenantId, tenantId, definition);
	}

	public void AddSearchSubscriptionSettings(Guid tenantId, IDictionary<string, object> settings)
	{
		AddSearchSubscriptionSettings_Tenant(tenantId, tenantId, settings);
	}

	public void RemoveSearchSubscriptionSettings(Guid tenantId, bool forceRemove = false)
	{
		RemoveSearchSubscriptionSettings_Tenant(tenantId, tenantId, forceRemove);
	}

	protected virtual Guid ConvertSiteIdToSubscriptionId(Guid siteId)
	{
		return Guid.Empty;
	}

	public DiscoverySource[] GetHoldStatus(Guid discoveryConsoleId, Guid rawPartitionId, string sourceType, Guid holdId, Dictionary<string, string> properties)
	{
		Guid routingTenantId = ConvertSiteIdToSubscriptionId(discoveryConsoleId);
		return GetHoldStatus_Tenant(routingTenantId, discoveryConsoleId, rawPartitionId, sourceType, holdId, properties);
	}

	public Dictionary<string, Keyword> GetSpecialTermsInfo(KeywordView view, KeywordFilter filter, string value, string consumerGpId)
	{
		if (!Guid.TryParse(consumerGpId, out var result))
		{
			string text = string.Format("ChameleonFacade[{0}]: Invalid siteId [{1}]", "GetSpecialTermsInfo", consumerGpId);
			ULS.SendTraceTag(36979481u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text);
			throw new ArgumentException(text);
		}
		Guid routingTenantId = ConvertSiteIdToSubscriptionId(result);
		return GetSpecialTermsInfo_Tenant(routingTenantId, view, filter, value, consumerGpId);
	}

	public List<int> GetSharePointContentSources()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<List<int>>("GetSharePointContentSources", new object[0]);
		return (List<int>)chameleonResponse.ReturnObject.GetParameter();
	}

	public DataTable GetCrawledUrls(Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<DataTable>("GetCrawledUrls", new object[10] { tenantId, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime });
		return (DataTable)chameleonResponse.ReturnObject.GetParameter();
	}

	public DataTable GetCrawledUrlsEx(Guid? tenantId, bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime, bool appOnlyRequest)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<DataTable>("GetCrawledUrlsEx", new object[14]
		{
			tenantId, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime,
			logLevel, isDeleted, orderByLastRepositoryModifiedTime, appOnlyRequest
		});
		return (DataTable)chameleonResponse.ReturnObject.GetParameter();
	}

	public ArrayList GetScsEndPointInfo()
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<ArrayList>("GetScsEndPointInfo", new object[0]);
		return (ArrayList)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> RemoveDocumentsFromSearchResults(Guid tenantID, List<string> urlsToRemove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<List<string>>("RemoveDocumentsFromSearchResults", new object[2] { tenantID, urlsToRemove });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> CheckURLsToRemove(Guid tenantID, List<string> urlsToRemove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<List<string>>("CheckURLsToRemove", new object[2] { tenantID, urlsToRemove });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public Dictionary<int, string> GetDocIDsToRemove(Guid tenantID, List<string> urlsToRemove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<Dictionary<int, string>>("GetDocIDsToRemove", new object[2] { tenantID, urlsToRemove });
		return (Dictionary<int, string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<int> CheckIfItemsRemoved(Guid tenantID, List<int> itemsToRemove)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<List<int>>("CheckIfItemsRemoved", new object[2] { tenantID, itemsToRemove });
		return (List<int>)chameleonResponse.ReturnObject.GetParameter();
	}

	public void UpdateCrawlLogPrincipal(Guid tenantId, List<string> newUsers, List<string> deletedUsers)
	{
		ExecuteRemotelyOnDefaultSearchFarm<object>("UpdateCrawlLogPrincipal", new object[3] { tenantId, newUsers, deletedUsers });
	}

	public List<string> GetCrawlLogPrincipal(Guid tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<List<string>>("GetCrawlLogPrincipal", new object[1] { tenantId });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public List<string> GetCrawlLogPrincipalEx(Guid tenantId)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<List<string>>("GetCrawlLogPrincipalEx", new object[1] { tenantId });
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public DataTable GetListCrawlInfo(Guid tenantId, string listUrl)
	{
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<DataTable>("GetListCrawlInfo", new object[2] { tenantId, listUrl });
		return (DataTable)chameleonResponse.ReturnObject.GetParameter();
	}

	private Exception Deprecated(string name)
	{
		string text = $"ChameleonFacade[{name}]: Method will be deprecated. Routing to default search farm by now";
		ULS.SendTraceTag(36979482u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
		return new NotSupportedException(text);
	}

	public SearchTaxonomySets GetSearchTaxonomySets()
	{
		Deprecated("GetSearchTaxonomySets");
		ChameleonResponse chameleonResponse = ExecuteRemotelyOnDefaultSearchFarm<SearchTaxonomySets>("GetSearchTaxonomySets", new object[0]);
		return (SearchTaxonomySets)chameleonResponse.ReturnObject.GetParameter();
	}

	public void RemoveOldTaxonomyTerms()
	{
		Deprecated("RemoveOldTaxonomyTerms");
		ExecuteRemotely<object>("RemoveOldTaxonomyTerms", new object[0]);
	}

	public long GetLastLocationConfigurationUpdate(long oldUpdateStamp)
	{
		Deprecated("GetLastLocationConfigurationUpdate");
		ChameleonResponse chameleonResponse = ExecuteRemotely<long>("GetLastLocationConfigurationUpdate", new object[1] { oldUpdateStamp });
		return (long)chameleonResponse.ReturnObject.GetParameter();
	}

	public LocationConfiguration[] GetLocationConfigurations(out long lastUpdate, out bool useCrawlProxy)
	{
		Deprecated("GetLocationConfigurations");
		object[] parameters = new object[2];
		ChameleonResponse chameleonResponse = ExecuteRemotely<LocationConfiguration[]>("GetLocationConfigurations", parameters);
		lastUpdate = (long)chameleonResponse.Parameters[0];
		useCrawlProxy = (bool)chameleonResponse.Parameters[1];
		return (LocationConfiguration[])chameleonResponse.ReturnObject.GetParameter();
	}

	public SearchProxyInfo GetProxyInfo()
	{
		Deprecated("GetProxyInfo");
		ChameleonResponse chameleonResponse = ExecuteRemotely<SearchProxyInfo>("GetProxyInfo", new object[0]);
		return (SearchProxyInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public DiscoveryActionStatus[] InvokeDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, DiscoveryAction[] actions, bool userInitiated)
	{
		Deprecated("InvokeDiscoveryActions");
		ChameleonResponse chameleonResponse = ExecuteRemotely<DiscoveryActionStatus[]>("InvokeDiscoveryActions", new object[4] { discoveryConsoleId, rawPartitionId, actions, userInitiated });
		return (DiscoveryActionStatus[])chameleonResponse.ReturnObject.GetParameter();
	}

	public void ReportDiscoveryActionStatus(Guid rawPartitionId, DiscoveryActionStatus[] status)
	{
		Deprecated("ReportDiscoveryActionStatus");
		ExecuteRemotely<object>("ReportDiscoveryActionStatus", new object[2] { rawPartitionId, status });
	}

	public void ClearDiscoveryActions(Guid discoveryConsoleId, Guid rawPartitionId, Guid[] actionIds)
	{
		Deprecated("ClearDiscoveryActions");
		ExecuteRemotely<object>("ClearDiscoveryActions", new object[3] { discoveryConsoleId, rawPartitionId, actionIds });
	}

	public void ClearOldDiscoveryActions()
	{
		Deprecated("ClearOldDiscoveryActions");
		ExecuteRemotely<object>("ClearOldDiscoveryActions", new object[0]);
	}

	public List<string> GetChangedConsumers(ref long lastChangeTimeStamp)
	{
		Deprecated("GetChangedConsumers");
		ChameleonResponse chameleonResponse = ExecuteRemotely<List<string>>("GetChangedConsumers", new object[1] { lastChangeTimeStamp });
		lastChangeTimeStamp = (long)chameleonResponse.Parameters[0];
		return (List<string>)chameleonResponse.ReturnObject.GetParameter();
	}

	public ConsumerInfo GetConsumerInformation(string consumerName)
	{
		Deprecated("GetConsumerInformation");
		ChameleonResponse chameleonResponse = ExecuteRemotely<ConsumerInfo>("GetConsumerInformation", new object[1] { consumerName });
		return (ConsumerInfo)chameleonResponse.ReturnObject.GetParameter();
	}

	public ChameleonFacade(Uri uri)
		: this(uri, new TenantStoreSettings(), new DatacenterInfoProvider(Constants.RedirectionInfo.RequestType.Admin), new ChameleonWebRequestProcessor())
	{
	}

	public ChameleonFacade(Uri uri, ITenantSettings tenantSettings, IDatacenterInfoProvider datacenterInfoProvider, IWebRequestProcessor webrequestCreator)
	{
		this.uri = uri;
		timeout = -1;
		clientRedirectionHandler = new ClientRedirectionHandler(uri.AbsoluteUri, tenantSettings, datacenterInfoProvider, webrequestCreator);
	}

	private ChameleonRequest CreateRequest(string method, object[] parameters)
	{
		HashSet<string> claims = new HashSet<string>();
		if (!SPKillSwitch.IsActivated(Constants.ChameleonClaimsPrincipalKillSwitch, "2018-02-14", "ChameleonClaimsPrincipalKillSwitch"))
		{
			claims = ChameleonTools.ExtractClaimsFromCurrentPrincipal();
		}
		ULS.SendTraceTag(36275015u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Executing refactored code");
		ChameleonRequest chameleonRequest = new ChameleonRequest();
		chameleonRequest.Method = method;
		chameleonRequest.Claims = claims;
		chameleonRequest.Parameters = ((parameters.Length > 0) ? parameters : new object[0]);
		return chameleonRequest;
	}

	private ChameleonResponse ExecuteRemotelyForSpecifiedTenant<T>(Guid tenantTarget, string method, params object[] parameters)
	{
		if (tenantTarget == Guid.Empty)
		{
			string text = $"ExecuteRemotely : [{method}] called with empty specified tenant";
			ULS.SendTraceTag(36979466u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, text);
			throw new ArgumentException(text, "tenantTarget");
		}
		bool overrideContext = true;
		if (SPServiceContext.Current != (SPServiceContext)null)
		{
			ULS.SendTraceTag(36979467u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteRemotely : [{0}] called with specified tenant and context. Will ignore specified tenant", method);
			overrideContext = false;
		}
		ULS.SendTraceTag(36979468u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteRemotely : [{0}] called with specified tenant [{1}]", method, tenantTarget);
		ChameleonRequest request = CreateRequest(method, parameters);
		return ExecuteRemotely(request, overrideContext, tenantTarget);
	}

	private ChameleonResponse ExecuteRemotelyOnDefaultSearchFarm<T>(string method, params object[] parameters)
	{
		ULS.SendTraceTag(36979469u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteRemotely : [{0}] called on default search farm", method);
		ChameleonRequest request = CreateRequest(method, parameters);
		return ExecuteRemotely(request, overrideContext: true, Guid.Empty);
	}

	private ChameleonResponse ExecuteRemotely<T>(string method, params object[] parameters)
	{
		ChameleonRequest request = CreateRequest(method, parameters);
		return ExecuteRemotely(request, overrideContext: false, Guid.Empty);
	}

	protected virtual ChameleonResponse ExecuteRemotely(ChameleonRequest request, bool overrideContext, Guid tenantOverride)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		if (SPKillSwitch.IsActivated(Constants.KillSwitches.ChameleonFacadeTenantRoutingOverride, "4/3/2018", "ChameleonFacadeTenantRoutingOverride"))
		{
			overrideContext = false;
			ULS.SendTraceTag(36991648u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Killswitch activated, not overriding context");
		}
		SPServiceContext val = SPServiceContext.Current;
		if (val == (SPServiceContext)null)
		{
			SPSiteSubscriptionIdentifier val2 = SPSiteSubscriptionIdentifier.Default;
			val = SPServiceContext.GetContext(GetDefaultServiceApplicationProxyGroup(), val2);
			ULS.SendTraceTag(36979471u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "No current context in SPServiceContext");
		}
		if (overrideContext)
		{
			ULS.SendTraceTag(36991649u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Overriding context with tenant [{0}]", tenantOverride);
			val = SPServiceContext.GetContext(GetDefaultServiceApplicationProxyGroup(), new SPSiteSubscriptionIdentifier(tenantOverride));
		}
		SPServiceContextScope val3 = new SPServiceContextScope(val);
		try
		{
			return clientRedirectionHandler.ExecuteWithRetries(request, timeout);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	protected virtual SPServiceApplicationProxyGroup GetDefaultServiceApplicationProxyGroup()
	{
		return SPServiceApplicationProxyGroup.Default;
	}
}
