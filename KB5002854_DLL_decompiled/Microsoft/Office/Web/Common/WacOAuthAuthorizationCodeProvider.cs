using System;
using System.Web;

namespace Microsoft.Office.Web.Common;

public class WacOAuthAuthorizationCodeProvider
{
	private const string AuthorizationCodeCookie = "AuthorizationCode";

	private const string AuthorizationProxyHandler = "/_layouts/AuthenticationProxyHandler.ashx";

	public static string AuthorizationCodeUri
	{
		get
		{
			HttpContext current = HttpContext.Current;
			return new UriBuilder(current.Request.Url.GetLeftPart(UriPartial.Authority) + current.Request.ApplicationPath + "/_layouts/AuthenticationProxyHandler.ashx")
			{
				Scheme = "https"
			}.Uri.AbsoluteUri;
		}
	}

	public static string AuthorizationCode
	{
		get
		{
			HttpContext current = HttpContext.Current;
			HttpCookie httpCookie = current.Request.Cookies["AuthorizationCode"];
			if (httpCookie == null)
			{
				return null;
			}
			HttpCookie httpCookie2 = new HttpCookie("AuthorizationCode");
			httpCookie2.HttpOnly = true;
			httpCookie2.Expires = DateTime.Now.AddDays(-1.0);
			current.Response.Cookies.Add(httpCookie2);
			return httpCookie.Value;
		}
	}
}
