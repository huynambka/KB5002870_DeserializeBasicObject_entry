using System;
using System.Data.Services.Client;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal class BaseHttpClient : IHttpClient
{
	private const string UserAgentHeader = "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0; Microsoft Office Existence Discovery)";

	private const string DefaultOAuthType = "Bearer";

	private readonly HttpMessageHandler messageHandler;

	private readonly HttpClientHandler clientHandler;

	private string oauthAccessToken;

	private string oauthTypePrefix;

	protected IDelveApiContext ApiContext { get; private set; }

	public bool IncludeContentOnBadAndInternalRequest { get; set; }

	internal BaseHttpClient()
	{
	}

	internal BaseHttpClient(HttpClientHandler handler)
	{
		clientHandler = handler;
	}

	internal BaseHttpClient(IDelveApiContext apiContext, HttpMessageHandler messageHandler)
		: this(apiContext)
	{
		this.messageHandler = messageHandler;
	}

	protected BaseHttpClient(IDelveApiContext apiContext)
	{
		if (apiContext == null)
		{
			throw new ArgumentNullException("apiContext");
		}
		ApiContext = apiContext;
	}

	public void SetAuthorizationToken(string token, string tokenType = null)
	{
		if (string.IsNullOrEmpty(token))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.OAuthInvalidAccessToken, "Unable to authorize with the discovery service. Missing token.");
		}
		if (!Oauth.ValidateAccessToken(token))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.OAuthExpiredAccessToken, "Discovery: Access token has expired.");
		}
		oauthAccessToken = token;
		oauthTypePrefix = tokenType ?? "Bearer";
	}

	public void EnableS2sAuthentication()
	{
		oauthAccessToken = string.Empty;
		oauthTypePrefix = "Bearer";
	}

	public virtual async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, bool followRedirects = true)
	{
		using HttpClient client = CreateHttpClient();
		HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
		LogResponseCorrelationId("BaseHttpClient.SendAsync", response);
		return response;
	}

	public virtual async Task<HttpResponseMessage> GetAsync(string requestUrl)
	{
		using HttpClient client = CreateHttpClient();
		HttpResponseMessage response = await client.GetAsync(requestUrl).ConfigureAwait(continueOnCapturedContext: false);
		LogResponseCorrelationId("BaseHttpClient.GetAsync", response);
		return response;
	}

	public virtual Task<Stream> SendAsync(string requestMethod, string url, string authenticationRealm, string jsonBody, int maxAttempts)
	{
		throw new NotSupportedException($"{GetType().Name} - not supported");
	}

	public async Task<HttpResponseMessage> SendAsyncAndWrapResponse(HttpRequestMessage requestMessage)
	{
		string[] ifNoneMatchHeaders = ApiContext.RequestHttpHeaders.GetValues("If-None-Match");
		if (ifNoneMatchHeaders != null)
		{
			string[] array = ifNoneMatchHeaders;
			foreach (string tag in array)
			{
				requestMessage.Headers.IfNoneMatch.Add(new EntityTagHeaderValue(tag));
			}
		}
		Guid originalCorrelationid = ULS.CorrelationGet();
		try
		{
			using HttpResponseMessage outgoingResponseMessage = await SendAsync(requestMessage, followRedirects: false).ConfigureAwait(continueOnCapturedContext: false);
			if (!outgoingResponseMessage.IsSuccessStatusCode)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationid);
				LogResponseDetails(requestMessage.RequestUri.AbsoluteUri, outgoingResponseMessage);
			}
			if (outgoingResponseMessage.IsSuccessStatusCode || (IncludeContentOnBadAndInternalRequest && (outgoingResponseMessage.StatusCode == HttpStatusCode.BadRequest || outgoingResponseMessage.StatusCode == HttpStatusCode.InternalServerError)))
			{
				HttpResponseHeaders headers = outgoingResponseMessage.Headers;
				HttpResponseMessage httpResponseMessage = new HttpResponseMessage(outgoingResponseMessage.StatusCode);
				HttpResponseHeaders headers2 = httpResponseMessage.Headers;
				if (headers.ETag != null)
				{
					headers2.ETag = headers.ETag;
				}
				headers2.Date = headers.Date ?? DateTimeOffset.UtcNow;
				if (headers.CacheControl != null)
				{
					headers2.CacheControl = headers.CacheControl;
					if (!headers2.CacheControl.NoCache)
					{
						if (!headers2.CacheControl.MaxAge.HasValue)
						{
							headers2.CacheControl.MaxAge = DelveConstants.CacheControlMaxAgeForImages;
						}
						if (!headers2.CacheControl.SharedMaxAge.HasValue)
						{
							headers2.CacheControl.SharedMaxAge = DelveConstants.CacheControlMaxAgeForImages;
						}
					}
				}
				else
				{
					headers2.CacheControl = new CacheControlHeaderValue
					{
						Private = true,
						MaxAge = DelveConstants.CacheControlMaxAgeForImages,
						SharedMaxAge = DelveConstants.CacheControlMaxAgeForImages
					};
				}
				httpResponseMessage.Content = outgoingResponseMessage.Content;
				outgoingResponseMessage.Content = null;
				return httpResponseMessage;
			}
			HttpStatusCode statusCode = outgoingResponseMessage.StatusCode;
			switch (statusCode)
			{
			case HttpStatusCode.NotModified:
			case HttpStatusCode.NotFound:
				throw new HttpResponseException(statusCode);
			default:
				if (IncludeContentOnBadAndInternalRequest || statusCode != HttpStatusCode.Forbidden)
				{
					break;
				}
				goto case HttpStatusCode.Unauthorized;
			case HttpStatusCode.Unauthorized:
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.AuthorizationError, "Failed to authorize with service: {0}", outgoingResponseMessage.ReasonPhrase);
			}
			string message = string.Format(CultureInfo.InvariantCulture, "HTTP download failed: {0}", new object[1] { outgoingResponseMessage.ReasonPhrase });
			throw new MiddleTierException(DelveApiErrorCode.InternalApiError, message, outgoingResponseMessage.StatusCode);
		}
		finally
		{
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationid);
		}
	}

	public static async Task<HttpResponseMessage> SendAsync(IHttpClient httpClient, Uri requestUri, Func<HttpRequestMessage> requestMaker, bool useDigestForm = true)
	{
		HttpResponseMessage response;
		if (httpClient is SharePointHttpClient sharePointHttpClient)
		{
			response = await sharePointHttpClient.SendAsync(requestUri, requestMaker, followRedirects: true, useDigestForm).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			using HttpRequestMessage request = requestMaker();
			response = await httpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
		}
		return response;
	}

	protected void LogResponseCorrelationId(string eventId, HttpResponseMessage response)
	{
		HttpResponseHeaders headers = response.Headers;
		if (headers.Contains("request-id"))
		{
			string text = headers.GetValues("request-id").FirstOrDefault();
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(17662794u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, eventId + ".RequestId", text);
			}
		}
		if (headers.Contains("X-CalculatedBETarget"))
		{
			string text2 = headers.GetValues("X-CalculatedBETarget").FirstOrDefault();
			if (!string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(17662795u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, eventId + ".CalculatedBETarget", text2);
			}
		}
	}

	private static void LogResponseDetails(string requestUri, HttpResponseMessage outgoingResponseMessage)
	{
		ULS.SendTraceTag(17662796u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Remote HTTP request failed for URI={0} with HTTP response code {1} ({2}).", requestUri, outgoingResponseMessage.StatusCode, outgoingResponseMessage.ReasonPhrase);
	}

	protected bool IsRetriableError(Exception exception)
	{
		HttpStatusCode? httpStatusCode = null;
		if (exception is DataServiceRequestException ex)
		{
			httpStatusCode = (HttpStatusCode)(ex.Response.FirstOrDefault()?.StatusCode ?? ex.Response.BatchStatusCode);
		}
		DataServiceClientException ex2 = exception as DataServiceClientException;
		if (!httpStatusCode.HasValue && ex2 != null)
		{
			httpStatusCode = (HttpStatusCode)ex2.StatusCode;
		}
		DataServiceQueryException ex3 = exception as DataServiceQueryException;
		if (!httpStatusCode.HasValue && ex3 != null)
		{
			httpStatusCode = (HttpStatusCode)ex3.Response.StatusCode;
		}
		if (!httpStatusCode.HasValue)
		{
			WebException ex4 = exception as WebException;
			if (ex4 != null || (ex4 = exception.InnerException as WebException) != null)
			{
				if (!(ex4.Response is HttpWebResponse httpWebResponse))
				{
					return ex4.Status == WebExceptionStatus.NameResolutionFailure;
				}
				httpStatusCode = httpWebResponse.StatusCode;
			}
		}
		if (httpStatusCode.HasValue)
		{
			if (HttpStatusCode.InternalServerError != httpStatusCode && HttpStatusCode.BadGateway != httpStatusCode)
			{
				return HttpStatusCode.ServiceUnavailable == httpStatusCode;
			}
			return true;
		}
		return false;
	}

	private HttpClient CreateHttpClient()
	{
		HttpClient httpClient = ((clientHandler != null) ? new HttpClient(clientHandler) : new HttpClient(messageHandler));
		httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0; Microsoft Office Existence Discovery)");
		if (!string.IsNullOrEmpty(oauthAccessToken))
		{
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(oauthTypePrefix, oauthAccessToken);
		}
		else if (!string.IsNullOrEmpty(oauthTypePrefix))
		{
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(oauthTypePrefix);
		}
		return httpClient;
	}
}
