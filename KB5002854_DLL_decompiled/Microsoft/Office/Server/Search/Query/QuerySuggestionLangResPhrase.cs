using System;

namespace Microsoft.Office.Server.Search.Query;

internal class QuerySuggestionLangResPhrase
{
	private Guid _tenantId;

	private Guid _siteId;

	private Guid _webId;

	private Guid _sourceId;

	private string _phrase;

	private string _mapping;

	private int _termCount;

	private bool[] _termsMatched;

	public Guid TenantId => _tenantId;

	public Guid SiteId => _siteId;

	public Guid WebId => _webId;

	public Guid SourceId => _sourceId;

	public string Phrase => _phrase;

	public string Mapping => _mapping;

	public int TermCount => _termCount;

	public bool AllTermsMatched
	{
		get
		{
			if (_termsMatched == null)
			{
				return false;
			}
			bool result = true;
			for (int i = 0; i < _termsMatched.Length; i++)
			{
				if (!_termsMatched[i])
				{
					result = false;
				}
			}
			return result;
		}
	}

	public QuerySuggestionLangResPhrase(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string phrase, string mapping)
	{
		_tenantId = tenantId;
		_siteId = siteId;
		_webId = webId;
		_sourceId = sourceId;
		_phrase = phrase;
		_mapping = mapping;
		_termsMatched = null;
	}

	public QuerySuggestionLangResPhrase Clone()
	{
		QuerySuggestionLangResPhrase querySuggestionLangResPhrase = new QuerySuggestionLangResPhrase(_tenantId, _siteId, _webId, _sourceId, _phrase, _mapping);
		querySuggestionLangResPhrase._termCount = _termCount;
		return querySuggestionLangResPhrase;
	}

	public void SetTermCount(int iTermCount)
	{
		_termCount = iTermCount;
	}

	public void ResetMatchedTerms()
	{
		_termsMatched = new bool[_termCount];
		for (int i = 0; i < _termCount; i++)
		{
			_termsMatched[i] = false;
		}
	}

	public void SetMatchedTerm(int iOccurrence, int iLength)
	{
		for (int i = 0; i < iLength; i++)
		{
			_termsMatched[iOccurrence - 1 + i] = true;
		}
	}
}
