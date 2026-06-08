using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.Server.Search.REST;

internal class OLSQueryExecutor
{
	private const int CompositeIdPrefixLength = 2;

	private const string CompositeIdPrefixV1 = "01";

	private const int CompositeIdLength = 34;

	private const int SizeOfGuid = 16;

	private static int numEchoThreads = 0;

	private static readonly int MaxNumEchoThreads = 2;

	private static readonly HashSet<string> clientTypeFilter = new HashSet<string> { "onedriveweb", "queryboxskydrive" };

	private bool echoToOLS;

	private Dictionary<string, string> propertyMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private int MaxRowsPerQuery = 15;

	private double OLSCall_ms;

	private double QueryPostProcession_ms;

	private readonly bool tdsDebug;

	public static bool ExecuteParallelEchoQuery(KeywordQuery query, SPServiceContext spServiceContext, ExecutionContext executionContext)
	{
		bool result = false;
		if (numEchoThreads >= 0 && numEchoThreads < MaxNumEchoThreads)
		{
			Interlocked.Increment(ref numEchoThreads);
			Task<SearchResult> task = Task.Run(() => ExecuteEchoQuery(query, spServiceContext, executionContext));
			task.ContinueWith(delegate
			{
				Interlocked.Decrement(ref numEchoThreads);
				ULS.SendTraceTag(24971072u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::ExecuteParallelEchoQuery Finished echo - numEchoThreads: {0}", numEchoThreads);
			});
			result = true;
		}
		else
		{
			ULS.SendTraceTag(24971073u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::ExecuteParallelEchoQuery Failed to echo - numEchoThreads: {0}", numEchoThreads);
		}
		return result;
	}

	private static SearchResult ExecuteEchoQuery(KeywordQuery query, SPServiceContext spServiceContext, ExecutionContext executionContext)
	{
		SearchResult result = null;
		ExecutionContext.Run(executionContext, delegate
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				SPServiceContextScope val = ((spServiceContext == (SPServiceContext)null) ? ((SPServiceContextScope)null) : new SPServiceContextScope(spServiceContext));
				try
				{
					ULS.SendTraceTag(24971074u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::ExecuteEchoQuery: {0}, clientType : {1}, StartRow : {2}, RowLimit {3}, RowsPerPage : {4} spServiceContextScope : {5}", query.UseOLSQuery, query.ClientType, query.StartRow, query.RowLimit, query.RowsPerPage, (val == null) ? "null" : "not null");
					OLSQueryExecutor oLSQueryExecutor = new OLSQueryExecutor(echo: true);
					result = oLSQueryExecutor.ExecuteQuery(query, query.OLSQuerySession);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24971075u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::ExecuteEchoQuery: Exception caught: {0} stack: {1}", ex.Message, ex.StackTrace);
			}
		}, null);
		return result;
	}

	public static bool OnRouteFlight(string clientType)
	{
		if (CheckSPContext() && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RouteODBQueryToOLS) && CheckEwsClientType(clientType))
		{
			return true;
		}
		return false;
	}

	public static bool OnEchoFlight(string clientType)
	{
		if (CheckSPContext() && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EchoODBQueryToOLS) && CheckEwsClientType(clientType))
		{
			return true;
		}
		return false;
	}

	private static bool CheckEwsClientType(string clientType)
	{
		if (clientType != null)
		{
			return clientTypeFilter.Contains(clientType.Trim().ToLowerInvariant());
		}
		return false;
	}

