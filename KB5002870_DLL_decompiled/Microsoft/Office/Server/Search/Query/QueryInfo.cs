using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(ElementName = "i")]
public sealed class QueryInfo
{
	private static XmlSerializer s_serializer = new XmlSerializer(typeof(QueryInfo), QueryService.RecordClickSoapAttribute().RequestNamespace);

	private bool _advanced;

	private string _click;

	private bool _didYouMeanReturned;

	private bool _continue;

	private string _site;

	private int _numHighConf;

	private long _numResults;

	private long _totalResults;

	private string _queryServer;

	private string _query;

	private int _rank;

	private string[] _scopes;

	private DateTime _searchTime;

	private DateTime _clickTime;

	private string _resultsUrl;

	private string _referrerUrl;

	private short _resultView;

	private int _numBestBets;

	private string _bestBetClicked;

	private string[] _NonClickedUrls;

	private string _contextualScope;

	private string _contextualUrl;

	private string _locationName;

	private string _sessionId;

	private string _queryGuid;

	private string _queryCulture;

	private int _itemsPerPage;

	private string _title;

	private string _userName;

	private Guid _tenantId = Guid.Empty;

	private string _didYouMean;

	private bool _fDefinitions;

	private QueryLogType _logType;

	private QueryLogClientType _clientType;

	private int _startItem;

	private string _searchServiceApplicationId;

	internal static XmlSerializer XmlSerializer => s_serializer;

	[DataMember]
	[XmlAttribute(AttributeName = "a", DataType = "boolean")]
	public bool AdvancedSearch
	{
		get
		{
			return _advanced;
		}
		set
		{
			_advanced = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "c", DataType = "string")]
	public string ClickedUrl
	{
		get
		{
			return _click;
		}
		set
		{
			_click = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "d", DataType = "boolean")]
	public bool DidYouMeanReturned
	{
		get
		{
			return _didYouMeanReturned;
		}
		set
		{
			_didYouMeanReturned = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "f", DataType = "boolean")]
	public bool ContinuedSession
	{
		get
		{
			return _continue;
		}
		set
		{
			_continue = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "g", DataType = "string")]
	public string SiteGuid
	{
		get
		{
			if (_site == null)
			{
				return string.Empty;
			}
			return _site;
		}
		set
		{
			_site = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "h", DataType = "int")]
	public int NumHighConfidenceResults
	{
		get
		{
			return _numHighConf;
		}
		set
		{
			_numHighConf = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "n", DataType = "long")]
	public long NumResults
	{
		get
		{
			return _numResults;
		}
		set
		{
			_numResults = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "tr", DataType = "long")]
	public long TotalResults
	{
		get
		{
			return _totalResults;
		}
		set
		{
			_totalResults = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "p", DataType = "string")]
	public string QueryServer
	{
		get
		{
			return _queryServer;
		}
		set
		{
			_queryServer = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "q", DataType = "string")]
	public string QueryString
	{
		get
		{
			if (_query == null)
			{
				return string.Empty;
			}
			return _query;
		}
		set
		{
			_query = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "r", DataType = "int")]
	public int ClickedUrlRank
	{
		get
		{
			return _rank;
		}
		set
		{
			_rank = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "s", DataType = "string")]
	public string[] Scopes
	{
		get
		{
			return _scopes;
		}
		set
		{
			_scopes = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "t", DataType = "dateTime")]
	public DateTime SearchTime
	{
		get
		{
			return _searchTime;
		}
		set
		{
			_searchTime = value;
		}
	}

