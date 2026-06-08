using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Common;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class FASTSearchRuntime : ILocationRuntime, IRefinableRuntime, IDisposable
{
	internal const char REFINEMENT_TOKEN_SEPARATOR = '=';

	private SearchServiceApplicationProxy _searchProxy;

	private KeywordQuery keywordQuery;

	private string _HiddenConstraints = string.Empty;

	private CultureInfo siteCulture = CultureInfo.CurrentCulture;

	internal Location location;

	private Dictionary<string, List<string>> appliedRefinements = new Dictionary<string, List<string>>();

	private RefinementManager refinementManager;

	private int trimDuplicatesKeepCount = 1;

	private long trimDuplicatesIncludeId;

	private string trimDuplicatesOnProperty = string.Empty;

	private bool enableFQL;

	private SpellcheckMode enableSpellcheck;

	private string refiners;

	private int maxShallowRefinementHits;

	private ResubmitFlag resubmitFlags;

	private string similarTo;

	private SimilarType similarType;

	private bool sortSimilar;

	private int maxSummaryLength = 185;

	private int maxUrlLength = 2048;

	private IList<VisualBestBetHelper> visualBestBets;

	private SortCollection sortList = new SortCollection();

	private string userContextGroupID;

	private SearcherInfo currentSearcherInfo;

	private UserContextManagement _userContextManagement;

	public RefinementManager RefinementManager
	{
		get
		{
			return refinementManager;
		}
		set
		{
			refinementManager = value;
		}
	}

	private SearcherInfo CurrentSearcherInfo
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("FastSearchRuntime::CurrentUserContextInfo");
			try
			{
				if (currentSearcherInfo == null)
				{
					currentSearcherInfo = SearcherInfo.GetSearcherInfo(location.CurrentUserProfile);
				}
				return currentSearcherInfo;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private UserContextManagement UserContextManagement
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("FastSearchRuntime::UserContextManagement");
			try
			{
				if (_userContextManagement == null)
				{
					if ((SPPersistedObject)(object)_searchProxy == (SPPersistedObject)null)
					{
						return null;
					}
					_userContextManagement = UserContextManagement.GetInstance(_searchProxy);
				}
				return _userContextManagement;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private bool DisableUserContext
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("FastSearchRuntime::DisableUserContext");
			try
			{
				bool result = false;
				if (UserContextManagement != null)
				{
					string value = (string)UserContextManagement.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchDisableUserContext);
					if (!string.IsNullOrEmpty(value))
					{
						bool.TryParse(value, out result);
					}
				}
				if (result)
				{
					ULS.SendTraceTag(1684828728u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FASTSearchRuntime::get_DisableUserContext--Query side context disabled or no personalized data");
				}
				return result;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public bool SupportsAsync => false;

	internal string HiddenConstraints
	{
		get
		{
			return _HiddenConstraints;
		}
		set
		{
			_HiddenConstraints = (string.IsNullOrEmpty(value) ? string.Empty : value);
		}
	}

	public Location Location
	{
		get
		{
			return location;
		}
		set
		{
			location = value;
		}
	}

	public LocationConfiguration Config { internal get; set; }

	public string TrimDuplicatesOnProperty
	{
		get
		{
			return trimDuplicatesOnProperty;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				trimDuplicatesOnProperty = string.Empty;
			}
			else
			{
				trimDuplicatesOnProperty = value;
			}
		}
	}

	public int TrimDuplicatesKeepCount
	{
		get
		{
			return trimDuplicatesKeepCount;
		}
		set
		{
			trimDuplicatesKeepCount = value;
		}
	}

	public long TrimDuplicatesIncludeId
	{
		get
		{
			return trimDuplicatesIncludeId;
		}
		set
		{
			trimDuplicatesIncludeId = value;
		}
	}

	public string Refiners
	{
		get
		{
			return refiners;
		}
		set
		{
			refiners = value;
		}
	}

	public int MaxShallowRefinementHits
	{
		get
		{
			return maxShallowRefinementHits;
		}
		set
		{
			maxShallowRefinementHits = value;
		}
	}

	public ResubmitFlag ResubmitFlags
	{
		get
		{
			return resubmitFlags;
		}
		set
		{
			resubmitFlags = value;
		}
	}

	public SimilarType SimilarType
	{
		get
		{
			return similarType;
		}
		set
		{
			similarType = value;
		}
	}

	public string SimilarTo
	{
		get
		{
			return similarTo;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				similarTo = string.Empty;
			}
			else
			{
				similarTo = value;
			}
		}
	}

	public bool SortSimilar
	{
		get
		{
			return sortSimilar;
		}
		set
		{
			sortSimilar = value;
		}
	}

	public int MaxSummaryLength
	{
		get
		{
			return maxSummaryLength;
		}
		set
		{
			maxSummaryLength = value;
		}
	}

	public int MaxUrlLength
	{
		get
		{
			return maxUrlLength;
		}
		set
		{
			maxUrlLength = value;
		}
	}

	public SortCollection SortList
	{
		get
		{
			return sortList;
		}
		set
		{
			sortList = value;
		}
	}

	public SpellcheckMode EnableSpellcheck
	{
		get
		{
			return enableSpellcheck;
		}
		set
		{
			enableSpellcheck = value;
		}
	}

	public bool EnableFQL
	{
		get
		{
			return enableFQL;
		}
		set
		{
			enableFQL = value;
		}
	}

	public IList<VisualBestBetHelper> VisualBestBets
	{
		get
		{
			return visualBestBets;
		}
		set
		{
			visualBestBets = value;
		}
	}

	public XmlDocument XmlHighConfDoc { get; set; }

	public string UserContextGroupID
	{
		get
		{
			return userContextGroupID;
		}
		set
		{
			userContextGroupID = value;
		}
	}

	public void Dispose()
	{
		if (keywordQuery != null)
		{
			keywordQuery.Dispose();
		}
	}

	public FASTSearchRuntime(SearchServiceApplicationProxy searchProxy)
	{
		_searchProxy = searchProxy;
		keywordQuery = new KeywordQuery(searchProxy);
		InitializeQueryWithDefaults();
	}

	private void InitializeQueryWithDefaults()
	{
		keywordQuery.StartRow = 0;
		keywordQuery.RowLimit = 10;
		keywordQuery.EnableSpellcheck = SpellcheckMode.Suggest;
		keywordQuery.ResubmitFlags = ResubmitFlag.NoResubmit;
		keywordQuery.ResultTypes = ResultType.RelevantResults | ResultType.SpecialTermResults | ResultType.VisualBestBetsResults | ResultType.RefinementResults;
	}

	internal void BuildQueryObject(string strQuery)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::BuildQueryObject";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			SearchFeaturesUtility.ConfirmNotNull(location, "this.location");
			SearchFeaturesUtility.ConfirmNotNull(location.Config, "this.location.Config");
			keywordQuery.QueryText = strQuery;
			keywordQuery.HiddenConstraints = HiddenConstraints;
			if (location.StartItem > 0)
			{
				keywordQuery.StartRow = location.StartItem - 1;
			}
			if (location.ItemsPerPage > 0)
			{
				keywordQuery.RowLimit = location.ItemsPerPage;
			}
			keywordQuery.Culture = location.RequestedLanguage;
			keywordQuery.EnableStemming = location.EnableStemming;
			keywordQuery.TimeZone = location.TimeZone;
			keywordQuery.ResultsProvider = SearchProvider.FASTSearch;
			keywordQuery.TrimDuplicates = location.TrimDuplicates;
			keywordQuery.TrimDuplicatesOnProperty = TrimDuplicatesOnProperty;
			keywordQuery.TrimDuplicatesKeepCount = TrimDuplicatesKeepCount;
			keywordQuery.TrimDuplicatesIncludeId = TrimDuplicatesIncludeId;
			keywordQuery.UserContextGroupID = UserContextGroupID;
			if (ResubmitFlags != 0)
			{
				keywordQuery.ResubmitFlags = ResubmitFlags;
			}
			if (EnableSpellcheck != 0)
			{
				keywordQuery.EnableSpellcheck = EnableSpellcheck;
			}
			if (SortList != null)
			{
				foreach (Sort sort in SortList)
				{
					keywordQuery.SortList.Add(sort.Property, sort.Direction);
				}
			}
			keywordQuery.SelectProperties.Clear();
			StringEnumerator enumerator2 = location.RequestedProperties.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					string current = enumerator2.Current;
					keywordQuery.SelectProperties.Add(current);
				}
			}
			finally
			{
				if (enumerator2 is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			keywordQuery.Refiners = Refiners;
			keywordQuery.MaxShallowRefinementHits = MaxShallowRefinementHits;
			keywordQuery.MaxSummaryLength = MaxSummaryLength;
			keywordQuery.MaxUrlLength = MaxUrlLength;
			keywordQuery.SimilarTo = SimilarTo;
			keywordQuery.SimilarType = SimilarType;
			keywordQuery.SortSimilar = SortSimilar;
			keywordQuery.EnableFQL = EnableFQL;
			keywordQuery.QueryInfo = location.QueryInfo;
			if (location.RefinementFilters != null)
			{
				ParseAppliedRefinement(location.RefinementFilters, appliedRefinements);
				keywordQuery.RefinementFilters = BuildRefinmentTokenList(appliedRefinements);
			}
			if (refinementManager != null && refinementManager._Categories != null)
			{
				keywordQuery.Refiners = BuildRefinersParameter(refinementManager);
				keywordQuery.CustomRefinementIntervals = GetCustomRefinementIntervals(refinementManager);
				keywordQuery.MaxShallowRefinementHits = refinementManager.AccuracyIndex;
			}
			if (!DisableUserContext && CurrentSearcherInfo != null)
			{
				keywordQuery.PersonalizationData = new QueryPersonalizationData(CurrentSearcherInfo.ProfileID);
				AddUserContextData(CurrentSearcherInfo);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static IDictionary<string, IList<RefinementInterval>> GetCustomRefinementIntervals(RefinementManager manager)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::GetCustomRefinementIntervals";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			return RefinementUtil.GetCustomRefinementIntervals(manager);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal ResultTableCollection GetQueryResult(string query)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::GetQueryResult";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			BuildQueryObject(query);
			return keywordQuery.Execute();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AddUserContextData(SearcherInfo searcherInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::AddUserContextData";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (UserContextManagement != null)
			{
				keywordQuery.UserContextData = UserContextManagement.GetUserContextURLParameter(searcherInfo.ProfileID);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static StringCollection BuildRefinmentTokenList(Dictionary<string, List<string>> appliedRefinements)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::BuildRefinmentTokenList";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			StringCollection stringCollection = new StringCollection();
			foreach (List<string> value in appliedRefinements.Values)
			{
				stringCollection.AddRange(value.ToArray());
			}
			return stringCollection;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static string BuildRefinersParameter(RefinementManager refManager)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::BuildRefinersParameter";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (refManager == null || refManager.RefinementProperties == null)
			{
				return null;
			}
			ManagedPropertyFilterGenerator managedPropertyFilterGenerator = (ManagedPropertyFilterGenerator)refManager.GetRegisteredFilterGeneratorByFilterType(ManagedPropertyFilterGenerator.FilterType);
			StringCollection refinementProperties = refManager.RefinementProperties;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < refinementProperties.Count; i++)
			{
				string text2 = refinementProperties[i];
				text2 = RefinementUtil.GetRefinerParameter(text2, managedPropertyFilterGenerator.GetCustomFilters(text2), managedPropertyFilterGenerator.GetCategoryConstraints(text2));
				if (i > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(text2);
			}
			return stringBuilder.ToString();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void ParseAppliedRefinement(string refinementString, Dictionary<string, List<string>> appliedRefinements)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::ParseAppliedRefinement";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (string.IsNullOrEmpty(refinementString))
			{
				return;
			}
			string[] array = refinementString.Split(' ');
			foreach (string text2 in array)
			{
				int num = text2.IndexOf('=');
				if (num <= 0 || num + 1 >= text2.Length)
				{
					continue;
				}
				string text3 = text2.Substring(0, num).Trim().ToLower(CultureInfo.InvariantCulture);
				string text4 = text2.Substring(num + 1).Trim();
				if (string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(text4))
				{
					ULS.SendTraceTag(1684828976u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTSearchRuntime::ParseAppliedRefinement--Can't find the token after the token separator {0}", new char[1] { '=' });
					continue;
				}
				if (text4.StartsWith("\"", StringComparison.Ordinal) && text4.EndsWith("\"", StringComparison.Ordinal))
				{
					text4 = text4.Substring(1, text4.Length - 2);
				}
				List<string> list = null;
				if (appliedRefinements.ContainsKey(text3))
				{
					list = appliedRefinements[text3];
				}
				else
				{
					list = new List<string>();
					appliedRefinements.Add(text3, list);
				}
				list.Add(text4);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void PopulateRefinementManager(ResultTable refinementTable, int totalResults)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::PopulateRefinementManager";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (RefinementManager == null)
			{
				return;
			}
			RefinementManager.TotalResults = totalResults;
			foreach (string key in appliedRefinements.Keys)
			{
				foreach (string item in appliedRefinements[key])
				{
					RefinementManager.AddDataToRefinement(key, item, RefinementUtil.GetRefinementNameFromToken(item), totalResults, 1f);
				}
			}
			if (refinementTable == null)
			{
				return;
			}
			List<Refinement> list = FastResultExtractor.ParseRefinementResultTable(refinementTable);
			if (list == null)
			{
				return;
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (Refinement item2 in list)
			{
				if (!appliedRefinements.ContainsKey(item2.RefinerName) || !appliedRefinements[item2.RefinerName].Contains(item2.RefinementToken))
				{
					if (!dictionary.ContainsKey(item2.RefinerName))
					{
						dictionary.Add(item2.RefinerName, 0);
					}
					if (dictionary[item2.RefinerName] < RefinementManager.AccuracyIndex)
					{
						dictionary[item2.RefinerName]++;
						RefinementManager.AddDataToRefinement(item2.RefinerName, item2.RefinementToken, item2.RefinementName, item2.RefinementCount, item2.RefinementPct);
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public XmlDocument SendRequest(string query)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "FASTSearchRuntime::SendRequest";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (keywordQuery == null)
			{
				ULS.SendTraceTag(1684828977u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "FASTSearchRuntime::SendRequest--KeywordQuery object is null. Query string: {0}", "<PII LogHelper.FormatLogString(query)>");
				return xmlDocument;
			}
			ResultTableCollection queryResult;
			try
			{
				queryResult = GetQueryResult(query);
			}
			catch (InvalidPropertyException ex)
			{
				ULS.SendTraceTag(1731487861u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FASTSearchRuntime::SendRequest--Invalid Property Exception when trying to search FAST backend: {0}", ex.GetType());
				location.ex = ex;
				return xmlDocument;
			}
			catch (QueryMalformedException ex2)
			{
				ULS.SendTraceTag(1731487862u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTSearchRuntime::SendRequest--Query Malformed Exception when trying to search FAST backend: {0}", ex2.GetType());
				location.ex = ex2;
				return xmlDocument;
			}
			catch (TooComplexQueryException ex3)
			{
				ULS.SendTraceTag(1731487863u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FASTSearchRuntime::SendRequest--Too Complex Exception when trying to search FAST backend: {0}", ex3.GetType());
				location.ex = ex3;
				return xmlDocument;
			}
			catch (SearchServiceNotFoundException ex4)
			{
				ULS.SendTraceTag(1731487864u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FASTSearchRuntime::SendRequest--Search Service Not Found Exception when trying to search FAST backend: {0}", ex4.GetType());
				location.ex = ex4;
				return xmlDocument;
			}
			catch (ScopeNotFoundException ex5)
			{
				ULS.SendTraceTag(1731487865u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FASTSearchRuntime::SendRequest--Scope Not Found Exception when trying to search FAST backend: {0}", ex5.GetType());
				location.ex = ex5;
				return xmlDocument;
			}
			catch (FASTSearchQueryException ex6)
			{
				ULS.SendTraceTag(1731487866u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FASTSearchRuntime::SendRequest--FAST Search Query Exception when trying to search FAST backend: {0}", ex6.GetType());
				location.ex = ex6;
				return xmlDocument;
			}
			catch (Exception ex7)
			{
				ULS.SendExceptionTag(1731488048u, ULSCat.msoulscat_SEARCH_Query, ex7, "FASTSearchRuntime::SendRequest--Exception when fetching results: {0}-{1}", ex7.GetType(), ex7.StackTrace);
				location.ex = ex7;
				return xmlDocument;
			}
			CreateResultStructures(xmlDocument, queryResult, out var totalResults, out var numberOfResults, out var totalResultsIncludingDuplicates);
			location.TotalResults = totalResults;
			location.ReturnedResults = numberOfResults;
			location.TotalResultsIncludingDuplicates = totalResultsIncludingDuplicates;
			location.SpellingSuggestion = queryResult.SpellingSuggestion;
			location.QueryModification = queryResult.QueryModification;
			if (keywordQuery.MaxUrlLength > 0)
			{
				TruncateElements(xmlDocument, "HHUrl", keywordQuery.MaxUrlLength);
			}
			if (keywordQuery != null)
			{
				keywordQuery.Dispose();
				keywordQuery = null;
			}
			foreach (ResultTable item in queryResult)
			{
				item?.Close();
			}
			return xmlDocument;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void CreateResultStructures(XmlDocument xmlDoc, ResultTableCollection rtc, out int totalResults, out int numberOfResults, out int totalResultsIncludingDuplicates)
	{
		int ReturnedTotalResults = 0;
		int ReturnedNumberOfResults = 0;
		int ReturnedTotalResultsIncludingDuplicates = 0;
		totalResults = 0;
		numberOfResults = 0;
		totalResultsIncludingDuplicates = 0;
		if ((keywordQuery.ResultTypes & ResultType.RelevantResults) != ResultType.None)
		{
			try
			{
				XMLBuilder.BuildXMLResultDom(xmlDoc, rtc, keywordQuery.ResultTypes, siteCulture, out ReturnedTotalResults, out ReturnedNumberOfResults, out ReturnedTotalResultsIncludingDuplicates);
				totalResults += ReturnedTotalResults;
				numberOfResults += ReturnedNumberOfResults;
				totalResultsIncludingDuplicates += ReturnedTotalResultsIncludingDuplicates;
			}
			catch (Exception ex)
			{
				if (location.ex == null)
				{
					location.ex = ex;
				}
				ULS.SendTraceTag(1714714977u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FASTSearchRuntime::CreateResultStructures--Exception while generating Core Results XML: {0}", ex.GetType());
			}
		}
		if ((keywordQuery.ResultTypes & ResultType.SpecialTermResults) != ResultType.None)
		{
			try
			{
				XmlHighConfDoc = new XmlDocument();
				XMLBuilder.BuildSpecialTermsDom(XmlHighConfDoc, rtc, siteCulture, out ReturnedTotalResults, out ReturnedNumberOfResults);
				totalResults += ReturnedTotalResults;
				numberOfResults += ReturnedNumberOfResults;
				totalResultsIncludingDuplicates += ReturnedTotalResults;
			}
			catch (Exception ex2)
			{
				if (location.ex == null)
				{
					location.ex = ex2;
				}
				ULS.SendTraceTag(1714714978u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FASTSearchRuntime::CreateResultStructures--Exception generating Best Bets XML: {0}", ex2.GetType());
			}
		}
		if ((keywordQuery.ResultTypes & ResultType.VisualBestBetsResults) != ResultType.None)
		{
			try
			{
				VisualBestBets = new List<VisualBestBetHelper>();
				XMLBuilder.BuildListVisualBestBets(VisualBestBets, rtc, siteCulture, out ReturnedTotalResults, out ReturnedNumberOfResults);
				totalResults += ReturnedTotalResults;
				numberOfResults += ReturnedNumberOfResults;
				totalResultsIncludingDuplicates += ReturnedTotalResults;
			}
			catch (Exception ex3)
			{
				if (location.ex == null)
				{
					location.ex = ex3;
				}
				ULS.SendTraceTag(1714714979u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FASTSearchRuntime::CreateResultStructures--Exception generating Visual Best Bets XML: {0}", ex3.GetType());
			}
		}
		if ((keywordQuery.ResultTypes & ResultType.RefinementResults) == 0)
		{
			return;
		}
		try
		{
			PopulateRefinementManager(rtc[ResultType.RefinementResults], totalResultsIncludingDuplicates);
		}
		catch (Exception ex4)
		{
			if (location.ex == null)
			{
				location.ex = ex4;
			}
			ULS.SendTraceTag(1714714980u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FASTSearchRuntime::CreateResultStructures--Exception while populating Refinement Manager: {0}", ex4.GetType());
		}
	}

	internal static bool TruncateElements(XmlDocument xmlDoc, string xmlTag, int length)
	{
		if (xmlDoc == null || string.IsNullOrEmpty(xmlTag) || length < 0)
		{
			return false;
		}
		XmlNodeList elementsByTagName = xmlDoc.GetElementsByTagName(xmlTag);
		IEnumerator enumerator = elementsByTagName.GetEnumerator();
		while (enumerator.MoveNext())
		{
			XmlNode xmlNode = (XmlNode)enumerator.Current;
			if (string.IsNullOrEmpty(xmlNode.InnerText) || xmlNode.InnerText.Length <= length)
			{
				continue;
			}
			int num = length / 2 - 2;
			int num2 = length / 2 - 1;
			XmlDocument xmlDocument = new XmlDocument();
			int num3 = num;
			int num4 = 0;
			xmlDocument.AppendChild(xmlDocument.CreateElement("root"));
			while (xmlNode.FirstChild != null)
			{
				num4 = xmlNode.FirstChild.InnerText.Length;
				if (num3 >= num4)
				{
					XmlNode node = xmlNode.RemoveChild(xmlNode.FirstChild);
					node = xmlDocument.ImportNode(node, deep: true);
					xmlDocument.FirstChild.AppendChild(node);
					num3 -= num4;
					continue;
				}
				if (num3 < num4 && num3 > 0)
				{
					XmlText newChild = xmlDocument.CreateTextNode(xmlNode.FirstChild.InnerText.Substring(0, num3));
					xmlDocument.FirstChild.AppendChild(newChild);
				}
				break;
			}
			xmlDocument.FirstChild.AppendChild(xmlDocument.CreateElement("ddd"));
			XmlDocument xmlDocument2 = new XmlDocument();
			xmlDocument2.AppendChild(xmlDocument2.CreateElement("root"));
			num3 = num2;
			while (xmlNode.LastChild != null)
			{
				num4 = xmlNode.LastChild.InnerText.Length;
				if (num3 >= num4)
				{
					xmlDocument2.FirstChild.AppendChild(xmlDocument2.ImportNode(xmlNode.RemoveChild(xmlNode.LastChild), deep: true));
					num3 -= num4;
					continue;
				}
				if (num3 < num4 && num3 > 0)
				{
					string innerText = xmlNode.LastChild.InnerText;
					XmlText newChild2 = xmlDocument2.CreateTextNode(innerText.Substring(innerText.Length - num3, num3));
					xmlDocument2.FirstChild.AppendChild(newChild2);
				}
				break;
			}
			xmlNode.RemoveAll();
			foreach (XmlNode childNode in xmlDocument.FirstChild.ChildNodes)
			{
				xmlNode.AppendChild(xmlDoc.ImportNode(childNode, deep: true));
			}
			while (xmlDocument2.FirstChild.LastChild != null)
			{
				xmlNode.AppendChild(xmlDoc.ImportNode(xmlDocument2.FirstChild.RemoveChild(xmlDocument2.FirstChild.LastChild), deep: true));
			}
		}
		return true;
	}

	public IAsyncResult SendRequest(string queryURL, ResultCallback callback)
	{
		throw new NotImplementedException();
	}

	public Exception GetException()
	{
		return location.ex;
	}

	public string EncodeForLocationQueryFormat(string str)
	{
		return str;
	}

	public string DecodeForLocationQueryFormat(string str)
	{
		return str;
	}

	public void Close()
	{
		Dispose();
	}
}
