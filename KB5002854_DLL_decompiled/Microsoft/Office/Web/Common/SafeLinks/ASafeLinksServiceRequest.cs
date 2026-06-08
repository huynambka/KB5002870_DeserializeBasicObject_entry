using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Office.Web.Common.ExchangeApi;
using Microsoft.Office.Web.Common.HttpUtils;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.SafeLinks;

public abstract class ASafeLinksServiceRequest
{
	public static string TenantIdParameter = "tenantid";

	public static string RcpAddressParameter = "rcpaddress";

	private int _defaultNumResponseCharsToLog;

	private int _timeoutMilliseconds;

	private int _maxResponseLength;

	private string _correlationIdHeaderName;

	private string _recipientAddressHeaderName;

	private string _workloadIdHeaderName;

	private string _userAgent;

	protected readonly LogCategory logCategory = (LogCategory)844;

	private const string SafeLinksServiceScope = "ServiceHealth.Read";

	private const string LocationHeaderKey = "Location";

	private const int MaxRedirects = 1;

	private const int MaxFailures = 1;

	private readonly IExchangeAuthHelper _exchangeAuthHelper;

	private readonly X509Certificate2 _certificate;

	protected readonly string _requestEndpointUrl;

	private readonly string _tenantId;

	private readonly string _userEmailAddress;

	private readonly bool _isSafeLinksDebugRequest;

	protected abstract HttpMethod HttpMethod { get; }

	protected abstract string LogRequestName { get; }

	protected abstract PerfMeasurementId PerfMeasurementId { get; }

	protected abstract string ContentType { get; }