	[DataMember]
	[XmlIgnore]
	public DateTime ClickTime
	{
		get
		{
			return _clickTime;
		}
		set
		{
			_clickTime = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "u", DataType = "string")]
	public string ResultsUrl
	{
		get
		{
			if (_resultsUrl == null)
			{
				return string.Empty;
			}
			return _resultsUrl;
		}
		set
		{
			_resultsUrl = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "ru", DataType = "string")]
	public string ReferrerUrl
	{
		get
		{
			if (_referrerUrl == null)
			{
				return string.Empty;
			}
			return _referrerUrl;
		}
		set
		{
			_referrerUrl = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "v", DataType = "short")]
	public short ResultView
	{
		get
		{
			return _resultView;
		}
		set
		{
			_resultView = value;
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "x", DataType = "int")]
	public int NumBestBets
	{
		get
		{
			return _numBestBets;
		}
		set
		{
			_numBestBets = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "y", DataType = "string")]
	public string BestBetClicked
	{
		get
		{
			return _bestBetClicked;
		}
		set
		{
			_bestBetClicked = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "z", DataType = "string")]
	public string[] NonClickedUrls
	{
		get
		{
			return _NonClickedUrls;
		}
		set
		{
			_NonClickedUrls = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "cs", DataType = "string")]
	public string ContextualScope
	{
		get
		{
			return _contextualScope;
		}
		set
		{
			_contextualScope = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "cu", DataType = "string")]
	public string ContextualScopeUrl
	{
		get
		{
			return _contextualUrl;
		}
		set
		{
			_contextualUrl = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "ln", DataType = "string")]
	public string Location
	{
		get
		{
			return _locationName;
		}
		set
		{
			_locationName = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "si", DataType = "string")]
	public string SessionId
	{
		get
		{
			return _sessionId;
		}
		set
		{
			_sessionId = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "qi", DataType = "string")]
	public string QueryGuid
	{
		get
		{
			return _queryGuid;
		}
		set
		{
			_queryGuid = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "qc", DataType = "string")]
	public string QueryCulture
	{
		get
		{
			return _queryCulture;
		}
		set
		{
			_queryCulture = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "ip", DataType = "int")]
	public int ItemsPerPage
	{
		get
		{
			return _itemsPerPage;
		}
		set
		{
			_itemsPerPage = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "ti", DataType = "string")]
	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "un", DataType = "string")]
	public string UserName
	{
		get
		{
			return _userName;
		}
		set
		{
			_userName = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "tn")]
	public Guid TenantId
	{
		get
		{
			return _tenantId;
		}
		set
		{
			_tenantId = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "dy", DataType = "string")]
	public string DidYouMean
	{
		get
		{
			return _didYouMean;
		}
		set
		{
			_didYouMean = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "df", DataType = "boolean")]
	public bool Definitions
	{
		get
		{
			return _fDefinitions;
		}
		set
		{
			_fDefinitions = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "lt")]
	public QueryLogType LogType
	{
		get
		{
			return _logType;
		}
		set
		{
			_logType = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "ct")]
	public QueryLogClientType ClientType
	{
		get
		{
			return _clientType;
		}
		set
		{
			_clientType = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "sr", DataType = "int")]
	public int StartItem
	{
		get
		{
			return _startItem;
		}
		set
		{
			_startItem = value;
		}
	}

	[DataMember]
	[XmlElement(ElementName = "sa", DataType = "string")]
	public string SearchServiceApplicationID
	{
		get
		{
			return _searchServiceApplicationId;
		}
		set
		{
			_searchServiceApplicationId = value;
		}
	}

	public string GetQueryLoggingScript(Page page, string startAt, string id, bool isWireSRBLinksSuppressed)
	{
		string text = NormalizeWebPartIdForScript(id);
		string regExpValue = "/^(SRB_" + text + "_)/";
		return GetQueryLoggingScript(page, startAt, id, isWireSRBLinksSuppressed, regExpValue);
	}

	public string GetQueryLoggingScript(Page page, string startAt, string id, bool isWireSRBLinksSuppressed, string regExpValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n    <script type='text/javascript'>\r\n    <!--\r\n");
		string text = NormalizeWebPartIdForScript(id);
		string text2 = "QLC_" + text;
		stringBuilder.Append("var " + text2 + "=0;");
		stringBuilder.Append("\r\n    function AddHandler(e, f){\r\n     var o=eval(e);\r\n     eval(e+'=o?function(){o();f();}:f;');\r\n    }\r\n    function WireSRBLinks(url, action, envId, start, re){\r\n");
		stringBuilder.Append("\r\n     var envElem = document.getElementById(envId);\r\n     var env = null;\r\n     if (envElem)\r\n     {\r\n         env = envElem.value;\r\n     }\r\n     var links=document.body.getElementsByTagName('a');\r\n     for (var i=0;i<links.length;i++)\r\n      if(re.exec(links[i].id)) links[i].onclick = function(){SearchEnsureSOD();SendClick(url,action,env,start,this);var envField=document.getElementById(envId);if(envField)envField.title='clicked';};\r\n    }\r\n");
		if (!isWireSRBLinksSuppressed)
		{
			stringBuilder.Append("\r\n     AddHandler('window.onload',function(){ var envId='" + QueryLoggingEnvHiddenFieldName(id) + "'; " + GetWireSRBLinksCall(page, startAt, id, regExpValue) + " });");
		}
		stringBuilder.Append("\r\n    // -->\r\n    </script>\r\n    ");
		return stringBuilder.ToString();
	}

	internal static string NormalizeWebPartIdForScript(string id)
	{
		return id?.Replace("-", "").Replace("{", "").Replace("}", "");
	}

	internal static string QueryLoggingEnvHiddenFieldName(string id)
	{
		return "QLogEnv_" + NormalizeWebPartIdForScript(id);
	}

	internal static string QueryLoggingEnvHiddenFieldNameUpdated(string id)
	{
		return QueryLoggingEnvHiddenFieldName(id) + "_Updated";
	}

	internal string GetWireSRBLinksCall(Page page, string startAt, string id)
	{
		string text = NormalizeWebPartIdForScript(id);
		string regExpValue = "/^(SRB_" + text + "_)/";
		return GetWireSRBLinksCall(page, startAt, id, regExpValue);
	}

	internal string GetWireSRBLinksCall(Page page, string startAt, string id, string regExpValue)
	{
		if (HttpContext.Current == null)
		{
			throw new ArgumentNullException("HttpContext.Current");
		}
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		stringBuilder = GetEncodedQueryInfoSoapEnvelop(page);
		page.ClientScript.RegisterHiddenField(QueryLoggingEnvHiddenFieldName(id), stringBuilder.ToString());
		return "WireSRBLinks('" + QueryService.WebPath(SPControl.GetContextWeb(HttpContext.Current)) + "','" + QueryService.RecordClickSoapAttribute().Action + "', envId, " + startAt + "," + regExpValue + ");";
	}

	internal StringBuilder GetEncodedQueryInfoSoapEnvelop(Page page)
	{
		StringBuilder stringBuilder = new StringBuilder(GetQueryInfoSoapEnvelope(page));
		stringBuilder.Replace("\\u002f", "/").Replace("\\u0022", "\"").Replace("\\u003c", "<")
			.Replace("\\u003e", ">");
		return stringBuilder;
	}

	private string GetQueryInfoSoapEnvelope(Page page)
	{
		string requestNamespace = QueryService.RecordClickSoapAttribute().RequestNamespace;
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement("soap", "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
		xmlTextWriter.WriteStartElement("soap:Body");
		xmlTextWriter.WriteStartElement("RecordClick", requestNamespace);
		xmlTextWriter.WriteStartElement("clickInfoXml");
		StringWriter stringWriter2 = new StringWriter();
		XmlTextWriter xmlTextWriter2 = new XmlTextWriter(stringWriter2);
		xmlTextWriter2.WriteRaw("<![CDATA[");
		XmlSerializer.Serialize(xmlTextWriter2, this);
		xmlTextWriter2.WriteRaw("]]>");
		xmlTextWriter.WriteRaw(stringWriter2.ToString());
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		return stringWriter.ToString();
	}
}
