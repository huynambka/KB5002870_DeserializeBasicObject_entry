using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class QuerySuggestion
{
	public const int MaxQueryCount = 1000000;

	private Guid _tenantId;

	private Guid _siteId;

	private Guid _webId;

	private Guid _sourceId;

	private int _iQueryId;

	private string _strQuery;

	private string _strTermToReplace;

	private string _strAcronymToMatch;

	private int _iTermCount;

	private int _iQueryCount;

	private int _iExactTermCount;

	private int _iCorrectPositionTermCount;

	private TokenDictionary _tokens;

	private PhraseToTokenTree _wbTokens;

	private string _allTokens;

	private bool _fNoCapitalization;

	private bool _fPersonalQuery;

	private bool _fPrefixMatch;

	public Guid TenantId => _tenantId;

	public Guid SiteId => _siteId;

	public Guid WebId => _webId;

	public Guid SourceId => _sourceId;

	public string Query => _strQuery;

	public int QueryId => _iQueryId;

	public string TermToReplace => _strTermToReplace;

	public string Acronym => _strAcronymToMatch;

	public int TermCount => _iTermCount;

	public int QueryCount => _iQueryCount;

	public int ExactTermCount => _iExactTermCount;

	public int CorrectPositionTermCount => _iCorrectPositionTermCount;

	public bool PersonalQuery => _fPersonalQuery;

	public int PrefixMatchWithUserQuery
	{
		get
		{
			if (!_fPrefixMatch)
			{
				return 0;
			}
			return 1;
		}
	}

	public TokenDictionary Tokens => _tokens;

	public PhraseToTokenTree TokenTree => _wbTokens;

	public string QueryWithoutWordBreaking => _allTokens;

	public bool NoCapitalization
	{
		get
		{
			return _fNoCapitalization;
		}
		set
		{
			_fNoCapitalization = value;
		}
	}

	public QuerySuggestion(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, int iQueryId, string strQuery, PhraseToTokenTree tokenTree, int iTermCount, string strTermToReplace, string strAcronymToMatch, int iQueryCount, int iExactTermCount, int iCorrectPositionTermCount, bool fPersonalQuery, bool isPrefixMatchWithUserQuery)
	{
		_tenantId = tenantId;
		_siteId = siteId;
		_webId = webId;
		_sourceId = sourceId;
		_iQueryId = iQueryId;
		_strQuery = strQuery;
		_iTermCount = iTermCount;
		_strTermToReplace = strTermToReplace;
		_strAcronymToMatch = strAcronymToMatch;
		_iQueryCount = ((iQueryCount > 1000000) ? 1000000 : iQueryCount);
		_iExactTermCount = iExactTermCount;
		_iCorrectPositionTermCount = iCorrectPositionTermCount;
		_fPersonalQuery = fPersonalQuery;
		_fPrefixMatch = isPrefixMatchWithUserQuery;
		_tokens = new TokenDictionary();
		StringBuilder allTokens = new StringBuilder();
		tokenTree.ForEachNode(fIncludeInflections: true, delegate(TokenTreeNode token)
		{
			_tokens.AddToken(token);
			if (token.TokenType == TokenTreeNode.TokenTypes.Word || token.TokenType == TokenTreeNode.TokenTypes.CompoundWord)
			{
				allTokens.Append(token.Token);
			}
			return PhraseToTokenTree.TraversalContinuation.ContinueAll;
		});
		_allTokens = allTokens.ToString();
		_wbTokens = tokenTree;
	}

	public string GetCapitalizedQuery(SearchServiceApplication searchApp, CultureInfo queryCulture)
	{
		char[] array = _strQuery.ToCharArray();
		if (!_fNoCapitalization)
		{
			QuerySuggestions.s_CacheLock.AcquireReaderLock(-1);
			try
			{
				QuerySuggestionApplicationCache appCache = QuerySuggestions.GetAppCache(((SPPersistedObject)searchApp).Name);
				foreach (TokenTreeNode token2 in _wbTokens.Tokens)
				{
					string token = token2.Token;
					if (appCache.IsAcronym(_tenantId, token.ToUpper(queryCulture)))
					{
						for (int i = token2.SrcPos; i < token2.SrcPos + token2.SrcLen; i++)
						{
							array[i] = char.ToUpper(array[i], queryCulture);
						}
					}
					else
					{
						array[token2.SrcPos] = char.ToUpper(array[token2.SrcPos], queryCulture);
					}
				}
			}
			finally
			{
				QuerySuggestions.s_CacheLock.ReleaseReaderLock();
			}
		}
		return new string(array);
	}
}
