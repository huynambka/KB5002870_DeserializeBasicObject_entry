using System.Net;

namespace Microsoft.Office.Server.Search.Query;

internal class CookieAuth : IAuthenticationModule
{
	public virtual string AuthenticationType => "CookieAuth";

	public bool CanPreAuthenticate => true;

	public static string Name => "CookieAuth";

	public Authorization PreAuthenticate(WebRequest request, ICredentials icredentials)
	{
		if (!(request is HttpWebRequest))
		{
			return null;
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)request;
		httpWebRequest.CookieContainer = new CookieContainer();
		if (icredentials is CredentialCache)
		{
			ICredentials credential = icredentials.GetCredential(httpWebRequest.RequestUri, "CookieAuth");
			if (credential == null)
			{
				credential = icredentials.GetCredential(httpWebRequest.RequestUri, "FormsAuth");
			}
			if (credential == null)
			{
				return null;
			}
			icredentials = credential;
		}
		if (icredentials is CookieCredentials)
		{
			CookieCredentials cookieCredentials = (CookieCredentials)icredentials;
			if (httpWebRequest.CookieContainer == null)
			{
				httpWebRequest.CookieContainer = new CookieContainer();
			}
			if (cookieCredentials.Cookies != null)
			{
				httpWebRequest.CookieContainer.Add(cookieCredentials.Cookies);
			}
			return new Authorization("");
		}
		return null;
	}

	public Authorization Authenticate(string challenge, WebRequest irequest, ICredentials icredentials)
	{
		if (!(irequest is HttpWebRequest))
		{
			return null;
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)irequest;
		httpWebRequest.CookieContainer = new CookieContainer();
		if (icredentials is CredentialCache)
		{
			ICredentials credential = icredentials.GetCredential(httpWebRequest.RequestUri, "CookieAuth");
			if (credential == null)
			{
				credential = icredentials.GetCredential(httpWebRequest.RequestUri, "FormsAuth");
			}
			if (credential == null)
			{
				return null;
			}
			icredentials = credential;
		}
		if (icredentials is CookieCredentials)
		{
			CookieCredentials cookieCredentials = (CookieCredentials)icredentials;
			CookieCollection cookieCollection = login(challenge, httpWebRequest, cookieCredentials);
			if (cookieCollection == null || cookieCollection.Count < 1)
			{
				return null;
			}
			if (cookieCredentials.Cookies == null)
			{
				cookieCredentials.Cookies = cookieCollection;
			}
			else if (cookieCollection != cookieCredentials.Cookies)
			{
				foreach (Cookie item in cookieCollection)
				{
					cookieCredentials.Cookies.Add(item);
				}
			}
			if (httpWebRequest.CookieContainer == null)
			{
				httpWebRequest.CookieContainer = new CookieContainer();
			}
			if (cookieCredentials.Cookies != null)
			{
				httpWebRequest.CookieContainer.Add(cookieCredentials.Cookies);
			}
			return new Authorization("");
		}
		return null;
	}

	protected virtual CookieCollection login(string challenge, HttpWebRequest request, ICredentials icredentials)
	{
		CookieCredentials cookieCredentials = (CookieCredentials)icredentials;
		return cookieCredentials.Cookies;
	}
}
