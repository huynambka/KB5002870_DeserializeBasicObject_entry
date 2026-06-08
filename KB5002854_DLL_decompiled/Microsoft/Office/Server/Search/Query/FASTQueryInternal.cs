using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Schema;

namespace Microsoft.Office.Server.Search.Query;

internal class FASTQueryInternal : QueryInternal
{
	private SearchServiceApplication _SearchApp;

	private SearchServiceApplication searchApp;

	internal NameValueCollection searchConfig;

	public FASTQueryInternal(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)searchApp)
		{
			throw new ArgumentNullException("searchApp");
		}
		_SearchApp = searchApp;
		this.searchApp = _SearchApp;
	}

	internal SearchRequest CreateSearchRequest(QueryProperties queryproperties)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		DateTime now = DateTime.Now;
		if (!(queryproperties is KeywordQueryProperties keywordQueryProperties))
		{
			return new SearchRequest();
		}
		SearchRequest searchRequest = new SearchRequest();
		searchRequest.TrimDuplicatesOnProperty = keywordQueryProperties.TrimDuplicatesOnProperty;
		searchRequest.TrimDuplicatesKeepCount = keywordQueryProperties.TrimDuplicatesKeepCount;
		searchRequest.TrimDuplicates = keywordQueryProperties.TrimDuplicates;
		searchRequest.TrimDuplicatesIncludeId = keywordQueryProperties.TrimDuplicatesIncludeId;
		searchRequest.EnableFQL = keywordQueryProperties.EnableFQL;
		searchRequest.Hits = keywordQueryProperties.RowLimit;
		searchRequest.EnableStemming = keywordQueryProperties.EnableStemming;
		searchRequest.Refiners = keywordQueryProperties.Refiners;
		searchRequest.CustomRefinementIntervals = keywordQueryProperties.CustomRefinementIntervals;
		searchRequest.MaxShallowRefinementHits = keywordQueryProperties.MaxShallowRefinementHits;
		searchRequest.MaxSummaryLength = keywordQueryProperties.MaxSummaryLength;
		searchRequest.Offset = keywordQueryProperties.StartRow;
		searchRequest.ResubmitFlags = keywordQueryProperties.ResubmitFlags;
		searchRequest.SelectProperties = keywordQueryProperties.SelectProperties;
		searchRequest.Sid = keywordQueryProperties.Sid;
		searchRequest.Spellcheck = keywordQueryProperties.EnableSpellcheck;
		searchRequest.SimilarTo = keywordQueryProperties.SimilarTo;
		searchRequest.SimilarType = keywordQueryProperties.SimilarType;
		searchRequest.SortSimilar = keywordQueryProperties.SortSimilar;
		searchRequest.SortList = keywordQueryProperties.SortList;
		searchRequest.ContextGroupID = keywordQueryProperties.UserContextGroupID;
		searchRequest.UserContext = keywordQueryProperties.UserContextData;
		searchRequest.UrlZone = keywordQueryProperties.UrlZone;
		searchRequest.TimeZoneID = keywordQueryProperties.TimeZoneID;
		SearchRequest searchRequest2 = searchRequest;
		string text = keywordQueryProperties.QueryText;
		ULS.SendTraceTag(1701262180u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTQueryInternal::CreateSearchRequest--Query text from user is PII, url zone is '<name>'{0}'</name>", keywordQueryProperties.UrlZone);
		if (!keywordQueryProperties.EnableFQL && !string.IsNullOrEmpty(keywordQueryProperties.HiddenConstraints))
		{
			text = QueryUtil.CombineQueryTextAndHiddenConstraints(keywordQueryProperties.QueryText, keywordQueryProperties.HiddenConstraints);
			ULS.SendTraceTag(1718446129u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTQueryInternal::CreateSearchRequest--Query text with constraints appended.");
		}
		if ((SPPersistedObject)(object)searchApp != (SPPersistedObject)null && searchApp.FASTUserContextManagement != null && (int)keywordQueryProperties.UrlZone != 0)
		{
			string text2 = (string)searchApp.FASTUserContextManagement.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchAlternateAccessMapProperties);
			StringCollection stringCollection = AAMUtil.ParseAAMString(text2);
			ULS.SendTraceTag(1717922360u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTQueryInternal::CreateSearchRequest--Consider query side AAM based on mapped properties: '{0}' ", text2);
			searchRequest2.AlternateAccessMapProperties = stringCollection;
			if (AAMUtil.IsQueryWithAAMRestrictions(text, stringCollection))
			{
				text = HandleQueryAAM(text, stringCollection);
				ULS.SendTraceTag(1718695989u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTQueryInternal::CreateSearchRequest--New query after AMM mapping.");
			}
			else
			{
				ULS.SendTraceTag(1718695990u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTQueryInternal::CreateSearchRequest--No AAM mapping on query.");
			}
			keywordQueryProperties.RefinementFilters = HandleRefinementAAM(keywordQueryProperties.RefinementFilters, stringCollection);
		}
		searchRequest2.UserQuery = QueryUtil.ExtractScopeExpressions(text, out var scopes);
		if (scopes != null && scopes.Count > 0)
		{
			ULS.SendTraceTag(1718446130u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTQueryInternal::CreateSearchRequest--Extracted scopes list has '{0}' elements", scopes.Count);
			BuildFilterParameters(scopes, keywordQueryProperties.SiteId, out var fqlFilter, out var fullTextIndex);
			searchRequest2.Filter = fqlFilter;
			searchRequest2.FullTextIndex = fullTextIndex;
			ULS.SendTraceTag(1684878128u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTQueryInternal::CreateSearchRequest--Setting FQL filter, full text index '{0}'", searchRequest2.FullTextIndex);
		}
		else
		{
			ULS.SendTraceTag(1701983075u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTQueryInternal::CreateSearchRequest--No scope expressions extracted from query");
		}
		searchRequest2.IncludeRefinementResults = (keywordQueryProperties.ResultTypes & ResultType.RefinementResults) == ResultType.RefinementResults;
		searchRequest2.IncludeRelevantResults = (keywordQueryProperties.ResultTypes & ResultType.RelevantResults) == ResultType.RelevantResults;
		searchRequest2.IncludeSpecialTermResults = (keywordQueryProperties.ResultTypes & ResultType.SpecialTermResults) == ResultType.SpecialTermResults;
		if (keywordQueryProperties.RefinementFilters != null)
		{
			searchRequest2.RefinementFilters = new StringCollection();
			StringEnumerator enumerator = keywordQueryProperties.RefinementFilters.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					searchRequest2.RefinementFilters.Add(current);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		if (keywordQueryProperties.Culture != null)
		{
			SetLanguage(keywordQueryProperties.Culture, searchRequest2);
			SetLocale(keywordQueryProperties.Culture, searchRequest2);
		}
		if (KeywordInclusion.AllKeywords.Equals(keywordQueryProperties.KeywordInclusion))
		{
			searchRequest2.KeywordQueryMode = KeywordQuerySearchMode.KWALL;
		}
		else
		{
			searchRequest2.KeywordQueryMode = KeywordQuerySearchMode.KWANY;
		}
		TimeSpan timeSpan = DateTime.Now.Subtract(now);
		ULS.SendTraceTag(1701589875u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FASTQueryInternal::CreateSearchRequest--Creation time: {0}", timeSpan.TotalMilliseconds);
		return searchRequest2;
	}

	internal static string HandleQueryAAM(string fs14Query, StringCollection scAAM)
	{
		DateTime now = DateTime.Now;
		string result = AAMUtil.UpdateQueryAAMPropertyRestrictions(fs14Query, scAAM);
		DateTime now2 = DateTime.Now;
		TimeSpan timeSpan = now2 - now;
		ULS.SendTraceTag(1717922361u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTQueryInternal::HandleQueryAAM--Query side AAM: {0}", timeSpan.TotalMilliseconds);
		return result;
	}

	internal static StringCollection HandleRefinementAAM(StringCollection refinementTokens, StringCollection scAAM)
	{
		DateTime now = DateTime.Now;
		StringCollection result = AAMUtil.UpdateRefinementAAMPropertyRestrictions(refinementTokens, scAAM);
		DateTime now2 = DateTime.Now;
		TimeSpan timeSpan = now2 - now;
		ULS.SendTraceTag(1718903859u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTQueryInternal::HandleRefinementAAM--Refinement AAM: {0}", timeSpan.TotalMilliseconds);
		return result;
	}

	internal void BuildFilterParameters(List<string> queryTextScopes, Guid siteGuid, out string fqlFilter, out string fullTextIndex)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (queryTextScopes != null && queryTextScopes.Count > 0)
		{
			ScopeCache scopeCache = ScopeCache.GetScopeCache(searchApp);
			if (scopeCache != null)
			{
				IEnumerable<ScopeInformation> scopes = scopeCache.GetScopes(siteGuid);
				IEnumerable<ScopeInformation> sharedScopes = scopeCache.GetSharedScopes();
				VerifyExtractedScopesExists(queryTextScopes, scopes, sharedScopes);
				AddFilterToLists(list, list2, queryTextScopes, scopes);
				AddFilterToLists(list, list2, queryTextScopes, sharedScopes);
			}
			else
			{
				ULS.SendTraceTag(1684878129u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTQueryInternal::BuildFilterParameters--Unable to find filter values in scope cache for search service app {0}", searchApp);
			}
		}
		fqlFilter = QueryUtil.BuildFQLAndQuery(list);
		fullTextIndex = QueryUtil.GetValidatedFullTextIndex(list2);
	}

	internal static void VerifyExtractedScopesExists(List<string> extractedScopes, IEnumerable<ScopeInformation> siteScopes, IEnumerable<ScopeInformation> globalScopes)
	{
		if (extractedScopes == null)
		{
			return;
		}
		List<string> list = new List<string>();
		if (siteScopes != null)
		{
			foreach (ScopeInformation siteScope in siteScopes)
			{
				list.Add(siteScope.Name.ToUpperInvariant());
			}
		}
		if (globalScopes != null)
		{
			foreach (ScopeInformation globalScope in globalScopes)
			{
				list.Add(globalScope.Name.ToUpperInvariant());
			}
		}
		foreach (string extractedScope in extractedScopes)
		{
			if (!list.Contains(extractedScope.ToUpperInvariant()))
			{
				ULS.SendTraceTag(1701983076u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FASTQueryInternal::VerifyExtractedScopesExists--Extracted scope was not found in site or global scope list");
				throw new ScopeNotFoundException(extractedScope);
			}
		}
	}

	internal void ExecuteSearch(SearchRequest request, ResultTableCollection rtc)
	{
		if (rtc == null)
		{
			rtc = new ResultTableCollection();
		}
		ISearchGateway fASTSearchGateway = searchApp.FASTSearchGateway;
		SearchResult searchResult = fASTSearchGateway.Search(request);
		if (request.IncludeRelevantResults)
		{
			ResultTable resultTable = new ResultTable(searchResult.ItemsAsDataTable, ResultType.RelevantResults, searchResult.Hits, searchResult.DocCount, isTotalRowsExact: true, request.TimeZoneID);
			resultTable.TotalRowsIncludingDuplicates = searchResult.DocCountIncludingDuplicates;
			rtc.Add(resultTable);
		}
		if (request.IncludeRefinementResults)
		{
			ResultTable resultTable2 = new ResultTable(searchResult.RefinersAsDataTable, ResultType.RefinementResults, 0, 0, isTotalRowsExact: true, request.TimeZoneID);
			rtc.Add(resultTable2);
		}
		if (request.IncludeSpecialTermResults)
		{
			ResultTable resultTable3 = new ResultTable(searchResult.BestBetsAsDataTable, ResultType.SpecialTermResults, searchResult.BestBetsAsDataTable.Rows.Count, searchResult.BestBetsAsDataTable.Rows.Count, isTotalRowsExact: true, request.TimeZoneID);
			rtc.Add(resultTable3);
			ResultTable resultTable4 = new ResultTable(searchResult.VisualBestBetsAsDataTable, ResultType.VisualBestBetsResults, searchResult.VisualBestBetsAsDataTable.Rows.Count, searchResult.VisualBestBetsAsDataTable.Rows.Count, isTotalRowsExact: true, request.TimeZoneID);
			rtc.Add(resultTable4);
		}
		rtc.SpellingSuggestion = GetSpellingSuggestion(searchResult.SuggestionsAsDataTable, request.UserQuery);
		rtc.QueryModification = GetQueryModification(searchResult.ModificationsAsDataTable, request.UserQuery);
		ExtractKeywordDefinition(rtc, searchResult);
		rtc.DatabaseTime = (int)searchResult.TimeUsed;
	}

	internal static string GetSpellingSuggestion(DataTable suggestionTable, string origQuery)
	{
		return SubstituteQueryTerms(suggestionTable, origQuery, new int[2] { 4, 12 });
	}

	internal static string GetQueryModification(DataTable modificationTable, string origQuery)
	{
		return SubstituteQueryTerms(modificationTable, origQuery, new int[2] { 3, 11 });
	}

	internal static string SubstituteQueryTerms(DataTable dataTable, string origQuery, int[] termChangeMessageIdFilters)
	{
		if (dataTable == null || dataTable.Rows.Count < 1)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (DataRow row in dataTable.Rows)
		{
			int num = (int)row["MessageId"];
			foreach (int num2 in termChangeMessageIdFilters)
			{
				if (num2 == num)
				{
					string[] array = ParseTermRewrite((string)row["Custom"]);
					if (array != null && !dictionary.ContainsKey(array[0]))
					{
						dictionary.Add(array[0], array[1]);
					}
				}
			}
		}
		return QueryUtil.SubstituteQueryTerms(origQuery, dictionary);
	}

	internal static string[] ParseTermRewrite(string rewrite)
	{
		int num = rewrite.IndexOf("->", StringComparison.Ordinal);
		if (num > 0 && rewrite.Length >= num + 2)
		{
			return new string[2]
			{
				rewrite.Substring(0, num),
				rewrite.Substring(num + 2)
			};
		}
		return null;
	}

	private static void ExtractKeywordDefinition(ResultTableCollection rtc, SearchResult result)
	{
		if (result.KeywordDefinitionAsDataTable == null || result.KeywordDefinitionAsDataTable.Rows.Count < 1)
		{
			return;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (DataRow row in result.KeywordDefinitionAsDataTable.Rows)
		{
			text2 = ((!string.IsNullOrEmpty(text2)) ? (text2 + ";" + (row["Definition"] as string)) : (row["Definition"] as string));
			text = ((!string.IsNullOrEmpty(text)) ? (text + ";" + (row["Term"] as string)) : (row["Term"] as string));
		}
		KeywordInformation keywordInformation = new KeywordInformation();
		keywordInformation.Definition = text2;
		keywordInformation.Keyword = text;
		rtc.KeywordInformation = keywordInformation;
	}

	internal static string[] GetQueryTerms(string queryText)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(queryText))
		{
			list.Add(queryText);
		}
		return list.ToArray();
	}

	internal static void AddFilterToLists(List<string> fqlFilterList, List<string> fullTextIndexList, List<string> scopeExpressions, IEnumerable<ScopeInformation> scopes)
	{
		foreach (ScopeInformation scope in scopes)
		{
			if (scope.Name != null && scopeExpressions.Contains(scope.Name.ToLower(CultureInfo.InvariantCulture)))
			{
				if (!string.IsNullOrEmpty(scope.Filter))
				{
					SplitScopeFilter(scope.Filter, out var fqlFilter, out var fullTextIndex);
					ULS.SendTraceTag(1731290211u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTQueryInternal::AddFilterToList--Scope {0} translates to FQL filter '{1}' and full text index '{2}'", scope.Name, fqlFilter, "<PII index>");
					fqlFilterList.Add(fqlFilter);
					fullTextIndexList.Add(fullTextIndex);
				}
				else
				{
					ULS.SendTraceTag(1684878130u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTQueryInternal::AddFilterToList--No filter value for provided scope with name {0}", scope.Name);
				}
			}
		}
	}

	internal static void SplitScopeFilter(string scopeFilter, out string fqlFilter, out string fullTextIndex)
	{
		fqlFilter = string.Empty;
		fullTextIndex = string.Empty;
		if (string.IsNullOrEmpty(scopeFilter))
		{
			return;
		}
		if (scopeFilter.ToUpperInvariant().Contains("FULLTEXTINDEX="))
		{
			if (scopeFilter.StartsWith("FULLTEXTINDEX=", StringComparison.InvariantCultureIgnoreCase))
			{
				fullTextIndex = scopeFilter.Remove(0, "FULLTEXTINDEX=".Length);
				return;
			}
			int num = scopeFilter.ToUpperInvariant().IndexOf(",FULLTEXTINDEX=", StringComparison.InvariantCultureIgnoreCase);
			fqlFilter = scopeFilter.Substring(0, num);
			fullTextIndex = scopeFilter.Substring(num + "FULLTEXTINDEX=".Length + 1, scopeFilter.Length - "FULLTEXTINDEX=".Length - fqlFilter.Length - 1);
		}
		else
		{
			fqlFilter = scopeFilter;
		}
	}

	internal static void SetLanguage(CultureInfo CultInfo, SearchRequest searchRequest)
	{
		switch (CultInfo.LCID)
		{
		case 3076:
			searchRequest.Language = "zh-tw";
			break;
		case 5124:
			searchRequest.Language = "zh-tw";
			break;
		case 2052:
			searchRequest.Language = "zh-cn";
			break;
		case 4:
			searchRequest.Language = "zh-cn";
			break;
		case 4100:
			searchRequest.Language = "zh-cn";
			break;
		case 1028:
			searchRequest.Language = "zh-tw";
			break;
		case 31748:
			searchRequest.Language = "zh-tw";
			break;
		default:
			searchRequest.Language = CultInfo.TwoLetterISOLanguageName;
			break;
		}
	}

	internal static void SetLocale(CultureInfo CultInfo, SearchRequest searchRequest)
	{
		searchRequest.Locale = CultInfo.ThreeLetterISOLanguageName;
	}

	public override ResultTableCollection Execute(QueryProperties props)
	{
		QueryProperties queryProperties = props;
		DateTime now = DateTime.Now;
		ResultTableCollection resultTableCollection = new ResultTableCollection();
		try
		{
			SearchRequest request = CreateSearchRequest(queryProperties);
			ExecuteSearch(request, resultTableCollection);
		}
		catch (InvalidPropertyException ex)
		{
			ULS.SendTraceTag(1731488049u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FASTQueryInternal::Execute--Invalid Property Exception when trying to search FAST backend: {0}", ex.GetType());
			throw;
		}
		catch (QueryMalformedException ex2)
		{
			ULS.SendTraceTag(1731488050u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTQueryInternal::Execute--Query Malformed Exception when trying to search FAST backend: {0}", ex2.GetType());
			throw;
		}
		catch (TooComplexQueryException ex3)
		{
			ULS.SendTraceTag(1731488051u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTQueryInternal::Execute--Too Complex Exception when trying to search FAST backend: {0}", ex3.GetType());
			throw;
		}
		catch (SearchServiceNotFoundException ex4)
		{
			ULS.SendTraceTag(1731488052u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FASTQueryInternal::Execute--Search Service Not Found Exception when trying to search FAST backend: {0}", ex4.GetType());
			throw;
		}
		catch (ScopeNotFoundException ex5)
		{
			ULS.SendTraceTag(1731488053u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FASTQueryInternal::Execute--Scope Not Found Exception when trying to search FAST backend: {0}", ex5.GetType());
			throw;
		}
		catch (FASTSearchQueryException ex6)
		{
			ULS.SendTraceTag(1731488054u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FASTQueryInternal::Execute--FAST Search Query Exception when trying to search FAST backend: {0}", ex6.GetType());
			throw;
		}
		catch (Exception ex7)
		{
			ULS.SendExceptionTag(1684878131u, ULSCat.msoulscat_SEARCH_Query, ex7, "FASTQueryInternal::Execute--Unexpected exception {0} trying to search for <name>'{1}'</name> with FAST backend: {2}", ex7.GetType(), "<PII query>", ex7.StackTrace);
			throw new FASTSearchQueryException("Unexpected exception searching against FAST Search engine " + ex7.Message);
		}
		resultTableCollection.IgnoredNoiseWords = new string[0];
		resultTableCollection.QueryTerms = GetQueryTerms(queryProperties.QueryText);
		DateTime now2 = DateTime.Now;
		TimeSpan timeSpan = now2 - now;
		resultTableCollection.QueryProcessingTime = (int)timeSpan.TotalMilliseconds;
		resultTableCollection.ElapsedTime = (int)timeSpan.TotalMilliseconds;
		ULS.SendTraceTag(1701262182u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FASTQueryInternal::Execute--Elapsed Time: {0}", timeSpan.TotalMilliseconds);
		return resultTableCollection;
	}

	public override ResultTableCollection Execute()
	{
		throw new NotSupportedException();
	}

	public override QueryProperties CreateQueryProperties()
	{
		return new KeywordQueryProperties();
	}

	public override int IsUrlMappingCached(Guid subscriptionId, SPUrlZone zone)
	{
		throw new NotSupportedException();
	}

	public override int IsUrlMappingCachedWithHash(Guid subscriptionId, SPUrlZone zone, string hash)
	{
		throw new NotSupportedException();
	}

	public override PropertyInformation[] GetProperties(QueryProperties properties)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		IList list = new List<PropertyInformation>();
		if (properties == null || searchApp.FASTAdminProxy == null)
		{
			return ConvertCollectionToArray(list);
		}
		SchemaContext schemaContext = searchApp.FASTAdminProxy.SchemaContext;
		if (schemaContext == null)
		{
			return ConvertCollectionToArray(list);
		}
		try
		{
			foreach (ManagedProperty item in (IEnumerable<ManagedProperty>)schemaContext.Schema.AllManagedProperties)
			{
				PropertyInformation value = new PropertyInformation(item.Name, item.Description, QueryUtil.GetSystemTypeFromManagedType(item.Type), (int)item.SummaryType != 0, item.Queryable, (int)item.SortableType == 1, item.RefinementEnabled);
				list.Add(value);
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Unable to retrieve FAST schema context -- Exception: {0}", new object[1] { ex.Message });
			ULS.SendExceptionTag(1684878132u, ULSCatBase.msoulscat_Unknown, ex, output);
			throw;
		}
		return ConvertCollectionToArray(list);
	}

	private static PropertyInformation[] ConvertCollectionToArray(IList piList)
	{
		PropertyInformation[] array = new PropertyInformation[piList.Count];
		piList.CopyTo(array, 0);
		return array;
	}
}
