using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

public class ScriptApplicationManager
{
	private const string CacheKey = "ScriptApplicationManager";

	private const string ShipTrace = "shipTrace";

	internal const string ShowSuggestions = "showSuggestions";

	internal const string ShowPersonalResults = "showPersonalResults";

	internal const string OpenDocumentsInClient = "openDocumentsInClient";

	internal const string Languages = "languages";

	internal const string BrowserLanguage = "browserLanguage";

	internal const string CurrentUserProfileId = "currentUserProfileId";

	internal const string WebUILanguageName = "webUILanguageName";

	internal const string WebDefaultLanguageName = "webDefaultLanguageName";

	internal const string DefaultPagesListName = "defaultPagesListName";

	internal const string SearchCenterUrl = "searchCenterUrl";

	internal const string ContextUrl = "contextUrl";

	internal const string ContextTitle = "contextTitle";

	internal const string DefaultQueryProperties = "defaultQueryProperties";

	internal const string ShowAdminDetails = "showAdminDetails";

	internal const string IsSPFSKU = "isSPFSKU";

	internal const string UserAdvancedLanguageSettingsUrl = "userAdvancedLanguageSettingsUrl";

	internal const string SupportedLanguages = "supportedLanguages";

	internal const string NavigationNodes = "navigationNodes";

	internal const string WebUILanguageDirectory = "webUILanguageDirectory";

	internal const string QueryDateTimeCulture = "QueryDateTimeCulture";

	internal const string TimeZone = "timeZoneOffsetInHours";

	internal const int MySiteHostWebTemplateId = 54;

	internal const int MySitePersonalWebTemplateId = 21;

	internal TraceManager TraceLog = new TraceManager();

	private Dictionary<string, ResultTableCollection> syncResults;

	private int defaultUserPreferenceLanguage = -1;

	private int browserLanguage = -1;

	private UserPreference userPref;

	private bool? isQueryStale = null;

	private Dictionary<string, object> states = new Dictionary<string, object>(StringComparer.Ordinal);

	private Dictionary<string, QueryGroup> queryGroups = new Dictionary<string, QueryGroup>(StringComparer.Ordinal);

	private SearcherInfo currentSearcherInfo;

	public Dictionary<string, object> States => states;

	public Dictionary<string, QueryGroup> QueryGroups => queryGroups;

	private SearcherInfo CurrentSearcherInfo
	{
		get
		{
			if (currentSearcherInfo == null)
			{
				currentSearcherInfo = SearcherInfo.GetSearcherInfo();
			}
			return currentSearcherInfo;
		}
	}

