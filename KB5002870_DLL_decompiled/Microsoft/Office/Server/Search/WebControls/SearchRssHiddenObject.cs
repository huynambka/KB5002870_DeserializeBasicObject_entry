using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SearchRssHiddenObject
{
	private enum PropertyType
	{
		Numberic,
		Text,
		DateTime
	}

	internal const string m_strImageUrl = "imageurl";

	internal const string m_strImageUrlDesc = "imageurldescription";

	internal const string m_csFreetextStartText = "freetext(defaultproperties,'";

	internal const int m_IPixelSize = 16;

	private bool m_fDoneQuery;

	private PagingCookie m_PagingCookie;

	private string m_strScope;

	private string m_strContextualScopeUrl;

	private SearchServiceApplicationProxy m_SearchProxy;

	private SearchServiceApplicationInfo m_SearchServiceApplicationInfo;

	private Page thisPage;

	private int m_iStartAt = 1;

	private int m_RowCount;

	private SrhdcException m_Exception;

	private bool m_bViewFromUrl;

	private ResultTableCollection m_Result;

	private string m_strSerializedQuery;

	private int m_totalRows;

	private XmlDocument m_xmlResponseDoc;

	private string _dynamicSort;

	private XmlDocument m_xmlHighConfDoc;

	private bool m_bIsKeywordQuery;

	private static char[] m_split = new char[1] { ',' };

	private static Random s_random = new Random();

	private static readonly short DefaultSummaryLength = 270;

	private string m_resultsWebPartName = string.Empty;

	private bool _NeedCoreResults = true;

	private bool _NeedSpecialTerms;

	private bool _NeedHighConfResults;

	private bool _NeedStats;

	private string _keywordQuery;

	private bool _IsFullTextQuerySetFromForm;

	private string _fullTextQuery;

	private Uri _SiteUrl;

	private ResultsView _ResultView;

	private string _RankingModelID = string.Empty;

	private PeopleResultsView _PeopleResultView = PeopleResultsView.SocialDistance;

	private UserProfile _CurrentUserProfile;

	private SearcherInfo _CurrentSearcherInfo;

	private string _UserContextGroupID;

	private short _ResultsRequested = 10;

	private short _SummaryLength = DefaultSummaryLength;

	private short _MaxSnippetLength = (short)((DefaultSummaryLength > 200) ? (DefaultSummaryLength / 3) : DefaultSummaryLength);

	private short _DesiredSnippetLength = (short)((DefaultSummaryLength > 200) ? (DefaultSummaryLength / 4) : (DefaultSummaryLength / 2));

	private short _HighestResultsPage = 1000;

	private short _ForwardPages = 1;

	private int _Timeout;

	private bool _DuplicatesRemoved = true;

	private bool _StemmingEnabled;

	private bool _PhoneticEnabled;

	private bool _NicknamesEnabled;

	private bool _NoiseIgnored;

	private bool _enableUrlSmashing = true;

	private CultureInfo _SiteCulture = CultureInfo.CurrentCulture;

	private CultureInfo _ClientLanguage;

	private string _ImageIconUrl = "";

	private bool m_IsRssQuery;

	private StringCollection _SearchRequestProperties;

	private List<string> m_ScopesSearched;

	private string m_strContextualScope;

	private int m_BestBetRowCount;

	private int m_HighConfidenceRowCount;

	private bool m_saveForQLog;

	private bool _SpecialTermInformationAvailable;

	private string m_AndQueryInputText;

	private string m_PhraseQueryInputText;

	private string m_OrQueryInputText;

	private string m_NotQueryInputText;

	public string m_FullTextQuerySummary = string.Empty;

	private string m_ScopeQuery = string.Empty;

	private string m_LangQuery = string.Empty;

	private string m_PropQuery = string.Empty;

	private string m_PropLogOp = string.Empty;

	private Hashtable PropertiesTypesHashTable;

	private SearchProvider m_SearchProvider = SearchProvider.SharepointSearch;

	public string ResultsWebPartName
	{
		get
		{
			return m_resultsWebPartName;
		}
		set
		{
			m_resultsWebPartName = value;
		}
	}

	public PagingCookie PagingCookie
	{
		get
		{
			return m_PagingCookie;
		}
		set
		{
			m_PagingCookie = value;
		}
	}

	public SearchProvider SearchProvider
	{
		get
		{
			return m_SearchProvider;
		}
		set
		{
			m_SearchProvider = value;
		}
	}

	public string DynamicSorting
	{
		get
		{
			return _dynamicSort;
		}
		set
		{
			_dynamicSort = value;
		}
	}

	public string Scope
	{
		get
		{
			return m_strScope;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			m_strScope = value;
		}
	}

	public bool NeedCoreResults
	{
		get
		{
			return _NeedCoreResults;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_NeedCoreResults = value;
		}
	}

	public bool NeedSpecialTerms
	{
		get
		{
			return _NeedSpecialTerms;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_NeedSpecialTerms = value;
		}
	}

	public bool NeedHighConfResults
	{
		get
		{
			return _NeedHighConfResults;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_NeedHighConfResults = value;
		}
	}

	public bool NeedStats
	{
		get
		{
			return _NeedStats;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_NeedStats = value;
		}
	}

	public string KeywordQuery
	{
		get
		{
			return _keywordQuery;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_keywordQuery = value;
			if (!string.IsNullOrEmpty(value))
			{
				m_bIsKeywordQuery = true;
			}
		}
	}

	public bool IsFullTextQuerySetFromForm => _IsFullTextQuerySetFromForm;

	public string FullTextQuery
	{
		get
		{
			return _fullTextQuery;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_fullTextQuery = string.Format(CultureInfo.InvariantCulture, value, new object[1] { string.Empty });
		}
	}

	public Uri SiteUrl
	{
		get
		{
			return _SiteUrl;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_SiteUrl = value;
		}
	}

	public ResultsView ResultView
	{
		get
		{
			return _ResultView;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			if (!m_bViewFromUrl)
			{
				_ResultView = value;
			}
		}
	}

	public string RankingModelID
	{
		get
		{
			return _RankingModelID;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_RankingModelID = value;
		}
	}

	public PeopleResultsView PeopleResultView
	{
		get
		{
			return _PeopleResultView;
		}
		set
		{
			_PeopleResultView = value;
		}
	}

	public UserProfile CurrentUserProfile
	{
		get
		{
			return _CurrentUserProfile;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_CurrentUserProfile = value;
		}
	}

	public SearcherInfo CurrentSearcherInfo
	{
		get
		{
			return _CurrentSearcherInfo;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_CurrentSearcherInfo = value;
		}
	}

	public string UserContextGroupID
	{
		get
		{
			return _UserContextGroupID;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_UserContextGroupID = value;
		}
	}

	public short ResultsRequested
	{
		get
		{
			return _ResultsRequested;
		}
		set
		{
			_ResultsRequested = value;
		}
	}

	public short SummaryLength
	{
		get
		{
			return _SummaryLength;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_SummaryLength = value;
		}
	}

	public short MaxSnippetLength
	{
		get
		{
			return _MaxSnippetLength;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_MaxSnippetLength = value;
		}
	}

	public short DesiredSnippetLength
	{
		get
		{
			return _DesiredSnippetLength;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_DesiredSnippetLength = value;
		}
	}

	public short HighestResultsPage
	{
		get
		{
			return _HighestResultsPage;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_HighestResultsPage = value;
		}
	}

	public short ForwardPages
	{
		get
		{
			return _ForwardPages;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_ForwardPages = value;
		}
	}

	public int TimeOut
	{
		get
		{
			return _Timeout;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_Timeout = value;
		}
	}

	public bool DuplicatesRemoved
	{
		get
		{
			return _DuplicatesRemoved;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_DuplicatesRemoved = value;
		}
	}

	public bool StemmingEnabled
	{
		get
		{
			return _StemmingEnabled;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_StemmingEnabled = value;
		}
	}

	public bool PhoneticEnabled
	{
		get
		{
			return _PhoneticEnabled;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_PhoneticEnabled = value;
		}
	}

	public bool NicknamesEnabled
	{
		get
		{
			return _NicknamesEnabled;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_NicknamesEnabled = value;
		}
	}

	public bool NoiseIgnored
	{
		get
		{
			return _NoiseIgnored;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_NoiseIgnored = value;
		}
	}

	public bool EnableUrlSmashing
	{
		get
		{
			return _enableUrlSmashing;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_enableUrlSmashing = value;
		}
	}

	public CultureInfo SiteCulture
	{
		get
		{
			return _SiteCulture;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_SiteCulture = value;
		}
	}

	internal CultureInfo ClientLanguage
	{
		get
		{
			return _ClientLanguage;
		}
		set
		{
			_ClientLanguage = value;
		}
	}

	public string ImageIconUrl
	{
		get
		{
			return _ImageIconUrl;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			_ImageIconUrl = value;
		}
	}

	public int StartAt
	{
		get
		{
			return m_iStartAt;
		}
		set
		{
			m_iStartAt = value;
		}
	}

	public long TotalResults
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return Convert.ToInt64(m_totalRows);
		}
	}

	public short ResultsReturned
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return Convert.ToInt16(m_RowCount);
		}
	}

	public string[] IgnoredNoiseWords
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_Result.IgnoredNoiseWords;
		}
	}

	public string DidYouMean
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			if (m_BestBetRowCount > 0 || m_HighConfidenceRowCount > 0)
			{
				return null;
			}
			return m_Result.SpellingSuggestion;
		}
	}

	internal bool IsRssQuery
	{
		get
		{
			return m_IsRssQuery;
		}
		set
		{
			if (m_fDoneQuery)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_TooLate));
			}
			m_IsRssQuery = value;
		}
	}

	internal string SerializedQuery
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_strSerializedQuery;
		}
	}

	public int ElapsedTime
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_Result.ElapsedTime;
		}
	}

	public int SqlTime
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_Result.DatabaseTime;
		}
	}

	public StringCollection SearchRequestProperties
	{
		get
		{
			if (_SearchRequestProperties == null)
			{
				_SearchRequestProperties = new StringCollection();
			}
			return _SearchRequestProperties;
		}
		set
		{
			_SearchRequestProperties = value;
		}
	}

	private List<string> _ScopesSearched
	{
		get
		{
			if (m_ScopesSearched == null)
			{
				m_ScopesSearched = new List<string>();
			}
			return m_ScopesSearched;
		}
	}

	internal string[] ScopesSearched
	{
		get
		{
			if (!m_saveForQLog)
			{
				throw new Exception("Value was not recorded because query logging is not enabled.");
			}
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			if (m_ScopesSearched == null)
			{
				return null;
			}
			return m_ScopesSearched.ToArray();
		}
	}

	internal string ContextualScopeUrl
	{
		get
		{
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_strContextualScopeUrl;
		}
	}

	internal string ContextualScope
	{
		get
		{
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_strContextualScope;
		}
	}

	internal int BestBetsReturned
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_BestBetRowCount;
		}
	}

	internal int HighConfidenceResultsReturned
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_HighConfidenceRowCount;
		}
	}

	internal string QueryServer
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_Result.QueryMachine;
		}
	}

	internal bool SaveInfoForQueryLogging => m_saveForQLog;

	internal bool SpecialTermInformationAvailable => _SpecialTermInformationAvailable;

	public XmlDocument CoreResults
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_xmlResponseDoc;
		}
	}

	public XmlDocument HighConfidenceResults
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return m_xmlHighConfDoc;
		}
	}

	internal Guid TenantId => Guid.Empty;

	public IDataReader RefinementResults
	{
		get
		{
			if (!m_fDoneQuery)
			{
				GetResultData();
			}
			if (m_Exception != null)
			{
				throw m_Exception;
			}
			return null;
		}
	}

	public string FullTextQuerySummary
	{
		get
		{
			if (m_FullTextQuerySummary.Length >= 12)
			{
				return m_FullTextQuerySummary.Substring(10, m_FullTextQuerySummary.Length - 12);
			}
			return string.Empty;
		}
	}

	public static string MakeValidXml(string xmlText)
	{
		return Microsoft.SharePoint.Portal.WebControls.SearchCommon.MakeValidXml(xmlText);
	}

	private SearchRssHiddenObject(Control cContorl, QueryId qryId)
	{
		thisPage = cContorl.Page;
		SPServiceContext current = SPServiceContext.Current;
		m_SearchProxy = ((current != (SPServiceContext)null) ? ((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(current)) : null);
		if ((SPPersistedObject)(object)m_SearchProxy == (SPPersistedObject)null)
		{
			throw new SrhdcException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoSearchApp), 2);
		}
		m_SearchServiceApplicationInfo = GetSearchServiceApplicationInfo();
		m_saveForQLog = m_SearchServiceApplicationInfo != null && m_SearchServiceApplicationInfo.QueryLoggingEnabled;
		FetchDataFromUrl(qryId);
	}

	internal void FetchDataFromForm()
	{
		bool flag = false;
		string defaultScopeName = null;
		string text = string.Empty;
		string[] allKeys = thisPage.Request.Form.AllKeys;
		foreach (string text2 in allKeys)
		{
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			bool flag2 = false;
			if (text2.Contains("ASB_TQS_"))
			{
				flag2 = StoreTextSectionInput(text2);
			}
			else if (text2.Contains("ASB_SS_"))
			{
				flag2 = StoreScopeSectionInput(text2, ref defaultScopeName);
			}
			else if (text2.Contains("ASB_PS_"))
			{
				flag2 = StorePropertiesSectionInput(text2);
			}
			else if (text2.Contains("ASB_ResType_Query"))
			{
				text = thisPage.Request.Form["ASB_ResType_Query"];
				if (string.IsNullOrEmpty(text))
				{
					text = string.Empty;
				}
			}
			if (!flag)
			{
				flag = flag2;
			}
		}
		if (!flag)
		{
			return;
		}
		if (string.IsNullOrEmpty(m_ScopeQuery))
		{
			if (!string.IsNullOrEmpty(defaultScopeName))
			{
				m_ScopeQuery = "\"scope\" = '" + defaultScopeName + "'";
			}
			else if (Scope != null)
			{
				m_ScopeQuery = "\"scope\" = '" + Scope + "'";
			}
		}
		FullTextQuery = ComposeFullTextQuery(text);
		_IsFullTextQuerySetFromForm = true;
	}

	private void FetchDataFromUrl(QueryId qryId)
	{
		string text = null;
		try
		{
			if (qryId == QueryId.Query1)
			{
				text = "k";
				if (thisPage.Request.QueryString[text] != null)
				{
					KeywordQuery = thisPage.Request.QueryString[text];
				}
				if (!string.IsNullOrEmpty(KeywordQuery))
				{
					m_bIsKeywordQuery = true;
				}
				text = "a";
				if (thisPage.Request.QueryString[text] != null)
				{
					KeywordQuery = KeywordQuery + " " + thisPage.Request.QueryString[text];
				}
			}
			text = SearchCommon.m_csQIScopesArr[(int)qryId];
			if (thisPage.Request.QueryString[text] != null)
			{
				m_strScope = thisPage.Request.QueryString[text];
			}
			else if (qryId == QueryId.Query1)
			{
				text = "s";
				if (thisPage.Request.QueryString[text] != null)
				{
					m_strScope = thisPage.Request.QueryString[text];
				}
			}
			text = SearchCommon.m_csQIContextualScopeUrlArr[(int)qryId];
			if (thisPage.Request.QueryString[text] != null)
			{
				m_strContextualScopeUrl = thisPage.Request.QueryString[text];
			}
			else if (qryId == QueryId.Query1)
			{
				text = "u";
				if (thisPage.Request.QueryString[text] != null)
				{
					m_strContextualScopeUrl = thisPage.Request.QueryString[text];
				}
			}
			text = SearchCommon.m_csQIContextualScopeArr[(int)qryId];
			if (thisPage.Request.QueryString[text] != null)
			{
				m_strContextualScope = thisPage.Request.QueryString[text];
			}
			else if (qryId == QueryId.Query1)
			{
				text = "cs";
				if (thisPage.Request.QueryString[text] != null)
				{
					m_strContextualScope = thisPage.Request.QueryString[text];
				}
			}
			text = SearchCommon.m_csQIStartAtArr[(int)qryId];
			if (thisPage.Request.QueryString[text] != null)
			{
				int num = 1;
				try
				{
					num = Convert.ToInt32(thisPage.Request.QueryString[text]);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1684943719u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "startAt value is not valid");
				}
				m_iStartAt = ((num <= 0) ? 1 : num);
				ULS.SendTraceTag(1684943720u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FetchDataFromURL start at: {0} param: {1}", m_iStartAt.ToString(), text);
			}
			else if (qryId == QueryId.Query1)
			{
				text = "start";
				if (thisPage.Request.QueryString[text] != null)
				{
					int num2 = 1;
					try
					{
						num2 = Convert.ToInt32(thisPage.Request.QueryString[text]);
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(1684943721u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "startAt value is not valid");
					}
					m_iStartAt = ((num2 <= 0) ? 1 : num2);
					ULS.SendTraceTag(1684943722u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FetchDataFromURL query 1 start at: {0} param: {1}", m_iStartAt.ToString(), text);
				}
				ULS.SendTraceTag(1684943723u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FetchDataFromURL start at(outside if): {0} param: {1}", m_iStartAt.ToString(), text);
			}
			string text2 = null;
			text = SearchCommon.m_csQIViewArr[(int)qryId];
			if (thisPage.Request.QueryString[text] != null)
			{
				text2 = thisPage.Request.QueryString[text];
			}
			else if (qryId == QueryId.Query1)
			{
				text = "v";
				if (thisPage.Request.QueryString[text] != null)
				{
					text2 = thisPage.Request.QueryString[text];
				}
			}
			if (text2 != null)
			{
				if (string.Compare(text2, "date", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
				{
					_ResultView = ResultsView.Modified_Date;
					m_bViewFromUrl = true;
				}
				else
				{
					_ResultView = ResultsView.Relevance;
					m_bViewFromUrl = true;
				}
			}
		}
		catch (Exception)
		{
			m_fDoneQuery = true;
			m_Exception = new SrhdcException(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_InvalidUrl), text), 0);
			throw m_Exception;
		}
	}

	private void GetResultData()
	{
		if (thisPage.IsCallback || m_fDoneQuery)
		{
			return;
		}
		if (string.IsNullOrEmpty(FullTextQuery))
		{
			m_bIsKeywordQuery = true;
		}
		if (m_bIsKeywordQuery && (KeywordQuery == null || KeywordQuery.Length == 0))
		{
			m_Exception = new SrhdcNoKeywordException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoKeyword), 0);
			throw m_Exception;
		}
		if (m_iStartAt > _HighestResultsPage * _ResultsRequested)
		{
			m_Exception = new SrhdcException(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_Config), _HighestResultsPage * _ResultsRequested, m_iStartAt), 0);
			throw m_Exception;
		}
		Microsoft.Office.Server.Search.Query.Query query = null;
		try
		{
			if (m_bIsKeywordQuery)
			{
				query = new KeywordQuery(SPContext.Current.Site);
				query.PagingCookie = PagingCookie;
				SetKeywordQueryProperties(query);
			}
			else
			{
				query = new FullTextSqlQuery(SPContext.Current.Site);
				query.PagingCookie = PagingCookie;
				if (ResultsView.Modified_Date == _ResultView)
				{
					query.QueryText = FullTextQuery + " Order By Write desc";
				}
				else if (_ResultView == ResultsView.Relevance)
				{
					query.QueryText = FullTextQuery + " Order By Rank desc";
				}
				query.KeywordInclusion = KeywordInclusion.AnyKeyword;
				ULS.SendTraceTag(1684943724u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Full Text Query: {0}", "<PII this.FullTextQuery>");
			}
			if (IsRssQuery && ClientLanguage != null)
			{
				query.Culture = ClientLanguage;
			}
			else if (thisPage.Request.UserLanguages != null && thisPage.Request.UserLanguages.Length > 0)
			{
				try
				{
					query.Culture = new CultureInfo(thisPage.Request.UserLanguages[0]);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1684943725u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception in CultureInfo ctor: {0}", ex.GetType());
					query.Culture = CultureInfo.CurrentCulture;
				}
			}
			SetQueryProperties(query);
			if (SaveInfoForQueryLogging)
			{
				_ScopesSearched.Add(m_strScope);
			}
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter);
			query.SerializeQuery(xmlWriter);
			m_strSerializedQuery = stringWriter.ToString();
			m_Result = query.Execute();
			PagingCookie = query.PagingCookie;
			XmlElement xmlElement = null;
			using (ResultTable resultTable = m_Result[ResultType.RelevantResults])
			{
				m_RowCount = resultTable.RowCount;
				m_totalRows = resultTable.TotalRows;
				m_xmlResponseDoc = new XmlDocument();
				xmlElement = m_xmlResponseDoc.CreateElement("All_Results");
				AppendHitsToXmlDocument(m_xmlResponseDoc, xmlElement, resultTable, addImageIcon: true);
			}
			string text = null;
			if (_NeedSpecialTerms || _NeedHighConfResults)
			{
				m_xmlHighConfDoc = new XmlDocument();
				XmlElement xmlElement2 = m_xmlHighConfDoc.CreateElement("All_Results");
				if (_NeedSpecialTerms)
				{
					XmlElement xmlElement3 = m_xmlHighConfDoc.CreateElement("SpecialTermInformation");
					if (!string.IsNullOrEmpty(m_Result.KeywordInformation.Keyword))
					{
						XmlElement xmlElement4 = m_xmlHighConfDoc.CreateElement("Keyword");
						xmlElement4.InnerText = m_Result.KeywordInformation.Keyword;
						xmlElement3.AppendChild(xmlElement4);
					}
					if (!string.IsNullOrEmpty(m_Result.KeywordInformation.Definition))
					{
						XmlElement xmlElement5 = m_xmlHighConfDoc.CreateElement("Description");
						text = (xmlElement5.InnerText = m_Result.KeywordInformation.Definition);
						xmlElement3.AppendChild(xmlElement5);
						xmlElement2.AppendChild(xmlElement3);
					}
					if (!string.IsNullOrEmpty(m_Result.KeywordInformation.Keyword) || !string.IsNullOrEmpty(m_Result.KeywordInformation.Definition))
					{
						_SpecialTermInformationAvailable = true;
					}
					using ResultTable resultTable2 = m_Result[ResultType.SpecialTermResults];
					m_BestBetRowCount = resultTable2.RowCount;
					if (m_BestBetRowCount > 0)
					{
						XmlElement xmlElement6 = m_xmlHighConfDoc.CreateElement("BestBetResults");
						AppendHitsToXmlDocument(m_xmlHighConfDoc, xmlElement6, resultTable2, addImageIcon: false);
						xmlElement2.AppendChild(xmlElement6);
					}
				}
				if (_NeedHighConfResults)
				{
					using ResultTable resultTable3 = m_Result[ResultType.HighConfidenceResults];
					m_HighConfidenceRowCount = resultTable3.RowCount;
					if (m_HighConfidenceRowCount > 0)
					{
						XmlElement xmlElement7 = m_xmlHighConfDoc.CreateElement("HighConfidenceResults");
						AppendHitsToXmlDocument(m_xmlHighConfDoc, xmlElement7, resultTable3, addImageIcon: false);
						xmlElement2.AppendChild(xmlElement7);
					}
				}
				if (xmlElement2.HasChildNodes)
				{
					m_xmlHighConfDoc.AppendChild(xmlElement2);
				}
			}
			if (text == null || text.Length == 0)
			{
				GetDiscoveredDefinitions(m_xmlResponseDoc, xmlElement);
			}
			m_xmlResponseDoc.AppendChild(xmlElement);
			m_fDoneQuery = true;
		}
		catch (Exception ex2)
		{
			m_fDoneQuery = true;
			if (ex2 is AllNoiseQueryException)
			{
				throw ex2;
			}
			if (ex2 is SearchServiceNotFoundException || ex2 is ScopeNotFoundException || ex2 is TimeoutException || ex2 is QueryContainsOnlyExcludedTermsException || ex2 is InvalidPropertyException || ex2 is RankingModelNotFoundException || ex2 is PluggableAccessCheckException || ex2 is UnSupportedTopologyException || ex2 is ProductExpiredException || ex2 is PartitionOptionsMismatchException || ex2 is SearchApplicationIsExtendedConnectorException || ex2 is SrhdcNoInternalUrlException)
			{
				m_Exception = new SrhdcException(ex2.Message, 1);
			}
			else
			{
				m_Exception = new SrhdcGenericException(ex2);
			}
			throw m_Exception;
		}
		finally
		{
			query?.Dispose();
		}
	}

	internal SearchServiceApplicationInfo GetSearchServiceApplicationInfo()
	{
		if ((SPPersistedObject)(object)m_SearchProxy == (SPPersistedObject)null)
		{
			return null;
		}
		return m_SearchProxy.GetCachedSearchServiceApplicationInfo();
	}

	private void GetDiscoveredDefinitions(XmlDocument doc, XmlElement xmlRoot)
	{
		ResultDefinition[] definition = m_Result.Definition;
		if (definition == null || definition.Length == 0)
		{
			return;
		}
		XmlElement xmlElement = doc.CreateElement("DiscoveredDefinitions");
		XmlElement xmlElement2 = doc.CreateElement("DDefinitions");
		string innerText = null;
		Hashtable hashtable = new Hashtable();
		ResultDefinition[] array = definition;
		for (int i = 0; i < array.Length; i++)
		{
			ResultDefinition resultDefinition = array[i];
			string sentence = resultDefinition.Sentence;
			if (!hashtable.ContainsKey(sentence))
			{
				hashtable.Add(sentence, sentence);
				int termOffset = resultDefinition.TermOffset;
				int termLength = resultDefinition.TermLength;
				int num = termOffset + termLength;
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				if (termOffset < sentence.Length && num <= sentence.Length)
				{
					XmlElement xmlElement3 = doc.CreateElement("DDefinition");
					empty = sentence.Substring(0, termOffset);
					empty2 = sentence.Substring(termOffset, termLength);
					empty3 = sentence.Substring(num);
					XmlElement xmlElement4 = doc.CreateElement("DDStart");
					xmlElement4.InnerText = MakeValidXml(empty);
					xmlElement3.AppendChild(xmlElement4);
					innerText = empty2;
					XmlElement xmlElement5 = doc.CreateElement("DDBold");
					xmlElement5.InnerText = MakeValidXml(empty2);
					xmlElement3.AppendChild(xmlElement5);
					XmlElement xmlElement6 = doc.CreateElement("DDEnd");
					xmlElement6.InnerText = MakeValidXml(empty3);
					xmlElement3.AppendChild(xmlElement6);
					XmlElement xmlElement7 = doc.CreateElement("DDUrl");
					xmlElement7.InnerText = MakeValidXml(resultDefinition.DocHref);
					xmlElement3.AppendChild(xmlElement7);
					XmlElement xmlElement8 = doc.CreateElement("DDTitle");
					xmlElement8.InnerText = resultDefinition.DocTitle;
					xmlElement3.AppendChild(xmlElement8);
					xmlElement2.AppendChild(xmlElement3);
				}
			}
		}
		XmlElement xmlElement9 = doc.CreateElement("DDFoundIn");
		xmlElement9.InnerText = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRFoundIn);
		xmlElement.AppendChild(xmlElement9);
		XmlElement xmlElement10 = doc.CreateElement("DDSearchTerm");
		xmlElement10.InnerText = innerText;
		xmlElement.AppendChild(xmlElement10);
		xmlElement.AppendChild(xmlElement2);
		xmlRoot.AppendChild(xmlElement);
	}

	private void SetKeywordQueryProperties(Microsoft.Office.Server.Search.Query.Query myRequest)
	{
		KeywordQuery keywordQuery = (KeywordQuery)myRequest;
		keywordQuery.ResultsProvider = SearchProvider;
		keywordQuery.QueryText = KeywordQuery;
		StringBuilder stringBuilder = new StringBuilder();
		if (m_strScope != null && m_strScope.Length != 0)
		{
			string[] array = m_strScope.Split(m_split);
			string[] array2 = array;
			foreach (string value in array2)
			{
				stringBuilder.Append(" scope:\"");
				stringBuilder.Append(value);
				stringBuilder.Append('"');
			}
		}
		if (m_strContextualScopeUrl != null && m_strContextualScopeUrl.Length != 0)
		{
			stringBuilder.Append(" site:\"");
			stringBuilder.Append(m_strContextualScopeUrl);
			stringBuilder.Append('"');
		}
		keywordQuery.HiddenConstraints = stringBuilder.ToString();
		keywordQuery.EnableUrlSmashing = _enableUrlSmashing;
		keywordQuery.TimeZone = SearchCommon.GetCurrentTimeZone();
		if (NeedCoreResults || NeedStats)
		{
			if (ResultsView.Modified_Date == _ResultView)
			{
				keywordQuery.SortList.Add("Write", SortDirection.Descending);
			}
			else if (_ResultView == ResultsView.Relevance)
			{
				keywordQuery.SortList.Add("Rank", SortDirection.Descending);
			}
			if (SearchRequestProperties.Count > 0)
			{
				StringEnumerator enumerator = SearchRequestProperties.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						keywordQuery.SelectProperties.Add(current);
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
		}
		if (SearchProvider != SearchProvider.FASTSearch || !((SPPersistedObject)(object)m_SearchProxy != (SPPersistedObject)null))
		{
			return;
		}
		bool result = false;
		UserContextManagement instance = UserContextManagement.GetInstance(m_SearchProxy);
		if (instance != null)
		{
			string value2 = (string)instance.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchDisableUserContext);
			if (!string.IsNullOrEmpty(value2))
			{
				bool.TryParse(value2, out result);
			}
			if (!result && CurrentSearcherInfo != null)
			{
				myRequest.PersonalizationData = new QueryPersonalizationData(CurrentSearcherInfo.ProfileID);
				keywordQuery.UserContextData = instance.GetUserContextURLParameter(CurrentUserProfile);
				if (UserContextGroupID != null)
				{
					keywordQuery.UserContextGroupID = UserContextGroupID;
				}
			}
		}
		keywordQuery.MaxShallowRefinementHits = 0;
		if (DynamicSorting != null)
		{
			keywordQuery.SortList.Clear();
			keywordQuery.SortList.Add(DynamicSorting, SortDirection.Ascending);
		}
	}

	private void SetQueryProperties(Microsoft.Office.Server.Search.Query.Query myRequest)
	{
		myRequest.Timeout = TimeOut;
		myRequest.TrimDuplicates = DuplicatesRemoved;
		myRequest.EnableStemming = StemmingEnabled;
		myRequest.EnablePhonetic = PhoneticEnabled;
		myRequest.EnableNicknames = NicknamesEnabled;
		myRequest.IgnoreAllNoiseQuery = NoiseIgnored;
		myRequest.SiteContext = _SiteUrl;
		myRequest.AuthenticationType = QueryAuthenticationType.NtAuthenticatedQuery;
		if (SPSecurity.AuthenticationMode != AuthenticationMode.Windows)
		{
			myRequest.AuthenticationType = QueryAuthenticationType.PluggableAuthenticatedQuery;
		}
		if (NeedCoreResults || NeedStats)
		{
			myRequest.ResultTypes |= ResultType.RelevantResults;
			myRequest.RowLimit = _ResultsRequested;
			myRequest.StartRow = m_iStartAt - 1;
			myRequest.SummaryLength = SummaryLength;
			myRequest.MaxSnippetLength = MaxSnippetLength;
			myRequest.DesiredSnippetLength = DesiredSnippetLength;
			myRequest.TotalRowsExactMinimum = m_iStartAt + _ResultsRequested * _ForwardPages;
		}
		if (!string.IsNullOrEmpty(RankingModelID))
		{
			myRequest.RankingModelId = RankingModelID;
		}
		if (_NeedSpecialTerms)
		{
			myRequest.ResultTypes |= ResultType.DefinitionResults | ResultType.SpecialTermResults;
		}
		if (_NeedHighConfResults)
		{
			myRequest.ResultTypes |= ResultType.HighConfidenceResults;
		}
		if (CurrentSearcherInfo != null && myRequest.PersonalizationData == null)
		{
			myRequest.PersonalizationData = new QueryPersonalizationData(CurrentSearcherInfo.ProfileID);
		}
	}

	private void AppendHitsToXmlDocument(XmlDocument xmlDoc, XmlElement xmlResults, ResultTable result, bool addImageIcon)
	{
		AppendHitsToXmlDocument(xmlDoc, xmlResults, result, addImageIcon, m_Result, _SiteCulture, _ImageIconUrl, DateTime.MinValue, bAlerts: false, thisPage, IsRssQuery);
	}

	internal static void AppendHitsToXmlDocument(XmlDocument xmlDoc, XmlElement xmlResults, ResultTable result, bool addImageIcon, ResultTableCollection resultCollection, CultureInfo siteCulture, string strImageIconUrl, DateTime dtLastNotificationTime, bool bAlerts, Page thisPage)
	{
		AppendHitsToXmlDocument(xmlDoc, xmlResults, result, addImageIcon, resultCollection, siteCulture, strImageIconUrl, dtLastNotificationTime, bAlerts, thisPage, isRssQuery: false);
	}

	internal static void AppendHitsToXmlDocument(XmlDocument xmlDoc, XmlElement xmlResults, ResultTable result, bool addImageIcon, ResultTableCollection resultCollection, CultureInfo siteCulture, string strImageIconUrl, DateTime dtLastNotificationTime, bool bAlerts, Page thisPage, bool isRssQuery)
	{
		int num = 0;
		int num2 = 0;
		XmlElement xmlElement = null;
		XmlElement xmlElement2 = null;
		if (bAlerts)
		{
			xmlElement = xmlDoc.CreateElement("NewResults");
			xmlElement2 = xmlDoc.CreateElement("ChangedResults");
		}
		if (result == null)
		{
			return;
		}
		int num3 = 0;
		while (result.Read())
		{
			num3++;
			XmlElement xmlElement3 = xmlDoc.CreateElement("Result");
			XmlElement xmlElement4 = xmlDoc.CreateElement("id");
			xmlElement4.InnerText = Convert.ToString(num3);
			xmlElement3.AppendChild(xmlElement4);
			string strFileName = string.Empty;
			string strContentclass = string.Empty;
			bool isDocument = false;
			for (int i = 0; i < result.FieldCount; i++)
			{
				string text = result.GetName(i).ToLower();
				if (text == "path")
				{
					text = "url";
				}
				if (bAlerts && text == "discoveredtime")
				{
					continue;
				}
				XmlElement xmlElement5 = xmlDoc.CreateElement(text);
				string text2 = string.Empty;
				Type fieldType = result.GetFieldType(i);
				if (!result.IsDBNull(i))
				{
					if (fieldType == typeof(DateTime))
					{
						DateTime dateTimeUtc = result.GetDateTimeUtc(i);
						if (dateTimeUtc != DateTime.MinValue)
						{
							if (isRssQuery)
							{
								text2 = dateTimeUtc.ToString("r", DateTimeFormatInfo.InvariantInfo);
							}
							else if (HttpContext.Current != null)
							{
								SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
								text2 = SPUtility.FormatDate(contextWeb, dateTimeUtc, (SPDateFormat)1);
							}
							else
							{
								text2 = result.GetDateTime(i).ToString("d", siteCulture);
							}
						}
					}
					else if (fieldType == typeof(long))
					{
						text2 = result.GetInt64(i).ToString(siteCulture);
					}
					else if (fieldType == typeof(double))
					{
						text2 = result.GetDouble(i).ToString(siteCulture);
					}
					else if (fieldType == typeof(string))
					{
						text2 = MakeValidXml(result.GetString(i));
					}
					else if (fieldType == typeof(bool))
					{
						text2 = result.GetBoolean(i).ToString(siteCulture);
					}
					else if (fieldType == typeof(string[]))
					{
						string[] value = (string[])result.GetValue(i);
						text2 = MakeValidXml(string.Join(";", value));
					}
					else
					{
						object value2 = result.GetValue(i);
						text2 = Convert.ToString(value2, siteCulture);
					}
				}
				switch (text)
				{
				case "hithighlightedproperties":
				case "hithighlightedsummary":
				{
					if (resultCollection.QueryTerms.Length > 10)
					{
						for (int k = 10; k < resultCollection.QueryTerms.Length; k++)
						{
							text2 = text2.Replace("<c" + k + ">", "<c9>");
							text2 = text2.Replace("</c" + k + ">", "</c9>");
						}
					}
					XmlDocumentFragment xmlDocumentFragment = xmlDoc.CreateDocumentFragment();
					try
					{
						xmlDocumentFragment.InnerXml = text2;
					}
					catch (XmlException ex2)
					{
						ULS.SendTraceTag(1731622777u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchRssHiddenObject::AppendHitsToXmlDocument--Encountered an invalid hithighlighted element (Not valid XML content). Encoding fragment instead. Ex: {0}", ex2.GetType());
						xmlDocumentFragment.InnerText = text2;
					}
					xmlElement5.AppendChild(xmlDocumentFragment);
					break;
				}
				case "popularsocialtags":
				{
					if (string.IsNullOrEmpty(text2))
					{
						break;
					}
					string[] separator = new string[1] { ";#" };
					int num4 = 0;
					string[] array = text2.Split(separator, StringSplitOptions.RemoveEmptyEntries);
					string[] array2 = array;
					foreach (string text3 in array2)
					{
						if (string.IsNullOrEmpty(text3))
						{
							continue;
						}
						int num5 = 0;
						num5 = text3.LastIndexOf('|');
						if (num5 > 0)
						{
							string name = "popularsocialtag" + num4;
							XmlElement xmlElement6 = xmlDoc.CreateElement(name);
							try
							{
								string innerText = text3.Substring(num5 + 1);
								xmlElement6.InnerText = innerText;
								xmlElement3.AppendChild(xmlElement6);
								num4++;
							}
							catch (ArgumentOutOfRangeException)
							{
							}
						}
					}
					break;
				}
				default:
					xmlElement5.InnerText = text2;
					break;
				}
				xmlElement3.AppendChild(xmlElement5);
				if (text == "url")
				{
					XmlElement xmlElement7 = xmlDoc.CreateElement("urlEncoded");
					xmlElement7.InnerText = SPHttpUtility.UrlKeyValueEncode(text2);
					xmlElement3.AppendChild(xmlElement7);
				}
				if (string.Compare("url", text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					strFileName = result.GetString(i);
				}
				if (string.Compare("contentclass", text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					strContentclass = result.GetString(i);
				}
				if (string.Compare("isdocument", text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					isDocument = result.GetBoolean(i);
				}
			}
			if (addImageIcon && thisPage != null)
			{
				XmlElement xmlElement8 = xmlDoc.CreateElement("imageurl");
				xmlElement8.InnerText = SearchCommon.GetItemIconUrl(thisPage.Cache, strContentclass, strFileName, isDocument, 16, out var strIconDescription);
				xmlElement8.SetAttribute("imageurldescription", strIconDescription);
				xmlElement3.AppendChild(xmlElement8);
			}
			if (bAlerts)
			{
				if (Convert.ToDateTime(result["DiscoveredTime"]) > dtLastNotificationTime)
				{
					num++;
					xmlElement.AppendChild(xmlElement3);
				}
				else
				{
					num2++;
					xmlElement2.AppendChild(xmlElement3);
				}
			}
			else
			{
				xmlResults.AppendChild(xmlElement3);
			}
		}
		if (bAlerts)
		{
			if (num > 0)
			{
				xmlResults.AppendChild(xmlElement);
			}
			if (num2 > 0)
			{
				xmlResults.AppendChild(xmlElement2);
			}
		}
	}

	public void ForceRerun()
	{
		m_fDoneQuery = false;
	}

	public static SearchRssHiddenObject GetSRHDC(Control cControl, QueryId qryId)
	{
		string key = "OSSSRHDC_" + (int)qryId;
		SearchRssHiddenObject searchRssHiddenObject = (SearchRssHiddenObject)HttpContext.Current.Items[key];
		if (searchRssHiddenObject == null)
		{
			searchRssHiddenObject = new SearchRssHiddenObject(cControl, qryId);
			if (searchRssHiddenObject == null)
			{
				throw new Exception("Could not create SRHDC");
			}
			HttpContext.Current.Items.Add(key, searchRssHiddenObject);
		}
		return searchRssHiddenObject;
	}

	internal string GetSearchedQueryString()
	{
		string text = "?k=" + WebPartPlatform.Current.UrlKeyValueEncode(KeywordQuery);
		text = text + "&s=" + WebPartPlatform.Current.UrlKeyValueEncode(Scope);
		string text2 = thisPage.Request.QueryString["cs"];
		if (!string.IsNullOrEmpty(text2))
		{
			text = text + "&cs=" + WebPartPlatform.Current.UrlKeyValueEncode(text2);
		}
		text = text + "&u=" + WebPartPlatform.Current.UrlKeyValueEncode(m_strContextualScopeUrl);
		text = text + "&start=" + WebPartPlatform.Current.UrlKeyValueEncode(StartAt.ToString(CultureInfo.InvariantCulture));
		if (ResultView == ResultsView.Modified_Date)
		{
			text = text + "&v=" + WebPartPlatform.Current.UrlKeyValueEncode("date");
		}
		if (!string.IsNullOrEmpty(RankingModelID))
		{
			text = text + "&rm=" + WebPartPlatform.Current.UrlKeyValueEncode(RankingModelID);
		}
		return text;
	}

	internal bool UseQdra()
	{
		return string.IsNullOrEmpty(FullTextQuery);
	}

	private bool StoreTextSectionInput(string FormKey)
	{
		if (FormKey.Contains("ASB_TQS_AndQ_tb"))
		{
			string text = thisPage.Request.Form[FormKey];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text.Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					m_AndQueryInputText = text2;
					return true;
				}
			}
		}
		else if (FormKey.Contains("ASB_TQS_PhraseQ_tb"))
		{
			string text3 = thisPage.Request.Form[FormKey];
			if (!string.IsNullOrEmpty(text3))
			{
				string text4 = text3.Trim();
				if (!string.IsNullOrEmpty(text4))
				{
					m_PhraseQueryInputText = text4;
					return true;
				}
			}
		}
		else if (FormKey.Contains("ASB_TQS_OrQ_tb"))
		{
			string text5 = thisPage.Request.Form[FormKey];
			if (!string.IsNullOrEmpty(text5))
			{
				string text6 = text5.Trim();
				if (!string.IsNullOrEmpty(text6))
				{
					m_OrQueryInputText = text6;
					return true;
				}
			}
		}
		else if (FormKey.Contains("ASB_TQS_NotQ_tb"))
		{
			string text7 = thisPage.Request.Form[FormKey];
			if (!string.IsNullOrEmpty(text7))
			{
				string text8 = text7.Trim();
				if (!string.IsNullOrEmpty(text8))
				{
					m_NotQueryInputText = text8;
					return true;
				}
			}
		}
		return false;
	}

	private bool StoreScopeSectionInput(string FormKey, ref string defaultScopeName)
	{
		if (FormKey.Contains("ASB_SS_scb_"))
		{
			string lastSubStringAfterUnderscoreFromID = GetLastSubStringAfterUnderscoreFromID(FormKey);
			int num = int.Parse(lastSubStringAfterUnderscoreFromID);
			ScopeCache current = ScopeCache.Current;
			ScopeInformation scope = null;
			if (!current.TryGetScope(SPContext.Current.Site.ID, num, out scope))
			{
				ULS.SendTraceTag(1684943726u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Unable to look up scope name for ID " + num);
			}
			if (scope != null && !string.IsNullOrEmpty(scope.Name))
			{
				if (!string.IsNullOrEmpty(m_ScopeQuery))
				{
					m_ScopeQuery += " Or ";
				}
				m_ScopeQuery = m_ScopeQuery + "\"scope\" = '" + scope.Name + "'";
			}
			if (SaveInfoForQueryLogging && scope != null)
			{
				_ScopesSearched.Add(scope.Name);
			}
			return true;
		}
		if (FormKey.Contains("ASB_SS_shf_"))
		{
			string lastSubStringAfterUnderscoreFromID2 = GetLastSubStringAfterUnderscoreFromID(FormKey);
			int num2 = int.Parse(lastSubStringAfterUnderscoreFromID2);
			ScopeCache current2 = ScopeCache.Current;
			ScopeInformation scope2 = null;
			if (!current2.TryGetScope(SPContext.Current.Site.ID, num2, out scope2))
			{
				ULS.SendTraceTag(1684943727u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Unable to look up scope name for ID " + num2);
			}
			if (scope2 != null && !string.IsNullOrEmpty(scope2.Name))
			{
				defaultScopeName = scope2.Name;
			}
			return true;
		}
		if (FormKey.Contains("ASB_SS_lcb_"))
		{
			string lastSubStringAfterUnderscoreFromID3 = GetLastSubStringAfterUnderscoreFromID(FormKey);
			if (!string.IsNullOrEmpty(m_LangQuery))
			{
				m_LangQuery += " Or ";
			}
			m_LangQuery = m_LangQuery + "DetectedLanguage = " + lastSubStringAfterUnderscoreFromID3;
			return true;
		}
		return false;
	}

	private string FormatSQLDate(DateTime date)
	{
		return $"{date.Year:D4}/{date.Month:D2}/{date.Day:D2} {date.Hour:D2}:{date.Minute:D2}:{date.Second:D2}";
	}

	private bool StorePropertiesSectionInput(string FormKey)
	{
		if (FormKey.Contains("ASB_PS_plb_"))
		{
			string empty = string.Empty;
			string lastSubStringAfterUnderscoreFromID = GetLastSubStringAfterUnderscoreFromID(FormKey);
			if (string.IsNullOrEmpty(lastSubStringAfterUnderscoreFromID))
			{
				return false;
			}
			string text = thisPage.Request.Form[FormKey];
			if (string.IsNullOrEmpty(text) || text.Equals("(Pick Property)", StringComparison.InvariantCultureIgnoreCase))
			{
				return false;
			}
			string name = FormKey.Replace("ASB_PS_plb_", "ASB_PS_olb_");
			string text2 = thisPage.Request.Form[name];
			if (string.IsNullOrEmpty(text2))
			{
				return false;
			}
			string sQLOperatorForOperator = AdvancedSearchCommon.GetSQLOperatorForOperator(text2);
			if (string.IsNullOrEmpty(sQLOperatorForOperator))
			{
				return false;
			}
			if (AdvancedSearchCommon.IsOperatorBooleanOperator(text2))
			{
				empty = text + sQLOperatorForOperator;
			}
			else
			{
				string name2 = FormKey.Replace("ASB_PS_plb_", "ASB_PS_pvtb_");
				string text3 = thisPage.Request.Form[name2];
				if (string.IsNullOrEmpty(text3))
				{
					return false;
				}
				PropertyType propertyType = GetPropertyType(text);
				if (propertyType == PropertyType.DateTime)
				{
					DateTime date;
					try
					{
						date = SPUtility.ParseDate(SPContext.Current.Web, text3, (SPDateFormat)1, true);
					}
					catch (FormatException)
					{
						throw new SrhdcException(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_DateFormatError), text3), 0);
					}
					catch (ArgumentException)
					{
						throw new SrhdcException(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_DateFormatError), text3), 0);
					}
					if (sQLOperatorForOperator == " = ")
					{
						DateTime date2 = date.AddDays(1.0);
						empty = string.Format("({0} >= '{1}' and {0} < '{2}')", text, FormatSQLDate(date), FormatSQLDate(date2));
					}
					else
					{
						text3 = "'" + FormatSQLDate(date) + "'";
						empty = text + sQLOperatorForOperator + text3;
					}
				}
				else
				{
					if (propertyType == PropertyType.Text)
					{
						text3 = text3.Replace("'", "''");
						if (sQLOperatorForOperator.Contains("like"))
						{
							text3 = "%" + text3 + "%";
						}
						text3 = "'" + text3 + "'";
					}
					else
					{
						try
						{
							Convert.ToInt32(text3);
						}
						catch (FormatException)
						{
							string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NeedNumericParameterError);
							throw new SrhdcException(string.Format(locResourceString, text, text3), 0);
						}
						catch (OverflowException)
						{
							string locResourceString2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_InvalidNumericRange);
							throw new SrhdcException(string.Format(locResourceString2, text, int.MinValue, int.MaxValue), 0);
						}
					}
					empty = text + sQLOperatorForOperator + text3;
				}
			}
			if (string.IsNullOrEmpty(m_PropQuery))
			{
				m_PropQuery = empty;
			}
			else
			{
				string logicalOperatorForProperties = GetLogicalOperatorForProperties();
				if (string.IsNullOrEmpty(logicalOperatorForProperties))
				{
					return false;
				}
				string propQuery = m_PropQuery;
				m_PropQuery = propQuery + " " + logicalOperatorForProperties + " " + empty;
			}
			return true;
		}
		return false;
	}

	private string GetLogicalOperatorForProperties()
	{
		if (string.IsNullOrEmpty(m_PropLogOp))
		{
			string[] allKeys = thisPage.Request.Form.AllKeys;
			foreach (string text in allKeys)
			{
				if (text.Contains("ASB_PS_lolb_0"))
				{
					m_PropLogOp = thisPage.Request.Form[text];
				}
			}
		}
		return AdvancedSearchCommon.GetSQLLogicalOperatorByName(m_PropLogOp);
	}

	private string ComposeFullTextQuery(string ResultTypeQueryAddOn)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		stringBuilder.Append("SELECT ");
		StringCollection stringCollection = SearchRequestProperties;
		if (SearchRequestProperties == null || SearchRequestProperties.Count <= 0)
		{
			stringCollection = Configuration.Properties;
		}
		StringEnumerator enumerator = stringCollection.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(current);
				flag = true;
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		stringBuilder.Append(" {0} ");
		stringBuilder.Append("from scope() where ");
		string keywordsAsQuery = GetKeywordsAsQuery();
		if (SaveInfoForQueryLogging)
		{
			m_FullTextQuerySummary = keywordsAsQuery;
		}
		bool flag2 = false;
		if (!string.IsNullOrEmpty(keywordsAsQuery))
		{
			keywordsAsQuery = keywordsAsQuery.Replace("{", "{{");
			keywordsAsQuery = keywordsAsQuery.Replace("}", "}}");
			stringBuilder.Append(keywordsAsQuery);
			flag2 = true;
		}
		if (!string.IsNullOrEmpty(m_ScopeQuery))
		{
			if (flag2)
			{
				stringBuilder.Append(" And ");
			}
			stringBuilder.Append("(");
			stringBuilder.Append(m_ScopeQuery);
			stringBuilder.Append(")");
			flag2 = true;
		}
		if (!string.IsNullOrEmpty(m_LangQuery))
		{
			if (flag2)
			{
				stringBuilder.Append(" And ");
			}
			stringBuilder.Append("(");
			stringBuilder.Append(m_LangQuery);
			stringBuilder.Append(")");
			flag2 = true;
		}
		if (!string.IsNullOrEmpty(m_PropQuery))
		{
			if (flag2)
			{
				stringBuilder.Append(" And ");
			}
			stringBuilder.Append("(");
			string text = m_PropQuery.Replace("{", "{{");
			text = text.Replace("}", "}}");
			stringBuilder.Append(text);
			stringBuilder.Append(")");
			flag2 = true;
		}
		if (!string.IsNullOrEmpty(ResultTypeQueryAddOn))
		{
			if (flag2)
			{
				stringBuilder.Append(" And ");
			}
			stringBuilder.Append("(");
			stringBuilder.Append(ResultTypeQueryAddOn);
			stringBuilder.Append(")");
			flag2 = true;
		}
		if (flag2)
		{
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	private void BuildPropertiesTypesHashTable()
	{
		PropertiesTypesHashTable = new Hashtable();
		string text = thisPage.Request.Form["ASB_TextDT_Props"];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(new string[1] { "#;#" }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string key = array[i].ToLower(WebPartPlatform.Current.SiteCulture);
			if (!PropertiesTypesHashTable.ContainsKey(key))
			{
				PropertiesTypesHashTable.Add(key, PropertyType.Text);
			}
		}
		string text2 = thisPage.Request.Form["ASB_DateTimeDT_Props"];
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		string[] array2 = text2.Split(new string[1] { "#;#" }, StringSplitOptions.RemoveEmptyEntries);
		for (int j = 0; j < array2.Length; j++)
		{
			string key2 = array2[j].ToLower(WebPartPlatform.Current.SiteCulture);
			if (!PropertiesTypesHashTable.ContainsKey(key2))
			{
				PropertiesTypesHashTable.Add(key2, PropertyType.DateTime);
			}
		}
	}

	private PropertyType GetPropertyType(string PropName)
	{
		if (PropertiesTypesHashTable == null)
		{
			BuildPropertiesTypesHashTable();
		}
		PropName = PropName.ToLower(WebPartPlatform.Current.SiteCulture);
		if (PropertiesTypesHashTable.ContainsKey(PropName))
		{
			return (PropertyType)PropertiesTypesHashTable[PropName];
		}
		return PropertyType.Numberic;
	}

	private static string GetLastSubStringAfterUnderscoreFromID(string ID)
	{
		int num = ID.LastIndexOf('_');
		if (num < 0 || num == ID.Length - 1)
		{
			return string.Empty;
		}
		return ID.Substring(num + 1);
	}

	private string GetKeywordsAsQuery()
	{
		new StringBuilder();
		string empty = string.Empty;
		string text = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		empty = GetSearchSQLScriptFromWords(SplitQueryInWords(m_AndQueryInputText), "+");
		if (!string.IsNullOrEmpty(m_PhraseQueryInputText))
		{
			if (!m_PhraseQueryInputText.StartsWith("\""))
			{
				text = "\"";
			}
			text += m_PhraseQueryInputText.Replace("'", "''");
			if (!m_PhraseQueryInputText.EndsWith("\""))
			{
				text += "\"";
			}
			text = "+" + text;
		}
		empty2 = GetSearchSQLScriptFromWords(SplitQueryInWords(m_OrQueryInputText), string.Empty);
		empty3 = GetSearchSQLScriptFromWords(SplitQueryInWords(m_NotQueryInputText), "-");
		return ComposeFreeText(empty, text, empty2, empty3);
	}

	private static string ComposeFreeText(string Query1, string Query2, string Query3, string Query4)
	{
		bool flag = true;
		string text = "";
		if (!string.IsNullOrEmpty(Query1))
		{
			text = "freetext(defaultproperties,'";
			text += Query1;
			flag = false;
		}
		if (!string.IsNullOrEmpty(Query2))
		{
			text = (flag ? "freetext(defaultproperties,'" : (text + " "));
			text += Query2;
			flag = false;
		}
		if (!string.IsNullOrEmpty(Query3))
		{
			text = (flag ? "freetext(defaultproperties,'" : (text + " "));
			text += Query3;
			flag = false;
		}
		if (!string.IsNullOrEmpty(Query4))
		{
			text = (flag ? "freetext(defaultproperties,'" : (text + " "));
			text += Query4;
			flag = false;
		}
		if (!string.IsNullOrEmpty(text))
		{
			text += "')";
		}
		return text;
	}

	private static string GetSearchSQLScriptFromWords(string[] Words, string WordPrefix)
	{
		if (Words == null || Words.Length <= 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		for (int i = 0; i < Words.Length; i++)
		{
			if (!string.IsNullOrEmpty(Words[i]))
			{
				if (!flag)
				{
					stringBuilder.Append(" ");
				}
				stringBuilder.Append(WordPrefix);
				stringBuilder.Append(Words[i]);
				flag = false;
			}
		}
		stringBuilder.Replace("'", "''");
		return stringBuilder.ToString();
	}

	private static string[] SplitQueryInWords(string QueryText)
	{
		if (string.IsNullOrEmpty(QueryText))
		{
			return null;
		}
		return QueryText.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
	}
}
