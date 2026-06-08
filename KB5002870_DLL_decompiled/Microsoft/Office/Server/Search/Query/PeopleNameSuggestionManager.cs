using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;
using Microsoft.Ceres.NlpBase.Phonetic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class PeopleNameSuggestionManager
{
	public static class Constants
	{
		public static readonly string MinedCandidatesCount = "10";

		public static readonly int ResultCount = 3;
	}

	private Guid m_tenantId;

	private SearchServiceApplication m_searchApp;

	private List<QuerySuggestionQuery> m_queries;

	private string m_queryText;

	private CultureInfo m_queryCulture;

	private string m_queryLanguage;

	private ICCASearcher m_ccaNameSearcher;

	private static readonly char[] DefaultSeperator = new char[1] { ' ' };

	public PeopleNameSuggestionManager(Guid tenant, SearchServiceApplication searchApp, List<QuerySuggestionQuery> queries, string queryText, CultureInfo queryCulture)
	{
		m_tenantId = tenant;
		m_searchApp = searchApp;
		m_queries = queries;
		m_queryText = queryText;
		m_queryCulture = queryCulture;
		m_queryLanguage = m_queryCulture.Name;
		m_ccaNameSearcher = CCASearcherFactory.GetCCASearcher((CCANameSearchType)3, null, null);
	}

	public bool GetNameSuggestions(out List<string> suggestedNames, out string errMessage)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		suggestedNames = null;
		errMessage = null;
		Dictionary<CCAExposedProperties, string> dictionary = new Dictionary<CCAExposedProperties, string>();
		dictionary.Add(CCAExposedProperties.MinedResultsThreshold, Constants.MinedCandidatesCount);
		Dictionary<CCAExposedProperties, string> exposedProperties = dictionary;
		if (!m_ccaNameSearcher.InitializeSearcher(exposedProperties, out errMessage))
		{
			return false;
		}
		if (!m_ccaNameSearcher.BootStrapSearcher(m_tenantId, out errMessage))
		{
			return false;
		}
		ImportPeopleNamesFactory.EnsurePeopleNamesImportJob(m_searchApp, m_tenantId);
		QueryWord query = new QueryWord(m_queryText, 0L, (long)m_queryText.Length, m_queryLanguage, m_tenantId);
		List<MinedTerm> minedResultCollection = null;
		CCAAnalysis cCAAnalysis = m_ccaNameSearcher.ExecuteSearcher(query, out minedResultCollection);
		if (minedResultCollection != null && minedResultCollection.Count > 0)
		{
			suggestedNames = OrganizeSuggestions(minedResultCollection);
		}
		if (cCAAnalysis == CCAAnalysis.Failed || cCAAnalysis == CCAAnalysis.UnSupported)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "Query Suggestions for query: {0} on tenant: {1} failed. Check logs for more details", new object[2] { m_queryText, m_tenantId });
			return false;
		}
		return true;
	}

	private List<string> OrganizeSuggestions(List<MinedTerm> minedResultCollection)
	{
		HashSet<string> hashSet = null;
		if (m_queries != null && m_queries.Count > 0)
		{
			hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (QuerySuggestionQuery query in m_queries)
			{
				if (!string.IsNullOrEmpty(query.OriginalQuery))
				{
					hashSet.Add(query.OriginalQuery.Trim());
				}
			}
		}
		Dictionary<double, List<string>> dictionary = new Dictionary<double, List<string>>();
		foreach (MinedTerm item in minedResultCollection)
		{
			if (dictionary.ContainsKey(item.Confidence))
			{
				dictionary[item.Confidence].Add(item.CandidateTerm);
				continue;
			}
			dictionary.Add(item.Confidence, new List<string> { item.CandidateTerm });
		}
		List<string> list = new List<string>();
		foreach (double key2 in dictionary.Keys)
		{
			double key = key2;
			if (list.Count == Constants.ResultCount)
			{
				break;
			}
			List<string> list2 = dictionary[key];
			list2.Sort(StringComparer.InvariantCulture);
			foreach (string item2 in list2)
			{
				if (list.Count != Constants.ResultCount)
				{
					if (hashSet == null || !hashSet.Contains(item2))
					{
						list.Add(DecoratedSuggestion(item2));
					}
					continue;
				}
				break;
			}
		}
		return list;
	}

	private string DecoratedSuggestion(string rawSuggestion)
	{
		string text = string.Empty;
		string[] array = rawSuggestion.Split(DefaultSeperator, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			char[] array3 = text2.ToCharArray();
			array3[0] = char.ToUpper(array3[0], m_queryCulture);
			string text3 = new string(array3);
			text = text + " " + text3;
		}
		return text.Trim();
	}
}
