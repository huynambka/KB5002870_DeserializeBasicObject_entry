using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.SearchSettings;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM.Query;
using Microsoft.Office.Server.Search.SearchSettings.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Ranking : RankingManager
{
	private RankingFilter rankingFilter;

	internal SearchServiceApplication searchServiceApplication;

	private SearchObjectOwner owner;

	internal CrcComputation crcComputation;

	private RankParamCollection rankingParameters;

	private DateTime lastRankingUpdateStart;

	private DateTime lastRankingUpdateEnd;

	private DateTime lastRefresh;

	private AnalysisState analysisState;

	private int analysisProgress;

	private static readonly TimeSpan GauranteedFreshInterval = new TimeSpan(0, 0, 2);

	private SqlSession sqlSessionConfig;

	private readonly string AnalysisName = "SearchAnalytics";

	private readonly string AnalysisConfigIncrementalDBDumpKey = "IncrementalDBDump";

	private readonly string AnalysisConfigInputFlowChunksKey = "InputFlowChunks";

	private IRankingDatabase database;

	private IQueryLanguageResources languageDatabase;

	private static CrcInitializer s_crcInit = new CrcInitializer();

	internal static CrcInitializer CrcInit => s_crcInit;

	internal IRankingDatabase Database
	{
		get
		{
			if (database == null)
			{
				if (FlightHelper.IsAccessorEnabled<RankingSearchSettings>())
				{
					database = SearchSettingsAccessor.GetSearchSettingsConfiguration<RankingSearchSettings>(new SearchServiceApplicationAccessor(SearchApplication));
				}
				else
				{
					database = new RankingDatabase(SearchApplication);
				}
			}
			return database;
		}
	}

	internal IQueryLanguageResources LanguageDatabase
	{
		get
		{
			if (languageDatabase == null)
			{
				if (FlightHelper.IsAccessorEnabled<IQueryLanguageResources>())
				{
					languageDatabase = SearchSettingsAccessor.GetSearchSettingsConfiguration<QueryLanguageResourcesSettings>(new SearchServiceApplicationAccessor(searchServiceApplication));
				}
				else
				{
					languageDatabase = new LanguageResourcesDatabase(searchServiceApplication);
				}
			}
			return languageDatabase;
		}
	}

	internal SearchServiceApplication SearchApplication => searchServiceApplication;

	internal SqlSession SqlConfig
	{
		get
		{
			if (sqlSessionConfig == null)
			{
				sqlSessionConfig = new SqlSession(searchServiceApplication.SearchSettingsDatabaseConnectionString);
			}
			return sqlSessionConfig;
		}
	}

	internal override SearchObjectOwner Owner => owner;

	internal override ISearchServiceApplication Ssa => searchServiceApplication;

	public Guid TenantId => owner.SPSiteSubscriptionId;

	[Obsolete]
	public RankParamCollection RankingParameters
	{
		get
		{
			if (owner.Level != SearchObjectLevel.Ssa)
			{
				throw new UnauthorizedAccessException();
			}
			if (rankingParameters == null)
			{
				rankingParameters = new RankParamCollection(this);
			}
			return rankingParameters;
		}
	}

	public DateTime LastUpdateStart
	{
		get
		{
			if (owner.Level < SearchObjectLevel.SPSiteSubscription)
			{
				throw new UnauthorizedAccessException();
			}
			RefreshAnalysisStatusIfNeeded();
			return lastRankingUpdateStart;
		}
	}

	public DateTime LastUpdateEnd
	{
		get
		{
			if (owner.Level < SearchObjectLevel.SPSiteSubscription)
			{
				throw new UnauthorizedAccessException();
			}
			RefreshAnalysisStatusIfNeeded();
			return lastRankingUpdateEnd;
		}
	}

	public AnalysisState Status
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (owner.Level < SearchObjectLevel.SPSiteSubscription)
			{
				throw new UnauthorizedAccessException();
			}
			RefreshAnalysisStatusIfNeeded();
			return analysisState;
		}
	}

	public int Progress
	{
		get
		{
			if (owner.Level < SearchObjectLevel.SPSiteSubscription)
			{
				throw new UnauthorizedAccessException();
			}
			RefreshAnalysisStatusIfNeeded();
			return analysisProgress;
		}
	}

	public override bool QuerySuggestionsEnabled
	{
		get
		{
			if (owner.Level < SearchObjectLevel.Ssa)
			{
				throw new UnauthorizedAccessException();
			}
			SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
			return searchServiceApplication.QuerySuggestionsEnabled;
		}
		set
		{
			if (owner.Level < SearchObjectLevel.Ssa)
			{
				throw new UnauthorizedAccessException();
			}
			SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
			searchServiceApplication.QuerySuggestionsEnabled = value;
			((SPPersistedObject)searchServiceApplication).Update();
		}
	}

	private void Initialize(SearchServiceApplication searchApplication, RankingFilter rankingFilter, SearchObjectOwner owner)
	{
		SearchAdminUtils.ThrowIfConnectorSearchApplication(searchApplication);
		searchServiceApplication = searchApplication;
		this.owner = owner;
		crcComputation = new CrcComputation();
		crcComputation.InitInternalTables();
		lastRefresh = DateTime.MinValue;
		this.rankingFilter = rankingFilter;
	}

	private void RefreshAnalysisStatusIfNeeded()
	{
		if ((DateTime.Now - lastRefresh).CompareTo(GauranteedFreshInterval) > 0)
		{
			RefreshAnalysisStatus();
		}
	}

	private void RefreshAnalysisStatus()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SystemClient systemClient = searchServiceApplication.GetSystemClient();
			try
			{
				IAnalysisEngineAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)systemClient).NodeName, "AnalysisEngineComponent");
				AnalysisInfo analysis = managementAgentClient.GetAnalysis(AnalysisName);
				analysisState = analysis.State;
				lastRefresh = DateTime.Now;
				lastRankingUpdateStart = analysis.LastRunCompletedStartTime ?? DateTime.MinValue;
				lastRankingUpdateEnd = analysis.LastRunCompletedTime ?? DateTime.MinValue;
				analysisProgress = analysis.Progress;
			}
			finally
			{
				((IDisposable)systemClient)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2209439u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception getting analytics progress: {0}", ex.GetType());
		}
	}

	internal Ranking(SearchServiceApplication searchApplication, RankingFilter rankingFilter, SearchObjectOwner owner)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		Initialize(searchApplication, rankingFilter, owner);
	}

	internal override void AddAuthorityPage(string urlNormalized, int level)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		urlNormalized = UrlNormalizationUtils.NormalizeUrl(urlNormalized);
		uint crc = crcComputation.Crc32(urlNormalized);
		Database.AddAuthorityPage(urlNormalized, (int)crc, level, owner.SPSiteSubscriptionId);
	}

	internal override void UpdateAuthorityPageUrl(string oldUrlNormalized, string newUrlNormalized)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		newUrlNormalized = UrlNormalizationUtils.NormalizeUrl(newUrlNormalized);
		uint newCrc = crcComputation.Crc32(newUrlNormalized);
		Database.UpdateAuthorityPageUrl(oldUrlNormalized, newUrlNormalized, (int)newCrc, owner.SPSiteSubscriptionId);
	}

	internal override void DeleteAuthorityPage(string url)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		Database.DeleteAuthorityPage(url, owner.SPSiteSubscriptionId);
	}

	internal void UpdateRankingParameter(string strParamName, float fParamValue)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		Database.UpdateRankingParameter(strParamName, fParamValue);
	}

	internal override List<AuthorityPage> GetAuthorityPages()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		return Database.GetAuthorityPages(authorityPages, owner.SPSiteSubscriptionId);
	}

	internal override List<DemotedSite> GetDemotedSites()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		return Database.GetDemotedSites(demotedSites, owner.SPSiteSubscriptionId);
	}

	internal override void AddDemotedSite(string urlNormalized)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		urlNormalized = UrlNormalizationUtils.NormalizeUrl(urlNormalized);
		uint crc = crcComputation.Crc32(urlNormalized);
		Database.AddDemotedSite(urlNormalized, (int)crc, owner.SPSiteSubscriptionId);
	}

	internal static string CreateDuplicateDemotedSiteExceptionMessage(string urlNormalized)
	{
		return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Ranking_DuplicateDemotedSite), new object[1] { urlNormalized });
	}

	internal static string CreateDuplicateAuthorityPageExceptionMessage(string urlNormalized)
	{
		return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Ranking_DuplicateAuthorityPage), new object[1] { urlNormalized });
	}

	internal override void DeleteDemotedSite(string url)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		Database.DeleteDemotedSite(url, owner.SPSiteSubscriptionId);
	}

	internal override List<int> GetLanguageResources()
	{
		if (rankingFilter == RankingFilter.Administration)
		{
			SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		}
		using IQueryLanguageResources queryLanguageResources = LanguageDatabase;
		return queryLanguageResources.GetLanguageResources(this);
	}

	internal override List<LanguageResourcePhrase> GetLanguagePhrases(LanguageResourceType type, CultureInfo culture)
	{
		if (rankingFilter == RankingFilter.Administration)
		{
			SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		}
		using IQueryLanguageResources queryLanguageResources = LanguageDatabase;
		return queryLanguageResources.GetLanguagePhrases(this, type, culture, rankingFilter);
	}

	internal override void AddLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		SearchApplication.EnsureSearchObjectOwner(owner);
		using IQueryLanguageResources queryLanguageResources = LanguageDatabase;
		queryLanguageResources.AddLanguageResourcePhrase(languageResourcePhrase);
	}

	internal override void RemoveLanguageResourcePhrase(LanguageResourcePhrase languageResourcePhrase)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		using IQueryLanguageResources queryLanguageResources = LanguageDatabase;
		queryLanguageResources.RemoveLanguageResourcePhrase(languageResourcePhrase);
	}

	internal override string GetSearchApplicationName()
	{
		return searchServiceApplication.GetSearchApplicationName();
	}

	internal override List<RankingModel> GetRankingModels()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		return Database.GetRankingModels(this, rankingFilter);
	}

	internal override void AddRankingModel(RankingModel model)
	{
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		SearchApplication.EnsureSearchObjectOwner(owner);
		Database.AddRankingModel(this, model, SearchApplication.MaxRankingModels);
	}

	internal override void RemoveRankingModel(RankingModel model)
	{
		if (rankingFilter != RankingFilter.Administration)
		{
			throw new UnauthorizedAccessException();
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		Database.RemoveRankingModel(this, model);
	}

	internal override void UpdateRankingModel(RankingModel model)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		Database.UpdateRankingModel(this, model);
	}

	internal override void MakeDefault(RankingModel model)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		Database.SetDefaultRankingModel(this, model);
	}

	internal void RemoveRelevanceSettingsForTenant(Guid tenantId)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		Database.RemoveRelevanceSettingsForTenant(tenantId);
	}

	[Obsolete("This constructor is deprecated now.")]
	public Ranking(SearchContext searchContext)
	{
		if (searchContext == null || (SPPersistedObject)(object)searchContext.SearchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchContext");
		}
		SearchObjectAccessChecker.CheckParentFarmRights(searchContext.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		SearchObjectOwner searchObjectOwner = new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty);
		Initialize(searchContext.SearchApplication, RankingFilter.Administration, searchObjectOwner);
	}

	public Ranking(SearchServiceApplication searchApplication, SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		Initialize(searchApplication, RankingFilter.Administration, owner);
	}

	public void StartRankingUpdate(RankingUpdateType type)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		if (owner.Level < SearchObjectLevel.SPSiteSubscription)
		{
			throw new UnauthorizedAccessException();
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		SystemClient systemClient = searchServiceApplication.GetSystemClient();
		try
		{
			IAnalysisEngineAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)systemClient).NodeName, "AnalysisEngineComponent");
			AnalysisState state = managementAgentClient.GetAnalysis(AnalysisName).State;
			if ((int)state == 0 || (int)state == 7)
			{
				bool flag = true;
				if (type == RankingUpdateType.FullUpdate)
				{
					managementAgentClient.ClearAnalysis(AnalysisName);
					flag = false;
				}
				SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(searchServiceApplication);
				searchAnalyticsApi.IncrementIncrementalTimestamps();
				Dictionary<string, string> analysisConfiguration = managementAgentClient.GetAnalysisConfiguration(AnalysisName);
				analysisConfiguration[AnalysisConfigIncrementalDBDumpKey] = flag.ToString(CultureInfo.InvariantCulture);
				analysisConfiguration[AnalysisConfigInputFlowChunksKey] = "1";
				managementAgentClient.SetAnalysisConfiguration(AnalysisName, analysisConfiguration);
				managementAgentClient.StartAnalysis(AnalysisName);
				return;
			}
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Ranking_InvalidAnalyticsState));
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}

	public void StopRankingUpdate()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		if (owner.Level < SearchObjectLevel.SPSiteSubscription)
		{
			throw new UnauthorizedAccessException();
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		SystemClient systemClient = searchServiceApplication.GetSystemClient();
		try
		{
			IAnalysisEngineAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)systemClient).NodeName, "AnalysisEngineComponent");
			AnalysisState state = managementAgentClient.GetAnalysis(AnalysisName).State;
			if ((int)state != 0 || ((int)state != 1 && (int)state != 7))
			{
				SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(searchServiceApplication);
				searchAnalyticsApi.IncrementIncrementalTimestamps();
				managementAgentClient.StopAnalysis(AnalysisName);
				return;
			}
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Ranking_InvalidAnalyticsState));
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}

	public override List<string> GetQuerySuggestionCandidates(Guid sourceId)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchApplication, owner.Level, SearchObjectRight.Manage, throwException: true);
		return Database.GetQuerySuggestionCandidates(sourceId, owner.SPSiteSubscriptionId, owner.SPSiteId, owner.SPWebId);
	}
}
