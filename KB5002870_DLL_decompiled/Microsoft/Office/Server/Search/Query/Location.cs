using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class Location : IDisposable
{
	private LocationConfiguration _config;

	internal XmlDocument _result;

	internal bool _resultUsed;

	internal Pattern pattern;

	private string _userQuery;

	internal string _mappedQuery;

	internal string _mappedMoreInfo;

	private string _constrainedQuery;

	private int _start = 1;

	private int _count = 10;

	private CultureInfo _reqlang = new CultureInfo("en-us");

	private bool _trimprop;

	private bool _allowmprop = true;

	private StringCollection _reqprop = new StringCollection();

	private StringCollection _hhprop = new StringCollection();

	private string _suppqry;

	internal IAsyncResult _request;

	private ResultCallback _callback;

	private int _timeout;

	private int _beExactIfLess;

	private bool _removeDuplicates = true;

	private bool _enableStemming;

	private bool _enablePhonetic;

	private bool _enableNicknames;

	private bool _ignoreNoise = true;

	private KeywordInclusion _defaultOperator;

	private ILocationRuntime _locationRuntime;

	private string _refinementFilters;

	private DateTime _GetResTime;

	internal int _totalResults;

	internal int _numberOfResults;

	internal Exception ex;

	private ICredentials _credentials;

	private string _spellingSuggestion;

	private string _rankingModelID;

	private UserProfile _currentUserProfile;

	private bool _belongsToTopAnswer;

	private DateTime _requestStartTime = DateTime.MinValue;

	private TimeSpan _elapsedTime = TimeSpan.Zero;

	private string _queryModification;

	private SearchServiceApplicationProxy _searchProxy;

	private QueryInfo _queryInfo;

	private SPDateFormat _DateFormat = (SPDateFormat)1;

	private SPTimeZone _TimeZone;

	private string _userName;

	private int _WCFTime;

	private int _QPTime;

	private int _DatabaseTime;

	private bool _IsLocationPeople;

	internal bool BelongsToTopAnswer
	{
		get
		{
			return _belongsToTopAnswer;
		}
		set
		{
			_belongsToTopAnswer = value;
		}
	}

	public int StartItem
	{
		get
		{
			return _start;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_Boundary, CultureInfo.InvariantCulture), new object[2] { "StartItem", "1" }));
			}
			_start = value;
		}
	}

	public int ItemsPerPage
	{
		get
		{
			return _count;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_Boundary, CultureInfo.InvariantCulture), new object[2] { "ItemsPerPage", "1" }));
			}
			_count = value;
		}
	}

	public CultureInfo RequestedLanguage
	{
		get
		{
			return _reqlang;
		}
		set
		{
			if (value == null)
			{
				_reqlang = CultureInfo.InvariantCulture;
			}
			else
			{
				_reqlang = value;
			}
		}
	}

	public bool TrimExtraProperties
	{
		get
		{
			return _trimprop;
		}
		set
		{
			_trimprop = value;
		}
	}

	public bool AllowMissingProperties
	{
		get
		{
			return _allowmprop;
		}
		set
		{
			_allowmprop = value;
		}
	}

	public StringCollection RequestedProperties
	{
		get
		{
			return _reqprop;
		}
		set
		{
			_reqprop = value;
		}
	}

	public StringCollection HitHighLightProperties
	{
		get
		{
			return _hhprop;
		}
		set
		{
			_hhprop = value;
		}
	}

	public string SupplementaryQueries
	{
		get
		{
			return _suppqry;
		}
		set
		{
			_suppqry = value;
		}
	}

	public QueryInfo QueryInfo
	{
		get
		{
			if (_queryInfo == null)
			{
				_queryInfo = new QueryInfo();
			}
			return _queryInfo;
		}
		internal set
		{
			_queryInfo = value;
		}
	}

	internal LocationConfiguration Config
	{
		get
		{
			return _config;
		}
		set
		{
			_config = value;
		}
	}

	public string UserQuery
	{
		get
		{
			return _userQuery;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_NullArgument, CultureInfo.InvariantCulture), new object[1] { "UserQuery" }));
			}
			if (_userQuery != value)
			{
				_userQuery = value;
				_result = null;
				_request = null;
			}
			_GetResTime = DateTime.Now;
		}
	}

	public string MappedQueryTemplateUrl
	{
		get
		{
			return _mappedQuery;
		}
		set
		{
			_mappedQuery = value;
			_GetResTime = DateTime.Now;
		}
	}

	public string MoreResultsLink
	{
		get
		{
			return _mappedMoreInfo;
		}
		set
		{
			_mappedMoreInfo = value;
		}
	}

	internal string ConstrainedQuery
	{
		get
		{
			return _constrainedQuery;
		}
		set
		{
			_constrainedQuery = value;
		}
	}

	public int Timeout
	{
		get
		{
			return _timeout;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_Boundary, CultureInfo.InvariantCulture), new object[2] { "Timeout", "1" }));
			}
			_timeout = value;
		}
	}

	public int BeExactIfLess
	{
		get
		{
			return _beExactIfLess;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "BeExactIfLess" }));
			}
			_beExactIfLess = value;
		}
	}

	public bool IgnoreAllNoiseQuery
	{
		get
		{
			return _ignoreNoise;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "IgnoreAllNoiseQuery" }));
			}
			_ignoreNoise = value;
		}
	}

	public bool EnableStemming
	{
		get
		{
			return _enableStemming;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "EnableStemming" }));
			}
			_enableStemming = value;
		}
	}

	public bool EnablePhonetic
	{
		get
		{
			return _enablePhonetic;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "EnablePhonetic" }));
			}
			_enablePhonetic = value;
		}
	}

	public bool EnableNicknames
	{
		get
		{
			return _enableNicknames;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "EnableNicknames" }));
			}
			_enableNicknames = value;
		}
	}

	public bool TrimDuplicates
	{
		get
		{
			return _removeDuplicates;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "TrimDuplicates" }));
			}
			_removeDuplicates = value;
		}
	}

	public KeywordInclusion DefaultOperator
	{
		get
		{
			return _defaultOperator;
		}
		set
		{
			_defaultOperator = value;
		}
	}

	internal ILocationRuntime LocationRuntime
	{
		get
		{
			return _locationRuntime;
		}
		set
		{
			_locationRuntime = value;
		}
	}

	public string RefinementFilters
	{
		get
		{
			return _refinementFilters;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "RefinementFilters" }));
			}
			_refinementFilters = value;
		}
	}

	public int TotalResults
	{
		get
		{
			WaitForAsyncResults();
			return _totalResults;
		}
		set
		{
			_totalResults = value;
		}
	}

	public int TotalResultsIncludingDuplicates { get; set; }

	public int ReturnedResults
	{
		get
		{
			WaitForAsyncResults();
			return _numberOfResults;
		}
		set
		{
			_numberOfResults = value;
		}
	}

	public string SpellingSuggestion
	{
		get
		{
			return _spellingSuggestion;
		}
		set
		{
			_spellingSuggestion = value;
		}
	}

	public string QueryModification
	{
		get
		{
			return _queryModification;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "QueryModification" }));
			}
			_queryModification = value;
		}
	}

	public ICredentials Credentials
	{
		get
		{
			return _credentials;
		}
		set
		{
			_credentials = value;
		}
	}

	public string RankingModelID
	{
		get
		{
			return _rankingModelID;
		}
		set
		{
			if (Config.Type == LocationType.OpenSearch)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_OpenSearchNotSupport, CultureInfo.InvariantCulture), new object[1] { "RankingModelID" }));
			}
			_rankingModelID = value;
		}
	}

	public UserProfile CurrentUserProfile
	{
		get
		{
			return _currentUserProfile;
		}
		set
		{
			_currentUserProfile = value;
		}
	}

	internal TimeSpan ElapsedTime => _elapsedTime;

	internal DateTime CompletedTime => _requestStartTime + _elapsedTime;

	internal int SharepointWCFTime
	{
		get
		{
			return _WCFTime;
		}
		set
		{
			if (value <= 0)
			{
				_WCFTime = 0;
			}
			else
			{
				_WCFTime = value;
			}
		}
	}

	internal int SharepointQueryProcessingTime
	{
		get
		{
			return _QPTime;
		}
		set
		{
			if (value <= 0)
			{
				_QPTime = 0;
			}
			else
			{
				_QPTime = value;
			}
		}
	}

	internal int SharepointDatabaseTime
	{
		get
		{
			return _DatabaseTime;
		}
		set
		{
			if (value <= 0)
			{
				_DatabaseTime = 0;
			}
			else
			{
				_DatabaseTime = value;
			}
		}
	}

	public Exception Exception
	{
		get
		{
			Exception exception = _locationRuntime.GetException();
			if (exception == null)
			{
				exception = ex;
			}
			return exception;
		}
	}

	internal SPDateFormat DateFormat
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _DateFormat;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_DateFormat = value;
		}
	}

	internal bool IsLocationPeople
	{
		get
		{
			if (!_IsLocationPeople)
			{
				if (Config != null)
				{
					return string.Compare(Config.InternalName, "LocalPeopleSearchIndex", StringComparison.Ordinal) == 0;
				}
				return false;
			}
			return true;
		}
		set
		{
			_IsLocationPeople = value;
		}
	}

	public SPTimeZone TimeZone
	{
		get
		{
			return _TimeZone;
		}
		set
		{
			_TimeZone = value;
		}
	}

	public IXPathNavigable Result => _result;

	internal Location()
	{
	}//IL_0062: Unknown result type (might be due to invalid IL or missing references)


	public Location(string name, SearchServiceApplicationProxy searchProxy)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		makeLocation(name, searchProxy, null);
	}

	public Location(string name, SearchServiceApplicationProxy searchProxy, ILocationRuntime handler)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)searchProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchProxy");
		}
		makeLocation(name, searchProxy, handler);
	}

	private void makeLocation(string name, SearchServiceApplicationProxy searchProxy, ILocationRuntime handler)
	{
		_searchProxy = searchProxy;
		LocationConfigurationCollection locationConfigurations = LocationCacheManager.GetLocationCache(searchProxy, forceRefresh: false).LocationConfigurations;
		if (locationConfigurations == null)
		{
			throw new ArgumentNullException("locationConfigurationCollection");
		}
		if (!locationConfigurations.TryGetLocationConfigurationByInternalName(name, out var configuration))
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Federation_CannotFindLocation));
		}
		Config = configuration;
		switch (configuration.Type)
		{
		case LocationType.OpenSearch:
			_locationRuntime = new OpenSearchRuntime(searchProxy);
			break;
		case LocationType.LocalSharepoint:
			_locationRuntime = new SharePointSearchRuntime(searchProxy);
			break;
		case LocationType.FASTSearch:
			_locationRuntime = new FASTSearchRuntime(searchProxy);
			break;
		case LocationType.Custom:
			_locationRuntime = MakeLocationRuntime(Config.typeName);
			break;
		default:
			if (handler == null)
			{
				_locationRuntime = new OpenSearchRuntime(searchProxy);
			}
			else
			{
				_locationRuntime = handler;
			}
			break;
		}
		_locationRuntime.Location = this;
		_locationRuntime.Config = Config;
		pattern = new Pattern(configuration.QueryReformatPattern);
	}

	public XmlDocument GetResults(QueryManager qdra)
	{
		if (qdra == null)
		{
			throw new ArgumentNullException("qdra");
		}
		_requestStartTime = DateTime.Now;
		if (LocationRuntime.SupportsAsync)
		{
			if (_request == null)
			{
				ULS.SendTraceTag(1684827446u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Async GetResults on location {0} for {1}", _config.InternalName, MappedQueryTemplateUrl);
				SendAsyncRequestInternal();
			}
			if (_result == null)
			{
				Wait();
			}
		}
		else
		{
			ULS.SendTraceTag(1684827447u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "GetResults on location {0} for {1}", _config.InternalName, MappedQueryTemplateUrl);
			_result = LocationRuntime.SendRequest(MappedQueryTemplateUrl);
		}
		XmlDocument result = _result;
		if (result != null && ReturnedResults == 0 && TotalResults == 0)
		{
			try
			{
				TotalResults = Convert.ToInt32(result.GetElementsByTagName("totalResults", "opensearch")[0].InnerText);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684827448u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching opensearch total result counts in location.GetResults: Exception: {0}", ex.GetType());
			}
			try
			{
				ReturnedResults = Convert.ToInt32(result.GetElementsByTagName("itemsPerPage", "opensearch")[0].InnerText);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1684827449u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching opensearch result counts in location.GetResults: Exception: {0}", ex2.GetType());
			}
			if (ReturnedResults == 0 && TotalResults == 0)
			{
				try
				{
					XmlElement xmlElement = (XmlElement)result.GetElementsByTagName("rss")[0];
					XmlElement xmlElement2 = (XmlElement)xmlElement.GetElementsByTagName("channel")[0];
					XmlNodeList elementsByTagName = xmlElement2.GetElementsByTagName("item");
					ReturnedResults = elementsByTagName.Count;
					TotalResults = Convert.ToInt32(xmlElement.GetElementsByTagName("TotalResults")[0].InnerText);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1684827696u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching rss result counts in location.GetResults: Exception: {0}", ex3.GetType());
				}
				if (ReturnedResults == 0)
				{
					try
					{
						XmlElement xmlElement3 = (XmlElement)result.GetElementsByTagName("feed")[0];
						XmlNodeList elementsByTagName2 = xmlElement3.GetElementsByTagName("entry");
						ReturnedResults = elementsByTagName2.Count;
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(1684827697u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching atom result counts in location.GetResults: Exception: {0}", ex4.GetType());
					}
				}
				if (ReturnedResults == 0)
				{
					try
					{
						XmlElement xmlElement4 = (XmlElement)result.GetElementsByTagName("rdf")[0];
						XmlElement xmlElement5 = (XmlElement)xmlElement4.GetElementsByTagName("channel")[0];
						XmlNodeList elementsByTagName3 = xmlElement5.GetElementsByTagName("item");
						ReturnedResults = elementsByTagName3.Count;
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(1684827698u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching rdf result counts in location.GetResults: Exception: {0}", ex5.GetType());
					}
				}
			}
		}
		ULS.SendTraceTag(1684827699u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "GetResults on location {0} for {1} completed with {2} results", _config.InternalName, "<PII MappedQueryTemplateUrl>", "<PII ReturnedResults>");
		_elapsedTime = DateTime.Now - _requestStartTime;
		return _result;
	}

	public IAsyncResult SendAsyncRequest(ResultCallback callback)
	{
		_requestStartTime = DateTime.Now;
		if (_request != null)
		{
			return _request;
		}
		_callback = callback;
		ULS.SendTraceTag(1684827700u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Async request to location {0} for {1}", _config.InternalName, "<PII MappedQueryTemplateUrl>");
		SendAsyncRequestInternal();
		return _request;
	}

	public void SendRequest()
	{
		ULS.SendTraceTag(1684827701u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Synchronous request to location {0} for {1}", _config.InternalName, "<PII MappedQueryTemplateUrl>");
		_requestStartTime = DateTime.Now;
		_result = LocationRuntime.SendRequest(MappedQueryTemplateUrl);
		XmlDocument result = _result;
		if (result != null && ReturnedResults == 0 && TotalResults == 0)
		{
			try
			{
				TotalResults = Convert.ToInt32(result.GetElementsByTagName("totalResults", "opensearch")[0].InnerText);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684827702u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception opensearch total result counts in location.SendRequest: Exception: {0}", ex.GetType());
			}
			try
			{
				ReturnedResults = Convert.ToInt32(result.GetElementsByTagName("itemsPerPage", "opensearch")[0].InnerText);
				TotalResults = Convert.ToInt32(result.GetElementsByTagName("TotalResults", "opensearch")[0].InnerText);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1684827703u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception opensearch result counts in location.SendRequest: Exception: {0}", ex2.GetType());
			}
			if (ReturnedResults == 0 && TotalResults == 0)
			{
				try
				{
					XmlElement xmlElement = (XmlElement)result.GetElementsByTagName("rss")[0];
					XmlElement xmlElement2 = (XmlElement)xmlElement.GetElementsByTagName("channel")[0];
					XmlNodeList elementsByTagName = xmlElement2.GetElementsByTagName("item");
					ReturnedResults = elementsByTagName.Count;
					TotalResults = Convert.ToInt32(xmlElement.GetElementsByTagName("TotalResults")[0].InnerText);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1684827704u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception rss result counts in location.SendRequest: Exception: {0}", ex3.GetType());
				}
				if (ReturnedResults == 0)
				{
					try
					{
						XmlElement xmlElement3 = (XmlElement)result.GetElementsByTagName("feed")[0];
						XmlNodeList elementsByTagName2 = xmlElement3.GetElementsByTagName("entry");
						ReturnedResults = elementsByTagName2.Count;
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(1684827705u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching atom result counts in location.SendRequest: Exception: {0}", ex4.GetType());
					}
				}
				if (ReturnedResults == 0)
				{
					try
					{
						XmlElement xmlElement4 = (XmlElement)result.GetElementsByTagName("rdf")[0];
						XmlElement xmlElement5 = (XmlElement)xmlElement4.GetElementsByTagName("channel")[0];
						XmlNodeList elementsByTagName3 = xmlElement5.GetElementsByTagName("item");
						ReturnedResults = elementsByTagName3.Count;
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(1684827952u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching rdf result counts in location.SendRequest: Exception: {0}", ex5.GetType());
					}
				}
			}
		}
		ULS.SendTraceTag(1684827953u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Request completed on location {0} for {1} with {2} results", _config.InternalName, "<PII MappedQueryTemplateUrl>", "<PII ReturnedResults>");
	}

	internal string MapToStoreProperties(string queryString)
	{
		string[] array = queryString.Split(' ');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			string text = null;
			if (text != null)
			{
				array2[0] = text;
				array[i] = string.Join(":", array2);
			}
		}
		return string.Join(" ", array);
	}

	public void Close()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (LocationRuntime != null)
		{
			LocationRuntime.Close();
		}
	}

	private void SendAsyncRequestInternal()
	{
		_userName = Thread.CurrentPrincipal.Identity.Name;
		_request = LocationRuntime.SendRequest(MappedQueryTemplateUrl, RequestCompleted);
	}

	private ILocationRuntime MakeLocationRuntime(string typeName)
	{
		try
		{
			Type type = Type.GetType(typeName, throwOnError: true);
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], null);
			return constructor.Invoke(new object[0]) as ILocationRuntime;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684827954u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception creating handler {0}: {1}", typeName, ex.GetType());
		}
		return new OpenSearchRuntime(_searchProxy);
	}

	private void RequestCompleted(XmlDocument xmlDoc)
	{
		_result = xmlDoc;
		if (xmlDoc != null && ReturnedResults == 0 && TotalResults == 0)
		{
			try
			{
				TotalResults = Convert.ToInt32(xmlDoc.GetElementsByTagName("totalResults", "opensearch")[0].InnerText);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684827955u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching opensearch total result counts in location.RequestCompleted: Exception: {0}", ex.GetType());
			}
			try
			{
				ReturnedResults = Convert.ToInt32(xmlDoc.GetElementsByTagName("itemsPerPage", "opensearch")[0].InnerText);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1684827956u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching opensearch result counts in location.RequestCompleted: Exception: {0}", ex2.GetType());
			}
			if (ReturnedResults == 0 && TotalResults == 0)
			{
				try
				{
					XmlElement xmlElement = (XmlElement)xmlDoc.GetElementsByTagName("rss")[0];
					XmlElement xmlElement2 = (XmlElement)xmlElement.GetElementsByTagName("channel")[0];
					XmlNodeList elementsByTagName = xmlElement2.GetElementsByTagName("item");
					ReturnedResults = elementsByTagName.Count;
					TotalResults = Convert.ToInt32(xmlElement.GetElementsByTagName("TotalResults")[0].InnerText);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1684827957u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception rss result counts in location.RequestCompleted: Exception: {0}", ex3.GetType());
				}
				if (ReturnedResults == 0)
				{
					try
					{
						XmlElement xmlElement3 = (XmlElement)xmlDoc.GetElementsByTagName("feed")[0];
						XmlNodeList elementsByTagName2 = xmlElement3.GetElementsByTagName("entry");
						ReturnedResults = elementsByTagName2.Count;
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(1684827958u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching atom result counts in location.RequestCompleted: Exception: {0}", ex4.GetType());
					}
				}
				if (ReturnedResults == 0)
				{
					try
					{
						XmlElement xmlElement4 = (XmlElement)xmlDoc.GetElementsByTagName("rdf")[0];
						XmlElement xmlElement5 = (XmlElement)xmlElement4.GetElementsByTagName("channel")[0];
						XmlNodeList elementsByTagName3 = xmlElement5.GetElementsByTagName("item");
						ReturnedResults = elementsByTagName3.Count;
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(1684827959u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring exception fetching rdf result counts in location.RequestCompleted: Exception: {0}", ex5.GetType());
					}
				}
			}
		}
		LogQueryData(TotalResults, ReturnedResults);
		ULS.SendTraceTag(1684827960u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Request completed for {0} with {1} results", "<PII MappedQueryTemplateUrl>", "<PII ReturnedResults>");
		_elapsedTime = DateTime.Now - _requestStartTime;
		if (_callback != null)
		{
			_callback(xmlDoc);
		}
	}

	private void LogQueryData(int totalResults, int resultsReturned)
	{
		QueryInfo.AdvancedSearch = false;
		QueryInfo.StartItem = StartItem;
		QueryInfo.ItemsPerPage = ItemsPerPage;
		QueryInfo.QueryCulture = ((RequestedLanguage == null) ? "en-us" : RequestedLanguage.Name);
		QueryInfo.QueryGuid = Guid.NewGuid().ToString();
		QueryInfo.QueryServer = "N/A";
		QueryInfo.QueryString = ConstrainedQuery;
		QueryInfo.SearchTime = DateTime.Now;
		QueryInfo.ClickTime = DateTime.Now;
		QueryInfo.TenantId = Guid.Empty;
		QueryInfo.UserName = ((_userName == null) ? string.Empty : _userName);
		QueryInfo.ResultView = -1;
		QueryInfo.Location = Config.InternalName;
		QueryInfo.ContextualScope = string.Empty;
		QueryInfo.ContextualScopeUrl = string.Empty;
		if (string.IsNullOrEmpty(QueryInfo.SessionId))
		{
			QueryInfo.SessionId = Guid.NewGuid().ToString();
		}
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			QueryInfo.ReferrerUrl = ((current.Request.UrlReferrer != null) ? current.Request.UrlReferrer.GetLeftPart(UriPartial.Path) : string.Empty);
			QueryInfo.ResultsUrl = ((SPAlternateUrl.ContextUri != null) ? SPAlternateUrl.ContextUri.ToString() : string.Empty);
			QueryInfo.SiteGuid = ((SPControl.GetContextSite(current) != null) ? SPControl.GetContextSite(current).ID.ToString() : string.Empty);
		}
		QueryInfo.Definitions = false;
		QueryInfo.DidYouMeanReturned = false;
		QueryInfo.DidYouMean = string.Empty;
		QueryInfo.NumBestBets = 0;
		QueryInfo.NumHighConfidenceResults = 0;
		QueryInfo.NumResults = resultsReturned;
		QueryInfo.TotalResults = totalResults;
		QueryInfo.LogType = QueryLogType.Query;
		AsynchronousQueryLogger.GetInstance().RecordQuery(QueryInfo, _searchProxy);
	}

	private void WaitForAsyncResults()
	{
		if (LocationRuntime.SupportsAsync)
		{
			if (_request == null)
			{
				ULS.SendTraceTag(1714843241u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Async GetResults on location {0} for {1}", _config.InternalName, "<PII MappedQueryTemplateUrl>");
				SendAsyncRequestInternal();
			}
			if (_result == null)
			{
				Wait();
			}
		}
	}

	public void Wait()
	{
		if (_request != null)
		{
			DateTime now = DateTime.Now;
			TimeSpan timeSpan = now - _GetResTime;
			int num = (int)((double)_timeout - timeSpan.TotalMilliseconds);
			if (num > 0)
			{
				((HttpRequestState)_request.AsyncState).allDone.WaitOne(num, exitContext: true);
			}
		}
	}
}
