using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.MyAnalytics;

internal sealed class MyAnalyticsDataProvider : IMyAnalyticsDataProvider
{
	private const string FwdCorrelationIdHeaderName = "X-CorrelationId";

	private const string MyAnalticsApiPathHeaderName = "X-MyAnalyticsApiPath";

	private readonly IDelveApiContext apiContext;

	private readonly BaseHttpClient myAnalyticsHttpClient;

	public MyAnalyticsDataProvider(IDelveApiContext apiContext, BaseHttpClient myAnalyticsHttpClient)
	{
		this.apiContext = apiContext;
		this.myAnalyticsHttpClient = myAnalyticsHttpClient;
		this.myAnalyticsHttpClient.IncludeContentOnBadAndInternalRequest = true;
	}

	public async Task<HttpResponseMessage> GetProxy()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, GetRequestUriOrThrow());
				CopyHeadersAndContent(requestMessage, GetHeaders(HttpMethod.Get));
				return await myAnalyticsHttpClient.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20730453u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed Proxy request for MyAnalytics GET: {0}", ex);
				HandleWeveError(ex);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.WeveProxyGenericError, "Failed Proxy request for MyAnalytics GET");
			}
		}
		finally
		{
			ULS.SendTraceTag(20730454u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "MYA-GetProxy finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public async Task<HttpResponseMessage> PostProxy()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, GetRequestUriOrThrow());
				CopyHeadersAndContent(requestMessage, GetHeaders(HttpMethod.Get));
				return await myAnalyticsHttpClient.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20730455u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed Proxy request for MyAnalytics POST: {0}", ex);
				HandleWeveError(ex);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.WeveProxyGenericError, "Failed Proxy request for MyAnalytics POST");
			}
		}
		finally
		{
			ULS.SendTraceTag(20730456u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "MYA-PostProxy finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	private NameValueCollection GetHeaders(HttpMethod httpMethod)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection["Accept"] = "application/json";
		if (httpMethod == HttpMethod.Get)
		{
			AddHeadersIfNotEmpty(nameValueCollection, "Content-Type");
		}
		AddHeadersIfNotEmpty(nameValueCollection, "Referer");
		AddHeadersIfNotEmpty(nameValueCollection, "User-Agent");
		string[] allKeys = apiContext.RequestHttpHeaders.AllKeys;
		foreach (string text in allKeys)
		{
			string text2 = text.ToLowerInvariant();
			if (text2.StartsWith("x-") && string.CompareOrdinal(text2, "X-CorrelationId".ToLowerInvariant()) != 0)
			{
				nameValueCollection[text] = apiContext.RequestHttpHeaders.Get(text);
			}
		}
		Guid guid = ULS.CorrelationGet();
		if (!guid.Equals(Guid.Empty))
		{
			nameValueCollection["X-CorrelationId"] = guid.ToString();
		}
		return nameValueCollection;
	}

	private void AddHeadersIfNotEmpty(NameValueCollection headerCollection, string header)
	{
		string value = apiContext.RequestHttpHeaders.Get(header);
		if (!string.IsNullOrEmpty(value))
		{
			headerCollection[header] = value;
		}
	}

	private string GetRequestUriOrThrow()
	{
		ThrowIfWeveDisabledFlight();
		string text = apiContext.RequestHttpHeaders.Get("X-MyAnalyticsApiPath");
		if (string.IsNullOrEmpty(text))
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.ApiRequestPathNullOrEmpty, true, string.Format("{0} header value is either empty or not found", "X-MyAnalyticsApiPath"));
		}
		string text2 = apiContext.ExchangeServerUrl.ToString();
		return string.Format(CultureInfo.InvariantCulture, "{0}/Weve/api/{1}", new object[2] { text2, text });
	}

	private void HandleWeveError(Exception e)
	{
		if (e is WebException { Response: HttpWebResponse response })
		{
			CheckErrorCodeAndThrow(response.StatusDescription, response.StatusCode);
		}
		if (e is MiddleTierException ex2)
		{
			CheckErrorCodeAndThrow(ex2.Message, ex2.HttpStatusCode);
		}
	}

	private void CheckErrorCodeAndThrow(string message, HttpStatusCode statusCode)
	{
		switch (statusCode)
		{
		case HttpStatusCode.BadRequest:
			throw new MiddleTierException(DelveApiErrorCode.ParameterValueNotValid, message, statusCode, expectedError: true);
		case HttpStatusCode.Forbidden:
			throw new MiddleTierException(DelveApiErrorCode.UserNotProvisioned, message, statusCode, expectedError: true);
		case HttpStatusCode.ServiceUnavailable:
			throw new MiddleTierException(DelveApiErrorCode.UserUnavailable, message, statusCode, expectedError: true);
		case HttpStatusCode.NotFound:
			throw new MiddleTierException(DelveApiErrorCode.ItemNotFound, message, statusCode, expectedError: true);
		}
	}

	private void AddRestrictedHeader(string headerKey, HttpRequestMessage message, string defaultValue)
	{
		string value = apiContext.RequestHttpHeaders.Get(headerKey) ?? defaultValue;
		if (!string.IsNullOrEmpty(value))
		{
			message.Headers.TryAddWithoutValidation(headerKey, value);
		}
	}

	private void CopyHeadersAndContent(HttpRequestMessage destination, NameValueCollection headers)
	{
		string[] allKeys = headers.AllKeys;
		foreach (string name in allKeys)
		{
			destination.Headers.Add(name, headers[name]);
		}
		string httpMethod = apiContext.RequestContext.Request.HttpMethod;
		if (string.Compare(HttpMethod.Post.Method, httpMethod, StringComparison.InvariantCultureIgnoreCase) == 0 || string.Compare(HttpMethod.Put.Method, httpMethod, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			destination.Content = new StreamContent(apiContext.RequestContext.Request.InputStream);
			string text = apiContext.RequestHttpHeaders.Get("Content-Type") ?? "application/json";
			if (!string.IsNullOrEmpty(text))
			{
				destination.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(text);
			}
		}
	}

	private void ThrowIfWeveDisabledFlight()
	{
		if (apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.DelveApiDisableWeve))
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.FlightNotActive, true, "Weve is disabled");
		}
	}
}
