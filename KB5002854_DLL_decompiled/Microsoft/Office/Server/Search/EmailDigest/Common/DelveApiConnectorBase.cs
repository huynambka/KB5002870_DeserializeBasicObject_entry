using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.EmailDigest.Common;

public class DelveApiConnectorBase
{
	protected const string DelveApiLinkUnsubscribe = "/_vti_bin/DelveApi.ashx/v1/userprofile/delveflags/256";

	protected const string DelveApiLinkSignalShown = "/_vti_bin/DelveApi.ashx/v1/signals/shown";

	protected const string DelveApiLinkSignalClicked = "/_vti_bin/DelveApi.ashx/v1/signals/clicked";

	protected const string UserAgentHeader = "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0; Microsoft Office Existence Discovery)";

	protected const string AcceptHeaderValue = "application/json;odata=verbose;charset=utf-8";

	protected const string ApiContextinfo = "{0}/_api/contextinfo";

	protected const string ContentTypeJsonOdataVerbose = "application/json;odata=verbose";

	private string ULSPrefix;

	private readonly HttpContext context;

	private readonly UserProfile userProfile;

	public DelveApiConnectorBase(HttpContext context, UserProfile userProfile, string ULSPrefix)
	{
		this.context = context;
		this.userProfile = userProfile;
		this.ULSPrefix = ULSPrefix;
	}

	internal Task<bool> ExecuteUnsubscribePostAsync(bool optOutValue)
	{
		string content = optOutValue.ToString().ToLower();
		return ExecuteDelveApiPostAsync(content, "/_vti_bin/DelveApi.ashx/v1/userprofile/delveflags/256");
	}

	protected async Task<bool> ExecuteDelveApiPostAsync(string content, string delveApiLink)
	{
		Uri delveUrl = new Uri(new Uri(userProfile.MySiteHostUrl), delveApiLink);
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, delveUrl);
			request.Content = new StringContent(content);
			request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json;odata=verbose");
			string formDigest = await GetFormDigest(request).ConfigureAwait(continueOnCapturedContext: false);
			if (!string.IsNullOrEmpty(formDigest))
			{
				request.Headers.Add("X-RequestDigest", formDigest);
				return await ExecuteDelveApiPostAsyncCore(request, delveUrl).ConfigureAwait(continueOnCapturedContext: false);
			}
			ULS.SendTraceTag(7644036u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ULSPrefix + "We have failed to get X-RequestDigest");
			throw new UnauthorizedAccessException("Failed to get X-RequestDigest.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644037u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ULSPrefix + "ExecuteDelveApiPostAsync response: {0}", ex);
			throw;
		}
	}

	private static string ExtractFormDigestValue(string formDigestJson)
	{
		JToken val = (JToken)(object)JObject.Parse(formDigestJson);
		JToken val2 = val.SelectToken("d").First.First.SelectToken("FormDigestValue");
		return ((object)val2).ToString();
	}

	private async Task<bool> ExecuteDelveApiPostAsyncCore(HttpRequestMessage request, Uri delveUrl)
	{
		try
		{
			request.Headers.Add("Accept", "application/json;odata=verbose;charset=utf-8");
			using HttpResponseMessage responseMessage = await SendAsync(request, delveUrl).ConfigureAwait(continueOnCapturedContext: false);
			if (!responseMessage.IsSuccessStatusCode)
			{
				throw new UnauthorizedAccessException(string.Format(CultureInfo.InvariantCulture, "Failed to change flag. Response Code: {0}", new object[1] { responseMessage.StatusCode }));
			}
			bool result;
			return bool.TryParse(await responseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false), out result) && result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644038u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ULSPrefix + "ExecuteDelveApiPostAsyncCore response: {0}", ex);
			throw;
		}
	}

	private async Task<string> GetFormDigest(HttpRequestMessage request)
	{
		string contextInfoAddress = string.Format(CultureInfo.InvariantCulture, "{0}/_api/contextinfo", new object[1] { request.RequestUri.GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped) });
		ULS.SendTraceTag(7644039u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "GetFormDigest::Context: {0}", contextInfoAddress);
		string formDigest;
		using (HttpRequestMessage formDigestRequest = new HttpRequestMessage(HttpMethod.Post, contextInfoAddress))
		{
			formDigestRequest.Headers.Add("Accept", "application/json;odata=verbose");
			using HttpResponseMessage formDigestResponseMessage = await SendAsync(formDigestRequest, new Uri(contextInfoAddress)).ConfigureAwait(continueOnCapturedContext: false);
			if (!formDigestResponseMessage.IsSuccessStatusCode)
			{
				throw new UnauthorizedAccessException(string.Format(CultureInfo.InvariantCulture, "Failed to get the form digest token. Response Code: {0}", new object[1] { formDigestResponseMessage.StatusCode }));
			}
			string text = ExtractFormDigestValue(await formDigestResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
			formDigest = text;
			ULS.SendTraceTag(7644040u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "GetFormDigest::Retrieved form digest token");
		}
		if (string.IsNullOrEmpty(formDigest))
		{
			ULS.SendTraceTag(7644041u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, ULSPrefix + "GetFormDigest::Form digest token is null");
		}
		return formDigest;
	}

	private Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, Uri delveUrl)
	{
		HttpClient httpClient = CreateClient(delveUrl, followRedirects: true);
		return httpClient.SendAsync(request);
	}

	private HttpClient CreateClient(Uri delveUrl, bool followRedirects)
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		httpClientHandler.AllowAutoRedirect = followRedirects;
		httpClientHandler.UseCookies = true;
		httpClientHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		HttpClientHandler httpClientHandler2 = httpClientHandler;
		HttpRequest request = context.Request;
		HttpCookieCollection cookies = request.Cookies;
		for (int i = 0; i < cookies.Count; i++)
		{
			HttpCookie httpCookie = cookies[i];
			if (httpCookie != null)
			{
				Cookie cookie = new Cookie(httpCookie.Name, httpCookie.Value);
				cookie.HttpOnly = true;
				Cookie cookie2 = cookie;
				if (request.IsSecureConnection)
				{
					cookie2.Secure = true;
				}
				httpClientHandler2.CookieContainer.Add(delveUrl, cookie2);
			}
		}
		HttpClient httpClient = new HttpClient(httpClientHandler2);
		httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0; Microsoft Office Existence Discovery)");
		return httpClient;
	}
}
