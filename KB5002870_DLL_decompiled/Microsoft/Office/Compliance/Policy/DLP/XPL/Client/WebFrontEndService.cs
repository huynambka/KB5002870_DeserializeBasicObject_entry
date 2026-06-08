using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public class WebFrontEndService : IFrontEndService
{
	private const string HttpGetMethod = "GET";

	private const string HttpPostMethod = "POST";

	private const string UserAgent = "DLP Express Lane Client 1.0";

	private const string ContentTypeJsonUtf8 = "application/json; charset=utf-8";

	private const string LogCategory = "FrontEndService";

	private const int DefaultApiVersion = 1;

	private Uri serviceEndpoint;

	public IClientConfigurationService Configuration { get; private set; }

	public IClientLoggingService ULS { get; private set; }

	public IFrontEndService FrontEndService { get; private set; }

	public Uri ServiceEndpoint
	{
		get
		{
			return serviceEndpoint;
		}
		set
		{
			if (serviceEndpoint != value)
			{
				ULS.SendTraceTag(17949716u, "FrontEndService", TraceEventType.Information, "Update front end service endpoint: {0}", value);
			}
			serviceEndpoint = value;
		}
	}

	public WebFrontEndService(IClientConfigurationService configuration, IClientLoggingService logging)
	{
		Configuration = configuration;
		ULS = logging;
	}

	public GetDocRecordsResult GetDocRecords(object context, Guid transactionId, bool isNewTransaction, Guid databaseId, int version)
	{
		try
		{
			GetDocRecordsResult getDocRecordsResult = PrepareGetDocRecords(transactionId, isNewTransaction, databaseId, version);
			using WebResponse webResponse = getDocRecordsResult.Request.GetResponse();
			return ProcessGetDocRecordsResponse(webResponse, getDocRecordsResult);
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(17949717u, "FrontEndService", TraceEventType.Critical, "GetDocRecords threw exception: {0}", ex);
			throw new DLPExpressLaneException("Failed to get doc records", ex);
		}
	}

	public async Task<GetDocRecordsResult> GetDocRecordsAsync(object context, Guid transactionId, bool isNewTransaction, Guid databaseId, int version)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			GetDocRecordsResult result = PrepareGetDocRecords(transactionId, isNewTransaction, databaseId, version);
			using WebResponse webResponse = await result.Request.GetResponseAsync();
			return ProcessGetDocRecordsResponse(webResponse, result);
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(17949718u, "FrontEndService", TraceEventType.Critical, "GetDocRecordsAsync threw exception: {0}", ex);
			throw new DLPExpressLaneException("Failed to get document records", ex);
		}
	}

	public void PostDocRecords(object context, Guid transactionId, IEnumerable<SPComplianceDocRecord> docRecords, int version)
	{
		try
		{
			HttpWebRequest httpWebRequest = PreparePostDocRecords(transactionId, docRecords, version);
			using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			bool flag = httpWebResponse.StatusCode == HttpStatusCode.OK;
			ULS.SendTraceTag(17949719u, "FrontEndService", TraceEventType.Information, "Transaction:{0} Status:{1} Location:PostDocRecords StatusCode:{2}", transactionId, flag ? "Success" : "Failed", httpWebResponse.StatusCode);
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(17949720u, "FrontEndService", TraceEventType.Critical, "Transaction:{0} Status:Faulted Location:PostDocRecords Exception:{1}", transactionId, ex);
		}
	}

	public async Task PostDocRecordsAsync(object context, Guid transactionId, IEnumerable<SPComplianceDocRecord> docRecords, int version)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			HttpWebRequest request = PreparePostDocRecords(transactionId, docRecords, version);
			using WebResponse webResponse = await request.GetResponseAsync();
			HttpWebResponse httpWebResponse = (HttpWebResponse)webResponse;
			bool flag = httpWebResponse.StatusCode == HttpStatusCode.OK;
			ULS.SendTraceTag(17949721u, "FrontEndService", TraceEventType.Information, "Transaction:{0} Status:{1} Location:PostDocRecords StatusCode:{2}", transactionId, flag ? "Success" : "Failed", httpWebResponse.StatusCode);
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(17949722u, "FrontEndService", TraceEventType.Critical, "Transaction:{0} Status:Faulted Location:PostDocRecordsAsync Exception:{1}", transactionId, ex);
		}
	}

	public void PostTransactionNotification(object context, Guid transactionId, Guid databaseId, string operation, int version)
	{
		throw new NotImplementedException("PostTransactionNotification is not implemented yet");
	}

	public Task PostTransactionNotificationAsync(object context, Guid transactionId, Guid databaseId, string operation, int version)
	{
		throw new NotImplementedException("PostTransactionNotification is not implemented yet");
	}

	private GetDocRecordsResult PrepareGetDocRecords(Guid transactionId, bool isNewTransaction, Guid databaseId, int version)
	{
		if (serviceEndpoint == null)
		{
			throw new DLPExpressLaneInvalidOperationException("Front End Service Endpoint should be set before calling GetDocRecords.");
		}
		ULS.SendTraceTag(17949723u, "FrontEndService", TraceEventType.Information, "PrepareGetDocRecords Begin: [Server:{0}, Database:{1}, Transaction:{2}, IsNewTransaction:{3}, ApiVersion:{4}", serviceEndpoint.GetLeftPart(UriPartial.Authority), databaseId, transactionId, isNewTransaction, version);
		GetDocRecordsResult getDocRecordsResult = new GetDocRecordsResult();
		getDocRecordsResult.ApiVersion = 1;
		getDocRecordsResult.DatabaseId = databaseId;
		getDocRecordsResult.TransactionId = transactionId;
		getDocRecordsResult.ServiceEndpoint = ServiceEndpoint;
		GetDocRecordsResult getDocRecordsResult2 = getDocRecordsResult;
		Uri requestUri = GenerateGetDocRecordsRequestUri(serviceEndpoint, databaseId, transactionId, isNewTransaction, version);
		getDocRecordsResult2.Request = GenerateRequestWithCommonFields(requestUri, "GET");
		return getDocRecordsResult2;
	}

	private HttpWebRequest PreparePostDocRecords(Guid transactionId, IEnumerable<SPComplianceDocRecord> docRecords, int version)
	{
		if (serviceEndpoint == null)
		{
			throw new DLPExpressLaneInvalidOperationException("Front End Service Endpoint should be set before calling PostDocRecords.");
		}
		ULS.SendTraceTag(17949724u, "FrontEndService", TraceEventType.Information, "PostDocRecords Begin: [Server:{0}, Transaction:{1}, ApiVersion:{2}", serviceEndpoint.GetLeftPart(UriPartial.Authority), transactionId, version);
		string jsonString = DocRecordUtils.SerializeDocRecords(docRecords.ToList(), ULS);
		return GeneratePostDocRecordsRequest(serviceEndpoint, transactionId, version, jsonString);
	}

	private GetDocRecordsResult ProcessGetDocRecordsResponse(WebResponse webResponse, GetDocRecordsResult result)
	{
		result.Response = (HttpWebResponse)webResponse;
		if (result.Response.StatusCode != HttpStatusCode.OK)
		{
			ULS.SendTraceTag(17949725u, "FrontEndService", TraceEventType.Critical, "GetDocRecords failed to get response. [StatusCode:{0}]", result.Response.StatusCode);
			throw new DLPExpressLaneException(string.Format(CultureInfo.InvariantCulture, "GetDocRecords return status {0}", new object[1] { result.Response.StatusCode }));
		}
		string text = string.Empty;
		Stream responseStream = result.Response.GetResponseStream();
		if (responseStream != null)
		{
			using StreamReader streamReader = new StreamReader(responseStream);
			text = streamReader.ReadToEnd();
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(17949726u, "FrontEndService", TraceEventType.Critical, "GetDocRecords got empty response string");
			throw new DLPExpressLaneException(string.Format(CultureInfo.InvariantCulture, "GetDocRecords received invalid empty string"));
		}
		result.DocRecords = DocRecordUtils.DeserializeDocRecords(text, ULS);
		ULS.SendTraceTag(17949727u, "FrontEndService", TraceEventType.Information, "GetDocRecords End: [RecordsCount:{0}]", result.DocRecords.Count());
		result.HasMoreRecords = !string.IsNullOrWhiteSpace(result.Response.Headers[DLPExpressLaneConstants.ResponseHeaderHasMore]);
		return result;
	}

	private static void CheckThrowEndpointUri(Uri endpoint)
	{
		if (!string.IsNullOrEmpty(endpoint.PathAndQuery) && endpoint.PathAndQuery != "/")
		{
			throw new DLPExpressLaneInvalidArgumentException(string.Format(CultureInfo.InvariantCulture, "endpoint has non-empty path and query '{0}' which might indicate something went wrong", new object[1] { endpoint.PathAndQuery }));
		}
	}

	private static Uri GenerateGetDocRecordsRequestUri(Uri endpoint, Guid dbId, Guid transId, bool newTrans, int version)
	{
		CheckThrowEndpointUri(endpoint);
		string relativeUri = string.Format(CultureInfo.InvariantCulture, DLPExpressLaneConstants.GetDocRecordsByDatabaseUrlFormat, version, dbId, transId, newTrans ? "1" : "0");
		return new Uri(endpoint, relativeUri);
	}

	private HttpWebRequest GeneratePostDocRecordsRequest(Uri endpoint, Guid transId, int version, string jsonString)
	{
		CheckThrowEndpointUri(endpoint);
		string relativeUri = string.Format(CultureInfo.InvariantCulture, DLPExpressLaneConstants.PostDocRecordsUrlFormat, new object[2] { version, transId });
		Uri requestUri = new Uri(endpoint, relativeUri);
		HttpWebRequest httpWebRequest = GenerateRequestWithCommonFields(requestUri, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(jsonString);
		httpWebRequest.ContentLength = bytes.Length;
		Stream requestStream = httpWebRequest.GetRequestStream();
		requestStream.Write(bytes, 0, bytes.Length);
		requestStream.Close();
		return httpWebRequest;
	}

	private HttpWebRequest GenerateRequestWithCommonFields(Uri requestUri, string method)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUri);
		httpWebRequest.Method = method;
		httpWebRequest.UserAgent = "DLP Express Lane Client 1.0";
		httpWebRequest.ContentType = "application/json; charset=utf-8";
		httpWebRequest.KeepAlive = true;
		httpWebRequest.Timeout = Configuration.WebRequestTimeout;
		if (Configuration.UseClientCertificateForAuthentication)
		{
			httpWebRequest.ClientCertificates.Clear();
			httpWebRequest.ClientCertificates.Add(Configuration.ClientCertificate);
		}
		return httpWebRequest;
	}
}
