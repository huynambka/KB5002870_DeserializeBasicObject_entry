using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

internal class QuerySuggestions
{
	private const int SuggestionMultiplier = 100;

	private const int MinSuggestions = 10;

	private const int MaxIdenticalQueries = 10;

	private const int TermFrequencyCutOff = 1000;

	private const int MaxTermsToSuggest = 5;

	private Guid _tenantId;

	private Guid _siteId;

	private Guid _webId;

	private Guid _sourceId;

	private string _queryText;

	private CultureInfo _queryCulture;

	private bool _enableStemming;

	private int _iNumberOfQuerySuggestions;

	private int _iNumberOfResultSuggestions;

	private bool _fPreQuerySuggestions;

	private bool _fHitHighlighting;

	private bool _fCapitalizeFirstLetters;

	private bool _fPrefixMatchAllTerms;

	private bool _fZeroTermsSuggestions;

	private bool _showPeopleNameSuggestions;

	private static List<QuerySuggestionQuery> emptySuggestions = new List<QuerySuggestionQuery>();

	internal static Dictionary<string, QuerySuggestionApplicationCache> s_ApplicationCache = new Dictionary<string, QuerySuggestionApplicationCache>();

	internal static ReaderWriterLock s_CacheLock = new ReaderWriterLock();

	private SearchServiceApplication _searchApp;

	private int _titleTruncationMark1;

	private int _titleTruncationMark2;

	private static Regex s_regexRemoveQuerySyntax = new Regex("(?<del>\\b((AND)|(OR)|(NOT)|(NEAR))\\b)|(?<del>\\(|\\))|(?<del>((WORDS)|(ALL)|(ANY)|(NONE))\\([^\\)]*\\))|(?<del>(-|\\+)?((\\w+)|(\"(((\"\")|[^\"])*)\"))((<>)|(>=)|(<=)|:|=|>|<)((\"([^\"]+)\")|([^\\s\\(\\)]+)))|((?<del>\")((?<del>\"\")|[^\"])*(?<del>\"))|([^\\s\"\\(\\)]+)", RegexOptions.ExplicitCapture | RegexOptions.Compiled);

	public QuerySuggestions(QueryInternal q, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms, bool fZeroTermsSuggestions, SearchServiceApplication searchApp)
		: this(q, iNumberOfQuerySuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms, searchApp, -1, -1, fZeroTermsSuggestions)
	{
	}

	public QuerySuggestions(QueryInternal q, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms, SearchServiceApplication searchApp, int titleTruncationMark1, int titleTruncationMark2, bool fZeroTermsSuggestions)
	{
		_queryText = q.QueryProperties.QueryText;
		_queryCulture = q.QueryProperties.Culture;
		_enableStemming = q.QueryProperties.EnableStemming;
		_tenantId = (q.QueryProperties.PartitionId.Equals(Guid.Empty) ? SearchObjectOwner.DefaultTenantId : q.QueryProperties.PartitionId);
		_webId = q.QueryProperties.WebId;
		_sourceId = q.QueryProperties.SourceId;
		_iNumberOfQuerySuggestions = iNumberOfQuerySuggestions;
		_iNumberOfResultSuggestions = iNumberOfResultSuggestions;
		_fPreQuerySuggestions = fPreQuerySuggestions;
		_fHitHighlighting = fHitHighlighting;
		_fCapitalizeFirstLetters = fCapitalizeFirstLetters;
		_fPrefixMatchAllTerms = fPrefixMatchAllTerms;
		_fZeroTermsSuggestions = fZeroTermsSuggestions;
		_searchApp = searchApp;
		if (_sourceId == Guid.Empty)
		{
			_sourceId = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		}
		_titleTruncationMark1 = titleTruncationMark1;
		_titleTruncationMark2 = titleTruncationMark2;
	}

	public QuerySuggestions(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string queryText, CultureInfo culture, bool enableStemming, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms, SearchServiceApplication searchApp, int titleTruncationMark1 = -1, int titleTruncationMark2 = -1, bool fZeroTermsSuggestions = false)
	{
		_queryText = queryText;
		_queryCulture = culture;
		_enableStemming = enableStemming;
		_tenantId = (tenantId.Equals(Guid.Empty) ? SearchObjectOwner.DefaultTenantId : tenantId);
		_siteId = siteId;
		_webId = webId;
		_sourceId = sourceId;
		_iNumberOfQuerySuggestions = iNumberOfQuerySuggestions;
		_iNumberOfResultSuggestions = iNumberOfResultSuggestions;
		_fPreQuerySuggestions = fPreQuerySuggestions;
		_fHitHighlighting = fHitHighlighting;
		_fCapitalizeFirstLetters = fCapitalizeFirstLetters;
		_fPrefixMatchAllTerms = fPrefixMatchAllTerms;
		_fZeroTermsSuggestions = fZeroTermsSuggestions;
		_searchApp = searchApp;
		if (_sourceId == Guid.Empty)
		{
			_sourceId = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		}
		_titleTruncationMark1 = titleTruncationMark1;
		_titleTruncationMark2 = titleTruncationMark2;
	}

