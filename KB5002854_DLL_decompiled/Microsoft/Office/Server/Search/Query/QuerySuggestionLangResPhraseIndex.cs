using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class QuerySuggestionLangResPhraseIndex
{
	private Dictionary<PhraseKey, List<QuerySuggestionPhraseOccurrence>> _index;

	private void IndexPhraseByToken(string strToken, QuerySuggestionLangResPhrase phrase, int iOccurrence, int iLength)
	{
		PhraseKey key = new PhraseKey(phrase.TenantId, phrase.SiteId, phrase.WebId, phrase.SourceId, strToken);
		List<QuerySuggestionPhraseOccurrence> list = LookupIndex(key);
		if (list == null)
		{
			list = new List<QuerySuggestionPhraseOccurrence>();
			_index.Add(key, list);
		}
		list.Add(new QuerySuggestionPhraseOccurrence(phrase, iOccurrence, iLength));
	}

	public QuerySuggestionLangResPhraseIndex()
	{
		_index = new Dictionary<PhraseKey, List<QuerySuggestionPhraseOccurrence>>();
	}

	public List<QuerySuggestionPhraseOccurrence> LookupIndex(PhraseKey key)
	{
		List<QuerySuggestionPhraseOccurrence> value = null;
		_index.TryGetValue(key, out value);
		return value;
	}

	public void IndexPhrase(WordBreakerContext wbContext, StemmerContext stmContext, CultureInfo culture, QuerySuggestionLangResPhrase phrase)
	{
		PhraseToTokenTree phraseToTokenTree = new PhraseToTokenTree(wbContext, stmContext, culture.LCID, phrase.Phrase, fStemming: false, StemmerType.Standard);
		int iMaxOccurrence = 0;
		phraseToTokenTree.ForEachNode(fIncludeInflections: true, delegate(TokenTreeNode token)
		{
			IndexPhraseByToken(token.Token, phrase, token.Position, token.Length);
			int num = token.Position + token.Length;
			if (iMaxOccurrence < num)
			{
				iMaxOccurrence = num;
			}
			return PhraseToTokenTree.TraversalContinuation.ContinueAll;
		});
		phrase.SetTermCount((iMaxOccurrence > 0) ? (iMaxOccurrence - 1) : 0);
	}

	public List<QuerySuggestionLangResPhrase> FindMatchingPhrases(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, TokenDictionary query, KeywordInclusion inclusion)
	{
		Dictionary<string, QuerySuggestionLangResPhrase> dictionary = new Dictionary<string, QuerySuggestionLangResPhrase>();
		foreach (string tokenKey in query.TokenKeys)
		{
			PhraseKey key = new PhraseKey(tenantId, siteId, webId, sourceId, tokenKey);
			List<QuerySuggestionPhraseOccurrence> list = LookupIndex(key);
			if (list == null)
			{
				continue;
			}
			foreach (QuerySuggestionPhraseOccurrence item in list)
			{
				QuerySuggestionLangResPhrase value = null;
				if (!dictionary.TryGetValue(item.Phrase.Phrase, out value))
				{
					value = item.Phrase.Clone();
					value.ResetMatchedTerms();
					dictionary.Add(value.Phrase, value);
				}
				value.SetMatchedTerm(item.Occurrence, item.Length);
			}
		}
		List<QuerySuggestionLangResPhrase> list2 = null;
		foreach (QuerySuggestionLangResPhrase value2 in dictionary.Values)
		{
			if (inclusion == KeywordInclusion.AllKeywords)
			{
				if (value2.AllTermsMatched)
				{
					if (list2 == null)
					{
						list2 = new List<QuerySuggestionLangResPhrase>();
					}
					list2.Add(value2);
				}
			}
			else
			{
				if (list2 == null)
				{
					list2 = new List<QuerySuggestionLangResPhrase>();
				}
				list2.Add(value2);
			}
		}
		return list2;
	}
}
