using System;
using System.Collections;
using System.Collections.Specialized;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal class SharePointHttpClient : BaseHttpClient
{
	private const string AcceptHeaderValue = "application/json;odata=verbose;charset=utf-8";

	private const string UserAgentHeader = "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0; Microsoft Office Existence Discovery)";

	private const int MaxUserSessionsInCache = 1000;

	private static readonly TimeSpan SharePointSessionLifetime = new TimeSpan(0, 60, 0);

	private readonly Func<IDictionary, NameValueCollection, CookieCollection, HttpClientHandler> httpHandlerFactory;

	private readonly CookieCollection authOverrideCookies;

	private Uri sharePointUrl;

	private Uri SharePointUrl => sharePointUrl ?? (sharePointUrl = base.ApiContext.SharePointServerUrl);

	public SharePointHttpClient(IDelveApiContext apiContext, CookieCollection authOverrideCookies = null)
		: base(apiContext)
	{
		this.authOverrideCookies = authOverrideCookies;
		Func<IDictionary, NameValueCollection, CookieCollection, HttpClientHandler> func = (IDictionary contextDictionary, NameValueCollection requestHeaders, CookieCollection cookieCollection) => new SharePointToSharePointAuthenticationHandler(apiContext, apiContext.SharePointServerUrl, contextDictionary, requestHeaders, cookieCollection);
		httpHandlerFactory = func;
	}

	public SharePointHttpClient(IDelveApiContext apiContext, Func<IDictionary, NameValueCollection, CookieCollection, HttpClientHandler> httpHandlerFactory, CookieCollection authOverrideCookies = null)
		: base(apiContext)
	{
		this.authOverrideCookies = authOverrideCookies;
		this.httpHandlerFactory = httpHandlerFactory;
	}

	public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, bool followRedirects = true)
	{
		return SendAsync(request.RequestUri, () => request, followRedirects);
	}

	public async Task<HttpResponseMessage> SendAsync(Uri requestUri, Func<HttpRequestMessage> requestMaker, bool followRedirects = true, bool useFormDigest = true)
	{
		if (requestUri.IsAbsoluteUri)
		{
			string relativeUri = requestUri.PathAndQuery + requestUri.Fragment;
			requestUri = new Uri(SharePointUrl, relativeUri);
		}
		else
		{
			requestUri = new Uri(SharePointUrl, requestUri);
		}
		using HttpRequestMessage request = requestMaker();
		request.RequestUri = requestUri;
		using HttpClient client = CreateClient(new CookieContainer(), followRedirects);
		AppendXRequestDigestHeaderIfPost(request);
		HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
		LogResponseCorrelationId("SharePointHttpClient.SendAsync", response);
		return response;
	}

	private HttpClient CreateClient(CookieContainer cookieContainer, bool followRedirects)
	{
		HttpClientHandler innerHandler = httpHandlerFactory(base.ApiContext.RequestContext.Items, base.ApiContext.RequestContext.Request.Headers, authOverrideCookies);
		HttpClient httpClient = new HttpClient(TracingHttpMessageHandlerFactory.GetHttpMessageHandler(innerHandler, "SharePoint"));
		httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0; Microsoft Office Existence Discovery)");
		return httpClient;
	}

	private bool AppendXRequestDigestHeaderIfPost(HttpRequestMessage request)
	{
		if (request.Method == HttpMethod.Post)
		{
			string value = base.ApiContext.RequestContext.Request.Headers["X-RequestDigest"];
			if (!string.IsNullOrEmpty(value))
			{
				request.Headers.Add("X-RequestDigest", value);
				return true;
			}
		}
		return false;
	}
}
