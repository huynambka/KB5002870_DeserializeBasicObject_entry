using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.Ceres.ContentEngine.Util;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.Dictionaries;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class QueryAutoCompletions
{
	private const int DictionaryMinScore = 180;

	private const int MaximumEditDistance = 0;

	private const double MinimunSimilarity = 0.7;

	private const int ExactPrefixLength = 2;

	private int currentCursorPosition;

	private int maxNumberOfQueryCompletions;

	private string sources;

	private readonly QueryCompletion queryCompletion = new QueryCompletion(new List<ICompletion>
	{
		CompletionFactory.Instance.Get((CompletionSourceType)8, new AssemblyName("Microsoft.QueryAutoCompletion.PersonalizedQueryLogs"), 0, 0.7, 2),
		CompletionFactory.Instance.Get((CompletionSourceType)4, new AssemblyName("Microsoft.QueryAutoCompletion.QueryLogs"), 0, 0.7, 2),
		CompletionFactory.Instance.Get((CompletionSourceType)1, new AssemblyName("Microsoft.System_Dictionaries_Spellcheck_align"), 0, 0.7, 2),
		CompletionFactory.Instance.Get((CompletionSourceType)16, new AssemblyName("Microsoft.QueryAutoCompletion.PersonalizedPeople"), 0, 0.7, 2),
		CompletionFactory.Instance.Get((CompletionSourceType)16, new AssemblyName("Microsoft.QueryAutoCompletion.People"), 0, 0.7, 2),
		CompletionFactory.Instance.Get((CompletionSourceType)64, new AssemblyName("Microsoft.QueryAutoCompletion.Tags"), 0, 0.7, 2),
		CompletionFactory.Instance.Get((CompletionSourceType)128, new AssemblyName("Microsoft.QueryAutoCompletion.PersonalizedTags"), 0, 0.7, 2)
	});

	private string queryText;

	private CultureInfo queryCulture;

	private SearchServiceApplication searchApp;

	private Guid tenantId;

	private Guid siteId;

	private Guid webId;

	private Guid sourceId;

	private DateTime filterUserTimestamp = DateTime.MinValue;

	public QueryAutoCompletions(QueryProperties q, int numberOfCompletions, string selectedSources, int cursorPosition)
	{
		queryText = q.QueryText;
		sources = selectedSources;
		currentCursorPosition = cursorPosition;
		queryCulture = q.Culture;
		tenantId = (q.PartitionId.Equals(Guid.Empty) ? SearchObjectOwner.DefaultTenantId : q.PartitionId);
		siteId = q.SiteId;
		webId = q.WebId;
		sourceId = q.SourceId;
		maxNumberOfQueryCompletions = numberOfCompletions;
		searchApp = SearchServiceApplication.GetApplication((Guid)q[QueryProperties.SearchApplicationIdKey]);
		if (q.TryGetValue(QueryProperties.FilterUserTimestampKey, out var value))
		{
			filterUserTimestamp = (DateTime)value;
		}
		if (sourceId == Guid.Empty)
		{
			sourceId = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		}
	}

	public QueryAutoCompletionResults GetQueryCompletions()
	{
		if (queryText == null)
		{
			throw new ArgumentNullException("QueryText");
		}
		bool flag = VariantConfiguration.IsFeatureEnabled((ExpFeatureId)6);
		bool querySuggestionsEnabled = searchApp.QuerySuggestionsEnabled;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(3773205u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryCompletion: GetQueryCompletions called for query, Max No of Completions: {0}, QuerySuggestionsEnabled: {1}, QueryCompletionsOff flight: {2}", maxNumberOfQueryCompletions, querySuggestionsEnabled, flag);
		}
		string correlationId = ULS.CorrelationGetVisibleID().ToString();
		if (flag || !querySuggestionsEnabled)
		{
			return new QueryAutoCompletionResults(Enumerable.Empty<QueryAutoCompletion>(), Guid.Empty.ToString(), 0L);
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		IEnumerable<QueryAutoCompletion> dictionaryBasedQueryCompletions = GetDictionaryBasedQueryCompletions();
		stopwatch.Stop();
		return new QueryAutoCompletionResults(dictionaryBasedQueryCompletions, correlationId, stopwatch.ElapsedMilliseconds);
	}

	private IEnumerable<QueryAutoCompletion> GetDictionaryBasedQueryCompletions()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("TenantId", tenantId.ToString());
		dictionary.Add("UserId", LinguisticQueryProcessingUtils.NormalizeUserId(SearchAdminUtils.GetCurrentUserName()));
		dictionary.Add("Language", LanguageFunctions.ToLanguageCode(queryCulture.Name));
		IReadOnlyDictionary<string, string> readOnlyDictionary = dictionary;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(4048384u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryCompletion: TenantId: {0}, UserId: <name>{1}</name>, Normalized UserId: <name>{2}</name>, filterUserTimestamp: {3}", readOnlyDictionary["TenantId"], SearchAdminUtils.GetCurrentUserName(), readOnlyDictionary["UserId"], filterUserTimestamp);
		}
		List<QueryAutoCompletion> list = new List<QueryAutoCompletion>();
		try
		{
			QueryCompletion.CompletionFilterInfo completionFilterInfo = new QueryCompletion.CompletionFilterInfo
			{
				Timestamp = filterUserTimestamp
			};
			CompletionSourceType val = ParseSourceTypes(sources);
			if ((val & 0x20) != 0)
			{
				return PreFetchAutoCompletions(readOnlyDictionary, completionFilterInfo);
			}
			List<ICompletionResult> list2 = queryCompletion.GetCompletions(queryText, currentCursorPosition, readOnlyDictionary, maxNumberOfQueryCompletions, queryCulture, null, val, completionFilterInfo).ToList();
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(3678432u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryCompletion: Sorting and creating list - {0} Entries", list2.Count);
			}
			for (int i = 0; i < Math.Min(maxNumberOfQueryCompletions, list2.Count); i++)
			{
				ICompletionResult val2 = list2[i];
				if (val2.Score < 180.0)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(3678433u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryCompletion: score is below 180");
					}
					break;
				}
				List<QueryAutoCompletionMatch> list3 = new List<QueryAutoCompletionMatch>();
				foreach (IMatchResult match in val2.Matches)
				{
					list3.Add(new QueryAutoCompletionMatch(((object)match.MatchType).ToString(), match.Start, match.End - match.Start, match.MatchedItem, string.Join("/", match.Attributes.Select((KeyValuePair<string, string> m) => m.Key + "/" + m.Value).ToArray()), match.Score, match.Alternation, match.SourceName));
				}
				list.Add(new QueryAutoCompletion(list3, val2.Query, ((object)val2.CompletionSourceType).ToString(), val2.Score));
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(3678434u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryCompletion: Completions for query");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3678435u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryCompletion: Caught Exception: {0}", Logs.ExceptionInfo(ex));
		}
		return list;
	}

	private IEnumerable<QueryAutoCompletion> PreFetchAutoCompletions(IReadOnlyDictionary<string, string> metaData, QueryCompletion.CompletionFilterInfo filterInfo)
	{
		List<QueryAutoCompletion> list = new List<QueryAutoCompletion>();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("TenantId", metaData["TenantId"]);
		Dictionary<string, string> metaData2 = dictionary;
		VerbatimLookUp verbatimLookUp = new VerbatimLookUp(new AssemblyName("Microsoft.QueryAutoCompletion.PreFetch"));
		IEnumerable<KeyValuePair<string, string>> source = verbatimLookUp.LookUp(metaData["UserId"], metaData2, filterInfo);
		stopwatch.Stop();
		KeyValuePair<string, string> keyValuePair = source.FirstOrDefault();
		if (string.IsNullOrWhiteSpace(keyValuePair.Value))
		{
			ULS.SendTraceTag(4569281u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryCompletion: No PreFetch candidates for tenant:{0}, user:<name>{1}</name>", metaData["TenantId"], metaData["UserId"]);
			return new List<QueryAutoCompletion>();
		}
		ULS.SendTraceTag(4532313u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryCompletion: PreFetch candidates for tenant: {0}, user:<name>{1}</name>, look-up time: {2}ms, PreFetch size: {3}bytes", metaData["TenantId"], metaData["UserId"], stopwatch.ElapsedMilliseconds.ToString(), Encoding.Unicode.GetByteCount(keyValuePair.Value));
		list.Add(new QueryAutoCompletion(Enumerable.Empty<QueryAutoCompletionMatch>(), keyValuePair.Value, ((object)(CompletionSourceType)32).ToString(), 0.0));
		return list;
	}

	private static CompletionSourceType ParseSourceTypes(string sources)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (sources == null)
		{
			return (CompletionSourceType)479;
		}
		try
		{
			return (CompletionSourceType)Enum.Parse(typeof(CompletionSourceType), sources, ignoreCase: true);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(3678467u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryCompletion: {0} is not a valid CompletionSourceType enumeration; will use all source types for matching.", sources);
			return (CompletionSourceType)479;
		}
	}
}