	protected ASafeLinksServiceRequest(IExchangeAuthHelper exchangeAuthHelper, X509Certificate2 certificate, string endpointUrl, string tenantId, string userEmailAddress, bool isSafeLinksDebugRequest)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_exchangeAuthHelper = exchangeAuthHelper;
		_certificate = certificate;
		_requestEndpointUrl = endpointUrl;
		_tenantId = tenantId;
		_userEmailAddress = userEmailAddress;
		_isSafeLinksDebugRequest = isSafeLinksDebugRequest;
	}

	protected abstract ISafeLinksServiceResponse CreateFailureResponse(string errorText = null, HttpStatusCode statusCode = HttpStatusCode.InternalServerError);

	protected abstract ISafeLinksServiceResponse CreateRedirectResponse(HttpStatusCode statusCode);

	protected abstract ISafeLinksServiceResponse ParseResponse(HttpRequestAsyncResult result, NameValueCollection responseHeaders, MemoryStream responseStream);

	protected virtual IHttpRequestAsync HttpRequestAsyncFactoryMethod(string url, string httpMethod, HttpRequestAsyncLogPrefix logPrefix, HttpRequestPerfTrackers trackers, AsyncBeginEndFilter beginEndFilter, AsyncEndFilter filter, List<string> allowedDomains, NameValueCollection requestHeaders, string userAgent, Stream requestStream, int requestStreamLength, Stream responseStream, int responseStreamLength, int timeoutMilliseconds)
	{
		return new HttpRequestAsync(url, httpMethod, logPrefix, trackers, beginEndFilter, filter, allowedDomains, requestHeaders, userAgent, requestStream, requestStreamLength, responseStream, responseStreamLength, timeoutMilliseconds);
	}

	protected virtual void WritePayloadToRequestStream(Stream requestStream)
	{
	}

	public virtual void SetConfigConstants(int defaultNumResponseCharsToLog, int timeoutInMs, int maxResponseLength, string correlationIdHeaderName, string recipientAddressHeaderName, string workloadIdHeaderName, string userAgent)
	{
		_defaultNumResponseCharsToLog = defaultNumResponseCharsToLog;
		_timeoutMilliseconds = timeoutInMs;
		_maxResponseLength = maxResponseLength;
		_correlationIdHeaderName = correlationIdHeaderName;
		_recipientAddressHeaderName = recipientAddressHeaderName;
		_workloadIdHeaderName = workloadIdHeaderName;
		_userAgent = userAgent;
	}

	public virtual async Task<ISafeLinksServiceResponse> ExecuteRequest()
	{
		Log.TraceTag(23189385u, logCategory, Log.Level.Info, $"{LogRequestName}: Execute Http send request");
		checked
		{
			using PerfMeasurementScoper perfObj = PerfMeasurementFactory.StartNew(PerfMeasurementId, isSuccessfulDefault: false);
			ISafeLinksServiceResponse safeLinksServiceResponse = null;
			string url = _requestEndpointUrl;
			int numRedirects = 0;
			int numFailures = 0;
			while (numRedirects <= 1 && numFailures <= 1)
			{
				safeLinksServiceResponse = await ExecuteRequestInternal(url);
				if (string.IsNullOrEmpty(safeLinksServiceResponse.RedirectUri) && safeLinksServiceResponse.WasSuccessful)
				{
					Log.TraceTag(34964609u, (LogCategory)844, Log.Level.Info, $"{LogRequestName}: Request was successful.");
					break;
				}
				if (safeLinksServiceResponse.RedirectUri != null)
				{
					Log.TraceTag(34964610u, (LogCategory)844, Log.Level.Info, $"{LogRequestName}: Executing new request to redirected Uri.");
					url = safeLinksServiceResponse.RedirectUri;
					numRedirects++;
				}
				else
				{
					numFailures++;
				}
			}
			if (numRedirects > 1 || numFailures > 1)
			{
				Log.TraceTag(34964611u, (LogCategory)844, Log.Level.Error, $"{LogRequestName}: All request redirect attempts failed. " + $"Attempted redirects: {numRedirects}," + $"Attempted retries: {numFailures}.");
			}
			perfObj.SetLogInfo(safeLinksServiceResponse.WasSuccessful, "StatusCode: " + safeLinksServiceResponse.StatusCode);
			return safeLinksServiceResponse;
		}
	}

	protected async Task<ISafeLinksServiceResponse> ExecuteRequestInternal(string url)
	{
		using MemoryStream responseStream = new MemoryStream();
		using MemoryStream requestStream = new MemoryStream();
		IHttpRequestAsync httpRequestAsync = await CreateHttpRequestAsync(requestStream, responseStream, url);
		if (httpRequestAsync == null)
		{
			return CreateFailureResponse(SafeLinksServiceErrorText.UnableToCreateHttpRequestErrorText);
		}
		using (httpRequestAsync)
		{
			Log.TraceTag(23189386u, logCategory, Log.Level.Info, $"{LogRequestName}: Sending a request to SafeLinks Service");
			HttpRequestAsyncResult httpRequestAsyncResult = await SendRequest(httpRequestAsync);
			if (httpRequestAsyncResult == null)
			{
				Log.TraceTag(23189387u, logCategory, Log.Level.Error, $"{LogRequestName}: Result of SafeLinks send request is null");
				return CreateFailureResponse(SafeLinksServiceErrorText.EmptyResponseErrorText);
			}
			LogResponseHeaders(httpRequestAsyncResult.ResponseHeaders, Log.Level.Info);
			if (IsRedirectedRequest(httpRequestAsyncResult.StatusCode))
			{
				return ParseRedirectResponse(httpRequestAsyncResult.StatusCode, httpRequestAsyncResult.ResponseHeaders);
			}
			return ParseResponse(httpRequestAsyncResult, httpRequestAsyncResult.ResponseHeaders, responseStream);
		}
	}

	private async Task<IHttpRequestAsync> CreateHttpRequestAsync(MemoryStream requestStream, MemoryStream responseStream, string url)
	{
		try
		{
			if (string.IsNullOrEmpty(url))
			{
				Log.TraceTag(23189388u, logCategory, Log.Level.Error, $"{LogRequestName}: Null endpoint Url provided for SafeLinks request.");
				return null;
			}
			NameValueCollection headers = CreateHeaders();
			if (!_isSafeLinksDebugRequest)
			{
				string text = await _exchangeAuthHelper.GetServiceAssertedAppV1Token("ServiceHealth.Read");
				if (string.IsNullOrEmpty(text))
				{
					Log.TraceTag(23189389u, logCategory, Log.Level.Error, $"{LogRequestName}: SafeLinks request could not obtain a valid access token");
					return null;
				}
				headers.Add("Authorization", "Bearer " + text);
			}
			Log.TraceTag(23189390u, logCategory, Log.Level.Info, $"{LogRequestName}: Creating request object");
			WritePayloadToRequestStream(requestStream);
			requestStream.Seek(0L, SeekOrigin.Begin);
			bool flag = requestStream.Length == 0;
			IHttpRequestAsync httpRequestAsync = HttpRequestAsyncFactoryMethod(url, HttpMethod.ToString(), new HttpRequestAsyncLogPrefix(HttpRequestCaller.SafeLinks, LogRequestName), null, null, null, null, headers, _userAgent, flag ? null : requestStream, checked((int)requestStream.Length), responseStream, _maxResponseLength, _timeoutMilliseconds);
			if (httpRequestAsync == null)
			{
				Log.TraceTag(23189391u, logCategory, Log.Level.Error, $"{LogRequestName}: Null Http request object returned.", LogRequestName);
				return null;
			}
			httpRequestAsync.ClientCertificate = _certificate;
			httpRequestAsync.ReadWebExceptionResponse = true;
			httpRequestAsync.AllowAutoRedirect = false;
			if (!string.IsNullOrEmpty(ContentType))
			{
				httpRequestAsync.ContentType = ContentType;
			}
			return httpRequestAsync;
		}
		catch (Exception ex)
		{
			ExceptionReporting.ReportExceptionTag(23189392u, logCategory, ex, $"{LogRequestName}: Exception creating a request: {ex.ToString()}");
			if (ex.IsFatal())
			{
				throw;
			}
			return null;
		}
	}

	protected virtual async Task<HttpRequestAsyncResult> SendRequest(IHttpRequestAsync asyncReq)
	{
		try
		{
			Log.TraceTag(23189393u, logCategory, Log.Level.Info, $"{LogRequestName}: Sending the Http request", LogRequestName);
			return await asyncReq.StartAsTask(null);
		}
		catch (WebException ex)
		{
			HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
			HttpWebResponseWrapper httpWebResponseWrapper = CreateResponseWrapper(httpWebResponse);
			if (httpWebResponseWrapper != null)
			{
				string firstXCharsOfStream = StringUtils.GetFirstXCharsOfStream(httpWebResponseWrapper.GetResponseStream(), _defaultNumResponseCharsToLog);
				HttpStatusCode statusCode = httpWebResponseWrapper.StatusCode;
				ExceptionReporting.ReportExceptionTag(23189394u, logCategory, ex, $"{LogRequestName} WebException executing SafeLinks request: Response: {firstXCharsOfStream} for endpoint {asyncReq.Url} with status {statusCode}");
				LogResponseHeaders(httpWebResponseWrapper.Headers, Log.Level.Error);
			}
			else
			{
				ExceptionReporting.ReportExceptionTag(23189395u, logCategory, ex, $"{LogRequestName} Unexpected WebException during execution of SafeLinks request with error {ex.ToString()}");
			}
		}
		catch (Exception ex2)
		{
			ExceptionReporting.ReportExceptionTag(23189396u, logCategory, ex2, $"{LogRequestName} Unhandled exception processing SafeLinks request with error {ex2.ToString()}");
			if (ex2.IsFatal())
			{
				throw;
			}
		}
		return null;
	}

	protected ISafeLinksServiceResponse ParseRedirectResponse(HttpStatusCode statusCode, NameValueCollection responseHeaders)
	{
		Log.TraceTag(34964612u, (LogCategory)844, Log.Level.Info, $"{LogRequestName}: Server returned a redirect {statusCode}.");
		ISafeLinksServiceResponse safeLinksServiceResponse = CreateRedirectResponse(statusCode);
		if (responseHeaders != null)
		{
			string text = responseHeaders.Get("Location");
			if (Uri.TryCreate(text, UriKind.Absolute, out var result))
			{
				Log.TraceTag(34964613u, (LogCategory)844, Log.Level.Info, $"{LogRequestName}: sending request to new end point with host name:{result.Host}.");
				safeLinksServiceResponse.RedirectUri = text;
				return safeLinksServiceResponse;
			}
			Log.TraceTag(34964614u, (LogCategory)844, Log.Level.Warning, $"{LogRequestName}: New endpoint URL provided is not a valid URI. {text}");
		}
		else
		{
			Log.TraceTag(34964615u, (LogCategory)844, Log.Level.Warning, $"{LogRequestName}: Response header is empty.");
		}
		return safeLinksServiceResponse;
	}

	protected virtual HttpWebResponseWrapper CreateResponseWrapper(HttpWebResponse httpWebResponse)
	{
		return HttpWebResponseWrapper.FromHttpWebResponse(httpWebResponse);
	}

	protected virtual NameValueCollection CreateHeaders()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		string value = ((Log.CorrelationGet() == default(Guid)) ? default(Guid).ToString() : Log.CorrelationGet().ToString());
		NameValueCollection nameValueCollection = new NameValueCollection
		{
			{ _correlationIdHeaderName, value },
			{ _recipientAddressHeaderName, _userEmailAddress },
			{
				_workloadIdHeaderName,
				Config.GetValue("SafeLinksWorkloadIdHeaderValue", string.Empty)
			}
		};
		if (_isSafeLinksDebugRequest)
		{
			Log.TraceTag(23725328u, logCategory, Log.Level.Info, "Setting debug headers on current request.");
			nameValueCollection.Add("X-SafeLinks-Debug", "1");
			nameValueCollection.Add("X-PassThru-TenantId", _tenantId);
			nameValueCollection.Add("X-PassThru-RcpAddress", _userEmailAddress);
		}
		return nameValueCollection;
	}

	protected virtual void LogFailureResponse(HttpRequestAsyncResult result, MemoryStream responseStream)
	{
		LogResponseHeaders(result.ResponseHeaders, Log.Level.Warning);
		ReadAndLogResponse(responseStream);
	}

	protected virtual void LogResponseHeaders(NameValueCollection headers, Log.Level logLevel)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (headers != null)
		{
			Log.TraceTag(35005569u, logCategory, logLevel, $"{0} headers present in response {LogRequestName}: {headers.AllKeys.Length}");
			StringBuilder stringBuilder = new StringBuilder();
			string[] allKeys = headers.AllKeys;
			foreach (string text in allKeys)
			{
				stringBuilder.Append($"Key: {text}, Value: {headers[text]}\r");
			}
			Log.TraceTag(23189397u, logCategory, logLevel, $"Response headers for request {LogRequestName}: {stringBuilder.ToString()}");
		}
		else
		{
			Log.TraceTag(23189398u, logCategory, Log.Level.Error, $"No response headers for request {LogRequestName}.");
		}
	}

	protected void ReadAndLogResponse(Stream responseStream)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (responseStream != null)
		{
			responseStream.Seek(0L, SeekOrigin.Begin);
			string firstXCharsOfStream = StringUtils.GetFirstXCharsOfStream(responseStream, _defaultNumResponseCharsToLog);
			Log.TraceTag(23189399u, logCategory, Log.Level.Error, $"{LogRequestName}: Response from the request is: {firstXCharsOfStream}");
		}
	}

	protected T DeserializeResponse<T>(Stream responseStream)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(23189400u, logCategory, Log.Level.Info, $"De-serializing the response for {LogRequestName}");
		T result = default(T);
		try
		{
			responseStream.Seek(0L, SeekOrigin.Begin);
			result = (T)new DataContractJsonSerializer(typeof(T)).ReadObject(responseStream);
			Log.TraceTag(23189401u, logCategory, Log.Level.Info, $"De-serialization for {LogRequestName} was successful");
		}
		catch (Exception ex)
		{
			ExceptionReporting.ReportExceptionTag(23189402u, logCategory, ex, $"Exception when parsing the response of {LogRequestName} with error {ex.ToString()}");
			if (ex.IsFatal())
			{
				throw;
			}
		}
		return result;
	}

	private bool IsRedirectedRequest(HttpStatusCode statusCode)
	{
		if (statusCode != HttpStatusCode.MovedPermanently && statusCode != HttpStatusCode.MovedPermanently && statusCode != HttpStatusCode.Found && statusCode != HttpStatusCode.TemporaryRedirect)
		{
			return statusCode == HttpStatusCode.TemporaryRedirect;
		}
		return true;
	}
}
