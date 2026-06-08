using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.ServiceProcess;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "SearchService", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{1DBA45DD-4E29-4975-82EB-51A4ABF22707}")]
internal sealed class SearchService
{
	internal const string DefaultQuerytext = null;

	internal const string DefaultSelectSources = null;

	internal const string DefaultQueryTemplate = null;

	internal const bool DefaultEnableInterleaving = true;

	internal const string DefaultRankingModelId = null;

	internal const int DefaultStartRow = 0;

	internal const int DefaultRowLimit = 10;

	internal const int DefaultRowsPerPage = 0;

	internal const string DefaultSelectProperties = null;

	internal const int DefaultCulture = -1;

	internal const string DefaultRefinementFilters = null;

	internal const string DefaultRefiners = null;

	internal const string DefaultHiddenConstraints = null;

	internal const string DefaultSortList = null;

	internal const bool DefaultEnableStemming = true;

	internal const bool DefaultTrimDuplicates = true;

	internal const int DefaultTimeout = 15000;

	internal const bool DefaultEnableNicknames = false;

	internal const bool DefaultEnablePhonetic = false;

	internal const bool DefaultEnableFQL = false;

	internal const string DefaultHitHighlightedProperties = null;

	internal const bool DefaultBypassResultTypes = true;

	internal const bool DefaultProcessBestBets = true;

	internal const bool DefaultProcessPersonalFavorites = true;

	internal const string DefaultClientType = null;

	internal const string DefaultResultsUrl = null;

	internal const string DefaultQueryTag = null;

	internal const long DefaultTrimDuplicatesIncludeId = 0L;

	internal const int DefaultTotalRowsExactMinimum = 0;

	internal const string DefaultImpressionId = null;

	internal const string DefaultProperties = null;

	internal const bool DefaultEnableQueryRules = true;

	internal const int DefaultSummaryLength = 180;

	internal const int DefaultMaxSnippetLength = 180;

	internal const int DefaultDesiredSnippetLength = 90;

	internal const int DefaultUILanguage = -1;

	internal const int DefaultBlockDedupeMode = 3;

	internal const bool DefaultGenerateBlockRankLog = false;

	internal const bool DefaultEnableSorting = true;

	internal const string DefaultCollapseSpecification = null;

	internal const bool DefaultEnableOrderingHitHighlightedProperty = false;

	internal const int DefaultHitHighlightedMultivaluePropertyLimit = -1;

	private const int DefaultNumberOfQuerySuggestions = 5;

	private const int DefaultNumberOfResultSuggestions = 5;

	private const bool DefaultPreQuerySuggestions = false;

	private const bool DefaultHitHighlighting = true;

	private const bool DefaultCapitalizeFirstLetters = false;

	private const bool DefaultShowPeopleNameSuggestions = false;

	private const bool DefaultfPrefixMatchAllTerms = false;

	private const string DefaultSourceid = null;

	private const int DefaultCursorPosition = -1;

	internal const string DefaultPageInfo = null;

	internal const string DefaultClickType = null;

	internal const int DefaultBlockType = -1;

	internal const string DefaultClickedResultId = null;

	internal const int DefaultSubResultIndex = 0;

	internal const string DefaultImmediacySourceId = null;

	internal const string DefaultImmediacyQueryString = null;

	internal const string DefaultImmediacyTitle = null;

	internal const string DefaultImmediacyUrl = null;

	internal const int DefaultTimeZoneId = -1;

	internal const int DefaultUseOLSQuery = 0;

	internal const string DefaultOLSQuerySession = null;

	internal const bool DefaultZeroTermSuggestions = false;

	private static readonly Guid SNAP_OLSQuery = new Guid("58195AAE-E978-4E0A-A303-C6DD848550F8");

