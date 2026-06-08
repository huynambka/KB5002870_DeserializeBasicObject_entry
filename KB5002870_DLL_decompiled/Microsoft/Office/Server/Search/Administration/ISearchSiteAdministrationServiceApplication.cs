using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchSiteAdministrationServiceApplication : IQuerypipelineManager
{
	[OperationContract]
	string GetSearchApplicationName();

	[OperationContract]
	ConsumerInfo GetConsumerInformation(string consumerName);

	[OperationContract]
	List<string> GetChangedConsumers(ref long lastChangeTimeStamp);

	[OperationContract]
	List<string> GetContentSourceNames();

	[OperationContract]
	List<ManagedPropertyInfo> GetManagedProperties();

	[OperationContract]
	int GetPropertyQueryRuleCount(string propertyName, string propertyValue);

	[OperationContract]
	int GetUrlRuleCount(string matchString);

	[OperationContract]
	int GetScopeRowCount(string scopeName, Guid consumerId);

	[OperationContract]
	List<string> GetConsumers();

	[OperationContract]
	string GetSearchApplicationDisplayName();

	[OperationContract]
	int AddConsumer(string consumerName);

	[OperationContract]
	void DeleteConsumer(string consumerName);

	[OperationContract]
	ScopesManagerInfo GetScopesManagerInfo();

	[OperationContract]
	VolatileScopesManagerInfo GetVolatileScopesManagerInfo();

	[OperationContract]
	void SetScopesManagerInfo(ScopesManagerInfo scopesManagerInfo);

	[OperationContract]
	void StartScopesCompilation();

	[OperationContract]
	int GetScopesCount();

	[OperationContract]
	int GetVisibleScopesCount();

	[OperationContract]
	List<ScopeInfo> GetScopesInfo();

	[OperationContract]
	List<ScopeInfo> GetScopesForConsumer(string consumerName);

	[OperationContract]
	List<ScopeInfo> GetUnusedScopesForConsumer(string consumerName);

	[OperationContract]
	int GetScopeIDFromName(string consumerName, string name);

	[OperationContract]
	int GetDisplayGroupsCount();

	[OperationContract]
	List<DisplayGroupInfo> GetDisplayGroupsInfo();

	[OperationContract]
	List<DisplayGroupInfo> GetDisplayGroupsForConsumer(string consumerName);

	[OperationContract]
	int GetDisplayGroupIDFromName(string consumerName, string name);

	[OperationContract]
	int AddScope(ScopeInfo scopeInfo, out int statusCode);

	[OperationContract]
	void DropScope(int scopeId);

	[OperationContract]
	List<int> GetContainingDisplayGroups(int scopeId);

	[OperationContract]
	ScopeInfo GetScopeInfo(int scopeId);

	[OperationContract]
	ScopeInfo GetVolatileScopeInfo(int scopeId);

	[OperationContract]
	void SetScopeInfo(ScopeInfo scopeInfo);

	[OperationContract]
	int GetRulesCount(int scopeId, out int statusCode);

	[OperationContract]
	List<RuleInfo> GetRulesInfo(int scopeId, out int statusCode);

	[OperationContract]
	int AddRule(RuleInfo ruleInfo, int scopeId);

	[OperationContract]
	void DropRule(int ruleId);

	[OperationContract]
	RuleInfo GetRuleInfo(int ruleId);

	[OperationContract]
	void SetRuleInfo(RuleInfo ruleInfo);

	[OperationContract]
	int AddDisplayGroup(DisplayGroupInfo displayGroupInfo, out int statusCode);

	[OperationContract]
	void DropDisplayGroup(int displayGroupId);

	[OperationContract]
	DisplayGroupInfo GetDisplayGroupInfo(int displayGroupId);

	[OperationContract]
	void SetDisplayGroupInfo(DisplayGroupInfo displayGroupInfo);

	[OperationContract]
	List<int> GetDisplayGroupListInfo(int displayGroupId);

	[OperationContract]
	void SetDisplayGroupListInfo(int displayGroupId, List<int> scopeIds);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	Keyword GetSpecialTerm(string term, string consumerGroupId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void AddSpecialTerm(ref Keyword term, string consumerGroupId);

	[OperationContract]
	Dictionary<string, Keyword> GetSpecialTermsInfo(KeywordView view, KeywordFilter filter, string value, string consumerGpId);

	[OperationContract]
	int GetSpecialTermsCount(KeywordView view, KeywordFilter filter, string value, string consumerGpId);

	[OperationContract]
	void DropSpecialTerm(Keyword term);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void SetSpecialTermInfo(Keyword term, string consumerGpId);

	[OperationContract]
	Dictionary<string, Keyword> GetSpecialTermsInfoForBestBet(BestBet parentBestBet);

	[OperationContract]
	int GetSpecialTermsCountForBestBet(BestBet parentBestBet);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	BestBet GetBestBet(Uri url, string consumerGpId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	BestBet GetBestBetForSpecialTerm(Uri url, Keyword parentSpecialTerm, string consumerGpId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void AddNewBestBet(ref BestBet bestBet, Keyword specialTerm, int order, string consumerGpId);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void AddBestBetLink(BestBet bestBet, Keyword parentSpecialTerm, int order);

	[OperationContract]
	void RemoveBestBetLink(Keyword parentSpecialTerm, BestBet bestBet);

	[OperationContract]
	Dictionary<Uri, BestBet> GetBestBetsInfoForSpecialTerm(Keyword st, ref ArrayList bestBetIds);

	[OperationContract]
	int GetBestBetsCountForSpecialTerm(Keyword st);

	[OperationContract]
	ArrayList GetBestBetsOrderInfoForSpecialTerm(Keyword st);

	[OperationContract]
	Dictionary<Uri, BestBet> GetBestBetsInfo(BestBetFilter filter, string value, string consumerGpId);

	[OperationContract]
	int GetBestBetsCount(BestBetFilter filter, string value, string consumerGpId);

	[OperationContract]
	void SetBestBetInfo(BestBet bestBet, string consumerGpId);

	[OperationContract]
	void UpdateBestBetsOrder(Keyword parentSpecialTerm, ArrayList bestBetIds);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	Synonym GetSynonym(string term, Keyword parentSpecialTerm);

	[OperationContract]
	int GetSynonymsCountForSpecialTerm(Keyword parentSpecialTerm);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void AddSynonym(Synonym syn, Keyword parentSpecialTerm);

	[OperationContract]
	void DropSynonym(Synonym syn, Keyword parentSpecialTerm);

	[OperationContract]
	Dictionary<string, Synonym> GetSynonymsInfoSpecialTerm(Keyword parentSpecialTerm);

	[OperationContract]
	long GetLastLocationConfigurationUpdate(long oldUpdateStamp);

	[OperationContract]
	string GetLocationDescription(int id);

	[OperationContract]
	void AddNewLocationConfiguration(LocationConfiguration configuration);

	[OperationContract]
	void UpdateLocationConfiguration(LocationConfiguration configuration);

	[OperationContract]
	void PutLocationVisualization(int id, Visualization visualization, bool shouldFirstDeleteAllVisualisations);

	[OperationContract]
	bool DeleteLocationConfiguration(int id);

	[OperationContract]
	Dictionary<string, Visualization> GetSharepointLocationVisualizations(int id);

	[OperationContract]
	Dictionary<string, Visualization> GetLocationVisualizations(int id);

	[OperationContract]
	LocationConfiguration[] GetLocationConfigurations(out long lastUpdate, out bool useCrawlProxy);

	[OperationContract]
	SearchProxyInfo GetProxyInfo();

	[OperationContract]
	UserPreferenceSerializeHelper GetUserPreferenceSerializeHelper(byte[] userID);

	[OperationContract]
	int SetUserPreferenceSerializeHelper(byte[] userID, UserPreferenceSerializeHelper preference);

	[OperationContract]
	AlertManagerInfo GetSearchAlertManagerInfo();

	[OperationContract]
	string GetSearchAlertNotificationFormat();

	[OperationContract]
	ResultItemType AddResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false);

	[OperationContract]
	ICollection<ResultItemType> GetResultItemTypes(int? id, Guid? internalID, SearchObjectOwner owner, bool IncludeHigherLevel, bool WrapExceptionsForProxy = false);

	[OperationContract]
	ResultItemType UpdateResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false);

	[OperationContract]
	void DeleteResultItemType(ResultItemType type, bool WrapExceptionsForProxy = false);

	[OperationContract]
	int GetSiteCollectionUpgradeStatus(Guid tenantId, Guid spSiteId, out SiteSettingsUpgradeStatus status);

	[OperationContract]
	int SetSiteCollectionUpgradeStatus(Guid tenantId, Guid spSiteId, SiteSettingsUpgradeStatus status, int statusChangeSequence, out SiteSettingsUpgradeStatus originalStatus, out int newStatusChangeSequence);

	[OperationContract]
	List<AuthorityPage> GetAuthorityPages(SearchObjectOwner owner);

	[OperationContract]
	void AddAuthorityPage(SearchObjectOwner owner, string url, int level);

	[OperationContract]
	void DeleteAuthorityPage(SearchObjectOwner owner, string url);

	[OperationContract]
	void UpdateAuthorityPageUrl(SearchObjectOwner owner, string oldUrl, string newUrl);

	[OperationContract]
	List<DemotedSite> GetDemotedSites(SearchObjectOwner owner);

	[OperationContract]
	void AddDemotedSite(SearchObjectOwner owner, string url);

	[OperationContract]
	void DeleteDemotedSite(SearchObjectOwner owner, string url);

	[OperationContract]
	List<string> GetQuerySuggestionCandidates(SearchObjectOwner owner, Guid sourceId);

	[OperationContract]
	List<int> GetLanguageResources(SearchObjectOwner owner);

	[OperationContract]
	List<LanguageResourcePhrase> GetLanguagePhrases(SearchObjectOwner owner, LanguageResourceType type, CultureInfo culture);

	[OperationContract]
	void AddLanguageResourcePhrase(SearchObjectOwner owner, LanguageResourcePhrase languageResourcePhrase);

	[OperationContract]
	void RemoveLanguageResourcePhrase(SearchObjectOwner owner, LanguageResourcePhrase languageResourcePhrase);

	[OperationContract]
	bool IsQuerySuggestionEnabled(SearchObjectOwner owner);

	[OperationContract]
	void SetQuerySuggestionEnabled(SearchObjectOwner owner, bool fEnabled);

	[OperationContract]
	List<RankingModel> GetRankingModels(SearchObjectOwner owner, RankingFilter rankingFilter);

	[OperationContract]
	void AddRankingModel(SearchObjectOwner owner, RankingModel model);

	[OperationContract]
	void UpdateRankingModel(SearchObjectOwner owner, RankingModel model);

	[OperationContract]
	void RemoveRankingModel(SearchObjectOwner owner, RankingModel model);

	[OperationContract]
	void MakeDefaultRankingModel(SearchObjectOwner owner, RankingModel model);

	[OperationContract]
	int SetUserPreferenceSerializeHelperSuggestionSettings(Guid tenantId, byte[] userID, string strUserName, bool fEnableQuerySuggestions, bool fEnablePersonalSuggestions, UserPreferenceSerializeHelper preference);

	[OperationContract]
	int ClearUserClickHistory(Guid tenantId, byte[] userID, string strUserName, UserPreferenceSerializeHelper preference);

	[OperationContract]
	UserPreferenceSerializeHelper GetUserPreferenceSerializeHelperForTenant(Guid tenantId, byte[] userID);

	[OperationContract]
	PopularQueriesExportResults GetPopularQueries(int startQuery, int batchSize, SearchObjectOwner webOwner, SourceRecord source, DateTime timeStamp);

	[OperationContract]
	int ImportPopularQueries(SearchObjectOwner webOwner, SourceRecord source, List<PopularQuery> queries, int ownerVolume);

	[OperationContract]
	void GetMaxNumberRefinersLimits(out int warningLimit, out int errorLimit);
}
