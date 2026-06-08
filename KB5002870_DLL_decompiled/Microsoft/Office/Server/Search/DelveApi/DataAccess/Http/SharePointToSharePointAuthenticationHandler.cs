using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal class SharePointToSharePointAuthenticationHandler : HttpClientHandler
{
	private readonly IDictionary contextDictionary;

	private readonly NameValueCollection requestHeaders;

	private readonly CookieCollection cookieCollection;

	private readonly Uri sharePointServerUrl;

	private readonly IDelveApiContext apiContext;

	public SharePointToSharePointAuthenticationHandler(IDelveApiContext apiContext, Uri sharePointServerUrl, IDictionary contextDictionary, NameValueCollection requestHeaders, CookieCollection cookieCollection)
	{
		this.apiContext = apiContext;
		this.sharePointServerUrl = sharePointServerUrl;
		this.contextDictionary = contextDictionary;
		this.requestHeaders = requestHeaders;
		this.cookieCollection = cookieCollection;
	}

	public void SetAuthentication()
	{
		List<Cookie> list = null;
		string text = requestHeaders.Get("X-DelveApiAuth");
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				string[] array = text.Split(new char[1] { '=' }, 2);
				if (array[0] != "SPOIDCRL" || string.IsNullOrEmpty(array[1]))
				{
					string message = string.Format(CultureInfo.InvariantCulture, "Invalid {0} header.", new object[1] { "X-DelveApiAuth" });
					throw new MiddleTierBadRequestException(DelveApiErrorCode.HeaderParseError, message);
				}
				Cookie cookie = new Cookie(array[0], array[1]);
				cookie.HttpOnly = true;
				cookie.Secure = true;
				Cookie item = cookie;
				List<Cookie> list2 = new List<Cookie>();
				list2.Add(item);
				list = list2;
			}
			catch (Exception)
			{
			}
		}
		else
		{
			HttpCookie httpCookie = null;
			HttpCookie httpCookie2 = null;
			HttpCookie httpCookie3 = null;
			HttpCookieCollection cookies = apiContext.RequestContext.Request.Cookies;
			httpCookie = cookies["SPOIDCRL"];
			httpCookie2 = cookies["rtFa"];
			httpCookie3 = cookies["FedAuth"];
			if (httpCookie != null)
			{
				ULS.SendTraceTag(9304009u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "HTTP client using SPOIDCRL cookie");
				List<Cookie> list3 = new List<Cookie>();
				list3.Add(CopyCookie(httpCookie, isSecure: true));
				list = list3;
			}
			else if (httpCookie2 != null && httpCookie3 != null)
			{
				ULS.SendTraceTag(9304010u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "HTTP client using FedAuth cookie");
				List<Cookie> list4 = new List<Cookie>();
				list4.Add(CopyCookie(httpCookie2, isSecure: true));
				list4.Add(CopyCookie(httpCookie3, isSecure: true));
				list = list4;
			}
		}
		if (list == null || !list.Any())
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "Missing {0} header or authentication cookie(s).", new object[1] { "X-DelveApiAuth" });
			throw new MiddleTierBadRequestException(DelveApiErrorCode.AuthorizationHeadersMissingOrInvalid, message2);
		}
		try
		{
			foreach (Cookie item2 in list)
			{
				base.CookieContainer.Add(sharePointServerUrl, item2);
			}
		}
		catch (Exception)
		{
			string message3 = string.Format(CultureInfo.InvariantCulture, "Invalid {0} header or cookie format.", new object[1] { "X-DelveApiAuth" });
			throw new MiddleTierBadRequestException(DelveApiErrorCode.AuthorizationHeadersMissingOrInvalid, message3);
		}
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		SetAuthentication();
		return base.SendAsync(request, cancellationToken);
	}

	private static Cookie CopyCookie(HttpCookie cookie, bool isSecure)
	{
		Cookie cookie2 = new Cookie(cookie.Name, cookie.Value, cookie.Domain);
		cookie2.HttpOnly = true;
		Cookie cookie3 = cookie2;
		cookie3.Secure = isSecure;
		return cookie3;
	}
}