	public QuerySuggestions(QueryProperties q, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms, bool fZeroTermsSuggestions)
	{
		_queryText = q.QueryText;
		_queryCulture = q.Culture;
		_enableStemming = q.EnableStemming;
		_tenantId = (q.PartitionId.Equals(Guid.Empty) ? SearchObjectOwner.DefaultTenantId : q.PartitionId);
		_siteId = q.SiteId;
		_webId = q.WebId;
		_sourceId = q.SourceId;
		_iNumberOfQuerySuggestions = iNumberOfQuerySuggestions;
		_iNumberOfResultSuggestions = iNumberOfResultSuggestions;
		_fPreQuerySuggestions = fPreQuerySuggestions;
		_fHitHighlighting = fHitHighlighting;
		_fCapitalizeFirstLetters = fCapitalizeFirstLetters;
		_fPrefixMatchAllTerms = fPrefixMatchAllTerms;
		_fZeroTermsSuggestions = fZeroTermsSuggestions;
		_searchApp = SearchServiceApplication.GetApplication((Guid)q[QueryProperties.SearchApplicationIdKey]);
		_showPeopleNameSuggestions = q.ShowPeopleNameSuggestions;
		if (_sourceId == Guid.Empty)
		{
			_sourceId = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		}
	}

	public static QuerySuggestionApplicationCache GetAppCache(string strAppName)
	{
		return s_ApplicationCache[strAppName];
	}

