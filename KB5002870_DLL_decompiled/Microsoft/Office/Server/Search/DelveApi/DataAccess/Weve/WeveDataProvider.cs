using System;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Weve;

internal sealed class WeveDataProvider : IWeveDataProvider
{
	private const string WeveProdEndpoint = "https://o365weve.com/";

	private const string WevePpeEndpoint = "https://o365weve-ppe.com/";

	private const string WeveDevEndpoint = "https://o365weve-dev.com/";

	private const string WeveGccEndpoint = "https://o365weve-gcc.com/";

	private const string FwdCorrelationIdHeaderName = "X-CorrelationId";

	private readonly IDelveApiContext apiContext;

	private readonly BaseHttpClient weveHttpClient;

	public WeveDataProvider(IDelveApiContext apiContext, BaseHttpClient weveHttpClient)
	{
		this.apiContext = apiContext;
		this.weveHttpClient = weveHttpClient;
		this.weveHttpClient.IncludeContentOnBadAndInternalRequest = true;
	}

	public async Task<HttpResponseMessage> GetWeveRawThroughProxy(string queryParameters, bool useDev = false)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, GetRequestUriOrThrow(queryParameters, useDev));
				CopyHeadersAndContent(requestMessage);
				return await weveHttpClient.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16795669u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed Proxy request for Weve GET: {0}", ex);
				HandleWeveError(ex);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.WeveProxyGenericError, "Failed Proxy request for Weve GET");
			}
		}
		finally
		{
			ULS.SendTraceTag(16795670u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "GetWeveRawThroughProxy finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public async Task<HttpResponseMessage> PostWeveRawThroughProxy(string queryParameters, bool useDev = false)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, GetRequestUriOrThrow(queryParameters, useDev));
				CopyHeadersAndContent(requestMessage);
				return await weveHttpClient.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16795671u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed Proxy request for Weve POST: {0}", ex);
				HandleWeveError(ex);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.WeveProxyGenericError, "Failed Proxy request for Weve POST");
			}
		}
		finally
		{
			ULS.SendTraceTag(16795672u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "PostWeveRawThroughProxy finished in {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	private string GetRequestUriOrThrow(string queryParametersEncoded, bool useDev)
	{
		ThrowIfWeveDisabledFlight();
		string text;
		try
		{
			text = Encoding.UTF8.GetString(Convert.FromBase64String(queryParametersEncoded));
		}
		catch (FormatException)
		{
			text = string.Empty;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = HttpUtility.UrlDecode(queryParametersEncoded);
		}
		if (string.IsNullOrEmpty(text))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidRequest, "Invalid queryParameters");
		}
		string text2 = "https://o365weve.com/";
		if (apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.DelveApiWevePpe))
		{
			text2 = ((!useDev) ? "https://o365weve-ppe.com/" : "https://o365weve-dev.com/");
		}
		else if (apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.DelveApiWeveDev))
		{
			text2 = "https://o365weve-dev.com/";
		}
		else if (apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.DelveApiWeveGCC))
		{
			text2 = "https://o365weve-gcc.com/";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}Api/{1}", new object[2] { text2, text });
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

	private void CopyHeadersAndContent(HttpRequestMessage destination)
	{
		AddRestrictedHeader("Accept", destination, "application/json");
		AddRestrictedHeader("Content-Type", destination, string.Empty);
		AddRestrictedHeader("Referer", destination, string.Empty);
		AddRestrictedHeader("User-Agent", destination, string.Empty);
		string[] allKeys = apiContext.RequestHttpHeaders.AllKeys;
		foreach (string text in allKeys)
		{
			string text2 = text.ToLowerInvariant();
			if (text2.StartsWith("x-") && string.CompareOrdinal(text2, "X-CorrelationId".ToLowerInvariant()) != 0)
			{
				destination.Headers.Add(text, apiContext.RequestHttpHeaders.Get(text));
			}
		}
		Guid guid = ULS.CorrelationGet();
		if (!guid.Equals(Guid.Empty))
		{
			destination.Headers.TryAddWithoutValidation("X-CorrelationId", guid.ToString());
		}
		string httpMethod = apiContext.RequestContext.Request.HttpMethod;
		if (string.Compare(HttpMethod.Post.Method, httpMethod, StringComparison.InvariantCultureIgnoreCase) == 0 || string.Compare(HttpMethod.Put.Method, httpMethod, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			destination.Content = new StreamContent(apiContext.RequestContext.Request.InputStream);
			string text3 = apiContext.RequestHttpHeaders.Get("Content-Type") ?? "application/json";
			if (!string.IsNullOrEmpty(text3))
			{
				destination.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(text3);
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
