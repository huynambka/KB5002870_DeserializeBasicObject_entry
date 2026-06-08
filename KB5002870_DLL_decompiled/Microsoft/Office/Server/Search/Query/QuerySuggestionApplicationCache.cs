using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class QuerySuggestionApplicationCache
{
	private SearchServiceApplication _searchApp;

	private Dictionary<PhraseKey, string> _acronyms;

	private Ranking _ranking;

	private Dictionary<int, QuerySuggestionLangResPhraseIndex> _blockListByLanguage;

	private Dictionary<int, QuerySuggestionLangResPhraseIndex> _blockListByPrimaryLanguage;

	private Dictionary<int, QuerySuggestionLangResPhraseIndex> _substitutionByLanguage;

	private Dictionary<int, QuerySuggestionLangResPhraseIndex> _substitutionByPrimaryLanguage;

	private DateTime _lastRefresh;

	private static readonly TimeSpan s_LangResFreshInterval = new TimeSpan(0, 15, 0);

	public QuerySuggestionApplicationCache(SearchServiceApplication searchApp)
	{
		_searchApp = searchApp;
		_ranking = null;
		_blockListByLanguage = new Dictionary<int, QuerySuggestionLangResPhraseIndex>();
		_blockListByPrimaryLanguage = new Dictionary<int, QuerySuggestionLangResPhraseIndex>();
		_substitutionByLanguage = new Dictionary<int, QuerySuggestionLangResPhraseIndex>();
		_substitutionByPrimaryLanguage = new Dictionary<int, QuerySuggestionLangResPhraseIndex>();
		_lastRefresh = DateTime.Now - TimeSpan.FromHours(24.0);
		_acronyms = new Dictionary<PhraseKey, string>();
		SqlSession searchSettingsStoreSqlSession = _searchApp.SearchSettingsStoreSqlSession;
		SqlCommand command = new SqlCommand("proc_MSS_GetUniqueAcronyms");
		using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			Guid tenantId = (Guid)sqlDataReader[0];
			string text = (string)sqlDataReader[1];
			PhraseKey key = new PhraseKey(tenantId, Guid.Empty, Guid.Empty, Guid.Empty, text);
			_acronyms[key] = text;
		}
	}

	public bool ShouldRefresh()
	{
		if ((DateTime.Now - _lastRefresh).CompareTo(s_LangResFreshInterval) > 0)
		{
			return true;
		}
		return false;
	}

	public void PrepareLanguageResources()
	{
		_ranking = new Ranking(_searchApp, RankingFilter.Query, new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty));
		_lastRefresh = DateTime.Now;
		_blockListByLanguage.Clear();
		_blockListByPrimaryLanguage.Clear();
		_substitutionByLanguage.Clear();
		_substitutionByPrimaryLanguage.Clear();
		using WordBreakerContext wbContext = WordBreakerService.Instance.CreateWordBreakerContext();
		using StemmerContext stmContext = StemmerService.Instance.CreateStemmerContext();
		foreach (LanguageResource languageResource in _ranking.LanguageResources)
		{
			QuerySuggestionLangResPhraseIndex querySuggestionLangResPhraseIndex = new QuerySuggestionLangResPhraseIndex();
			foreach (LanguageResourcePhrase querySuggestionsBlock in languageResource.QuerySuggestionsBlockList)
			{
				QuerySuggestionLangResPhrase phrase = new QuerySuggestionLangResPhrase(querySuggestionsBlock.Key.TenantId, querySuggestionsBlock.Key.SiteId, querySuggestionsBlock.Key.WebId, querySuggestionsBlock.Key.SourceId, querySuggestionsBlock.Phrase, string.Empty);
				querySuggestionLangResPhraseIndex.IndexPhrase(wbContext, stmContext, languageResource.Culture, phrase);
			}
			_blockListByLanguage[languageResource.Culture.LCID] = querySuggestionLangResPhraseIndex;
			if (!_blockListByPrimaryLanguage.ContainsKey(languageResource.Culture.Parent.LCID))
			{
				_blockListByPrimaryLanguage[languageResource.Culture.Parent.LCID] = querySuggestionLangResPhraseIndex;
			}
			QuerySuggestionLangResPhraseIndex querySuggestionLangResPhraseIndex2 = new QuerySuggestionLangResPhraseIndex();
			foreach (LanguageResourcePhrase querySuggestionsSubstitution in languageResource.QuerySuggestionsSubstitutions)
			{
				QuerySuggestionLangResPhrase phrase2 = new QuerySuggestionLangResPhrase(querySuggestionsSubstitution.Key.TenantId, querySuggestionsSubstitution.Key.SiteId, querySuggestionsSubstitution.Key.WebId, querySuggestionsSubstitution.Key.SourceId, querySuggestionsSubstitution.Phrase, querySuggestionsSubstitution.Mapping);
				querySuggestionLangResPhraseIndex2.IndexPhrase(wbContext, stmContext, languageResource.Culture, phrase2);
			}
			_substitutionByLanguage[languageResource.Culture.LCID] = querySuggestionLangResPhraseIndex2;
			if (!_substitutionByPrimaryLanguage.ContainsKey(languageResource.Culture.Parent.LCID))
			{
				_substitutionByPrimaryLanguage[languageResource.Culture.Parent.LCID] = querySuggestionLangResPhraseIndex2;
			}
		}
	}

	public bool IsAcronym(Guid tenantId, string strPhrase)
	{
		PhraseKey key = new PhraseKey(tenantId, Guid.Empty, Guid.Empty, Guid.Empty, strPhrase);
		return _acronyms.ContainsKey(key);
	}

	public QuerySuggestionLangResPhraseIndex GetBlockListIndex(CultureInfo culture)
	{
		QuerySuggestionLangResPhraseIndex value = null;
		if (_blockListByLanguage.TryGetValue(culture.LCID, out value))
		{
			return value;
		}
		if (_blockListByPrimaryLanguage.TryGetValue(culture.LCID, out value))
		{
			return value;
		}
		if (_blockListByLanguage.TryGetValue(culture.Parent.LCID, out value))
		{
			return value;
		}
		if (_blockListByPrimaryLanguage.TryGetValue(culture.Parent.LCID, out value))
		{
			return value;
		}
		return null;
	}

	public QuerySuggestionLangResPhraseIndex GetSubstitutionIndex(CultureInfo culture)
	{
		QuerySuggestionLangResPhraseIndex value = null;
		if (_substitutionByLanguage.TryGetValue(culture.LCID, out value))
		{
			return value;
		}
		if (_substitutionByPrimaryLanguage.TryGetValue(culture.LCID, out value))
		{
			return value;
		}
		if (_substitutionByLanguage.TryGetValue(culture.Parent.LCID, out value))
		{
			return value;
		}
		if (_substitutionByPrimaryLanguage.TryGetValue(culture.Parent.LCID, out value))
		{
			return value;
		}
		return null;
	}
}