	public QuerySuggestionResults GetSuggestions()
	{
		if (_queryText == null)
		{
			throw new ArgumentNullException("QueryText");
		}
		string text = NormalizeQuery(_queryText);
		bool flag = false;
		if (!_searchApp.QuerySuggestionsEnabled)
		{
			flag = true;
		}
		bool flag2 = false;
		if (text != _queryText)
		{
			flag2 = true;
			if (_fPreQuerySuggestions)
			{
				flag = true;
			}
		}
		if (flag)
		{
			return new QuerySuggestionResults(new QuerySuggestionQuery[0], new PersonalResultSuggestion[0], new string[0]);
		}
		bool flag3 = false;
		if (string.IsNullOrEmpty(_queryText) && !flag2 && !_fZeroTermsSuggestions)
		{
			flag3 = true;
		}
		string text2 = text.ToUpper(_queryCulture);
		List<QuerySuggestion> list = new List<QuerySuggestion>();
		List<QuerySuggestion> list2 = new List<QuerySuggestion>();
		CrcComputation crc = Ranking.CrcInit.Crc;
		int num = ((_iNumberOfQuerySuggestions > 0) ? (_iNumberOfQuerySuggestions * 100) : 10);
		s_CacheLock.AcquireReaderLock(-1);
		QuerySuggestionApplicationCache value = null;
		bool flag4 = false;
		if (s_ApplicationCache.TryGetValue(((SPPersistedObject)_searchApp).Name, out value))
		{
			if (value.ShouldRefresh())
			{
				flag4 = true;
			}
		}
		else
		{
			flag4 = true;
		}
		try
		{
			if (flag4)
			{
				LockCookie lockCookie = s_CacheLock.UpgradeToWriterLock(-1);
				try
				{
					if (value == null)
					{
						value = new QuerySuggestionApplicationCache(_searchApp);
						s_ApplicationCache.Add(((SPPersistedObject)_searchApp).Name, value);
					}
					value.PrepareLanguageResources();
				}
				finally
				{
					s_CacheLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
		}
		finally
		{
			s_CacheLock.ReleaseReaderLock();
		}
		TokenDictionary queryTerms = new TokenDictionary();
		TokenDictionary queryStems = new TokenDictionary();
		string[] arrTokens = new string[5];
		for (int i = 0; i < 5; i++)
		{
			arrTokens[i] = string.Empty;
		}
		int iToken = 0;
		TokenTreeNode lastToken = null;
		int iLastTokenIndex = -1;
		int queryTokenCount = 0;
		List<QuerySuggestionQuery> list4;
		List<PersonalResultSuggestion> list5;
		using (WordBreakerContext wbContext = WordBreakerService.Instance.CreateWordBreakerContext())
		{
			using StemmerContext stmContext = StemmerService.Instance.CreateStemmerContext();
			List<TokenTreeNode> list3 = null;
			PhraseToTokenTree phraseToTokenTree = null;
			if (!flag3 && !_fZeroTermsSuggestions)
			{
				phraseToTokenTree = new PhraseToTokenTree(wbContext, stmContext, _queryCulture.LCID, text2, fStemming: true, StemmerType.Standard);
				list3 = phraseToTokenTree.Tokens;
				int iLastTokenEndPosition = 0;
				phraseToTokenTree.ForEachNode(fIncludeInflections: true, delegate(TokenTreeNode token)
				{
					if (iToken >= 5)
					{
						return PhraseToTokenTree.TraversalContinuation.ContinueAll;
					}
					if (token.TokenType == TokenTreeNode.TokenTypes.Word || token.TokenType == TokenTreeNode.TokenTypes.CompoundWord || token.TokenType == TokenTreeNode.TokenTypes.Segment)
					{
						queryTerms.AddToken(token);
						if (token.TokenType != TokenTreeNode.TokenTypes.CompoundWord)
						{
							queryTokenCount++;
						}
						if (token.TokenType != TokenTreeNode.TokenTypes.Segment)
						{
							if (lastToken != null)
							{
								string token2 = lastToken.Token + token.Token;
								TokenTreeNode node = new TokenTreeNode(token2, lastToken.Position, 0, lastToken.Length + token.Length, lastToken.SrcPos, lastToken.SrcLen + token.SrcLen, TokenTreeNode.TokenTypes.CompoundWord);
								queryTerms.AddToken(node);
							}
							lastToken = token;
							iLastTokenEndPosition = token.SrcPos + token.SrcLen;
							iLastTokenIndex = iToken;
						}
						arrTokens[iToken] = token.Token;
						iToken++;
					}
					else
					{
						queryStems.AddToken(token);
					}
					return PhraseToTokenTree.TraversalContinuation.ContinueAll;
				});
				bool flag5 = false;
				for (int num2 = 0; num2 < iLastTokenIndex; num2++)
				{
					if (arrTokens[num2] == lastToken.Token)
					{
						flag5 = true;
					}
				}
				if ((iLastTokenEndPosition < text2.Length || flag5) && _fPreQuerySuggestions)
				{
					lastToken = null;
				}
			}
			SqlCommand sqlCommand = null;
			if (_fZeroTermsSuggestions)
			{
				sqlCommand = new SqlCommand("proc_MSS_GetZeroTermQuerySuggestions");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@tenantId", SqlDbType.UniqueIdentifier)).Value = _tenantId;
				sqlCommand.Parameters.Add(new SqlParameter("@siteId", SqlDbType.UniqueIdentifier)).Value = _siteId;
				sqlCommand.Parameters.Add(new SqlParameter("@webId", SqlDbType.UniqueIdentifier)).Value = _webId;
				sqlCommand.Parameters.Add(new SqlParameter("@sourceId", SqlDbType.UniqueIdentifier)).Value = _sourceId;
				sqlCommand.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar)).Value = SearchAdminUtils.GetCurrentUserName();
				sqlCommand.Parameters.Add(new SqlParameter("@nMaxSuggestions", SqlDbType.Int)).Value = num;
				sqlCommand.Parameters.Add(new SqlParameter("@nMaxResultSuggestions", SqlDbType.Int)).Value = num;
				sqlCommand.Parameters.Add(new SqlParameter("@QueryFrequencyThreshold", SqlDbType.Int)).Value = _searchApp.HeadQueryFrequencyThreshold;
			}
			else
			{
				sqlCommand = new SqlCommand("proc_MSS_GetQuerySuggestions");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@tenantId", SqlDbType.UniqueIdentifier)).Value = _tenantId;
				sqlCommand.Parameters.Add(new SqlParameter("@siteId", SqlDbType.UniqueIdentifier)).Value = _siteId;
				sqlCommand.Parameters.Add(new SqlParameter("@webId", SqlDbType.UniqueIdentifier)).Value = _webId;
				sqlCommand.Parameters.Add(new SqlParameter("@sourceId", SqlDbType.UniqueIdentifier)).Value = _sourceId;
				sqlCommand.Parameters.Add(new SqlParameter("@q", SqlDbType.NVarChar)).Value = text2;
				sqlCommand.Parameters.Add(new SqlParameter("@qHash", SqlDbType.Int)).Value = QueryLogUtility.GetHash(crc, text2, _queryCulture.LCID);
				sqlCommand.Parameters.Add(new SqlParameter("@nTerms", SqlDbType.Int)).Value = iToken;
				sqlCommand.Parameters.Add(new SqlParameter("@nMaxSuggestions", SqlDbType.Int)).Value = num;
				sqlCommand.Parameters.Add(new SqlParameter("@nMaxResultSuggestions", SqlDbType.Int)).Value = num;
				sqlCommand.Parameters.Add(new SqlParameter("@LastTerm", SqlDbType.NVarChar)).Value = ((_fPreQuerySuggestions && lastToken != null) ? lastToken.Token : string.Empty);
				sqlCommand.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar)).Value = SearchAdminUtils.GetCurrentUserName();
				sqlCommand.Parameters.Add(new SqlParameter("@QueryFrequencyThreshold", SqlDbType.Int)).Value = _searchApp.HeadQueryFrequencyThreshold;
				sqlCommand.Parameters.Add(new SqlParameter("@TermFrequencyCutOff", SqlDbType.Int)).Value = 1000;
				for (iToken = 0; iToken < 5; iToken++)
				{
					sqlCommand.Parameters.Add(new SqlParameter("@qHash" + iToken, SqlDbType.Int)).Value = QueryLogUtility.GetHash(crc, arrTokens[iToken], _queryCulture.LCID);
					sqlCommand.Parameters.Add(new SqlParameter("@q" + iToken, SqlDbType.NVarChar)).Value = (_fPrefixMatchAllTerms ? arrTokens[iToken] : string.Empty);
				}
				for (iToken = 0; iToken < 4; iToken++)
				{
					sqlCommand.Parameters.Add(new SqlParameter("@qHash" + iToken + (iToken + 1), SqlDbType.Int)).Value = QueryLogUtility.GetHash(crc, arrTokens[iToken] + arrTokens[iToken + 1], _queryCulture.LCID);
				}
			}
			SqlSession searchSettingsStoreSqlSession = _searchApp.SearchSettingsStoreSqlSession;
			int[] array = new int[10];
			int num3 = 0;
			for (int num4 = 0; num4 < 10; num4++)
			{
				array[num4] = -1;
			}
			using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string text3 = (string)sqlDataReader[0];
				int num5 = (int)sqlDataReader[1];
				int iTermCount = (int)sqlDataReader[2];
				string text4 = (string)sqlDataReader[3];
				string text5 = (string)sqlDataReader[4];
				int iQueryCount = (int)sqlDataReader[5];
				_ = (int)sqlDataReader[7];
				bool fPersonalQuery = (bool)sqlDataReader[8];
				string text6 = NormalizeQuery(text3);
				if (text3 != text6 || (text5.Length > 0 && text5 != text3.ToUpper(_queryCulture)))
				{
					continue;
				}
				int num6 = 0;
				int num7 = 0;
				bool flag6 = false;
				queryTerms.PrepareMatching();
				if (text4.Length > 0)
				{
					if (text4 == text2)
					{
						flag6 = true;
					}
					else if (!queryTerms.MatchTokenForRanking(text4, 0, fPrefixMatch: false))
					{
						continue;
					}
				}
				PhraseToTokenTree phraseToTokenTree2 = new PhraseToTokenTree(wbContext, stmContext, _queryCulture.LCID, text6, fStemming: true, StemmerType.Standard);
				bool fCountedLastToken = false;
				bool fLastTokenPositionMatch = false;
				bool fMatchedLastToken = false;
				bool fMatchedLastTokenExact = false;
				bool fLastTokenSegmentMatch = false;
				if (!_fZeroTermsSuggestions)
				{
					phraseToTokenTree2.ForEachNode(fIncludeInflections: false, delegate(TokenTreeNode token)
					{
						if (_fPrefixMatchAllTerms)
						{
							queryTerms.MatchTokenForRanking(token.Token, token.Position, fPrefixMatch: true);
						}
						else if (_fPreQuerySuggestions && lastToken != null)
						{
							if (!queryTerms.MatchTokenForRanking(token.Token, token.Position, fPrefixMatch: false))
							{
								if (!fMatchedLastToken && token.Token.StartsWith(lastToken.Token, StringComparison.OrdinalIgnoreCase))
								{
									fCountedLastToken = true;
									fMatchedLastToken = true;
									if (iLastTokenIndex + 1 == token.Position)
									{
										fLastTokenPositionMatch = true;
									}
								}
							}
							else if (token.Token == lastToken.Token)
							{
								fMatchedLastToken = true;
								fMatchedLastTokenExact = true;
								if (token.SegmentPositionInCompound > 0)
								{
									fLastTokenSegmentMatch = true;
								}
							}
						}
						else
						{
							queryTerms.MatchTokenForRanking(token.Token, token.Position, fPrefixMatch: false);
						}
						return PhraseToTokenTree.TraversalContinuation.ContinueAll;
					});
					if (flag6)
					{
						num7 = (num6 = queryTokenCount);
					}
					else
					{
						num6 = queryTerms.CountMatchedTokens;
						num7 = queryTerms.CountMatchedPositionTokens;
						if (fCountedLastToken && !fMatchedLastTokenExact)
						{
							num6++;
						}
						if (fLastTokenPositionMatch && !fLastTokenSegmentMatch)
						{
							num7++;
						}
					}
					if ((queryTokenCount >= 2 && num6 < 2) || (_fPreQuerySuggestions && !_fPrefixMatchAllTerms && !fMatchedLastToken && lastToken != null))
					{
						continue;
					}
				}
				QuerySuggestion querySuggestion = new QuerySuggestion(_tenantId, _siteId, Guid.Empty, Guid.Empty, num5, text3, phraseToTokenTree2, iTermCount, text4, text5, iQueryCount, num6, num7, fPersonalQuery, !_fZeroTermsSuggestions && text6.StartsWith(text, ignoreCase: true, _queryCulture));
				if (!_fZeroTermsSuggestions)
				{
					if (_fPreQuerySuggestions && num6 < queryTokenCount)
					{
						continue;
					}
					if (queryTokenCount <= querySuggestion.Tokens.Count && !queryStems.ContainsUniqueTerm(querySuggestion.Tokens))
					{
						if (num3 < 10)
						{
							array[num3] = num5;
							num3++;
						}
						if (num3 > 1)
						{
							continue;
						}
					}
				}
				list.Add(querySuggestion);
			}
			list.Sort(delegate(QuerySuggestion x, QuerySuggestion y)
			{
				double num10 = 0.1;
				double num11 = (double)(x.CorrectPositionTermCount * 2 + x.ExactTermCount) + (double)x.PrefixMatchWithUserQuery * num10;
				double num12 = (double)(y.CorrectPositionTermCount * 2 + y.ExactTermCount) + (double)y.PrefixMatchWithUserQuery * num10;
				if (num11 > num12)
				{
					return -1;
				}
				if (num11 < num12)
				{
					return 1;
				}
				if (x.QueryCount > y.QueryCount)
				{
					return -1;
				}
				return (x.QueryCount < y.QueryCount) ? 1 : string.Compare(x.Query, y.Query);
			});
			if (!flag3 && !_fZeroTermsSuggestions)
			{
				QuerySuggestion substitution = GetSubstitution(text, lastToken, list3.Count, phraseToTokenTree, _queryCulture);
				if (substitution != null)
				{
					list2.Add(substitution);
				}
			}
			foreach (QuerySuggestion item2 in list)
			{
				if (list2.Count >= _iNumberOfQuerySuggestions)
				{
					break;
				}
				if (IsQueryBlockListed(item2, _queryCulture))
				{
					continue;
				}
				bool flag7 = true;
				foreach (QuerySuggestion item3 in list2)
				{
					flag7 = item2.Tokens.ContainsUniqueTerm(item3.Tokens);
					if (flag7)
					{
						if (item3.QueryWithoutWordBreaking == item2.QueryWithoutWordBreaking)
						{
							flag7 = false;
							break;
						}
						continue;
					}
					break;
				}
				if (flag7)
				{
					list2.Add(item2);
				}
			}
			list4 = new List<QuerySuggestionQuery>();
			foreach (QuerySuggestion item4 in list2)
			{
				list4.Add(new QuerySuggestionQuery(DecorateQuery(item4, queryTerms, lastToken), item4.Query, item4.PersonalQuery));
			}
			sqlDataReader.NextResult();
			list5 = new List<PersonalResultSuggestion>();
			while (sqlDataReader.Read() && list5.Count < _iNumberOfResultSuggestions)
			{
				int num8 = (int)sqlDataReader[0];
				string text7 = (string)sqlDataReader[1];
				string text8 = (string)sqlDataReader[2];
				int clickCount = (int)sqlDataReader[3];
				DateTime searchTime = (DateTime)sqlDataReader[4];
				bool isBestBet = (bool)sqlDataReader[5];
				bool flag8 = false;
				bool flag9 = false;
				for (int num9 = 0; num9 < 10 && array[num9] != -1; num9++)
				{
					if (num8 == array[num9])
					{
						flag9 = true;
						break;
					}
				}
				if (flag9 || _iNumberOfQuerySuggestions == 0)
				{
					flag8 = true;
				}
				else
				{
					foreach (QuerySuggestion item5 in list2)
					{
						if (item5.QueryId == num8)
						{
							flag8 = true;
							break;
						}
					}
				}
				bool flag10 = false;
				foreach (PersonalResultSuggestion item6 in list5)
				{
					if (item6.Url == text7)
					{
						flag10 = true;
					}
				}
				if ((flag8 || flag3) && !flag10)
				{
					PersonalResultSuggestion item = new PersonalResultSuggestion(text7, text8, HighlightStringForResults(text8, queryTerms, lastToken, wbContext, stmContext, _titleTruncationMark1, _titleTruncationMark2), isBestBet, clickCount, searchTime);
					list5.Add(item);
				}
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read() && list5.Count < _iNumberOfResultSuggestions)
			{
				string text9 = (string)sqlDataReader[0];
				string text10 = (string)sqlDataReader[1];
				string text11 = (string)sqlDataReader[2];
				int clickCount2 = (int)sqlDataReader[3];
				DateTime searchTime2 = (DateTime)sqlDataReader[4];
				string text12 = NormalizeCase(text9, _queryCulture);
				bool flag11 = false;
				if (text12 == NormalizeCase(_queryText, _queryCulture) || _iNumberOfQuerySuggestions == 0)
				{
					flag11 = true;
				}
				else
				{
					foreach (QuerySuggestionQuery item7 in list4)
					{
						if (NormalizeCase(item7.OriginalQuery, _queryCulture) == text12)
						{
							flag11 = true;
						}
					}
				}
				if (!flag11 && !flag3)
				{
					list4.Insert(0, new QuerySuggestionQuery(HighlightString(text9, queryTerms, lastToken, wbContext, stmContext), text9, isPersonal: true));
				}
				bool flag12 = false;
				foreach (PersonalResultSuggestion item8 in list5)
				{
					if (item8.Url == text10)
					{
						flag12 = true;
						break;
					}
				}
				if (!flag12 && (flag3 || !string.IsNullOrEmpty(text2)))
				{
					list5.Add(new PersonalResultSuggestion(text10, text11, HighlightStringForResults(text11, queryTerms, lastToken, wbContext, stmContext, _titleTruncationMark1, _titleTruncationMark2), isBestBet: false, clickCount2, searchTime2));
				}
			}
			list5.Sort(delegate(PersonalResultSuggestion x, PersonalResultSuggestion y)
			{
				if (x.ClickCount > y.ClickCount)
				{
					return -1;
				}
				if (x.ClickCount > y.ClickCount)
				{
					return 1;
				}
				if (x.SearchTime > y.SearchTime)
				{
					return -1;
				}
				return (x.SearchTime < y.SearchTime) ? 1 : 0;
			});
		}
		string[] names = new string[0];
		if (_showPeopleNameSuggestions)
		{
			string errMessage = null;
			List<string> suggestedNames = null;
			bool nameSuggestions = new PeopleNameSuggestionManager(_tenantId, _searchApp, list4, text2, _queryCulture).GetNameSuggestions(out suggestedNames, out errMessage);
			if (!nameSuggestions || suggestedNames == null)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2450700u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Name suggestions did not return any fuzzy matches for query. Status: {0}, Error message: {1}", nameSuggestions, errMessage);
				}
			}
			else
			{
				names = suggestedNames.ToArray();
			}
		}
		return new QuerySuggestionResults(list4.ToArray(), list5.ToArray(), names);
	}

	private string NormalizeQuery(string searchQuery)
	{
		return s_regexRemoveQuerySyntax.Replace(searchQuery, ReplaceKeywords);
	}

	private static string ReplaceKeywords(Match match)
	{
		if (!string.IsNullOrEmpty(match.Groups["del"].Value))
		{
			return string.Empty;
		}
		return match.Value;
	}

	private bool IsQueryBlockListed(QuerySuggestion qs, CultureInfo culture)
	{
		s_CacheLock.AcquireReaderLock(-1);
		try
		{
			QuerySuggestionApplicationCache appCache = GetAppCache(((SPPersistedObject)_searchApp).Name);
			QuerySuggestionLangResPhraseIndex blockListIndex = appCache.GetBlockListIndex(culture);
			if (blockListIndex == null)
			{
				return false;
			}
			if (blockListIndex.FindMatchingPhrases(qs.TenantId, qs.SiteId, qs.WebId, qs.SourceId, qs.Tokens, KeywordInclusion.AllKeywords) != null)
			{
				return true;
			}
			if (blockListIndex.FindMatchingPhrases(qs.TenantId, qs.SiteId, qs.WebId, Guid.Empty, qs.Tokens, KeywordInclusion.AllKeywords) != null)
			{
				return true;
			}
			if (blockListIndex.FindMatchingPhrases(qs.TenantId, qs.SiteId, Guid.Empty, Guid.Empty, qs.Tokens, KeywordInclusion.AllKeywords) != null)
			{
				return true;
			}
			if (blockListIndex.FindMatchingPhrases(qs.TenantId, Guid.Empty, Guid.Empty, Guid.Empty, qs.Tokens, KeywordInclusion.AllKeywords) != null)
			{
				return true;
			}
			if (blockListIndex.FindMatchingPhrases(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, qs.Tokens, KeywordInclusion.AllKeywords) != null)
			{
				return true;
			}
		}
		finally
		{
			s_CacheLock.ReleaseReaderLock();
		}
		return false;
	}

	private QuerySuggestion GetSubstitution(string strQueryText, TokenTreeNode lastToken, int termCount, PhraseToTokenTree tokens, CultureInfo culture)
	{
		s_CacheLock.AcquireReaderLock(-1);
		try
		{
			if (lastToken != null && lastToken.Token.Length > 0)
			{
				QuerySuggestionApplicationCache appCache = GetAppCache(((SPPersistedObject)_searchApp).Name);
				QuerySuggestionLangResPhraseIndex substitutionIndex = appCache.GetSubstitutionIndex(culture);
				if (substitutionIndex != null)
				{
					TokenDictionary tokenDictionary = new TokenDictionary();
					tokenDictionary.AddToken(lastToken);
					List<QuerySuggestionLangResPhrase> list = substitutionIndex.FindMatchingPhrases(_tenantId, _siteId, _webId, _sourceId, tokenDictionary, KeywordInclusion.AnyKeyword);
					if (list == null && _sourceId != Guid.Empty)
					{
						list = substitutionIndex.FindMatchingPhrases(_tenantId, _siteId, _webId, Guid.Empty, tokenDictionary, KeywordInclusion.AnyKeyword);
					}
					if (list == null && _webId != Guid.Empty)
					{
						list = substitutionIndex.FindMatchingPhrases(_tenantId, _siteId, Guid.Empty, Guid.Empty, tokenDictionary, KeywordInclusion.AnyKeyword);
					}
					if (list == null && _siteId != Guid.Empty)
					{
						list = substitutionIndex.FindMatchingPhrases(_tenantId, Guid.Empty, Guid.Empty, Guid.Empty, tokenDictionary, KeywordInclusion.AnyKeyword);
					}
					if (list == null && _tenantId != Guid.Empty)
					{
						list = substitutionIndex.FindMatchingPhrases(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, tokenDictionary, KeywordInclusion.AnyKeyword);
					}
					if (list != null && list.Count > 0 && strQueryText.Length > lastToken.Token.Length + 1)
					{
						QuerySuggestionLangResPhrase querySuggestionLangResPhrase = list[0];
						string strB = " " + lastToken.Token;
						if (string.Compare(strQueryText, strQueryText.Length - lastToken.Token.Length - 1, strB, 0, lastToken.Token.Length, StringComparison.OrdinalIgnoreCase) == 0)
						{
							string strQuery = strQueryText.Substring(0, strQueryText.Length - lastToken.Token.Length - 1).TrimEnd() + " " + querySuggestionLangResPhrase.Mapping;
							PhraseToTokenTree phraseToTokenTree = tokens.Clone();
							phraseToTokenTree.AddToken(querySuggestionLangResPhrase.Mapping);
							QuerySuggestion querySuggestion = new QuerySuggestion(_tenantId, _siteId, _webId, _sourceId, -1, strQuery, phraseToTokenTree, termCount + 1, string.Empty, string.Empty, 1000000, termCount + 1, termCount + 1, fPersonalQuery: false, isPrefixMatchWithUserQuery: false);
							querySuggestion.NoCapitalization = true;
							return querySuggestion;
						}
					}
				}
			}
		}
		finally
		{
			s_CacheLock.ReleaseReaderLock();
		}
		return null;
	}

	private string HighlightStringValue(TokenDictionary queryTokens, TokenTreeNode lastToken, PhraseToTokenTree valueTokenTree, string value, string highlightingTagName, string truncationTagName = "", int hhTitleWbMarker1 = -1, int hhTitleWbMarker2 = -1)
	{
		StringBuilder sbHighlighted = new StringBuilder(valueTokenTree.Length * 2);
		List<int> wbTruncationMarkers = new List<int>();
		if (hhTitleWbMarker1 >= 0)
		{
			wbTruncationMarkers.Add(hhTitleWbMarker1);
		}
		if (hhTitleWbMarker2 >= 0)
		{
			wbTruncationMarkers.Add(hhTitleWbMarker2);
		}
		wbTruncationMarkers.Sort();
		string openTag = "<" + highlightingTagName + ">";
		string closeTag = "</" + highlightingTagName + ">";
		string truncationTag = (string.IsNullOrEmpty(truncationTagName) ? string.Empty : ("<" + truncationTagName + "/>"));
		int iProcessedPosition = 0;
		int wbMarkerMappedInd = 0;
		int wbMarkerInsertedInd = 0;
		int lastWordEnd = 0;
		int lastHighlightedWordEnd = 0;
		valueTokenTree.ForEachNode(fIncludeInflections: true, delegate(TokenTreeNode tokenNode)
		{
			int iLongestMatchingToken = 0;
			bool flag = false;
			if (lastHighlightedWordEnd <= tokenNode.SrcPos)
			{
				if (queryTokens.MatchToken(tokenNode, _fPrefixMatchAllTerms, out iLongestMatchingToken))
				{
					lastHighlightedWordEnd = tokenNode.SrcPos + tokenNode.SrcLen;
					flag = true;
				}
				else if (lastToken != null && tokenNode.Token.StartsWith(lastToken.Token, StringComparison.OrdinalIgnoreCase))
				{
					iLongestMatchingToken = lastToken.Token.Length;
					lastHighlightedWordEnd = tokenNode.SrcPos + iLongestMatchingToken;
					flag = true;
				}
			}
			if (lastWordEnd <= tokenNode.SrcPos && (tokenNode.TokenType == TokenTreeNode.TokenTypes.Word || tokenNode.TokenType == TokenTreeNode.TokenTypes.AltWord || tokenNode.TokenType == TokenTreeNode.TokenTypes.CompoundWord))
			{
				for (; wbMarkerMappedInd < wbTruncationMarkers.Count; wbMarkerMappedInd++)
				{
					int num = wbTruncationMarkers[wbMarkerMappedInd];
					if (lastWordEnd > num || tokenNode.SrcPos + tokenNode.SrcLen <= num)
					{
						break;
					}
					wbTruncationMarkers[wbMarkerMappedInd] = lastWordEnd;
				}
				lastWordEnd = tokenNode.SrcPos + tokenNode.SrcLen;
			}
			if (flag)
			{
				if (iLongestMatchingToken > tokenNode.SrcLen)
				{
					iLongestMatchingToken = tokenNode.SrcLen;
				}
				AppendNoHighlightedText(value, sbHighlighted, tokenNode.SrcPos, iProcessedPosition, wbTruncationMarkers, wbMarkerInsertedInd, wbMarkerMappedInd, truncationTag);
				wbMarkerInsertedInd = wbMarkerMappedInd;
				sbHighlighted.Append(openTag);
				if (iLongestMatchingToken > 0)
				{
					sbHighlighted.Append(SPHttpUtility.HtmlEncode(value.Substring(tokenNode.SrcPos, iLongestMatchingToken)));
				}
				sbHighlighted.Append(closeTag);
				iProcessedPosition = tokenNode.SrcPos + iLongestMatchingToken;
				return PhraseToTokenTree.TraversalContinuation.StopFormsAndSegments;
			}
			return PhraseToTokenTree.TraversalContinuation.ContinueAll;
		});
		AppendNoHighlightedText(value, sbHighlighted, value.Length, iProcessedPosition, wbTruncationMarkers, wbMarkerInsertedInd, wbMarkerMappedInd, truncationTag);
		return sbHighlighted.ToString();
	}

	private static void AppendNoHighlightedText(string value, StringBuilder sbHighlighted, int tokenStartPos, int iProcessedPosition, List<int> wbTruncationMarkers, int wbMarkerInsertedInd, int wbMarkerMappedInd, string truncationTag)
	{
		if (tokenStartPos <= iProcessedPosition)
		{
			return;
		}
		int num = iProcessedPosition;
		while (wbMarkerInsertedInd < wbMarkerMappedInd)
		{
			int num2 = wbTruncationMarkers[wbMarkerInsertedInd];
			if (num2 >= num)
			{
				sbHighlighted.Append(SPHttpUtility.HtmlEncode(value.Substring(num, num2 - num)));
				sbHighlighted.Append(truncationTag);
				num = num2;
			}
			wbMarkerInsertedInd++;
		}
		sbHighlighted.Append(SPHttpUtility.HtmlEncode(value.Substring(num, tokenStartPos - num)));
	}

	private string DecorateQuery(QuerySuggestion qs, TokenDictionary queryTokens, TokenTreeNode lastToken)
	{
		string text = qs.Query;
		if (_fCapitalizeFirstLetters)
		{
			text = qs.GetCapitalizedQuery(_searchApp, _queryCulture);
		}
		if (_fHitHighlighting)
		{
			text = HighlightStringValue(queryTokens, lastToken, qs.TokenTree, text, "B");
		}
		return text;
	}

	public string HighlightString(string value, TokenDictionary queryTokens, TokenTreeNode lastToken, WordBreakerContext wbContext, StemmerContext stmContext)
	{
		string text = value;
		if (_fHitHighlighting)
		{
			PhraseToTokenTree valueTokenTree = new PhraseToTokenTree(wbContext, stmContext, _queryCulture.LCID, value, fStemming: true, StemmerType.Standard);
			text = HighlightStringValue(queryTokens, lastToken, valueTokenTree, text, "B");
		}
		return text;
	}

	public string HighlightStringForResults(string value, TokenDictionary queryTokens, TokenTreeNode lastToken, WordBreakerContext wbContext, StemmerContext stmContext, int hhTitleWbMarker1, int hhTitleWbMarker2)
	{
		string text = value;
		if (_fHitHighlighting)
		{
			PhraseToTokenTree valueTokenTree = new PhraseToTokenTree(wbContext, stmContext, _queryCulture.LCID, value, fStemming: true, StemmerType.Standard);
			text = HighlightStringValue(queryTokens, lastToken, valueTokenTree, text, "c0", "t0", hhTitleWbMarker1, hhTitleWbMarker2);
		}
		return text;
	}

	internal static string NormalizeCase(string value, CultureInfo culture)
	{
		return value.ToUpper(culture);
	}
}
