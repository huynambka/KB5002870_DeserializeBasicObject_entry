using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SharePointSearchRuntime : ILocationRuntime, IRefinableRuntime, IDisposable
{
	private const string MultiValPostFix = "_multival";

	private const string ProfileColleagueCategory = "colleaguecategory";

	private const string ProfileViewLastMonth = "profileviewlastmonth";

	private const string ProfileViewLastWeek = "profileviewlastweek";

	private const string AddToMyColleaguesUrl = "addtomycolleaguesurl";

	private const string ProfileQueriesFoundYou = "queriesfoundyou";

	private const string ProfileQueriesFoundYouMulti = "queriesfoundyou_multival";

	private const string EditProfileSubPath = "_layouts/editprofile.aspx";

	private const string UpdateKeywordsSubPath = "_layouts/editprofile.aspx#keywords";

	private const string AddAsColleagueSubPath = "_layouts/QuickLinks.aspx?Mode=Person&data={0}";

	private const string EditProfileUrl = "editprofileurl";

	private const string UpdateKeywordsUrl = "updatekeywordsurl";

	private const string ProfileUrlSpliter = "Person.aspx?";

	private SearchServiceApplicationProxy _searchProxy;

	private KeywordQuery _query;

	private string _HiddenConstraints = string.Empty;

	private string _serializedQuery;

	private CultureInfo _siteCulture = CultureInfo.CurrentCulture;

	internal Location location;

	private Guid _tenantId = Guid.Empty;

	private bool _needHighConfidenceResults;

	private bool _needSpecialTerms;

	private XmlDocument _xmlHighConfDoc;

	private int _previousSocialDistance;

	private int _maxSummaryLength = 200;

	private int _maxUrlLength = 2048;

	internal static readonly string ProfileUserProfile_GUID = "UserProfile_GUID".ToLower(CultureInfo.CurrentCulture);

	internal static readonly string ProfileInterests = "Interests".ToLower(CultureInfo.CurrentCulture);

	internal static readonly string AccountName = "AccountName".ToLower(CultureInfo.CurrentCulture);

	internal static readonly string ServiceApplicationID = "ServiceApplicationID".ToLower(CultureInfo.CurrentCulture);

	internal static readonly string SocialDistance = "SocialDistance".ToLower(CultureInfo.CurrentCulture);

	private RefinementManager _refinementManager;

	private UserProfileApplicationProxy profileProxy;

	private SearcherInfo currentSearcherInfo;

	private string colleagueMe = string.Empty;

	private string colleagueLevelOne = string.Empty;

	private string colleagueLevelTwo = string.Empty;

	private Guid ProfileServiceApplicationID
	{
		get
		{
			if ((SPPersistedObject)(object)profileProxy == (SPPersistedObject)null)
			{
				profileProxy = Microsoft.Office.Server.Search.WebControls.SearchCommon.GetUserProfileApplicationProxy(location.CurrentUserProfile);
			}
			if ((SPPersistedObject)(object)profileProxy != (SPPersistedObject)null)
			{
				return profileProxy.AppID;
			}
			return Guid.Empty;
		}
	}

	private SearcherInfo CurrentSearcherInfo
	{
		get
		{
			if (currentSearcherInfo == null)
			{
				currentSearcherInfo = SearcherInfo.GetSearcherInfo(location.CurrentUserProfile);
			}
			return currentSearcherInfo;
		}
	}

	private string ColleagueMe
	{
		get
		{
			if (string.IsNullOrEmpty(colleagueMe))
			{
				colleagueMe = StringResourceManager.GetString(LocStringId.SearchResults_PCRMe);
			}
			return colleagueMe;
		}
	}

	private string ColleagueLevelOne
	{
		get
		{
			if (string.IsNullOrEmpty(colleagueLevelOne))
			{
				colleagueLevelOne = StringResourceManager.GetString(LocStringId.SearchResults_PCRColleague);
			}
			return colleagueLevelOne;
		}
	}

	private string ColleagueLevelTwo
	{
		get
		{
			if (string.IsNullOrEmpty(colleagueLevelTwo))
			{
				colleagueLevelTwo = StringResourceManager.GetString(LocStringId.SearchResults_PCRColleagueOfColleague);
			}
			return colleagueLevelTwo;
		}
	}

	public bool SupportsAsync => false;

	public RefinementManager RefinementManager
	{
		get
		{
			return _refinementManager;
		}
		set
		{
			_refinementManager = value;
		}
	}

	internal string SerializedQuery => _serializedQuery;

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

	internal Guid TenantId => _tenantId;

	internal bool NeedHighConfidenceResults
	{
		get
		{
			return _needHighConfidenceResults;
		}
		set
		{
			_needHighConfidenceResults = value;
		}
	}

	internal bool NeedSpecialTerms
	{
		get
		{
			return _needSpecialTerms;
		}
		set
		{
			_needSpecialTerms = value;
		}
	}

	internal XmlDocument XmlHighConfDoc => _xmlHighConfDoc;

	public int MaxSummaryLength
	{
		get
		{
			return _maxSummaryLength;
		}
		set
		{
			_maxSummaryLength = value;
		}
	}

	public int MaxUrlLength
	{
		get
		{
			return _maxUrlLength;
		}
		set
		{
			_maxUrlLength = value;
		}
	}

	public KeywordQuery KeywordQueryObject => _query;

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

	public LocationConfiguration Config
	{
		set
		{
		}
	}

	public SharePointSearchRuntime()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		SPSite val = new SPSite("http://localhost");
		try
		{
			_query = new KeywordQuery(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		_defaultInit();
	}

	internal SharePointSearchRuntime(SearchServiceApplicationProxy searchProxy)
	{
		_searchProxy = searchProxy;
		_query = new KeywordQuery(_searchProxy);
		_defaultInit();
	}

	private void EnsureQueryObject()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (_query == null && (SPPersistedObject)(object)_searchProxy == (SPPersistedObject)null)
		{
			SPSite val = new SPSite("http://localhost");
			try
			{
				_query = new KeywordQuery(val);
				_defaultInit();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else if (_query == null)
		{
			_query = new KeywordQuery(_searchProxy);
			_defaultInit();
		}
		SearchFeaturesUtility.ConfirmNotNull(_query, "_query");
	}

	private void MergeStringCollection(StringCollection source, ref Dictionary<string, byte> target)
	{
		if (source == null || target == null)
		{
			return;
		}
		StringEnumerator enumerator = source.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!target.ContainsKey(current))
				{
					target.Add(current, 0);
				}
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

	private void RecordSerializedQuery()
	{
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter);
		_query.SerializeQuery(xmlWriter);
		_serializedQuery = stringWriter.ToString();
	}

	public string SetAndRetrieveQueryTermOnly(string FullQueryText)
	{
		EnsureQueryObject();
		_query.QueryText = FullQueryText;
		string searchTerms = _query.SearchTerms;
		if (string.IsNullOrEmpty(searchTerms))
		{
			_query.QueryText = string.Empty;
		}
		else
		{
			_query.QueryText = searchTerms.Trim();
		}
		return _query.QueryText;
	}

	public void SetSortOrderToLastModifiedTime()
	{
		EnsureQueryObject();
		if (_query.SortList != null)
		{
			_query.SortList.Clear();
			_query.SortList.Add("lastmodifiedtime", SortDirection.Descending);
		}
	}

	internal ResultTableCollection GetQueryResult(string query)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "SharePointSearchRuntime::GetQueryResult";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			EnsureQueryObject();
			SearchFeaturesUtility.ConfirmNotNull(location, "this.location");
			SearchFeaturesUtility.ConfirmNotNull(location.Config, "this.location.Config");
			if (location.BelongsToTopAnswer && location.IsLocationPeople)
			{
				string text2 = SetAndRetrieveQueryTermOnly(query);
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = text2.Replace('"', ' ');
				}
				text2 = text2.Trim();
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(1684828470u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Top answer location reveived query '{0}' which has no keyword.", "<PII query>");
					return null;
				}
				ScopeCache current = ScopeCache.Current;
				if (current == null)
				{
					ULS.SendTraceTag(1684828471u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Top answer location cannot retrieve scope cache for keyward query '{0}'.", "<PII tempKeyword>");
					return null;
				}
				string text3 = null;
				ScopeInformation scope = null;
				if (!current.TryGetSharedScope(0, out scope))
				{
					ULS.SendTraceTag(1684828720u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Top answer location cannot retrieve people scope for keyward query '{0}'.", "<PII tempKeyword>");
					return null;
				}
				if (scope == null)
				{
					ULS.SendTraceTag(1684828472u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Top answer location got a null people scope for keyward query '{0}'.", "<PII tempKeyword>");
					return null;
				}
				text3 = scope.Name;
				if (string.IsNullOrEmpty(text3))
				{
					ULS.SendTraceTag(1684828473u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Top answer location got an empty people scope name for keyward query '{0}'.", "<PII tempKeyword>");
					return null;
				}
				string text4 = "(CombinedName=\"" + text2 + "\"";
				text4 = text4 + " OR PreferredName=\"" + text2 + "\"";
				text4 = text4 + " OR AccountName=\"" + text2 + "\"";
				text4 = text4 + " OR UserName=\"" + text2 + "\"";
				text4 = text4 + " OR WorkEmail=\"" + text2 + "\"";
				text4 = text4 + " OR SipAddress=\"" + text2 + "\")";
				text4 = text4 + " scope:\"" + text3 + "\"";
				_query.QueryText = text4;
			}
			else
			{
				_query.QueryText = query;
			}
			string siteUrl = WebPartPlatform.Current.SiteUrl;
			if (!string.IsNullOrEmpty(siteUrl))
			{
				_query.SiteContext = new Uri(siteUrl);
			}
			if (location.StartItem > 0)
			{
				_query.StartRow = location.StartItem - 1;
			}
			if (location.ItemsPerPage > 0)
			{
				_query.RowLimit = location.ItemsPerPage;
			}
			if (RefinementManager != null && RefinementManager.AccuracyIndex > location.ItemsPerPage)
			{
				_query.RowLimit = RefinementManager.AccuracyIndex;
				_query.RowsPerPage = location.ItemsPerPage;
			}
			if (location.Timeout > 0)
			{
				_query.Timeout = location.Timeout;
			}
			if (location.BeExactIfLess > 0)
			{
				_query.TotalRowsExactMinimum = location.BeExactIfLess;
			}
			_query.TrimDuplicates = location.TrimDuplicates;
			_query.IgnoreAllNoiseQuery = location.IgnoreAllNoiseQuery;
			_query.EnableStemming = location.EnableStemming;
			_query.EnablePhonetic = location.EnablePhonetic;
			_query.EnableNicknames = location.EnableNicknames;
			_query.Culture = location.RequestedLanguage;
			_query.HiddenConstraints = HiddenConstraints;
			_query.KeywordInclusion = location.DefaultOperator;
			_query.ResultsProvider = SearchProvider.SharepointSearch;
			_query.TimeZone = location.TimeZone;
			_query.SummaryLength = MaxSummaryLength;
			_query.MaxSnippetLength = ((_query.SummaryLength > 200) ? (_query.SummaryLength / 3) : _query.SummaryLength);
			_query.DesiredSnippetLength = ((_query.SummaryLength > 200) ? (_query.SummaryLength / 4) : (_query.SummaryLength / 2));
			_query.MaxUrlLength = MaxUrlLength;
			Dictionary<string, byte> target = new Dictionary<string, byte>(StringComparer.InvariantCultureIgnoreCase);
			MergeStringCollection(location.RequestedProperties, ref target);
			if (RefinementManager != null && RefinementManager.RefinementProperties != null)
			{
				MergeStringCollection(RefinementManager.RefinementProperties, ref target);
			}
			_query.SelectProperties.Clear();
			foreach (string key in target.Keys)
			{
				_query.SelectProperties.Add(key);
			}
			_query.HitHighlightedProperties.Clear();
			if (location.HitHighLightProperties != null)
			{
				StringEnumerator enumerator2 = location.HitHighLightProperties.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current3 = enumerator2.Current;
						if (!string.IsNullOrEmpty(current3) && !_query.HitHighlightedProperties.Contains(current3))
						{
							_query.HitHighlightedProperties.Add(current3);
						}
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			if (!string.IsNullOrEmpty(location.RankingModelID))
			{
				_query.RankingModelId = location.RankingModelID;
			}
			if (location.IsLocationPeople && CurrentSearcherInfo != null)
			{
				_query.PersonalizationData = new QueryPersonalizationData(CurrentSearcherInfo.ProfileID);
				ULS.SendTraceTag(1731290736u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Using profile GUID '{0}' to issue query", CurrentSearcherInfo.ProfileID);
			}
			if (NeedHighConfidenceResults)
			{
				_query.ResultTypes |= ResultType.HighConfidenceResults;
			}
			if (NeedSpecialTerms)
			{
				_query.ResultTypes |= ResultType.SpecialTermResults;
				_query.ResultTypes |= ResultType.DefinitionResults;
			}
			if (location.IsLocationPeople)
			{
				_query.SourceId = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");
			}
			ULS.SendTraceTag(1701590882u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Using LCID '{0}' to issue query", _query.Culture.LCID);
			ULS.SendTraceTag(1719154550u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Using ranking model '{0}' to issue query", _query.RankingModelId);
			_query.QueryInfo = location.QueryInfo;
			ResultTableCollection resultTableCollection = _query.Execute();
			location.SharepointWCFTime = resultTableCollection.ElapsedTime - resultTableCollection.QueryProcessingTime;
			location.SharepointQueryProcessingTime = resultTableCollection.QueryProcessingTime;
			location.SharepointDatabaseTime = resultTableCollection.DatabaseTime;
			RecordSerializedQuery();
			return resultTableCollection;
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
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		string text = "SharePointSearchRuntime::SendRequest";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			ResultTableCollection queryResult;
			try
			{
				queryResult = GetQueryResult(query);
				if (queryResult == null)
				{
					return xmlDocument;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684828721u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception when fetching results: {0}", ex.GetType());
				location.ex = ex;
				return xmlDocument;
			}
			XmlElement xmlElement = xmlDocument.CreateElement("All_Results");
			location.TotalResults = 0;
			location.ReturnedResults = 0;
			location.SpellingSuggestion = queryResult.SpellingSuggestion;
			if ((_query.ResultTypes & ResultType.RelevantResults) != ResultType.None)
			{
				try
				{
					bool flag = !queryResult.Exists(ResultType.RefinementResults);
					ResultTable resultTable = queryResult[ResultType.RelevantResults];
					location.ReturnedResults += resultTable.RowCount;
					location.TotalResults += resultTable.TotalRows;
					MakeSharepointXmlResult(xmlDocument, xmlElement, resultTable, addImageIcon: true, queryResult.QueryTerms, _siteCulture, location.DateFormat, flag);
					if (!flag)
					{
						PopulateRefinementManager(queryResult[ResultType.RefinementResults], resultTable.TotalRows);
					}
				}
				catch (Exception ex2)
				{
					if (location.ex == null)
					{
						location.ex = ex2;
					}
					ULS.SendTraceTag(1684828724u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while generating core results: {0}", ex2.GetType());
				}
			}
			XmlElement xmlElement2 = null;
			if ((_query.ResultTypes & ResultType.SpecialTermResults) != ResultType.None || (_query.ResultTypes & ResultType.HighConfidenceResults) != ResultType.None)
			{
				_xmlHighConfDoc = new XmlDocument();
				xmlElement2 = _xmlHighConfDoc.CreateElement("All_Results");
				_xmlHighConfDoc.AppendChild(xmlElement2);
			}
			if ((_query.ResultTypes & ResultType.SpecialTermResults) != ResultType.None)
			{
				try
				{
					XmlElement xmlElement3 = _xmlHighConfDoc.CreateElement("SpecialTermInformation");
					if (!string.IsNullOrEmpty(queryResult.KeywordInformation.Keyword) && !string.IsNullOrEmpty(queryResult.KeywordInformation.Definition))
					{
						XmlElement xmlElement4 = _xmlHighConfDoc.CreateElement("Keyword");
						xmlElement4.InnerText = queryResult.KeywordInformation.Keyword;
						xmlElement3.AppendChild(xmlElement4);
						XmlElement xmlElement5 = _xmlHighConfDoc.CreateElement("Description");
						xmlElement5.InnerText = queryResult.KeywordInformation.Definition;
						xmlElement3.AppendChild(xmlElement5);
						xmlElement2.AppendChild(xmlElement3);
					}
					using ResultTable resultTable2 = queryResult[ResultType.SpecialTermResults];
					XmlElement xmlElement6 = _xmlHighConfDoc.CreateElement("BestBetResults");
					location.ReturnedResults += resultTable2.RowCount;
					location.TotalResults += resultTable2.TotalRows;
					MakeSharepointXmlResult(_xmlHighConfDoc, xmlElement6, resultTable2, addImageIcon: false, queryResult.QueryTerms, _siteCulture, location.DateFormat, bRefine: false);
					xmlElement2.AppendChild(xmlElement6);
				}
				catch (Exception ex3)
				{
					if (location.ex == null)
					{
						location.ex = ex3;
					}
					ULS.SendTraceTag(1684828722u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception generating Best Bets: {0}", ex3.GetType());
				}
			}
			if ((_query.ResultTypes & ResultType.HighConfidenceResults) != ResultType.None)
			{
				try
				{
					using ResultTable resultTable3 = queryResult[ResultType.HighConfidenceResults];
					XmlElement xmlElement7 = _xmlHighConfDoc.CreateElement("HighConfidenceResults");
					location.ReturnedResults += resultTable3.RowCount;
					location.TotalResults += resultTable3.TotalRows;
					MakeSharepointXmlResult(_xmlHighConfDoc, xmlElement7, resultTable3, addImageIcon: false, queryResult.QueryTerms, _siteCulture, location.DateFormat, bRefine: false);
					xmlElement2.AppendChild(xmlElement7);
				}
				catch (Exception ex4)
				{
					if (location.ex == null)
					{
						location.ex = ex4;
					}
					ULS.SendTraceTag(1684828723u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception generating HighConfidence results: {0}", ex4.GetType());
				}
			}
			try
			{
				GetDiscoveredDefinitions(xmlDocument, xmlElement, queryResult.Definition);
			}
			catch (Exception ex5)
			{
				if (location.ex == null)
				{
					location.ex = ex5;
				}
				ULS.SendTraceTag(1684828725u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while generating discovered definitions: {0}", ex5.GetType());
			}
			XmlElement xmlElement8 = xmlDocument.CreateElement("TotalResults");
			xmlElement8.InnerText = string.Concat(location.TotalResults);
			xmlElement.AppendChild(xmlElement8);
			XmlElement xmlElement9 = xmlDocument.CreateElement("NumberOfResults");
			xmlElement9.InnerText = string.Concat(location.ReturnedResults);
			xmlElement.AppendChild(xmlElement9);
			xmlDocument.AppendChild(xmlElement);
			if (_query != null)
			{
				_query.Dispose();
				_query = null;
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

	public IAsyncResult SendRequest(string query, ResultCallback callback)
	{
		throw new NotImplementedException();
	}

	public Exception GetException()
	{
		return location.ex;
	}

	private void _defaultInit()
	{
		_query.StartRow = 1;
		_query.RowLimit = 10;
		_query.TotalRowsExactMinimum = 100;
		_query.ResultTypes = ResultType.RelevantResults;
		_query.SortList.Add("Rank", SortDirection.Descending);
		_query.TrimDuplicates = true;
		_query.EnableUrlSmashing = true;
		_query.HiddenConstraints = string.Empty;
		_query.AuthenticationType = QueryAuthenticationType.NtAuthenticatedQuery;
		_query.SummaryLength = 200;
		_query.MaxSnippetLength = 66;
		_query.DesiredSnippetLength = 50;
		if (SPSecurity.AuthenticationMode != AuthenticationMode.Windows)
		{
			_query.AuthenticationType = QueryAuthenticationType.PluggableAuthenticatedQuery;
		}
	}

	private void GetDiscoveredDefinitions(XmlDocument doc, XmlElement xmlRoot, ResultDefinition[] defs)
	{
		if (defs == null || defs.Length == 0)
		{
			return;
		}
		XmlElement xmlElement = doc.CreateElement("DiscoveredDefinitions");
		XmlElement xmlElement2 = doc.CreateElement("DDefinitions");
		string innerText = null;
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < defs.Length; i++)
		{
			ResultDefinition resultDefinition = defs[i];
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
					xmlElement4.InnerText = Microsoft.SharePoint.Portal.WebControls.SearchCommon.MakeValidXml(empty);
					xmlElement3.AppendChild(xmlElement4);
					innerText = empty2;
					XmlElement xmlElement5 = doc.CreateElement("DDBold");
					xmlElement5.InnerText = Microsoft.SharePoint.Portal.WebControls.SearchCommon.MakeValidXml(empty2);
					xmlElement3.AppendChild(xmlElement5);
					XmlElement xmlElement6 = doc.CreateElement("DDEnd");
					xmlElement6.InnerText = Microsoft.SharePoint.Portal.WebControls.SearchCommon.MakeValidXml(empty3);
					xmlElement3.AppendChild(xmlElement6);
					XmlElement xmlElement7 = doc.CreateElement("DDUrl");
					xmlElement7.InnerText = Microsoft.SharePoint.Portal.WebControls.SearchCommon.MakeValidXml(resultDefinition.DocHref);
					xmlElement3.AppendChild(xmlElement7);
					XmlElement xmlElement8 = doc.CreateElement("DDTitle");
					xmlElement8.InnerText = Microsoft.SharePoint.Portal.WebControls.SearchCommon.MakeValidXml(resultDefinition.DocTitle);
					xmlElement3.AppendChild(xmlElement8);
					xmlElement2.AppendChild(xmlElement3);
				}
			}
		}
		XmlElement xmlElement9 = doc.CreateElement("DDFoundIn");
		xmlElement9.InnerText = StringResourceManager.GetString(LocStringId.SearchResults_CRFoundIn);
		xmlElement.AppendChild(xmlElement9);
		XmlElement xmlElement10 = doc.CreateElement("DDSearchTerm");
		xmlElement10.InnerText = innerText;
		xmlElement.AppendChild(xmlElement10);
		xmlElement.AppendChild(xmlElement2);
		xmlRoot.AppendChild(xmlElement);
	}

	internal void PopulateRefinementManager(ResultTable refinementTable, int totalResults)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "SharePointSearchRuntime::PopulateRefinementManager";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (RefinementManager == null)
			{
				return;
			}
			RefinementManager.TotalResults = totalResults;
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			foreach (string key in dictionary.Keys)
			{
				foreach (string item in dictionary[key])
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
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			foreach (Refinement item2 in list)
			{
				if (!dictionary.ContainsKey(item2.RefinerName) || !dictionary[item2.RefinerName].Contains(item2.RefinementToken))
				{
					if (!dictionary2.ContainsKey(item2.RefinerName))
					{
						dictionary2.Add(item2.RefinerName, 0);
					}
					if (dictionary2[item2.RefinerName] < RefinementManager.AccuracyIndex)
					{
						dictionary2[item2.RefinerName]++;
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

	private string MakeValidXml(string xmlText)
	{
		char[] array = xmlText.ToCharArray();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			char c = array[i];
			if (c != '\n' && c != '\r' && c != '\t' && (c < ' ' || c > '\ud7ff') && (c < '\ue000' || c > '\ufffd'))
			{
				array[i] = ' ';
			}
		}
		return new string(array);
	}

	private string GetPropertyValue(XmlDocument xmlDoc, XmlElement Result, CultureInfo siteCulture, ResultTable result, int i, SPDateFormat dateFormat, ref Type colType)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		string name = result.GetName(i);
		colType = result.GetFieldType(i);
		if (!result.IsDBNull(i))
		{
			SPWeb val = null;
			SPUser val2 = null;
			if (HttpContext.Current != null)
			{
				val = SPControl.GetContextWeb(HttpContext.Current);
				if (val != null)
				{
					val2 = val.CurrentUser;
					siteCulture = Microsoft.Office.Server.Search.WebControls.SearchCommon.GetDisplayCulture(val, val2);
				}
			}
			if (colType == typeof(DateTime))
			{
				DateTime dateTimeUtc = result.GetDateTimeUtc(i);
				if (dateTimeUtc != DateTime.MinValue)
				{
					if (val2 != null && val2.RegionalSettings != null)
					{
						text = val2.RegionalSettings.TimeZone.UTCToLocalTime(dateTimeUtc).ToString("d", siteCulture);
					}
					else
					{
						if (val != null)
						{
							try
							{
								text = SPUtility.FormatDate(val, dateTimeUtc, dateFormat);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(3010834u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception from SPUtility.FormatDate: date:{0}, format:{1}, exception: {2}", dateTimeUtc, dateFormat, ex.GetType());
							}
						}
						if (string.IsNullOrEmpty(text))
						{
							text = result.GetDateTime(i).ToString("d", siteCulture);
						}
					}
				}
			}
			else if (colType == typeof(long))
			{
				text = result.GetInt64(i).ToString(siteCulture);
			}
			else if (colType == typeof(double))
			{
				text = result.GetDouble(i).ToString(siteCulture);
			}
			else if (colType == typeof(string))
			{
				text = MakeValidXml(result.GetString(i));
			}
			else if (colType == typeof(bool))
			{
				text = result.GetBoolean(i).ToString(siteCulture);
			}
			else if (colType == typeof(string[]))
			{
				string[] array = (string[])result.GetValue(i);
				text = MakeValidXml(string.Join(";", array));
				if (array != null && array.Length > 0)
				{
					string[] array2 = array;
					foreach (string xmlText in array2)
					{
						XmlElement xmlElement = xmlDoc.CreateElement(name.ToLower(CultureInfo.CurrentCulture) + "_multival");
						xmlElement.InnerText = MakeValidXml(xmlText);
						Result.AppendChild(xmlElement);
					}
				}
			}
			else
			{
				object value = result.GetValue(i);
				text = Convert.ToString(value, siteCulture);
			}
		}
		return text;
	}

	private void AddPeopleProfileViews(XmlDocument xmlDoc, XmlElement xmlResults, XmlElement result, string profileGUID, string profileUrl, string accountName, string applicationID, string socialDistance)
	{
		ULS.SendTraceTag(1731424113u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "profileGUID:'{0}' profileUrl:'{1}' accountName:'{2}' applicationID:'{3}' socialDistance:'{4}'", profileGUID, "<PII profileUrl>", "<PII accountName>", applicationID, socialDistance);
		Guid profileServiceApplicationID = ProfileServiceApplicationID;
		if (Guid.Empty == profileServiceApplicationID)
		{
			ULS.SendTraceTag(1718957162u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Current web app isn't connected to a user profile application.");
			return;
		}
		Guid guid = StringUtility.ParseGuid(applicationID);
		if (profileServiceApplicationID != guid)
		{
			ULS.SendTraceTag(1718957163u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Profile app ID '{0}' of result '{1}' doesn't match the profile app ID '{2}' of the current web app", guid, "<PII profileUrl>", profileServiceApplicationID);
			return;
		}
		int result2 = 0;
		if (!int.TryParse(socialDistance, out result2))
		{
			ULS.SendTraceTag(1718838064u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Parsing social distance '{0}' for profile '{1}' failed.", socialDistance, "<PII profileUrl>");
		}
		XmlElement xmlElement = null;
		string empty = string.Empty;
		string text = string.Empty;
		if (!string.IsNullOrEmpty(profileGUID))
		{
			Guid guid2 = StringUtility.ParseGuid(profileGUID);
			if (CurrentSearcherInfo != null)
			{
				string text2 = null;
				if (!string.IsNullOrEmpty(profileUrl))
				{
					profileUrl = QueryLogger.NormalizeUrl(profileUrl);
					int num = profileUrl.IndexOf("Person.aspx?", StringComparison.OrdinalIgnoreCase);
					if (num != -1)
					{
						text2 = profileUrl.Substring(0, num);
					}
				}
				if (CurrentSearcherInfo.ProfileID == guid2)
				{
					result2 = 4;
					empty = ColleagueMe;
					text = "Me";
					if (!string.IsNullOrEmpty(profileUrl))
					{
						if (profileUrl.Length <= 1024)
						{
							if (!string.IsNullOrEmpty(text2))
							{
								xmlElement = xmlDoc.CreateElement("editprofileurl");
								xmlElement.InnerText = MakeValidXml(text2 + "_layouts/editprofile.aspx");
								result.AppendChild(xmlElement);
								xmlElement = xmlDoc.CreateElement("updatekeywordsurl");
								xmlElement.InnerText = MakeValidXml(text2 + "_layouts/editprofile.aspx#keywords");
								result.AppendChild(xmlElement);
							}
							int[] clickFrequenciesForUrl = _searchProxy.GetClickFrequenciesForUrl(profileUrl, DateTime.UtcNow.Date);
							xmlElement = xmlDoc.CreateElement("profileviewlastmonth");
							xmlElement.InnerXml = MakeValidXml(string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_ProfileViewLastMonth)), new object[1] { "&lt;span id=\"pvlm\"&gt;" + clickFrequenciesForUrl[0] + "&lt;/span&gt;" }));
							result.AppendChild(xmlElement);
							xmlElement = xmlDoc.CreateElement("profileviewlastweek");
							xmlElement.InnerXml = MakeValidXml(string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_ProfileViewLastWeek)), new object[1] { "&lt;span id=\"pvlw\"&gt;" + clickFrequenciesForUrl[1] + "&lt;/span&gt;" }));
							result.AppendChild(xmlElement);
							string[] topQueryStringsForUrl = _searchProxy.GetTopQueryStringsForUrl(profileUrl, 5);
							bool flag = false;
							string[] array = topQueryStringsForUrl;
							foreach (string text3 in array)
							{
								if (!string.IsNullOrEmpty(text3))
								{
									flag = true;
									xmlElement = xmlDoc.CreateElement("queriesfoundyou_multival");
									xmlElement.InnerText = MakeValidXml(text3);
									result.AppendChild(xmlElement);
								}
							}
							if (flag)
							{
								xmlElement = xmlDoc.CreateElement("queriesfoundyou");
								xmlElement.InnerText = MakeValidXml(string.Join(";", topQueryStringsForUrl));
								result.AppendChild(xmlElement);
							}
						}
						else
						{
							ULS.SendTraceTag(1684828726u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Profile url {0} is longer than 1024 characters.", "<PII profileUrl>");
						}
					}
				}
				else
				{
					switch (result2)
					{
					case 1:
						empty = ColleagueLevelOne;
						text = "Colleague";
						break;
					case 2:
						empty = ColleagueLevelTwo;
						text = "ColleagueOfColleague";
						if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(accountName))
						{
							xmlElement = xmlDoc.CreateElement("addtomycolleaguesurl");
							xmlElement.InnerText = MakeValidXml(text2 + string.Format(CultureInfo.InvariantCulture, "_layouts/QuickLinks.aspx?Mode=Person&data={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(accountName) }));
							result.AppendChild(xmlElement);
						}
						break;
					case 3:
						text = "Everyone";
						if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(accountName))
						{
							xmlElement = xmlDoc.CreateElement("addtomycolleaguesurl");
							xmlElement.InnerText = MakeValidXml(text2 + string.Format(CultureInfo.InvariantCulture, "_layouts/QuickLinks.aspx?Mode=Person&data={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(accountName) }));
							result.AppendChild(xmlElement);
						}
						break;
					}
				}
				if (_previousSocialDistance != result2)
				{
					if (!string.IsNullOrEmpty(text))
					{
						XmlElement xmlElement2 = xmlDoc.CreateElement("DummyResult");
						XmlElement newChild = xmlDoc.CreateElement(text);
						xmlElement2.AppendChild(newChild);
						xmlResults.AppendChild(xmlElement2);
					}
					_previousSocialDistance = result2;
				}
			}
		}
		xmlElement = xmlDoc.CreateElement("colleaguecategory");
		xmlElement.InnerText = MakeValidXml(empty);
		result.AppendChild(xmlElement);
	}

	private void MakeSharepointXmlResult(XmlDocument xmlDoc, XmlElement xmlResults, ResultTable result, bool addImageIcon, string[] queryTerms, CultureInfo siteCulture, SPDateFormat dateFormat, bool bRefine)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		string text = "SharePointSearchRuntime::MakeSharepointXmlResult";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (result == null)
			{
				return;
			}
			bool flag = false;
			StringCollection selectProperties = _query.SelectProperties;
			if (selectProperties != null)
			{
				StringEnumerator enumerator = selectProperties.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						if (!string.IsNullOrEmpty(current) && string.Compare(current, ProfileUserProfile_GUID, StringComparison.CurrentCultureIgnoreCase) == 0)
						{
							flag = true;
						}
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
			_previousSocialDistance = -1;
			int num = 0;
			while (result.Read())
			{
				num++;
				XmlElement xmlElement = xmlDoc.CreateElement("Result");
				XmlElement xmlElement2 = xmlDoc.CreateElement("id");
				xmlElement2.InnerText = Convert.ToString(num);
				xmlElement.AppendChild(xmlElement2);
				string strFileName = string.Empty;
				string strContentclass = string.Empty;
				bool isDocument = false;
				bool flag2 = num > location.ItemsPerPage;
				if (!bRefine && flag2)
				{
					result.Close();
					break;
				}
				string profileUrl = null;
				string profileGUID = null;
				string accountName = null;
				string applicationID = null;
				string socialDistance = null;
				for (int i = 0; i < result.FieldCount; i++)
				{
					string name = result.GetName(i);
					if (string.IsNullOrEmpty(name))
					{
						ULS.SendTraceTag(1684828727u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Encountered an empty colName in constructing result xml from ResultTable.  Skipping...");
						continue;
					}
					string text2 = name.ToLower(CultureInfo.CurrentCulture);
					if (text2 == "path")
					{
						text2 = "url";
					}
					XmlElement xmlElement3 = null;
					if (!flag2)
					{
						xmlElement3 = xmlDoc.CreateElement(text2);
					}
					else if (RefinementManager != null && !RefinementManager.IsRefinedProperty(name))
					{
						continue;
					}
					Type colType = null;
					string text3 = GetPropertyValue(xmlDoc, xmlElement, siteCulture, result, i, dateFormat, ref colType);
					if (bRefine && RefinementManager != null && RefinementManager.IsRefinedProperty(name))
					{
						StringCollection stringCollection = new StringCollection();
						if (text2.Equals("author", StringComparison.OrdinalIgnoreCase))
						{
							string[] array = text3.Split(Microsoft.Office.Server.Search.WebControls.SearchCommon.MultiValuePropDilimitors);
							string[] array2 = array;
							foreach (string text4 in array2)
							{
								stringCollection.Add(text4.Trim());
							}
						}
						else
						{
							stringCollection.Add(text3);
						}
						StringEnumerator enumerator2 = stringCollection.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								string current2 = enumerator2.Current;
								if (!string.IsNullOrEmpty(current2))
								{
									RefinementManager.AddDataToRefinement(name, current2, colType);
								}
							}
						}
						finally
						{
							if (enumerator2 is IDisposable disposable2)
							{
								disposable2.Dispose();
							}
						}
					}
					if (flag2)
					{
						continue;
					}
					switch (text2)
					{
					case "hithighlightedproperties":
					case "hithighlightedsummary":
						if (queryTerms != null && queryTerms.Length > 10)
						{
							for (int l = 10; l < queryTerms.Length; l++)
							{
								text3 = text3.Replace("<c" + l + ">", "<c9>");
								text3 = text3.Replace("</c" + l + ">", "</c9>");
							}
						}
						try
						{
							XmlDocumentFragment xmlDocumentFragment = xmlDoc.CreateDocumentFragment();
							xmlDocumentFragment.InnerXml = text3;
							xmlElement3.AppendChild(xmlDocumentFragment);
						}
						catch (XmlException ex2)
						{
							ULS.SendTraceTag(538716u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Error generating XML from the doc-summary: {0}, illegal line: {2}. Normalizing xml and retrying", ex2.GetType(), "<PII innerText>");
							XmlDocumentFragment xmlDocumentFragment2 = xmlDoc.CreateDocumentFragment();
							xmlDocumentFragment2.InnerXml = SecurityElement.Escape(text3);
							xmlElement3.AppendChild(xmlDocumentFragment2);
						}
						break;
					case "popularsocialtags":
					{
						if (string.IsNullOrEmpty(text3))
						{
							break;
						}
						string[] separator = new string[1] { ";#" };
						int num2 = 0;
						StringBuilder stringBuilder = new StringBuilder();
						string[] array3 = text3.Split(separator, StringSplitOptions.RemoveEmptyEntries);
						string[] array4 = array3;
						foreach (string text5 in array4)
						{
							if (string.IsNullOrEmpty(text5))
							{
								continue;
							}
							int num3 = 0;
							num3 = text5.LastIndexOf('|');
							if (num3 > 0)
							{
								string name2 = "popularsocialtag" + num2;
								XmlElement xmlElement4 = xmlDoc.CreateElement(name2);
								try
								{
									string innerText = text5.Substring(num3 + 1);
									xmlElement4.InnerText = innerText;
									xmlElement.AppendChild(xmlElement4);
									num2++;
								}
								catch (ArgumentOutOfRangeException)
								{
								}
							}
						}
						xmlElement3.InnerText = stringBuilder.ToString();
						break;
					}
					default:
						xmlElement3.InnerText = text3;
						break;
					}
					xmlElement.AppendChild(xmlElement3);
					if (string.Compare(text2, ProfileUserProfile_GUID, StringComparison.Ordinal) == 0)
					{
						profileGUID = text3;
					}
					if (string.Compare(text2, AccountName, StringComparison.Ordinal) == 0)
					{
						accountName = text3;
					}
					if (string.Compare(text2, ServiceApplicationID, StringComparison.Ordinal) == 0)
					{
						applicationID = text3;
					}
					if (string.Compare(text2, SocialDistance, StringComparison.Ordinal) == 0)
					{
						socialDistance = text3;
					}
					if (text2 == "url")
					{
						XmlElement xmlElement5 = xmlDoc.CreateElement("urlEncoded");
						xmlElement5.InnerText = SPHttpUtility.UrlKeyValueEncode(text3);
						xmlElement.AppendChild(xmlElement5);
						profileUrl = text3;
					}
					if (string.Compare("url", text2, StringComparison.OrdinalIgnoreCase) == 0)
					{
						strFileName = result.GetString(i);
					}
					if (string.Compare("contentclass", text2, StringComparison.OrdinalIgnoreCase) == 0)
					{
						strContentclass = result.GetString(i);
					}
					if (string.Compare("IsDocument".ToLower(CultureInfo.CurrentCulture), text2, StringComparison.Ordinal) == 0)
					{
						isDocument = result.GetBoolean(i);
					}
				}
				if (flag)
				{
					AddPeopleProfileViews(xmlDoc, xmlResults, xmlElement, profileGUID, profileUrl, accountName, applicationID, socialDistance);
				}
				if (!flag2)
				{
					if (addImageIcon && HttpContext.Current != null && HttpContext.Current.Cache != null)
					{
						XmlElement xmlElement6 = xmlDoc.CreateElement("imageurl");
						xmlElement6.InnerText = Microsoft.Office.Server.Search.WebControls.SearchCommon.GetItemIconUrl(HttpContext.Current.Cache, strContentclass, strFileName, isDocument, 16, out var strIconDescription);
						xmlElement6.SetAttribute("imageurldescription", strIconDescription);
						xmlElement.AppendChild(xmlElement6);
					}
					xmlResults.AppendChild(xmlElement);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void Close()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (_query != null)
		{
			_query.Dispose();
			_query = null;
		}
	}

	public string EncodeForLocationQueryFormat(string str)
	{
		return str;
	}

	public string DecodeForLocationQueryFormat(string str)
	{
		return str;
	}

	private static string SerializeToXmlString(XmlDocument xmlDocument)
	{
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter w = new XmlTextWriter(stringWriter);
		xmlDocument.WriteTo(w);
		return stringWriter.ToString();
	}
}