	private bool HasPeopleQuery
	{
		get
		{
			if (QueryGroups != null)
			{
				foreach (QueryGroup value in QueryGroups.Values)
				{
					if (value != null && value.DataProvider != null && value.DataProvider.PersonalizedQuery)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	internal string SearchSessionID
	{
		get
		{
			if (HttpContext.Current != null && SPContext.Current != null && !PublishingHttpModule.IsContextPageForOutputCache())
			{
				string name = "SearchSession";
				HttpCookie httpCookie = HttpContext.Current.Request.Cookies[name];
				if (httpCookie == null)
				{
					ULS.SendTraceTag(2211856u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Creating new search session cookie...");
					httpCookie = new HttpCookie(name, SPHttpUtility.UrlKeyValueEncode(Guid.NewGuid().ToString()));
					httpCookie.Path = SPContext.Current.Web.ServerRelativeUrl;
					if (HttpContext.Current.Request.IsSecureConnection)
					{
						httpCookie.Secure = true;
					}
					HttpContext.Current.Response.Cookies.Set(httpCookie);
				}
				string result = SPHttpUtility.UrlKeyValueDecode(httpCookie.Value);
				ULS.SendTraceTag(2211857u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchSessionID called");
				return result;
			}
			return null;
		}
	}

	public static ScriptApplicationManager GetCurrent(Page page)
	{
		ScriptApplicationManager mgr = null;
		if (page == null)
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				mgr = new ScriptApplicationManager();
			}
			else
			{
				mgr = current.Items["ScriptApplicationManager"] as ScriptApplicationManager;
				if (mgr == null)
				{
					mgr = new ScriptApplicationManager();
					current.Items["ScriptApplicationManager"] = mgr;
				}
			}
		}
		else
		{
			mgr = page.Items["ScriptApplicationManager"] as ScriptApplicationManager;
			if (mgr == null)
			{
				mgr = new ScriptApplicationManager();
				page.Items["ScriptApplicationManager"] = mgr;
				page.Load += delegate
				{
					mgr.EnsureMySiteUrl(page);
				};
				page.PreRenderComplete += mgr.SerializeToClient;
				page.PreRender += mgr.ConfigureWebPartThatShouldDisplayDataErrors;
				page.Unload += mgr.ReportTraceTime;
			}
		}
		return mgr;
	}

	private void ConfigureWebPartThatShouldDisplayDataErrors(object sender, EventArgs e)
	{
		foreach (QueryGroup value in QueryGroups.Values)
		{
			value.ConfigureWebPartThatDisplaysDataErrors();
		}
	}

	private void ReportTraceTime(object sender, EventArgs e)
	{
		if (TraceLog != null)
		{
			TraceLog.LogTimingsToETW();
		}
	}

	public void RegisterScriptWebPart(ScriptWebPart wp)
	{
		if (wp == null)
		{
			return;
		}
		if (wp is DisplayScriptWebPart displayScriptWebPart)
		{
			QueryGroup queryGroup = EnsureQueryGroup(displayScriptWebPart.QueryGroupName);
			if (wp is ResultScriptWebPart { UseSharedDataProvider: false } resultScriptWebPart)
			{
				if (queryGroup.DataProvider != null)
				{
					if (queryGroup.DataProvider != resultScriptWebPart.DataProvider)
					{
						queryGroup = new QueryGroup(Guid.NewGuid().ToString());
						QueryGroups.Add(queryGroup.Name, queryGroup);
						ULS.SendTraceTag(823440u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Query group id '{0}' already exists with a different data provider, creat a new query group with id '{1}'", "<PII rwp.QueryGroupName>", "<PII qg.Name>");
						resultScriptWebPart.QueryGroupName = queryGroup.Name;
						resultScriptWebPart.UpdateWebPartProperty();
					}
					else
					{
						ULS.SendTraceTag(1632275u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Query group id '{0}' already exists with the same data provider.", "<PII rwp.QueryGroupName>");
					}
				}
				ULS.SendTraceTag(823441u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Adding DataProvider in WebPart '{0}' to query group '{1}'", "<PII rwp.Title>", "<PII qg.Name>");
				queryGroup.DataProvider = resultScriptWebPart.DataProvider;
			}
			if (!queryGroup.Displays.Contains(displayScriptWebPart))
			{
				ULS.SendTraceTag(1835480687u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Adding Display '{0}' to query group '{1}'", "<PII dwp.Title>", "<PII qg.Name>");
				queryGroup.Displays.Add(displayScriptWebPart);
			}
			else
			{
				ULS.SendTraceTag(1632276u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Display '{0}' is already in query group '{1}'", "<PII dwp.Title>", "<PII qg.Name>");
			}
		}
		else if (wp is DataProviderScriptWebPart dataProviderScriptWebPart)
		{
			if (dataProviderScriptWebPart.ParentResult != null)
			{
				ULS.SendTraceTag(1632277u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Skipping self registration of embedded DataProvider '{0}' with parent Result '{1}'", "<PII dpwp.Title>", "<PII dpwp.ParentResult.Title>");
				return;
			}
			QueryGroup queryGroup2 = EnsureQueryGroup(dataProviderScriptWebPart.QueryGroupName);
			if (queryGroup2.DataProvider == null)
			{
				ULS.SendTraceTag(1835480688u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Adding DataProvider '{0}' to query group '{1}'", "<PII dpwp.Title>", "<PII qg.Name>");
				queryGroup2.DataProvider = dataProviderScriptWebPart;
			}
			else if (queryGroup2.DataProvider == dataProviderScriptWebPart)
			{
				ULS.SendTraceTag(1632278u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "DataProvider '{0}' is already registered with query group '{1}'", "<PII dpwp.Title>", "<PII qg.Name>");
			}
			else
			{
				ULS.SendTraceTag(1835480689u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "DataProvider '{0}' not added to to query group '{1}' because another data DataProvider '{2}' is already registered", "<PII dpwp.Title>", "<PII qg.Name>", "<PII qg.DataProvider.Title>");
			}
		}
		else
		{
			if (!(wp is SearchBoxScriptWebPart { QueryGroupNames: not null, QueryGroupNames: var queryGroupNames } searchBoxScriptWebPart))
			{
				return;
			}
			foreach (string name in queryGroupNames)
			{
				QueryGroup queryGroup3 = EnsureQueryGroup(name);
				if (!queryGroup3.SearchBoxes.Contains(searchBoxScriptWebPart))
				{
					ULS.SendTraceTag(1835480690u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Adding SearchBox '{0}' to query group '{1}'", "<PII swp.Title>", "<PII qg.Name>");
					queryGroup3.SearchBoxes.Add(searchBoxScriptWebPart);
				}
				else
				{
					ULS.SendTraceTag(1632279u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "SearchBox '{0}' is already in query group '{1}'", "<PII swp.Title>", "<PII qg.Name>");
				}
			}
		}
	}

	public ResultTableCollection GetSyncResult(string queryGroupName, bool overrideForcedAsync = false)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ScriptApplicationManager.GetSyncResult");
		try
		{
			if (syncResults == null)
			{
				IEnumerable<QueryGroup> enumerable = QueryGroups.Values.Where((QueryGroup syncGroup) => syncGroup != null && syncGroup.DataProvider != null && (overrideForcedAsync ? (!syncGroup.DataProvider.LegacyEffectiveAsynchronousResultRetrieval) : (!syncGroup.DataProvider.EffectiveAsynchronousResultRetrieval)) && syncGroup.DataProvider.Active);
				ULS.SendTraceTag(1835480691u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Issuing query for batched sync query groups: {0}", "<PII string.Join(", ", (from queryGroup in syncQueryGroups select queryGroup.Name).ToArray<string>())>");
				Dictionary<string, Microsoft.Office.Server.Search.Query.Query> dictionary = new Dictionary<string, Microsoft.Office.Server.Search.Query.Query>();
				if (SPContext.Current != null && SPContext.Current.Web != null)
				{
					foreach (QueryGroup item in enumerable)
					{
						if (item != null && item.DataProvider != null)
						{
							int language = GetLanguage(item.DataProvider.InitialQueryState, item.DataProvider);
							KeywordQuery value = PrepareQueryForExecution(item, language);
							dictionary.Add(item.DataProvider.QueryGroupName, value);
						}
					}
				}
				if (dictionary.Count > 0)
				{
					SearchExecutor searchExecutor = new SearchExecutor();
					syncResults = searchExecutor.ExecuteQueries(dictionary, handleExceptions: true);
				}
				else
				{
					ULS.SendTraceTag(120900u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "queries is empty");
				}
			}
			if (syncResults != null)
			{
				ResultTableCollection value2 = null;
				syncResults.TryGetValue(queryGroupName, out value2);
				return value2;
			}
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal KeywordQuery CreateTemplateQuery(string queryGroupName)
	{
		QueryGroup value = null;
		if (!QueryGroups.TryGetValue(queryGroupName, out value))
		{
			throw new ArgumentException("queryGroupName");
		}
		int lang = 0;
		return PrepareQueryForExecution(value, lang);
	}

	internal KeywordQuery PrepareQueryForExecution(QueryGroup qg, int lang)
	{
		KeywordQuery keywordQuery = new KeywordQuery(SPContext.Current.Web);
		QueryState initialQueryState = qg.DataProvider.InitialQueryState;
		keywordQuery.QueryText = qg.DataProvider.InitialQueryState.k;
		keywordQuery.QueryTemplate = qg.DataProvider.QueryTemplate;
		List<ResultSort> sorts = GetSorts(initialQueryState, qg.DataProvider);
		if (sorts != null && sorts.Count > 0)
		{
			foreach (ResultSort item in sorts)
			{
				if (item != null)
				{
					ULS.SendTraceTag(120899u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Adding sort '{0}' {1}", "<PII rs.p>", item.d);
					keywordQuery.SortList.Add(item.p, item.d);
				}
			}
		}
		if (initialQueryState.s > 0)
		{
			keywordQuery.StartRow = initialQueryState.s - 1;
		}
		if (initialQueryState.r != null && initialQueryState.r.Count > 0)
		{
			List<string> list = new List<string>();
			foreach (RefinementCategory item2 in initialQueryState.r)
			{
				if (item2 != null)
				{
					list.Add(item2.ToString());
				}
			}
			keywordQuery.RefinementFilters.AddRange(list.ToArray());
		}
		else if (qg.DataProvider.FallbackRefinementFilters != null && qg.DataProvider.FallbackRefinementFilters.Count > 0)
		{
			List<string> list2 = new List<string>();
			foreach (RefinementCategory fallbackRefinementFilter in qg.DataProvider.FallbackRefinementFilters)
			{
				if (fallbackRefinementFilter != null)
				{
					list2.Add(fallbackRefinementFilter.ToString());
				}
			}
			keywordQuery.RefinementFilters.AddRange(list2.ToArray());
		}
		if (!string.IsNullOrEmpty(qg.DataProvider.ContextualScopeUrl))
		{
			string text = "";
			text = text + " site:\"" + qg.DataProvider.ContextualScopeUrl + "\"";
			keywordQuery.HiddenConstraints = text;
		}
		if (lang > 0)
		{
			keywordQuery.Culture_Client = lang;
		}
		if (qg.DataProvider.ResultsPerPage > 0)
		{
			keywordQuery.RowsPerPage = qg.DataProvider.ResultsPerPage;
			keywordQuery.RowLimit = qg.DataProvider.ResultsPerPage;
			keywordQuery.TotalRowsExactMinimum = keywordQuery.StartRow + 1 + keywordQuery.RowsPerPage * qg.DataProvider.MaxPagesAfterCurrent;
		}
		if (Guid.TryParse(qg.DataProvider.SourceID, out var result))
		{
			keywordQuery.SourceId = result;
		}
		if (!string.IsNullOrEmpty(qg.DataProvider.SourceName) && !string.IsNullOrEmpty(qg.DataProvider.SourceLevel))
		{
			keywordQuery.Properties["SourceName"] = qg.DataProvider.SourceName;
			keywordQuery.Properties["SourceLevel"] = qg.DataProvider.SourceLevel;
		}
		if (qg.DataProvider.SelectedRefiners != null)
		{
			keywordQuery.Refiners = string.Join(",", qg.DataProvider.SelectedRefiners);
		}
		if (qg.DataProvider.SelectedProperties != null && qg.DataProvider.SelectedProperties.Length > 0)
		{
			keywordQuery.SelectProperties.AddRange(qg.DataProvider.SelectedProperties);
		}
		if (qg.DataProvider.HitHighlightedProperties != null && qg.DataProvider.HitHighlightedProperties.Length > 0)
		{
			keywordQuery.HitHighlightedProperties.AddRange(qg.DataProvider.HitHighlightedProperties);
		}
		if (!string.IsNullOrEmpty(initialQueryState.m))
		{
			keywordQuery.RankingModelId = initialQueryState.m;
		}
		else if (!string.IsNullOrEmpty(qg.DataProvider.FallbackRankingModelID))
		{
			keywordQuery.RankingModelId = qg.DataProvider.FallbackRankingModelID;
		}
		keywordQuery.EnableStemming = qg.DataProvider.EnableStemming;
		keywordQuery.EnablePhonetic = qg.DataProvider.EnablePhonetic;
		keywordQuery.EnableNicknames = qg.DataProvider.EnableNicknames;
		keywordQuery.TrimDuplicates = qg.DataProvider.TrimDuplicates;
		foreach (KeyValuePair<string, object> property in qg.DataProvider.Properties)
		{
			keywordQuery.KeywordQueryProperties_Client.SetQueryPropertyValue(property.Key, QueryUtility.Create(property.Key, property.Value));
		}
		if (qg.DataProvider.PersonalizedQuery && CurrentSearcherInfo != null)
		{
			keywordQuery.PersonalizationData = new QueryPersonalizationData(CurrentSearcherInfo.ProfileID);
		}
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			keywordQuery.ResultsUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + HttpContext.Current.Request.RawUrl;
		}
		keywordQuery.BypassResultTypes = qg.DataProvider.BypassResultTypes;
		if (initialQueryState.d > 0)
		{
			keywordQuery.TrimDuplicatesIncludeId = initialQueryState.d;
		}
		string text2 = qg.DataProvider.ClientType;
		if (string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(qg.DataProvider.QueryTemplate) && Regex.IsMatch(qg.DataProvider.QueryTemplate, "\\{searchboxquery\\}|\\[searchboxquery\\]", RegexOptions.IgnoreCase))
		{
			text2 = QueryLogClientType.UI.ToString();
		}
		keywordQuery.ClientType = text2;
		string clientFunction = qg.DataProvider.ClientFunction;
		if (!string.IsNullOrEmpty(clientFunction))
		{
			keywordQuery.Properties["ClientFunction"] = clientFunction;
		}
		string clientFunctionDetails = qg.DataProvider.ClientFunctionDetails;
		if (!string.IsNullOrEmpty(clientFunctionDetails))
		{
			keywordQuery.Properties["ClientFunctionDetails"] = clientFunctionDetails;
		}
		if (qg.DataProvider.RankRules != null && qg.DataProvider.RankRules.Count > 0)
		{
			foreach (RankRule rankRule in qg.DataProvider.RankRules)
			{
				if (rankRule != null)
				{
					ULS.SendTraceTag(1401176u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Adding reordering rule '{0}' '{1}' {2}", "<PII rr.matchType>", "<PII rr.matchValue>", rankRule.boost);
					keywordQuery.ReorderingRules.Add(rankRule.matchType, rankRule.matchValue, rankRule.boost);
				}
			}
		}
		keywordQuery.EnableInterleaving = qg.DataProvider.EnableInterleaving;
		if (initialQueryState.e > 0)
		{
			keywordQuery.EnableQueryRules = false;
		}
		else
		{
			keywordQuery.EnableQueryRules = qg.DataProvider.EnableQueryRules;
		}
		keywordQuery.ProcessBestBets = qg.DataProvider.ProcessBestBets;
		keywordQuery.UILanguage = Thread.CurrentThread.CurrentUICulture.LCID;
		keywordQuery.SummaryLength = qg.DataProvider.SummaryLength;
		keywordQuery.DesiredSnippetLength = qg.DataProvider.DesiredSnippetLength;
		keywordQuery.Properties["QuerySession"] = qg.DataProvider.SearchSessionID;
		keywordQuery.CollapseSpecification = qg.DataProvider.CollapseSpecification;
		keywordQuery.ProcessPersonalFavorites = qg.DataProvider.ProcessPersonalFavorites;
		keywordQuery.EnableOrderingHitHighlightedProperty = qg.DataProvider.EnableOrderingHitHighlightedProperty;
		keywordQuery.HitHighlightedMultivaluePropertyLimit = qg.DataProvider.HitHighlightedMultivaluePropertyLimit;
		keywordQuery.SafeQueryPropertiesTemplateUrl = qg.DataProvider.QueryPropertiesTemplateUrl;
		keywordQuery.IgnoreSafeQueryPropertiesTemplateUrl = string.IsNullOrWhiteSpace(keywordQuery.SafeQueryPropertiesTemplateUrl);
		if (States.ContainsKey("shipTrace") && (bool)States["shipTrace"])
		{
			keywordQuery.Properties["DebugMode"] = true;
		}
		keywordQuery.TimeZoneId = qg.DataProvider.TimeZoneId;
		return keywordQuery;
	}

	internal void FetchServiceAppSettings()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ScriptApplicationManager.FetchServiceAppSettings");
		try
		{
			if (userPref != null)
			{
				return;
			}
			try
			{
				userPref = UserPreference.GetUserPreference();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(823442u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Getting user preference failed: {0}", ex.GetType());
			}
			if (userPref == null)
			{
				return;
			}
			States["showSuggestions"] = userPref.IsSettingEnabled(UserPreference.Settings.ShowPrequerySuggestion);
			States["showPersonalResults"] = userPref.IsSettingEnabled(UserPreference.Settings.ShowPersonalSuggestions);
			States["openDocumentsInClient"] = userPref.IsSettingEnabled(UserPreference.Settings.OpenDocumentsInClient);
			if (userPref.QueryLanguages != null && userPref.QueryLanguages.Length > 0)
			{
				List<LanguagePreference> list = new List<LanguagePreference>(userPref.QueryLanguages.Length);
				int[] queryLanguages = userPref.QueryLanguages;
				foreach (int num in queryLanguages)
				{
					if (num > 0)
					{
						string queryLanguageDisplayName = SearchAdminUtils.GetQueryLanguageDisplayName(num);
						if (!string.IsNullOrEmpty(queryLanguageDisplayName))
						{
							LanguagePreference item = new LanguagePreference(num, queryLanguageDisplayName);
							list.Add(item);
						}
						else
						{
							ULS.SendTraceTag(3768772u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Skipping language: {0} because no label found for it", num);
						}
					}
				}
				States["languages"] = list;
				if (list.Count > 0)
				{
					defaultUserPreferenceLanguage = list[0].id;
					ULS.SendTraceTag(3768773u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Found {0} query languages", list.Count);
				}
				else
				{
					ULS.SendTraceTag(3768774u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "No defaultUserPreferenceLanguage found");
				}
			}
			else
			{
				ULS.SendTraceTag(3768775u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Retrieved zero query languages from user preferences");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static int GetQueryDateTimeCulture()
	{
		if (HttpContext.Current != null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb != null)
			{
				CultureInfo displayCulture = SearchCommon.GetDisplayCulture(contextWeb, contextWeb.CurrentUser);
				if (displayCulture != null)
				{
					return displayCulture.LCID;
				}
			}
		}
		return CultureInfo.CurrentCulture.LCID;
	}

	private static double GetTimeZoneOffsetSinceGMT()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SPTimeZone currentTimeZone = SearchCommon.GetCurrentTimeZone();
		if (currentTimeZone != null)
		{
			SPTimeZoneInformation information = currentTimeZone.Information;
			return (double)(-((SPTimeZoneInformation)(ref information)).Bias) / 60.0;
		}
		return 0.0;
	}

	private ScriptApplicationManager()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ScriptApplicationManager");
		try
		{
			if (HttpContext.Current == null)
			{
				return;
			}
			HttpRequest request = HttpContext.Current.Request;
			if (request.QueryString["st"] != null)
			{
				States["shipTrace"] = true;
			}
			if (SPContext.Current != null)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					InitSPWebDependentStates(web, States, out browserLanguage);
				}
			}
			InitHttpContextDependentStates(States);
			InitDefaultKeywordQueryProperties(States);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void InitDefaultKeywordQueryProperties(Dictionary<string, object> states)
	{
		KeywordQueryProperties keywordQueryProperties = new KeywordQueryProperties();
		if (keywordQueryProperties != null)
		{
			DefaultQueryProperties defaultQueryProperties = new DefaultQueryProperties();
			defaultQueryProperties.culture = keywordQueryProperties.Culture.LCID;
			defaultQueryProperties.uiLanguage = keywordQueryProperties.UILanguage;
			defaultQueryProperties.summaryLength = keywordQueryProperties.SummaryLength;
			defaultQueryProperties.desiredSnippetLength = keywordQueryProperties.DesiredSnippetLength;
			defaultQueryProperties.enableStemming = keywordQueryProperties.EnableStemming;
			defaultQueryProperties.enablePhonetic = keywordQueryProperties.EnablePhonetic;
			defaultQueryProperties.enableNicknames = keywordQueryProperties.EnableNicknames;
			defaultQueryProperties.trimDuplicates = keywordQueryProperties.TrimDuplicates;
			defaultQueryProperties.bypassResultTypes = keywordQueryProperties.BypassResultTypes;
			defaultQueryProperties.enableInterleaving = keywordQueryProperties.EnableInterleaving;
			defaultQueryProperties.enableQueryRules = keywordQueryProperties.EnableQueryRules;
			defaultQueryProperties.processBestBets = keywordQueryProperties.ProcessBestBets;
			defaultQueryProperties.enableOrderingHitHighlightedProperty = keywordQueryProperties.EnableOrderingHitHighlightedProperty;
			defaultQueryProperties.hitHighlightedMultivaluePropertyLimit = keywordQueryProperties.HitHighlightedMultivaluePropertyLimit;
			defaultQueryProperties.processPersonalFavorites = keywordQueryProperties.ProcessPersonalFavorites;
			states["defaultQueryProperties"] = defaultQueryProperties;
		}
	}

	internal static void InitHttpContextDependentStates(Dictionary<string, object> states)
	{
		states["showAdminDetails"] = ShouldUserSeeAdminDetails();
		states["defaultPagesListName"] = PageUtility.DefaultPagesListName;
		bool flag = SearchAdminUtils.IsSPFSKU();
		states["isSPFSKU"] = flag;
	}

	internal static void InitSPWebDependentStates(SPWeb web, Dictionary<string, object> states, out int browserLanguage)
	{
		browserLanguage = -1;
		if (web.CurrentUser != null)
		{
			SPLanguageCollection clientLanguages = web.CurrentUser.LanguageSettings.ClientLanguages;
			if (clientLanguages != null && ((SPBaseCollection)clientLanguages).Count > 0)
			{
				ULS.SendTraceTag(4261913u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ScriptApplicationManager: Using lcid {0} for browser language", clientLanguages[0].LCID);
				states["browserLanguage"] = clientLanguages[0].LCID;
				browserLanguage = clientLanguages[0].LCID;
			}
			else
			{
				ULS.SendTraceTag(4261914u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ScriptApplicationManager: Unable to find a browser language");
			}
		}
		else
		{
			ULS.SendTraceTag(4261915u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ScriptApplicationManager: Unable to determine the current user to determine a browser language");
		}
		states["webUILanguageName"] = GetWebUILanguage(web);
		states["webDefaultLanguageName"] = new CultureInfo((int)web.Language).Name;
		states["QueryDateTimeCulture"] = GetQueryDateTimeCulture();
		states["timeZoneOffsetInHours"] = GetTimeZoneOffsetSinceGMT();
		if (web.IsAppWeb)
		{
			states["contextUrl"] = web.NonHostHeaderUrl;
			ULS.SendTraceTag(2482840u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ScriptApplicationManager: The site is an appweb, using NonHostHeaderUrl");
		}
		else
		{
			states["contextUrl"] = web.Url;
			ULS.SendTraceTag(2482841u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ScriptApplicationManager: The site is a normal web, using regular Url");
		}
		states["contextTitle"] = GetDisplayTitle(web);
		List<LanguagePreference> list = new List<LanguagePreference>();
		int[] queryLanguages = SearchAdminUtils.QueryLanguages;
		foreach (int num in queryLanguages)
		{
			string queryLanguageDisplayName = SearchAdminUtils.GetQueryLanguageDisplayName(num);
			if (!string.IsNullOrEmpty(queryLanguageDisplayName))
			{
				list.Add(new LanguagePreference(num, queryLanguageDisplayName));
			}
		}
		states["supportedLanguages"] = list;
		states["navigationNodes"] = NavigationNode.CurrentNavigationCollection;
		if (!states.ContainsKey("webUILanguageDirectory"))
		{
			states.Add("webUILanguageDirectory", string.Empty);
		}
		states["webUILanguageDirectory"] = GetBestNameOfLanguageDirectory(web, (string)states["webUILanguageName"]);
	}

	internal static string GetBestNameOfLanguageDirectory(SPWeb web, string webUiLanguage)
	{
		string value = string.Empty;
		if (!string.IsNullOrEmpty(webUiLanguage))
		{
			value = webUiLanguage.Substring(0, webUiLanguage.IndexOf('-') + 1);
		}
		string text = string.Empty;
		try
		{
			foreach (string item in from SPLanguage language in (IEnumerable)web.RegionalSettings.InstalledLanguages
				select new CultureInfo(language.LCID).Name)
			{
				if (webUiLanguage.Equals(item, StringComparison.InvariantCultureIgnoreCase))
				{
					text = webUiLanguage;
					break;
				}
				if (item.StartsWith(value, StringComparison.InvariantCultureIgnoreCase))
				{
					text = item;
				}
				else if (string.IsNullOrEmpty(text))
				{
					text = item;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6295686u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ScriptApplicationManager.DetermineBestNameOfLanguageFile: Exception while checking for language files: {0}", ex.GetType());
		}
		return text;
	}

	private void EnsureMySiteUrl(Page page)
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return;
		}
		SPWeb web = SPContext.Current.Web;
		IPersonalPage val = (IPersonalPage)(object)((page is IPersonalPage) ? page : null);
		if ((web.WebTemplateId == 54 || web.WebTemplateId == 21) && !web.IsAppWeb && val != null)
		{
			if (val.PersonalSiteUrl == null)
			{
				ULS.SendTraceTag(2482842u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "EnsureMySiteUrl: PersonalSiteUrl of page <PII page.Title> is null!");
				return;
			}
			States["contextUrl"] = val.PersonalSiteUrl;
			States["contextTitle"] = GetDisplayTitle(web);
			ULS.SendTraceTag(2482843u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "EnsureMySiteUrl: Accessing PersonalSiteUrl of page <PII page.Title>");
		}
	}

	private static string GetDisplayTitle(SPWeb web)
	{
		if (!string.IsNullOrEmpty(web.Title))
		{
			return web.Title;
		}
		return WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_ThisSite_Label);
	}

	private static bool ShouldUserSeeAdminDetails()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I8
		if (HttpContext.Current != null)
		{
			if (!HttpContext.Current.Request.IsAuthenticated)
			{
				return false;
			}
			SPWeb web = SPContext.Current.Web;
			if (web != null && (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)4) || ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)524288) || ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)long.MaxValue)))
			{
				return true;
			}
			if (SPContext.Current.ContextPageInfo != null && (long?)((_003F?)SPContext.Current.ContextPageInfo.BasePermissions & 4) == 4)
			{
				return true;
			}
		}
		return false;
	}

	private static string GetWebUILanguage(SPWeb web)
	{
		if (web != null && web.Locale != null && SearchCommon.GetCurrentSiteProperty("Variation Group Id") != null)
		{
			return web.Locale.Name;
		}
		return Thread.CurrentThread.CurrentUICulture.Name;
	}

	private void SerializeToClient(object sender, EventArgs e)
	{
		if (HasPeopleQuery && CurrentSearcherInfo != null)
		{
			States["currentUserProfileId"] = CurrentSearcherInfo.ProfileID.ToString();
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string text = javaScriptSerializer.Serialize(States);
		string text2 = "\r\n            ExecuteOrDelayUntilScriptLoaded(\r\n                function() \r\n                {                    \r\n                    Srch.ScriptApplicationManager.get_current().states = " + text + ";\r\n                    Srch.U.trace(null, 'SerializeToClient', 'ScriptApplicationManager state initialized.');\r\n                }, 'Search.ClientControls.js');";
		if (!SPPageContentManager.IsStartupScriptRegistered((Page)sender, GetType(), "ScriptApplicationManager"))
		{
			SPPageContentManager.RegisterStartupScript((Page)sender, GetType(), "ScriptApplicationManager", text2);
		}
		ScriptLink.RegisterOnDemand((Page)sender, "Search.ClientControls.js", false);
	}

	private QueryGroup EnsureQueryGroup(string name)
	{
		QueryGroup value = null;
		if (!QueryGroups.TryGetValue(name, out value))
		{
			value = new QueryGroup(name);
			QueryGroups.Add(name, value);
		}
		return value;
	}

	internal int GetLanguage(QueryState qs, DataProviderScriptWebPart dp)
	{
		int num = -1;
		string text = string.Empty;
		if (num < 1 && dp != null && dp.FallbackLanguage > 0)
		{
			num = dp.FallbackLanguage;
			text = " from fallback language...";
		}
		if (num < 1 && qs.l > 0)
		{
			num = qs.l;
			text = " from query state...";
		}
		if (num < 1 && defaultUserPreferenceLanguage > 0)
		{
			num = defaultUserPreferenceLanguage;
			text = " from default user preference language...";
		}
		if (num < 1 && browserLanguage > 0)
		{
			num = browserLanguage;
			text = " from browser language...";
		}
		ULS.SendTraceTag(120902u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "GetLanguage::Setting query languge to '{0}'" + text, num);
		return num;
	}

	internal static List<ResultSort> GetSorts(QueryState qs, DataProviderScriptWebPart dp)
	{
		List<ResultSort> list = null;
		string output = "Not using explicit sort...";
		if (qs.o != null)
		{
			list = qs.o;
			output = "Using query state sorts...";
		}
		ComplexResultSort[] availableSorts = dp.AvailableSorts;
		if (list == null && availableSorts != null && availableSorts.Length > 0)
		{
			List<ResultSort> sorts = availableSorts[0].sorts;
			if (sorts != null)
			{
				list = sorts;
				output = "Using default available sorts...";
			}
		}
		if (list == null && dp.FallbackSort != null)
		{
			list = dp.FallbackSort;
			output = "Using fall back sorts...";
		}
		ULS.SendTraceTag(120903u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, output);
		return list;
	}

	internal List<RankRule> GetReorderingRules(QueryState qs, DataProviderScriptWebPart dp)
	{
		List<RankRule> result = null;
		string output = "Not using explicit reordering rules...";
		if (qs.x != null)
		{
			result = qs.x;
			output = "Using query state reordering rules...";
		}
		ULS.SendTraceTag(1401177u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, output);
		return result;
	}

	internal bool IsQueryStale(Page page)
	{
		if (!isQueryStale.HasValue)
		{
			isQueryStale = false;
			if (HttpContext.Current != null && page != null)
			{
				ULS.SendTraceTag(2404547u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "IsQueryStale::Checking to see if server side query is stale");
				string text = string.Empty;
				KeywordQueryReader instance = KeywordQueryReader.GetInstance(page);
				if (instance != null)
				{
					text = instance.Keywords;
					if (text == null)
					{
						text = string.Empty;
					}
				}
				string text2 = "SearchQuery";
				ULS.SendTraceTag(2404549u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, $"IsQueryStale::Looking for cookie with name '{text2}'");
				HttpCookie httpCookie = HttpContext.Current.Request.Cookies[text2];
				if (httpCookie != null)
				{
					string strA = SPHttpUtility.UrlKeyValueDecode(httpCookie.Value);
					ULS.SendTraceTag(2404550u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, $"IsQueryStale::Found search query cookie");
					if (string.Compare(strA, text, StringComparison.Ordinal) == 0)
					{
						ULS.SendTraceTag(2404551u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "IsQueryStale::Search query is stale.");
						isQueryStale = true;
					}
				}
				if (!isQueryStale.Value)
				{
					httpCookie = new HttpCookie(text2, SPHttpUtility.UrlKeyValueEncode(text));
					Uri contextUri = SPAlternateUrl.ContextUri;
					if (contextUri != null)
					{
						httpCookie.Path = contextUri.AbsolutePath;
					}
					ULS.SendTraceTag(2404552u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, string.Format("IsQueryStale::Setting search query cookie value and path '{0}'", "<PII cookie.Path>"));
					HttpContext.Current.Response.Cookies.Set(httpCookie);
				}
			}
		}
		return isQueryStale.Value;
	}
}
