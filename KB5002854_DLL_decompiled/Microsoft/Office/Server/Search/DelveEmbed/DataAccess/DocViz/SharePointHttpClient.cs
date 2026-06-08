using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataAccess.DocViz;

internal class SharePointHttpClient
{
	private const string UserAgentHeader = "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0; Microsoft Office Existence Discovery)";

	private readonly HttpContext httpContext;

	private readonly string sharePointUrl;

	public SharePointHttpClient(HttpContext incomingContext, Uri sharePointUrl)
	{
		httpContext = incomingContext;
		this.sharePointUrl = sharePointUrl.AbsoluteUri;
	}

	public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, bool followRedirects)
	{
		using HttpClient client = CreateClient(new CookieContainer(), followRedirects);
		return await client.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static Cookie CopyCookie(HttpCookie cookie, HttpRequest currentRequest)
	{
		Cookie cookie2 = new Cookie(cookie.Name, cookie.Value, cookie.Domain);
		cookie2.HttpOnly = true;
		Cookie cookie3 = cookie2;
		if (currentRequest.IsSecureConnection)
		{
			cookie3.Secure = true;
		}
		return cookie3;
	}

	private HttpClient CreateClient(CookieContainer cookieContainer, bool followRedirects)
	{
		LoggingHttpClientHandler loggingHttpClientHandler = new LoggingHttpClientHandler();
		loggingHttpClientHandler.UseDefaultCredentials = true;
		loggingHttpClientHandler.AllowAutoRedirect = followRedirects;
		loggingHttpClientHandler.UseCookies = true;
		loggingHttpClientHandler.CookieContainer = cookieContainer;
		loggingHttpClientHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		HttpClientHandler handler = loggingHttpClientHandler;
		HttpClient httpClient = new HttpClient(handler);
		httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0; Microsoft Office Existence Discovery)");
		HttpRequest request = httpContext.Request;
		HttpCookieCollection cookies = request.Cookies;
		List<Cookie> list = null;
		HttpCookie httpCookie = cookies["SPOIDCRL"];
		HttpCookie httpCookie2 = cookies["rtFa"];
		HttpCookie httpCookie3 = cookies["FedAuth"];
		if (httpCookie != null)
		{
			ULS.SendTraceTag(8409755u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "HTTP client using SPOIDCRL cookie");
			List<Cookie> list2 = new List<Cookie>();
			list2.Add(CopyCookie(httpCookie, request));
			list = list2;
		}
		else if (httpCookie2 != null && httpCookie3 != null)
		{
			ULS.SendTraceTag(8409756u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "HTTP client using FedAuth cookie and Rtfa cookie");
			List<Cookie> list3 = new List<Cookie>();
			list3.Add(CopyCookie(httpCookie2, request));
			list3.Add(CopyCookie(httpCookie3, request));
			list = list3;
		}
		if (list == null || !list.Any())
		{
			ULS.SendTraceTag(8795872u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Cookies were not present in request, trying to use OAuth token for authentication");
			string text = httpContext.Request.Headers.Get("Authorization");
			if (string.IsNullOrEmpty(text))
			{
				throw new DelveEmbedException(DelveEmbedErrorCode.UserIsNotAuthorized, "User doesn’t have authorization to view the item", HttpStatusCode.Unauthorized);
			}
			string[] array = text.Split(' ');
			if (array.Length != 2)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Invalid Header format when parsing authorization header");
				throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.HeaderParseError, message);
			}
			ULS.SendTraceTag(8795873u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Authorization header available and using that value for authentication");
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(array[0], array[1]);
		}
		else
		{
			try
			{
				foreach (Cookie item in list)
				{
					cookieContainer.Add(new Uri(sharePointUrl), item);
				}
			}
			catch (Exception)
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "Invalid cookie format.");
				throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.HeaderParseError, message2);
			}
		}
		return httpClient;
	}
}