	public static bool CheckSPContext()
	{
		if (SPContext.Current == null)
		{
			ULS.SendTraceTag(24971076u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchService::GetSPContext SPContext.Current is null");
			return false;
		}
		return true;
	}

	public OLSQueryExecutor(bool echo)
	{
		echoToOLS = echo;
		AddPropertyMappings();
	}

	public SearchResult ExecuteQuery(KeywordQuery query, string OLSQuerySession)
	{
		List<string> queryProperties = FillFromSpProperties(query.SelectProperties);
		string text;
		if (string.IsNullOrEmpty(OLSQuerySession))
		{
			text = Guid.NewGuid().ToString();
			ULS.SendTraceTag(18400030u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuery new sessionId {0}, ClientType : {1}", text.ToString(), query.ClientType);
		}
		else
		{
			text = OLSQuerySession;
			ULS.SendTraceTag(19981346u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuery using provided sessionId {0}, ClientType : {1}", text.ToString(), query.ClientType);
		}
		SearchResult searchResult = new SearchResult();
		searchResult.ElapsedTime = 10;
		searchResult.SpellingSuggestion = "NoSuggestions";
		SearchResult searchResult2 = searchResult;
		QueryResult queryResult = new QueryResult();
		queryResult.QueryId = text;
		queryResult.QueryRuleId = Guid.NewGuid();
		QueryResult queryResult2 = (searchResult2.PrimaryQueryResult = queryResult);
		searchResult2.Properties = new Dictionary<string, object>();
		searchResult2.Properties.Add("RowLimit", query.RowLimit);
		if (string.IsNullOrEmpty(query.QueryText) || string.IsNullOrWhiteSpace(query.QueryText) || query.QueryText == "*")
		{
			if (!CallWebService_StartSearchSession(text))
			{
				ULS.SendTraceTag(18929635u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuery CallWebService_StartSearchSession failed for sessionId {0}", text.ToString());
				return null;
			}
			searchResult2.Properties.Add("SessionID", text);
			return searchResult2;
		}
		DataTable dataTable = new DataTable("Items");
		InitializeItemsDataTable(queryProperties, dataTable);
		ULS.SendTraceTag(18400032u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuery  starting execution : sessionId {0}", text.ToString());
		bool moreResultsAvailable = true;
		int num = 1;
		while (moreResultsAvailable && dataTable.Rows.Count < query.RowLimit && num > 0)
		{
			int count = dataTable.Rows.Count;
			if (!CallWebService_Search(text, query.ClientType, query.QueryText, queryProperties, dataTable, query.RowLimit, dataTable.Rows.Count, out moreResultsAvailable))
			{
				ULS.SendTraceTag(18929664u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuery CallWebService_Search failed for sessionId {0}", text.ToString());
				return null;
			}
			num = dataTable.Rows.Count - count;
			ULS.SendTraceTag(20230411u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuery  done execution : sessionId {0}, num result total : {1}, moreResultsAvailable : {2}, num results last query : {3}", text.ToString(), dataTable.Rows.Count, moreResultsAvailable, num);
		}
		ULS.SendTraceTag(18400033u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuery  done execution : sessionId {0}, number of results : {1}", text.ToString(), dataTable.Rows.Count);
		queryResult2.RelevantResults = new RelevantResults
		{
			RowCount = dataTable.Rows.Count,
			TotalRows = dataTable.Rows.Count,
			TotalRowsIncludingDuplicates = dataTable.Rows.Count,
			ResultTitle = "ResultTitle",
			ResultTitleUrl = "ResultTitleURL",
			GroupTemplateId = "GroupTemplateId",
			ItemTemplateId = "ItemTemplateId",
			Table = dataTable
		};
		queryResult2.RelevantResults.Properties = new Dictionary<string, object>();
		queryResult2.RelevantResults.Properties.Add("StartRecord", 0);
		if (moreResultsAvailable)
		{
			queryResult2.RelevantResults.Properties.Add("MoreResultsAvailable", 1);
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>(2);
		dictionary.Add("OLSCall", OLSCall_ms);
		dictionary.Add("QueryPostProcession", QueryPostProcession_ms);
		Dictionary<string, object> dictionary2 = dictionary;
		try
		{
			SPUserEngagement.WriteLog("OLSQueryExecutor_ExecuteQuery", dictionary2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22856838u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuery SPUserEngagement threw exception : {0}", ex.ToString());
		}
		return searchResult2;
	}

	public QuerySuggestionResults ExecuteQuerySuggestions(KeywordQuery query, string OLSQuerySession)
	{
		string text;
		if (string.IsNullOrEmpty(OLSQuerySession))
		{
			text = Guid.NewGuid().ToString();
			ULS.SendTraceTag(19981347u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuerySuggestions new sessionId {0}, QueryText : {1}", text.ToString(), query.QueryText);
		}
		else
		{
			text = OLSQuerySession;
			ULS.SendTraceTag(19981376u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuerySuggestions using provided sessionId {0}, QueryText : {1}", text.ToString(), query.QueryText);
		}
		QuerySuggestionResults suggestions = null;
		ULS.SendTraceTag(18929669u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuerySuggestions  starting execution : sessionId {0}", text.ToString());
		if (!CallWebService_GetSuggestions(text, query.QueryText, query.RowLimit, out suggestions))
		{
			ULS.SendTraceTag(18929670u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuerySuggestions CallWebService_Search failed for sessionId {0}", text.ToString());
			return null;
		}
		ULS.SendTraceTag(18929671u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuerySuggestions  done execution : sessionId {0}", text.ToString());
		Dictionary<string, object> dictionary = new Dictionary<string, object>(2);
		dictionary.Add("OLSCall", OLSCall_ms);
		dictionary.Add("QueryPostProcession", QueryPostProcession_ms);
		Dictionary<string, object> dictionary2 = dictionary;
		try
		{
			SPUserEngagement.WriteLog("OLSQueryExecutor_ExecuteQuerySuggestions", dictionary2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22856839u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ExecuteQuerySuggestions SPUserEngagement threw exception : {0}", ex.ToString());
		}
		return suggestions;
	}

	private void InitializeItemsDataTable(List<string> queryProperties, DataTable dataTable)
	{
		for (int i = 0; i < queryProperties.Count; i++)
		{
			DataColumn dataColumn = null;
			if (queryProperties[i] == "IsContainer" || queryProperties[i] == "IsDocument")
			{
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = Type.GetType("System.Boolean");
				dataColumn2.ColumnName = queryProperties[i];
				dataColumn2.ReadOnly = true;
				dataColumn2.Unique = false;
				dataColumn = dataColumn2;
			}
			else if (queryProperties[i] == "Size")
			{
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = Type.GetType("System.Int32");
				dataColumn3.ColumnName = queryProperties[i];
				dataColumn3.ReadOnly = true;
				dataColumn3.Unique = false;
				dataColumn = dataColumn3;
			}
			else if (queryProperties[i] == "LastModifiedTime" || queryProperties[i] == "Created")
			{
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = Type.GetType("System.DateTime");
				dataColumn4.ColumnName = queryProperties[i];
				dataColumn4.ReadOnly = true;
				dataColumn4.Unique = false;
				dataColumn = dataColumn4;
			}
			else
			{
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = Type.GetType("System.String");
				dataColumn5.ColumnName = queryProperties[i];
				dataColumn5.ReadOnly = true;
				dataColumn5.Unique = false;
				dataColumn = dataColumn5;
			}
			try
			{
				dataTable.Columns.Add(dataColumn);
			}
			catch (Exception)
			{
				ULS.SendTraceTag(25040984u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::InitializeItemsDataTable: error adding column {0} to DataTable", queryProperties[i]);
			}
		}
	}

	public bool CallWebService_StartSearchSession(string sessionID)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml($"  <soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\"   xmlns:t=\"http://schemas.microsoft.com/exchange/services/2006/types\"   xmlns:m=\"http://schemas.microsoft.com/exchange/services/2006/messages\"   xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">       <soap:Header>          <t:RequestServerVersion Version=\"V2017_01_07\" />          <t:MailboxCulture>en-us</t:MailboxCulture>       </soap:Header>      <soap:Body>          <m:StartSearchSession>              <m:SearchSessionId>{sessionID}</m:SearchSessionId>              <m:WarmupOptions>All</m:WarmupOptions>               <m:SearchScope >                  <t:PrimaryMailboxSearchScope>                      <t:IsDeepTraversal>true</t:IsDeepTraversal>                  </t:PrimaryMailboxSearchScope>              </m:SearchScope>              <m:ItemTypes>Files</m:ItemTypes>          </m:StartSearchSession>      </soap:Body>  </soap:Envelope>");
		string returnMessage;
		return CallWebService(xmlDocument, out returnMessage);
	}

	public bool CallWebService_Search(string sessionID, string clientType, string queryString, List<string> queryProperties, DataTable dataTable, int rowLimit, int offset, out bool moreResultsAvailable)
	{
		string text = string.Format("Files.{0}{1}{2}", string.IsNullOrEmpty(clientType) ? "None" : clientType, echoToOLS ? ".Echo" : string.Empty, tdsDebug ? ".Debug" : string.Empty);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml($"  <soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\"   xmlns:t=\"http://schemas.microsoft.com/exchange/services/2006/types\"   xmlns:m=\"http://schemas.microsoft.com/exchange/services/2006/messages\"   xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">       <soap:Header>          <t:RequestServerVersion Version=\"V2017_01_07\" />          <t:MailboxCulture>en-us</t:MailboxCulture>       </soap:Header>      <soap:Body>          <m:ExecuteSearch>              <m:SearchSessionId>{sessionID}</m:SearchSessionId>              <m:SearchScope >                  <t:PrimaryMailboxSearchScope>                      <t:IsDeepTraversal>true</t:IsDeepTraversal>                  </t:PrimaryMailboxSearchScope>              </m:SearchScope>              <m:Query>({queryString}) AND (IsSecondaryCopy:FALSE OR IsSharedWithMailboxOwner:TRUE) AND (NOT extensions:FileContextType.ClassicAttachment)</m:Query>              <m:ResultRowOffset>{offset}</m:ResultRowOffset>              <m:ResultRowCount>{offset + MaxRowsPerQuery}</m:ResultRowCount>              <m:MaxResultsCountHint>{rowLimit}</m:MaxResultsCountHint>              <m:RetrieveRefiners>false</m:RetrieveRefiners>              <m:MaxRefinersCountPerRefinerType>20</m:MaxRefinersCountPerRefinerType>              <m:IdFormat>EwsId</m:IdFormat>              <m:ItemTypes>Files</m:ItemTypes>              <m:PropertySetName>Default</m:PropertySetName>              <m:SortOrder>Relevance</m:SortOrder>              <m:Scenario>{text}</m:Scenario>          </m:ExecuteSearch>      </soap:Body>  </soap:Envelope>");
		moreResultsAvailable = false;
		int numResults = 0;
		if (!CallWebService(xmlDocument, out var returnMessage))
		{
			return false;
		}
		if (!echoToOLS)
		{
			DateTime utcNow = DateTime.UtcNow;
			ParseXml(returnMessage, queryProperties, rowLimit, ref dataTable, out moreResultsAvailable, out numResults);
			QueryPostProcession_ms += (DateTime.UtcNow - utcNow).TotalMilliseconds;
		}
		return true;
	}

	public bool CallWebService_GetSuggestions(string sessionID, string queryString, int rowLimit, out QuerySuggestionResults suggestions)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml($"  <soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\"   xmlns:t=\"http://schemas.microsoft.com/exchange/services/2006/types\"   xmlns:m=\"http://schemas.microsoft.com/exchange/services/2006/messages\"   xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">       <soap:Header>          <t:RequestServerVersion Version=\"V2016_07_24\" />          <t:MailboxCulture>en-us</t:MailboxCulture>       </soap:Header>      <soap:Body>          <m:GetSearchSuggestions>              <m:SearchSessionId>{sessionID}</m:SearchSessionId>              <m:SearchScope >                  <t:PrimaryMailboxSearchScope>                      <t:IsDeepTraversal>true</t:IsDeepTraversal>                  </t:PrimaryMailboxSearchScope>              </m:SearchScope>              <m:Query>{queryString}</m:Query>              <m:ResultRowOffset>0</m:ResultRowOffset>              <m:ResultRowCount>{rowLimit}</m:ResultRowCount>              <m:MaxResultsCountHint>250</m:MaxResultsCountHint>              <m:RetrieveRefiners>false</m:RetrieveRefiners>              <m:MaxSuggestionsCountPerSuggestionType>20</m:MaxSuggestionsCountPerSuggestionType>              <m:IdFormat>EwsId</m:IdFormat>              <m:SuggestionTypes>Files</m:SuggestionTypes>              <m:PropertySetName>Default</m:PropertySetName>              <m:SortOrder>Relevance</m:SortOrder>              <m:Scenario>Files</m:Scenario>          </m:GetSearchSuggestions>      </soap:Body>  </soap:Envelope>");
		suggestions = new QuerySuggestionResults(new QuerySuggestionQuery[0], new PersonalResultSuggestion[0], new string[0]);
		if (!CallWebService(xmlDocument, out var returnMessage))
		{
			return false;
		}
		DateTime utcNow = DateTime.UtcNow;
		ParseXmlSuggestions(returnMessage, ref suggestions);
		QueryPostProcession_ms += (DateTime.UtcNow - utcNow).TotalMilliseconds;
		return true;
	}

	private bool CallWebService(XmlDocument soapEnvelop, out string returnMessage)
	{
		returnMessage = string.Empty;
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			string relativeUri = "/EWS/Exchange.asmx";
			string authenticationRealmForSiteSubscription = GetAuthenticationRealmForSiteSubscription();
			HttpWebRequest httpWebRequest = null;
			if (tdsDebug)
			{
				string requestUriString = "https://outlook.office365.com/EWS/Exchange.asmx";
				httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
				httpWebRequest.ContentType = "text/xml;charset=\"utf-8\"";
				httpWebRequest.Accept = "text/xml";
				httpWebRequest.Method = "POST";
				httpWebRequest.UserAgent = "OneDrive for Business";
				string text = "";
				httpWebRequest.PreAuthenticate = true;
				httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer " + text);
				using StringWriter stringWriter = new StringWriter();
				using XmlWriter xmlWriter = XmlWriter.Create(stringWriter);
				soapEnvelop.WriteTo(xmlWriter);
				xmlWriter.Flush();
				ULS.SendTraceTag(24971077u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::CallWebService : Debug query : {0}", stringWriter.GetStringBuilder().ToString());
			}
			else
			{
				SPFarm local = SPFarm.Local;
				if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
				{
					ULS.SendTraceTag(19190491u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::CallWebService : SPFarm object is NULL");
					return false;
				}
				string value = local.InitializationSettings.GetValue<string>("ExternalService_ExchangeOnlineDomain");
				if (string.IsNullOrEmpty(value))
				{
					ULS.SendTraceTag(19190492u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::CallWebService: Failed to retrieve property for ExternalService_ExchangeOnlineDomain");
					return false;
				}
				ULS.SendTraceTag(19190493u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "OLSQueryExecutor::CallWebService : ExternalService_ExchangeOnlineDomain from farm is {0}", value);
				string text2 = "https://" + value;
				ULS.SendTraceTag(19190494u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "OLSQueryExecutor::CallWebService : exchangeWebServerBaseUrl : {0}", text2);
				Uri uri = new Uri(new Uri(text2), relativeUri);
				string text3 = uri.ToString();
				ULS.SendTraceTag(19190495u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::CallWebService : url : {0}", text3);
				httpWebRequest = (HttpWebRequest)WebRequest.Create(text3);
				httpWebRequest.ContentType = "text/xml;charset=\"utf-8\"";
				httpWebRequest.Accept = "text/xml";
				httpWebRequest.Method = "POST";
				httpWebRequest.UserAgent = "OneDrive for Business";
				ULS.SendTraceTag(18929674u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::CallWebService : Calling SPOAuth2BearerCredentials with realm : {0}", authenticationRealmForSiteSubscription);
				httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create((string)null, authenticationRealmForSiteSubscription);
				httpWebRequest.PreAuthenticate = true;
				httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			}
			using (Stream outStream = httpWebRequest.GetRequestStream())
			{
				soapEnvelop.Save(outStream);
			}
			ULS.SendTraceTag(18400066u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::CallWebService sent request");
			IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, null);
			ULS.SendTraceTag(18400067u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::CallWebService started gettting response");
			asyncResult.AsyncWaitHandle.WaitOne();
			ULS.SendTraceTag(18400068u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::CallWebService WaitOne returned");
			using (WebResponse webResponse = httpWebRequest.EndGetResponse(asyncResult))
			{
				using StreamReader streamReader = new StreamReader(webResponse.GetResponseStream());
				returnMessage = streamReader.ReadToEnd();
			}
			ULS.SendTraceTag(18400069u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::CallWebService done on request");
			if (tdsDebug)
			{
				ULS.SendTraceTag(24971078u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor:: returned: " + returnMessage);
			}
			OLSCall_ms += (DateTime.UtcNow - utcNow).TotalMilliseconds;
		}
		catch (WebException ex)
		{
			string text4 = string.Empty;
			if (ex.Response != null && ex.Response.Headers != null)
			{
				text4 = ex.Response.Headers.ToString();
			}
			string text5 = string.Empty;
			if (ex.Response != null && ex.Response.ResponseUri != null)
			{
				text5 = ex.Response.ResponseUri.ToString();
			}
			ULS.SendTraceTag(18929675u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::CallWebService WebException caught : {0}, Headers : {1}, ResponseURI : {2}", ex.ToString(), text4, text5);
			return false;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(18400070u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::CallWebService exception caught : {0}", ex2.ToString());
			return false;
		}
		return true;
	}

	private void ParseXmlSuggestions(string xmlString, ref QuerySuggestionResults suggestions)
	{
		ULS.SendTraceTag(21283340u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::ParseXmlSuggestions starting");
		try
		{
			List<PersonalResultSuggestion> list = new List<PersonalResultSuggestion>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			string key = string.Empty;
			StringBuilder output = new StringBuilder();
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(xmlString)))
			{
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.Indent = true;
				using (XmlWriter.Create(output, xmlWriterSettings))
				{
					while (xmlReader.Read())
					{
						switch (xmlReader.NodeType)
						{
						case XmlNodeType.Element:
							if (xmlReader.Name == "Suggestion")
							{
								if (dictionary.Count > 0)
								{
									try
									{
										FillRowSuggestion(dictionary, list);
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(22381518u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::FillRowSuggestion exception caught : {0}, skipping the result", ex.Message);
									}
								}
								dictionary.Clear();
							}
							if (xmlReader.Name != "String")
							{
								key = xmlReader.Name;
							}
							break;
						case XmlNodeType.Text:
							if (dictionary.ContainsKey(key))
							{
								dictionary[key] += xmlReader.Value;
							}
							else
							{
								dictionary.Add(key, xmlReader.Value);
							}
							break;
						}
					}
				}
				if (dictionary.Count > 0)
				{
					try
					{
						FillRowSuggestion(dictionary, list);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(22381519u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::FillRowSuggestion exception caught : {0}, skipping the result", ex2.Message);
					}
				}
			}
			if (list.Count > 0)
			{
				suggestions = new QuerySuggestionResults(new QuerySuggestionQuery[0], list.ToArray(), new string[0]);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(19219215u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ParseXmlSuggestions exception caught : {0}", ex3.Message);
		}
	}

	private void ParseXml(string xmlString, List<string> queryProperties, int rowLimit, ref DataTable dataTable, out bool moreResultsAvailable, out int numResults)
	{
		moreResultsAvailable = false;
		numResults = 0;
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			string text = string.Empty;
			StringBuilder output = new StringBuilder();
			using XmlReader xmlReader = XmlReader.Create(new StringReader(xmlString));
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			using (XmlWriter.Create(output, xmlWriterSettings))
			{
				while (xmlReader.Read())
				{
					switch (xmlReader.NodeType)
					{
					case XmlNodeType.Element:
						if (xmlReader.Name == "ItemId")
						{
							if (dictionary.Count > 0)
							{
								try
								{
									FillRow(dictionary, queryProperties, dataTable);
									numResults++;
									if (dataTable.Rows.Count == rowLimit)
									{
										ULS.SendTraceTag(20230412u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ParseXml extracted rowLimit ( {0} ) number of results - breaking", rowLimit);
										return;
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(22381520u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::FillRow exception caught : {0}, skipping the result", ex.Message);
								}
							}
							dictionary.Clear();
						}
						if (xmlReader.Name != "String")
						{
							text = xmlReader.Name;
						}
						break;
					case XmlNodeType.Text:
						if (text == "MoreResultsAvailable" && xmlReader.Value == "true")
						{
							moreResultsAvailable = true;
						}
						if (dictionary.ContainsKey(text))
						{
							dictionary[text] += xmlReader.Value;
						}
						else
						{
							dictionary.Add(text, xmlReader.Value);
						}
						break;
					}
				}
			}
			if (dictionary.Count > 0)
			{
				try
				{
					FillRow(dictionary, queryProperties, dataTable);
					numResults++;
					return;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(22381521u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::FillRow exception caught : {0}, skipping the result", ex2.Message);
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(18400071u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ParseXml exception caught : {0}", ex3.Message);
		}
	}

	private void FillRow(Dictionary<string, string> resultValues, List<string> queryProperties, DataTable dataTable)
	{
		DataRow dataRow = dataTable.NewRow();
		int num = 0;
		bool flag = false;
		for (int i = 0; i < queryProperties.Count; i++)
		{
			if (string.Compare(queryProperties[i], "IsContainer", ignoreCase: true) == 0 || string.Compare(queryProperties[i], "IsDocument", ignoreCase: true) == 0)
			{
				continue;
			}
			if (propertyMappings.ContainsKey(queryProperties[i]))
			{
				string text = propertyMappings[queryProperties[i]];
				if (resultValues.ContainsKey(text))
				{
					if (string.Compare(queryProperties[i], "Size", ignoreCase: true) == 0)
					{
						double result = 0.0;
						if (!double.TryParse(resultValues[text], out result))
						{
							ULS.SendTraceTag(19219216u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::FillRow failed to parse int : {0}", resultValues[text]);
							continue;
						}
						dataRow[queryProperties[i]] = (int)result;
					}
					else if (string.Compare(queryProperties[i], "LastModifiedTime", ignoreCase: true) == 0 || string.Compare(queryProperties[i], "Created", ignoreCase: true) == 0)
					{
						DateTime result2 = DateTime.Now;
						if (!DateTime.TryParse(resultValues[text], out result2))
						{
							ULS.SendTraceTag(19219217u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::ParseXml failed to parse DateTime : {0}", resultValues[text]);
							continue;
						}
						dataRow[queryProperties[i]] = result2;
					}
					else if (string.Compare(queryProperties[i], "ParentLink", ignoreCase: true) == 0)
					{
						string text2 = resultValues[text];
						int num2 = text2.IndexOf("\\");
						if (num2 != -1)
						{
							dataRow[queryProperties[i]] = text2.Substring(num2 + 1, text2.Length - num2 - 1);
						}
						else
						{
							dataRow[queryProperties[i]] = text2;
						}
					}
					else if (string.Compare(text, "VisualizationAccessUrl", ignoreCase: true) == 0)
					{
						string text3 = HttpUtility.UrlDecode(resultValues[text]);
						if (text3.EndsWith("?web=1"))
						{
							text3 = text3.Substring(0, text3.Length - 6);
						}
						dataRow[queryProperties[i]] = text3;
					}
					else
					{
						dataRow[queryProperties[i]] = resultValues[text];
					}
					num++;
					continue;
				}
				if (string.Compare(queryProperties[i], "Path", ignoreCase: true) == 0)
				{
					return;
				}
				if (string.Compare(queryProperties[i], "ModifiedBy", ignoreCase: true) == 0)
				{
					if (resultValues.ContainsKey("Author"))
					{
						dataRow[queryProperties[i]] = resultValues["Author"];
					}
				}
				else if (string.Compare(queryProperties[i], "FileExtension", ignoreCase: true) == 0)
				{
					flag = true;
				}
			}
			else if (string.Compare(queryProperties[i], "UniqueId", ignoreCase: true) == 0 && resultValues.ContainsKey("FileID"))
			{
				string text4 = resultValues["FileID"];
				string[] array = text4.Split('_');
				if (array.Length >= 3)
				{
					string id = array[2];
					dataRow[queryProperties[i]] = DecodeFileId(id).ToString("D");
				}
			}
		}
		if (queryProperties.Contains("IsContainer"))
		{
			dataRow["IsContainer"] = flag;
		}
		if (queryProperties.Contains("IsDocument"))
		{
			dataRow["IsDocument"] = !flag;
		}
		if (num <= 0)
		{
			return;
		}
		try
		{
			_ = Guid.Empty;
			if (queryProperties.Contains("SiteID"))
			{
				Guid.Parse((string)dataRow["SiteID"]);
			}
			_ = Guid.Empty;
			if (queryProperties.Contains("WebId"))
			{
				Guid.Parse((string)dataRow["WebId"]);
			}
			_ = Guid.Empty;
			if (queryProperties.Contains("ListID"))
			{
				Guid.Parse((string)dataRow["ListID"]);
			}
			Guid guid = Guid.Empty;
			if (queryProperties.Contains("UniqueID"))
			{
				guid = Guid.Parse((string)dataRow["UniqueID"]);
			}
			_ = string.Empty;
			if (queryProperties.Contains("FileExtension"))
			{
				_ = (string)dataRow["FileExtension"];
			}
			string text5 = string.Empty;
			if (queryProperties.Contains("Path"))
			{
				text5 = (string)dataRow["Path"];
			}
			_ = string.Empty;
			int num3 = text5.IndexOf("://");
			if (num3 > 0)
			{
				int num4 = text5.IndexOf("/", num3 + 3);
				if (num4 > 0)
				{
					text5.Substring(0, num4);
				}
			}
			if (guid != Guid.Empty && queryProperties.Contains("LinkingUrl") && queryProperties.Contains("Path"))
			{
				string text6 = guid.ToString("N");
				string text7 = (string)dataRow["Path"];
				dataRow["LinkingUrl"] = text7 + "?d=w" + text6;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22623052u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::FillRow failed to generate parameters for microservice - exception : {0}", ex.ToString());
		}
		dataTable.Rows.Add(dataRow);
	}

	private void FillRowSuggestion(Dictionary<string, string> resultValues, List<PersonalResultSuggestion> personalResults)
	{
		string url;
		if (resultValues.ContainsKey("FileReferenceId"))
		{
			url = resultValues["FileReferenceId"];
		}
		else
		{
			if (!resultValues.ContainsKey("ContainerUrl"))
			{
				return;
			}
			url = resultValues["ContainerUrl"];
		}
		string title;
		if (resultValues.ContainsKey("FileTitle"))
		{
			title = resultValues["FileTitle"];
		}
		else
		{
			if (!resultValues.ContainsKey("FileName"))
			{
				return;
			}
			title = resultValues["FileName"];
		}
		string highlightedtitle = ((!resultValues.ContainsValue("FileExtension")) ? "FOLDER" : resultValues["FileExtension"]);
		PersonalResultSuggestion item = new PersonalResultSuggestion(url, title, highlightedtitle, isBestBet: false, 0, DateTime.UtcNow);
		personalResults.Add(item);
	}

	private static string GetAuthenticationRealmForSiteSubscription()
	{
		string text = null;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
		if (settings == null)
		{
			ULS.SendTraceTag(18400072u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "OLSQueryExecutor::GetAuthenticationRealmForSiteSubscription: Failed. SiteSubscriptionSettings is null");
			throw new InvalidOperationException("OLSQueryExecutor::GetAuthenticationRealmForSiteSubscription: Failed. SiteSubscriptionSettings is null");
		}
		settings.TryGetAdminProperty("MS.SP.AuthRealm", ref text);
		if (string.IsNullOrEmpty(text))
		{
			text = ((object)SPServiceContext.Current.SiteSubscriptionId).ToString();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ((SPPersistedObject)SPFarm.Local).Id.ToString();
		}
		return text;
	}

	private void AddPropertyMappings()
	{
		propertyMappings.Add("Path", "VisualizationAccessUrl");
		propertyMappings.Add("SecondaryFileExtension", "FileExtension");
		propertyMappings.Add("FileExtension", "FileExtension");
		propertyMappings.Add("ParentLink", "VisualizationContainerUrl");
		propertyMappings.Add("Size", "FileSize");
		propertyMappings.Add("Description", "Preview");
		propertyMappings.Add("CreatedBy", "Author");
		propertyMappings.Add("Created", "FileCreatedTime");
		propertyMappings.Add("ModifiedBy", "LastModifiedBy");
		propertyMappings.Add("LastModifiedTime", "FileModifiedTime");
		propertyMappings.Add("Title", "Title");
		propertyMappings.Add("SharedWithDetails", "DisplayTo");
		propertyMappings.Add("Filename", "FileName");
		propertyMappings.Add("SharedWithUsersOWSUser", "DisplayTo");
		propertyMappings.Add("HitHighlightedSummary", "Preview");
		propertyMappings.Add("OriginalPath", "VisualizationAccessUrl");
		propertyMappings.Add("ServerRedirectedURL", "VisualizationAccessUrl");
		propertyMappings.Add("editorowsuser", "Author");
		propertyMappings.Add("authorowsuser", "Author");
		propertyMappings.Add("SiteID", "SharepointItemSiteId");
		propertyMappings.Add("WebId", "SharepointItemWebId");
		propertyMappings.Add("ListID", "SharepointItemListId");
		propertyMappings.Add("SPWebURL", "SharepointItemSitePath");
	}

	private List<string> FillFromSpProperties(StringCollection queryProps)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (queryProps == null || queryProps.Count == 0)
		{
			ULS.SendTraceTag(25040985u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::FillFromSpProperties: empty query.SelectProperties so adding some defaults.");
			hashSet.Add("Path");
			hashSet.Add("Filename");
			hashSet.Add("Title");
		}
		else
		{
			StringEnumerator enumerator = queryProps.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (!string.IsNullOrEmpty(current) && !hashSet.Add(current))
					{
						ULS.SendTraceTag(25040986u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OLSQueryExecutor::FillFromSpProperties: ingnored repeated selectProperty: {0}", current);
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
		return hashSet.ToList();
	}

	internal static Guid DecodeFileId(string id)
	{
		if (string.IsNullOrEmpty(id) || id.Length > 34)
		{
			return Guid.Empty;
		}
		string text = id.Substring(2, 32);
		byte[] source = Base32Encoding.ConvertFromBase32(text.ToUpperInvariant()).ToArray();
		return new Guid(source.Skip(4).Take(16).ToArray());
	}
}
