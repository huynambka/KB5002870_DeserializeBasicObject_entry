using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal class IndexedListQueryExecutionContext
{
	internal delegate Exception QueryExecutionCallback(string listCamlQuery, FieldIndexRef indexUsed, bool isPartialResultsFallback, IndexedListQueryExecutionContext context);

	internal const int ERROR_IS_JOIN_PATH = -2147024749;

	internal const string FallbackPanelBeginHTML = "<table cellpadding='2' cellspacing='0' width='100%' class='ms-informationbar s4-status-s3 ms-status-msg ms-status-yellow' style='margin-bottom: 5px;' border='0'><tbody><tr><td>";

	internal const string FallbackPanelBeginText = "<DIV><STRONG>";

	internal const string FallbackPanelEndText = "</STRONG></DIV>";

	internal const string FallbackPanelEndHTML = "</td></tr></tbody></table>";

	private Exception queryExecutionException;

	private IndexedQueryCollection applicableIndexedQueriesCache = new IndexedQueryCollection();

	private SPList contextList;

	private SPWeb contextWeb;

	private QueryClauseCollection originalOrderedClauses;

	private QueryClauseCollection originalOrderedWithIndexClauses;

	private ParsedCamlQuery contextParsedQueryShared;

	private bool skipRedundantIndexedQueries = true;

	private int partialResultsLowerLimitId = -1;

	private NameValueCollection unusedIndexedFields = new NameValueCollection();

	private NameValueCollection usedIndexedInClauseFields = new NameValueCollection();

	private NameValueCollection unsuccessfulIndexedFields = new NameValueCollection();

	private FieldIndexRef indexUsed = FieldIndexRef.NoIndex;

	private string contextOriginalCamlQuery;

	private string contextCurrentCamlQuery = string.Empty;

	private SPViewScope contextQueryScope = (SPViewScope)2;

	private QueryExecutionCallback queryExecutionCallback;

	private int skippedQueryCount;

	public Exception LastQueryExecutionException => queryExecutionException;

	public IndexedQueryCollection ApplicableIndexedQueries => applicableIndexedQueriesCache;

	public SPList List => contextList;

	public SPWeb Web => contextWeb;

	public ParsedCamlQuery ParsedQuery => contextParsedQueryShared;

	internal bool ReturningPartialResults => PartialResultsLowerLimitId > -1;

	internal bool SkipRedundantIndexedQueries => skipRedundantIndexedQueries;

	internal int PartialResultsLowerLimitId => partialResultsLowerLimitId;

	public NameValueCollection UnusedIndexedFields => unusedIndexedFields;

	public NameValueCollection UsedIndexedInClauseFields => usedIndexedInClauseFields;

	public NameValueCollection UnsuccessfulIndexedFields => unsuccessfulIndexedFields;

	internal FieldIndexRef IndexUsed => indexUsed;

	public string OriginalCamlQuery => contextOriginalCamlQuery;

	public string CurrentCamlQuery => contextCurrentCamlQuery;

	public SPViewScope ListQueryScope => contextQueryScope;

	private bool HasCurrentLargeListException => IsLargeListException(LastQueryExecutionException);

	private IndexedListQueryExecutionContext()
	{
	}//IL_0052: Unknown result type (might be due to invalid IL or missing references)


	private IndexedListQueryExecutionContext(SPWeb web, SPList list, string originalCamlQuery, ParsedCamlQuery parsedCamlQuery, SPViewScope listQueryScope, QueryExecutionCallback callbackForQueryExecution)
		: this(web, list, originalCamlQuery, parsedCamlQuery, listQueryScope, callbackForQueryExecution, skipRedundantQueries: true)
	{
	}//IL_0006: Unknown result type (might be due to invalid IL or missing references)


	private IndexedListQueryExecutionContext(SPWeb web, SPList list, string originalCamlQuery, ParsedCamlQuery parsedCamlQuery, SPViewScope listQueryScope, QueryExecutionCallback callbackForQueryExecution, bool skipRedundantQueries)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		contextWeb = web;
		contextList = list;
		contextOriginalCamlQuery = originalCamlQuery;
		contextParsedQueryShared = parsedCamlQuery;
		originalOrderedClauses = ((contextParsedQueryShared == null) ? new QueryClauseCollection() : contextParsedQueryShared.AllAndedClauses);
		originalOrderedWithIndexClauses = ((contextParsedQueryShared == null) ? new QueryClauseCollection() : contextParsedQueryShared.AllAndedWithIndexClauses);
		skipRedundantIndexedQueries = skipRedundantQueries;
		contextQueryScope = listQueryScope;
		queryExecutionCallback = callbackForQueryExecution;
	}

	internal static IndexedListQueryExecutionContext ExecuteListQueryWithRetryAndFallback(SPWeb web, SPList list, string listCamlQuery, SPViewScope listQueryScope, QueryExecutionCallback callbackForQueryExecution)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return ExecuteListQueryInternal(web, list, listCamlQuery, new ParsedCamlQuery(listCamlQuery), listQueryScope, callbackForQueryExecution);
	}

	internal static IndexedListQueryExecutionContext ExecuteListQueryWithRetryAndFallback(SPWeb web, SPList list, ParsedCamlQuery parsedCamlQuery, SPViewScope listQueryScope, QueryExecutionCallback callbackForQueryExecution)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return ExecuteListQueryInternal(web, list, parsedCamlQuery.GenerateCamlXml(), parsedCamlQuery, listQueryScope, callbackForQueryExecution);
	}

	private static IndexedListQueryExecutionContext ExecuteListQueryInternal(SPWeb web, SPList list, string originalCamlQuery, ParsedCamlQuery parsedCamlQuery, SPViewScope listQueryScope, QueryExecutionCallback callbackForQueryExecution)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		IndexedListQueryExecutionContext indexedListQueryExecutionContext = new IndexedListQueryExecutionContext(web, list, originalCamlQuery, parsedCamlQuery, listQueryScope, callbackForQueryExecution);
		indexedListQueryExecutionContext.RunIndexedAndFallbackQueries();
		return indexedListQueryExecutionContext;
	}

	public static IndexedListQueryExecutionContext GenerateFallbackRecoverySuggestionInfo(SPWeb web, SPList list, ParsedCamlQuery parsedCamlQuery, SPViewScope listQueryScope)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		IndexedListQueryExecutionContext indexedListQueryExecutionContext = new IndexedListQueryExecutionContext(web, list, parsedCamlQuery.GenerateCamlXml(), parsedCamlQuery, listQueryScope, null);
		indexedListQueryExecutionContext.GenerateFallbackRecoverySuggestionInfoDetails();
		return indexedListQueryExecutionContext;
	}

	internal static bool IsLargeListException(Exception exception)
	{
		SPQueryThrottledException ex = (SPQueryThrottledException)(object)((exception is SPQueryThrottledException) ? exception : null);
		if (ex != null)
		{
			return -2147024749 != ((SPException)ex).ErrorCode;
		}
		return false;
	}

	private void RunIndexedAndFallbackQueries()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between I4 and Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between I4 and Unknown
		bool flag = false;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			bool? flag2 = SPRequestParameterUtility.TryGetValue<bool?>(current.Request, "ForceSkip");
			if (flag2.HasValue)
			{
				flag = true;
				skipRedundantIndexedQueries = flag2.Value;
			}
		}
		SPMonitoredScope val = new SPMonitoredScope("Throttling Error Recovery" + (flag ? (":ForceSkip=" + skipRedundantIndexedQueries) : string.Empty), 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			IndexedQuery indexedFallbackQueryCandidate = null;
			if (2 == (int)ListQueryScope)
			{
				CalculateApplicableIndexedQueries();
				indexedFallbackQueryCandidate = RetryIndexedQueries();
			}
			if (HasCurrentLargeListException || applicableIndexedQueriesCache.Count == 0 || applicableIndexedQueriesCache.Count == skippedQueryCount)
			{
				if (2 == (int)ListQueryScope)
				{
					ExecuteFallbackQuery(indexedFallbackQueryCandidate);
				}
				GenerateFallbackRecoverySuggestionInfoDetails();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void GenerateFallbackRecoverySuggestionInfoDetails()
	{
		if (List == null || applicableIndexedQueriesCache == null)
		{
			return;
		}
		FieldIndexDictionary availableIndicesForList = FieldIndexDictionary.GetAvailableIndicesForList(List);
		unusedIndexedFields = new NameValueCollection();
		usedIndexedInClauseFields = new NameValueCollection();
		unsuccessfulIndexedFields = new NameValueCollection();
		foreach (IndexedQuery item in applicableIndexedQueriesCache)
		{
			FieldIndexRef indexToUse = item.IndexToUse;
			unsuccessfulIndexedFields.Add(indexToUse.FieldName, indexToUse.ToString());
			if (indexToUse.IsCompoundIndex)
			{
				unsuccessfulIndexedFields.Add(indexToUse.FieldNameSecondary, indexToUse.ToString());
			}
			if (availableIndicesForList.Contains(indexToUse.FieldIndexKey))
			{
				availableIndicesForList.Remove(indexToUse.FieldIndexKey);
			}
			QueryClauseCollection indexedQueryClauses = item.IndexedQueryClauses;
			foreach (QueryClause item2 in indexedQueryClauses)
			{
				if (item2.IsIn && item2.TermIncludeDescendents && !item2.IsEqualityForIndexing)
				{
					usedIndexedInClauseFields.Add(item2.FieldName, item2.ToString());
				}
			}
		}
		foreach (FieldIndexRef item3 in availableIndicesForList)
		{
			if (unsuccessfulIndexedFields.GetValues(item3.FieldName) == null && contextParsedQueryShared != null && !contextParsedQueryShared.AndedClauseLookup.Contains(item3.FieldName))
			{
				unusedIndexedFields.Add(item3.FieldName, item3.ToString());
			}
			else if (item3.IsCompoundIndex && unsuccessfulIndexedFields.GetValues(item3.FieldNameSecondary) == null && contextParsedQueryShared != null && !contextParsedQueryShared.AndedClauseLookup.Contains(item3.FieldNameSecondary))
			{
				unusedIndexedFields.Add(item3.FieldNameSecondary, item3.ToString());
			}
		}
	}

	internal static Control CreateSimplePartialResutlsWarningControl()
	{
		Literal literal = new Literal();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<table cellpadding='2' cellspacing='0' width='100%' class='ms-informationbar s4-status-s3 ms-status-msg ms-status-yellow' style='margin-bottom: 5px;' border='0'><tbody><tr><td>");
		stringBuilder.Append("<DIV><STRONG>");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(GetThrottlingText((SPViewScope)2)));
		stringBuilder.Append("</STRONG></DIV>");
		stringBuilder.Append("</td></tr></tbody></table>");
		literal.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
		return literal;
	}

	internal static string GetThrottlingText(SPViewScope scopeOfThrottledQuery)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (IsRecursiveScope(scopeOfThrottledQuery))
		{
			return StringResourceManager.GetString("ListQueryExecution_FallbackMessage_Intro");
		}
		return StringResourceManager.GetString("ListQueryExecution_FallbackMessage_ThrottledFolder");
	}

	internal static bool IsRecursiveScope(SPViewScope scopeOfThrottledQuery)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (1 != (int)scopeOfThrottledQuery)
		{
			return 2 == (int)scopeOfThrottledQuery;
		}
		return true;
	}

	private void ExecuteFallbackQuery(IndexedQuery indexedFallbackQueryCandidate)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		FieldIndexRef fieldIndexRef = null;
		string text = string.Empty;
		if (indexedFallbackQueryCandidate != null)
		{
			text = indexedFallbackQueryCandidate.GenerateIndexedFallbackQueryXml(Web, List, ListQueryScope);
			if (indexedFallbackQueryCandidate.FallbackLowerLimitID > -1)
			{
				partialResultsLowerLimitId = indexedFallbackQueryCandidate.FallbackLowerLimitID;
			}
			fieldIndexRef = indexedFallbackQueryCandidate.IndexToUse;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = contextParsedQueryShared.GenerateCamlXmlWithSimpleFallback(Web, List, ListQueryScope, out partialResultsLowerLimitId);
			fieldIndexRef = FieldIndexRef.NoIndex;
		}
		if (fieldIndexRef == null)
		{
			fieldIndexRef = FieldIndexRef.NoIndex;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		indexUsed = fieldIndexRef;
		contextCurrentCamlQuery = text;
		ULS.SendTraceTag(1647851063u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "ExecuteFallbackQuery CAML Index[{0}][{1}] Due to previous exception[{2}]", fieldIndexRef.ToString(), text, (LastQueryExecutionException == null) ? "{No Exception Found}" : LastQueryExecutionException.Message);
		StaticScopeValue staticScopeValue = new StaticScopeValue("Fallback CAML", text, "The reorganized CAML for a fallback Query");
		SPMonitoredScope val = new SPMonitoredScope("Fallback Query:" + fieldIndexRef.FieldIndexKey, 200u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			staticScopeValue
		});
		try
		{
			queryExecutionException = queryExecutionCallback(text, indexUsed, isPartialResultsFallback: true, this);
			if (queryExecutionException != null)
			{
				if (queryExecutionException is SPQueryThrottledException)
				{
					val.Name += ":ERROR";
					staticScopeValue.Value = string.Concat(staticScopeValue.Value, " fallback was unexpectedly throttled.  The fallback lowerlimitID condition did not allow the query to succeed.");
				}
				else
				{
					val.Name += ":ERROR";
					staticScopeValue.Value = string.Concat(staticScopeValue.Value, " ERROR: Unexpected Exception (not simply a throttled query) - ", queryExecutionException.ToString());
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		staticScopeValue.Dispose();
	}

	private IndexedQuery RetryIndexedQueries()
	{
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		IndexedQuery indexedQuery = null;
		int num = 0;
		skippedQueryCount = 0;
		QueryClauseCollectionComparer queryClauseCollectionComparer = new QueryClauseCollectionComparer();
		Dictionary<string, FieldIndexRef> dictionary = new Dictionary<string, FieldIndexRef>();
		checked
		{
			foreach (IndexedQuery item in applicableIndexedQueriesCache)
			{
				string text = ((item.IndexToUse == null) ? "{Query not indexed}" : item.IndexToUse.FieldIndexKey);
				text = "[" + num.ToString(CultureInfo.InvariantCulture) + "]" + text;
				contextCurrentCamlQuery = item.GenerateIndexedQueryXml();
				indexUsed = item.IndexToUse;
				bool flag = false;
				string text2 = string.Empty;
				if (item.IndexToUse.IsCompoundIndex)
				{
					if (dictionary.ContainsKey(item.IndexKey))
					{
						flag = true;
						text2 = dictionary[item.IndexKey].ToString();
					}
					else
					{
						dictionary[item.IndexToUse.FieldName] = item.IndexToUse;
						dictionary[item.IndexToUse.FieldNameSecondary] = item.IndexToUse;
						dictionary[item.IndexToUse.FieldIndexKey] = item.IndexToUse;
						string key = item.IndexToUse.FieldNameSecondary + "+" + item.IndexToUse.FieldName;
						dictionary[key] = item.IndexToUse;
					}
				}
				else if (dictionary.ContainsKey(item.IndexToUse.FieldName))
				{
					flag = true;
					text2 = dictionary[item.IndexToUse.FieldName].ToString();
				}
				else if (originalOrderedClauses.Count < 2 && !item.IsUnfilteredOrderByIndex && queryClauseCollectionComparer.Compare(item.ParsedQuery.AllAndedClauses, originalOrderedClauses) == 0 && queryClauseCollectionComparer.Compare(item.ParsedQuery.AllAndedWithIndexClauses, originalOrderedWithIndexClauses) == 0)
				{
					flag = true;
					text2 = "{Original CAML Query}";
				}
				ULS.SendTraceTag(1647851064u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "MDNContext Retry[{0}]: IndexChosen[{1}] - {2}]  Due to previous exception: [{3}]", num.ToString(CultureInfo.InvariantCulture), item.ToString(), (flag ? "Skipping equivalent CAML: [" : "Rewriting CAML to: [") + CurrentCamlQuery, (LastQueryExecutionException == null) ? "{No Exception Found}" : LastQueryExecutionException.Message);
				StaticScopeValue staticScopeValue = new StaticScopeValue("Indexed CAML", item.ToString() + " - " + CurrentCamlQuery, "The reorganized CAML using this list index");
				SPMonitoredScope val = new SPMonitoredScope("Retry Index" + text, 200u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
				{
					(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
					staticScopeValue
				});
				try
				{
					if (!flag || !SkipRedundantIndexedQueries)
					{
						queryExecutionException = queryExecutionCallback(CurrentCamlQuery, IndexUsed, isPartialResultsFallback: false, this);
						if (queryExecutionException == null)
						{
							val.Name += " : SUCCESS";
						}
						else if (queryExecutionException is SPQueryThrottledException)
						{
							staticScopeValue.Value = string.Concat(staticScopeValue.Value, " was throttled because the indexed clause was not selective enough.  Will continue to try any remaining possible indexed queries.");
						}
						else
						{
							val.Name += " : ERROR";
							staticScopeValue.Value = string.Concat(staticScopeValue.Value, " ERROR: Unexpected Exception (not simply a throttled query) - ", queryExecutionException.ToString());
						}
					}
					else
					{
						skippedQueryCount++;
						val.Name = "Skip Index" + text;
						staticScopeValue.Value = "Skipping because equivalent indexed CAML [" + text2 + "] was already attempted: " + staticScopeValue.Value;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				staticScopeValue.Dispose();
				if (indexedQuery == null && item.SupportsIndexedFallbackQuery)
				{
					indexedQuery = item;
					ULS.SendTraceTag(1647851065u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Caching the first indexed query that can support fallback: [{1}]", indexedQuery.ToString());
				}
				if (!flag)
				{
					if (queryExecutionException == null)
					{
						return indexedQuery;
					}
					if (!IsLargeListException(queryExecutionException))
					{
						return indexedQuery;
					}
				}
				num++;
			}
			return indexedQuery;
		}
	}

	private void CalculateApplicableIndexedQueries()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		StaticScopeValue staticScopeValue = new StaticScopeValue("Applicable Indices", 0, "A list of the different list indices found that can be used for the current list view CAML query.");
		SPMonitoredScope val = new SPMonitoredScope("Find Applicable Indexed Queries", 5u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			staticScopeValue,
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
		});
		try
		{
			applicableIndexedQueriesCache = IndexedQuery.GetApplicableIndexedQueries(contextParsedQueryShared, List);
			staticScopeValue.Value = applicableIndexedQueriesCache.ToString() + " from CAML: " + OriginalCamlQuery;
			QueryClauseCollection allAndedClauses = contextParsedQueryShared.AllAndedClauses;
			ULS.SendTraceTag(1647851105u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Calculated applicable Indexed Queries[{0}] in Count[{1}] AndedClauses[{2}] Parsed from CAML[{3}]", applicableIndexedQueriesCache.ToString(), allAndedClauses.Count.ToString(CultureInfo.InvariantCulture), allAndedClauses.ToString(), OriginalCamlQuery);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		staticScopeValue.Dispose();
	}
}
