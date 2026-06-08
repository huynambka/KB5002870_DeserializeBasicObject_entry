using System;
using System.Net;

namespace Microsoft.Office.Server.Search.Query;

public class CookieCredentials : NetworkCredential
{
	private CookieCollection _cookies;

	private Uri _errorPage;

	public CookieCollection Cookies
	{
		get
		{
			return _cookies;
		}
		set
		{
			_cookies = value;
		}
	}

	public Uri ErrorPage
	{
		get
		{
			return _errorPage;
		}
		set
		{
			_errorPage = value;
		}
	}

	protected CookieCredentials()
	{
	}

	public CookieCredentials(Cookie cookie)
	{
		_cookies = new CookieCollection();
		_cookies.Add(cookie);
	}

	public CookieCredentials(CookieCollection cookies)
	{
		_cookies = cookies;
	}

	public CookieCredentials(CookieContainer cookie_c, Uri uri)
	{
		_cookies = cookie_c.GetCookies(uri);
	}
}