	[ClientCallableMethod(RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	public SearchService()
	{
	}

	[ClientCallableMethod(Name = "query", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SearchResult Query(string querytext = null, string queryTemplate = null, bool enableInterleaving = true, Guid sourceId = default(Guid), string rankingModelId = null, int startRow = 0, int rowLimit = 10, int rowsPerPage = 0, string selectProperties = null, int culture = -1, string refinementFilters = null, string refiners = null, string hiddenConstraints = null, string sortList = null, bool enableStemming = true, bool trimDuplicates = true, int timeout = 15000, bool enableNicknames = false, bool enablePhonetic = false, bool enableFQL = false, string hitHighlightedProperties = null, bool bypassResultTypes = true, bool processBestBets = true, string clientType = null, Guid personalizationData = default(Guid), string resultsUrl = null, string queryTag = null, long trimDuplicatesIncludeId = 0L, int totalRowsExactMinimum = 0, string impressionId = null, string properties = null, bool enableQueryRules = true, int summaryLength = 180, int maxSnippetLength = 180, int desiredSnippetLength = 90, int uiLanguage = -1, int blockDedupeMode = 3, bool generateBlockRankLog = false, bool enableSorting = true, string collapseSpecification = null, bool processPersonalFavorites = true, bool enableOrderingHitHighlightedProperty = false, int hitHighlightedMultivaluePropertyLimit = -1, string queryTemplatePropertiesUrl = null, int timeZoneId = -1, int useOLSQuery = 0, string OLSQuerySession = null)
	{
		return ExecuteQuery(delegate(KeywordQuery query)
		{
			query.Initialize(querytext, queryTemplate, enableInterleaving, sourceId, rankingModelId, startRow, rowLimit, rowsPerPage, selectProperties, culture, refinementFilters, refiners, hiddenConstraints, sortList, enableStemming, trimDuplicates, timeout, enableNicknames, enablePhonetic, enableFQL, hitHighlightedProperties, bypassResultTypes, processBestBets, clientType, personalizationData, resultsUrl, queryTag, trimDuplicatesIncludeId, totalRowsExactMinimum, impressionId, properties, enableQueryRules, summaryLength, maxSnippetLength, desiredSnippetLength, uiLanguage, blockDedupeMode, generateBlockRankLog, enableSorting, collapseSpecification, processPersonalFavorites, enableOrderingHitHighlightedProperty, hitHighlightedMultivaluePropertyLimit, queryTemplatePropertiesUrl, timeZoneId, useOLSQuery, OLSQuerySession);
		});
	}

	[ClientCallableMethod(Name = "postquery", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SearchResult ComplexQuery(SearchRequest request)
	{
		return ExecuteQuery(delegate(KeywordQuery query)
		{
			query.Initialize(request);
		});
	}

	[ClientCallableMethod(Name = "suggest", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal QuerySuggestionResults Suggest(string querytext = null, int iNumberOfQuerySuggestions = 5, int iNumberOfResultSuggestions = 5, bool fPreQuerySuggestions = false, bool fHitHighlighting = true, bool fCapitalizeFirstLetters = false, int culture = -1, bool enableStemming = true, bool showPeopleNameSuggestions = false, bool enableQueryRules = true, bool fPrefixMatchAllTerms = false, string sourceId = null, string clientType = null, int useOLSQuery = 0, string OLSQuerySession = null, bool zeroTermSuggestions = false)
	{
		Action<KeywordQuery> initializer = delegate(KeywordQuery query)
		{
			query.Initialize(querytext, culture, enableStemming, showPeopleNameSuggestions, sourceId, clientType, useOLSQuery, OLSQuerySession);
		};
		Func<KeywordQuery, QuerySuggestionResults> executor = delegate(KeywordQuery query)
		{
			if (iNumberOfQuerySuggestions < 0)
			{
				throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTInvalidParameterInput), new object[1] { "iNumberOfQuerySuggestions" }));
			}
			if (iNumberOfResultSuggestions < 0)
			{
				throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTInvalidParameterInput), new object[1] { "iNumberOfResultSuggestions" }));
			}
			if (zeroTermSuggestions)
			{
				return query.GetZeroTermsQuerySuggestionsWithResults(iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fCapitalizeFirstLetters);
			}
			if (!SPKillSwitch.IsActivated(SNAP_OLSQuery, "3/17/2016", "SNAP_CRAWL"))
			{
				if (query.UseOLSQuery > 0)
				{
					OLSQueryExecutor oLSQueryExecutor = new OLSQueryExecutor(echo: false);
					return oLSQueryExecutor.ExecuteQuerySuggestions(query, query.OLSQuerySession);
				}
				return query.GetQuerySuggestionsWithResults(iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms);
			}
			return query.GetQuerySuggestionsWithResults(iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms);
		};
		return Execute(initializer, executor);
	}

	[ClientCallableMethod(Name = "autocompletions", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal QueryAutoCompletionResults AutoCompletions(string querytext = null, string sources = null, int numberOfCompletions = 5, int cursorPosition = -1)
	{
		Action<KeywordQuery> initializer = delegate(KeywordQuery query)
		{
			query.Initialize(querytext, -1, enableStemming: true, showPeopleNameSuggestions: true);
		};
		Func<KeywordQuery, QueryAutoCompletionResults> executor = delegate(KeywordQuery query)
		{
			if (numberOfCompletions < 0)
			{
				throw new KeywordQueryInitializerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTInvalidParameterInput), new object[1] { "numberOfCompletions" }));
			}
			return query.GetQueryCompletions(numberOfCompletions, sources, cursorPosition);
		};
		return Execute(initializer, executor);
	}

	[ClientCallableMethod(Name = "resultspageaddress", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal string GetResultsPageAddress()
	{
		string empty = string.Empty;
		try
		{
			if (SearchCommon.GetSPSiteSubscriptionSetting("SRCH_SB_SET") is SharedSearchBoxSettings { ShowNavigation: false, ResultsPageAddress: var resultsPageAddress })
			{
				return resultsPageAddress;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4588253u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching tenant properties failed. Exception: {0} ", Logs.ExceptionInfo(ex));
		}
		try
		{
			SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
			{
				SearchServiceApplicationInfo cachedSearchServiceApplicationInfo = searchServiceApplicationProxy.GetCachedSearchServiceApplicationInfo();
				if (cachedSearchServiceApplicationInfo != null)
				{
					string sharedSearchBoxSettings2 = cachedSearchServiceApplicationInfo.SharedSearchBoxSettings;
					SharedSearchBoxSettings sharedSearchBoxSettings3 = SharedSearchBoxSettings.Deserialize(sharedSearchBoxSettings2);
					if (sharedSearchBoxSettings3 != null && !sharedSearchBoxSettings3.ShowNavigation)
					{
						return sharedSearchBoxSettings3.ResultsPageAddress;
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4588254u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.Unexpected, "Fetching app info failed. Exception: {0}", Logs.ExceptionInfo(ex2));
		}
		return empty;
	}

	[ClientCallableMethod(Name = "searchcenterurl", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal string GetSearchCenterUrl()
	{
		return SearchCommon.GetSearchCenterUrl();
	}

	[ClientCallableMethod(Name = "RecordPageClick", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void RecordPageClick(string pageInfo = null, string clickType = null, int blockType = -1, string clickedResultId = null, int subResultIndex = 0, string immediacySourceId = null, string immediacyQueryString = null, string immediacyTitle = null, string immediacyUrl = null)
	{
		ThrowIfNullOrEmpty(pageInfo, "pageInfo");
		ThrowIfNullOrEmpty(clickType, "clickType");
		ThrowIfNullOrEmpty(clickedResultId, "clickedResultId");
		SearchExecutor searchExecutor = new SearchExecutor();
		searchExecutor.RecordPageClick(pageInfo, clickType, blockType, clickedResultId, subResultIndex, immediacySourceId, immediacyQueryString, immediacyTitle, immediacyUrl);
	}

	[ClientCallableMethod(Name = "export", RequiredRight = ResourceRight.None, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal string ExportQueryLogs(string userName, DateTime startTime)
	{
		try
		{
			if (!SPTenantAdmin.IsCurrentUserTenantAdministrator())
			{
				throw new UnauthorizedAccessException("Unauthorized: The caller is not an admin.");
			}
			ULS.SendTraceTag(36815712u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchService.ExportQueryLogs:user:<name>{0}</name>, startTime:{1}", userName, startTime.ToString());
			ThrowIfNullOrEmpty(userName, "userName");
			KeywordQuery keywordQuery = new KeywordQuery();
			return keywordQuery.ExportQueryLogs(userName, startTime);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36815713u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchService.ExportQueryLogs:Exception:<name>{0}</name>", ex.ToString());
			throw;
		}
	}

	private static void ThrowIfNullOrEmpty(string parameter, string parameterName)
	{
		if (string.IsNullOrEmpty(parameter))
		{
			throw new SearchServiceException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTInvalidParameterInput), new object[1] { parameterName }), HttpStatusCode.BadRequest);
		}
	}

	private SearchResult ExecuteQuery(Action<KeywordQuery> initializer)
	{
		Func<KeywordQuery, SearchResult> executor = delegate(KeywordQuery query)
		{
			if (!SPKillSwitch.IsActivated(SNAP_OLSQuery, "3/17/2016", "SNAP_CRAWL"))
			{
				if (query.UseOLSQuery > 0 || OLSQueryExecutor.OnRouteFlight(query.ClientType))
				{
					ULS.SendTraceTag(19981377u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchService::ExecuteQuery (OLSQueryExecutor) only OLS: {0}, clientType : {1}, StartRow : {2}, RowLimit {3}, RowsPerPage : {4}", query.UseOLSQuery, query.ClientType, query.StartRow, query.RowLimit, query.RowsPerPage);
					OLSQueryExecutor oLSQueryExecutor = new OLSQueryExecutor(echo: false);
					return oLSQueryExecutor.ExecuteQuery(query, query.OLSQuerySession);
				}
				SearchExecutor searchExecutor = new SearchExecutor();
				ResultTableCollection resultTableCollection = searchExecutor.ExecuteQuery_Client(query);
				if (OLSQueryExecutor.OnEchoFlight(query.ClientType))
				{
					if (resultTableCollection.Properties.ContainsKey("CorrelationId"))
					{
						query.OLSQuerySession = resultTableCollection.Properties["CorrelationId"].ToString();
					}
					ULS.SendTraceTag(23978517u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchService::ExecuteQuery (OLSQueryExecutor) fork thread to echo to OLS: {0}, clientType : {1}, StartRow : {2}, RowLimit {3}, RowsPerPage : {4}", query.UseOLSQuery, query.ClientType, query.StartRow, query.RowLimit, query.RowsPerPage);
					OLSQueryExecutor.ExecuteParallelEchoQuery(query, SPServiceContext.Current, ExecutionContext.Capture());
				}
				return ResultMapper.Map(resultTableCollection);
			}
			SearchExecutor searchExecutor2 = new SearchExecutor();
			ResultTableCollection result = searchExecutor2.ExecuteQuery_Client(query);
			return ResultMapper.Map(result);
		};
		return Execute(initializer, executor);
	}

	private T Execute<T>(Action<KeywordQuery> initializer, Func<KeywordQuery, T> executor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		KeywordQuery keywordQuery = null;
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)137438953472L);
		try
		{
			if (SPContext.Current == null)
			{
				ULS.SendTraceTag(837473u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "SPContext.Current is null in SearchService.ExecuteQuery method.");
				throw new SearchServiceException(HttpStatusCode.NotFound);
			}
			keywordQuery = new KeywordQuery(SPContext.Current.Site);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		try
		{
			using (keywordQuery)
			{
				initializer(keywordQuery);
				return executor(keywordQuery);
			}
		}
		catch (KeywordQueryInitializerException ex)
		{
			ULS.SendTraceTag(837474u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "KeywordQueryInitializerException caught in SearchService.Execute method. Exception: {0}", Logs.ExceptionInfo((Exception)ex));
			throw new SearchServiceException(ex.Message, HttpStatusCode.BadRequest);
		}
		catch (ResultMapperException ex2)
		{
			ULS.SendTraceTag(837475u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultMapperException caught in SearchService.Execute method. Exception: {0}", Logs.ExceptionInfo((Exception)ex2));
			throw new SearchServiceException(StringResourceManager.GetString(LocStringId.IBRESTUnknownFailure), HttpStatusCode.InternalServerError, ex2);
		}
		catch (InvalidPropertyException ex3)
		{
			ULS.SendTraceTag(1709852u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "InvalidPropertyException caught in SearchService.Execute method. Exception: {0}", Logs.ExceptionInfo((Exception)ex3));
			throw new SearchServiceException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.IBRESTInvalidParameterInput), new object[1] { ex3.Property }), HttpStatusCode.BadRequest, ex3);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(837504u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception caught in SearchService.Execute method. Exception: {0}", Logs.ExceptionInfo(ex4));
			string message = ((!(ex4 is AllNoiseQueryException) && !(ex4 is SearchServiceNotFoundException) && !(ex4 is QueryMalformedException) && !(ex4 is ScopeNotFoundException) && !(ex4 is QueryContainsOnlyExcludedTermsException) && !(ex4 is RankingModelNotFoundException) && !(ex4 is UnSupportedTopologyException) && !(ex4 is System.ServiceProcess.TimeoutException) && !(ex4 is FASTSearchQueryException) && !(ex4 is PartitionOptionsMismatchException) && !(ex4 is SearchApplicationIsExtendedConnectorException) && !(ex4 is TooComplexQueryException) && !(ex4 is QueryThrottledException) && !(ex4 is QueryTransformInvalidPropertyException) && !(ex4 is UnauthorizedAccessException) && !(ex4 is ArgumentOutOfRangeException) && !(ex4 is SPException) && !(ex4 is SerializationException) && !(ex4 is FileNotFoundException) && !(ex4 is ArgumentException) && !(ex4 is ApplicationSpecificException)) ? StringResourceManager.GetString(LocStringId.IBRESTUnknownFailure) : ex4.Message);
			if (ex4 is ApplicationSpecificException ex5)
			{
				throw new SearchServiceException(message, HttpStatusCode.InternalServerError, ex4, (int)ex5.ErrorCode);
			}
			throw new SearchServiceException(message, HttpStatusCode.InternalServerError, ex4);
		}
	}
}
