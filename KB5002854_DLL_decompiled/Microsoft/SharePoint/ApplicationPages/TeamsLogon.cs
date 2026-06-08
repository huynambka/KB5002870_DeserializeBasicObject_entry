using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TeamsLogon : UnsecuredLayoutsPageBase
{
	private static readonly Guid KillPage = new Guid("0AE86411-583C-4A7F-84BD-35451C744664");

	protected override bool AllowAnonymousAccess => true;

	private Uri SiteCollectionUri
	{
		get
		{
			string text = HttpContext.Current.Request.Url.AbsoluteUri.ToLowerInvariant();
			int num = text.IndexOf("_layouts");
			if (num > 1)
			{
				return new Uri(text.Substring(0));
			}
			ULS.SendTraceTag(36234506u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "TeamsNoCk:OnLoad(): Unable to find layouts relative path", new object[1] { text });
			throw new InvalidOperationException();
		}
	}

	private string AuthToken
	{
		get
		{
			string text = HttpContext.Current.Request.QueryString["auth_token"];
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(36234507u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "TeamsNoCk:OnLoad(): No auth token provided");
				throw new InvalidOperationException();
			}
			return text;
		}
	}

	private Uri DestinationUri
	{
		get
		{
			HttpRequest request = HttpContext.Current.Request;
			string text = request.QueryString["dest"];
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentOutOfRangeException("dest");
			}
			Uri uri = new Uri(SiteCollectionUri, text);
			if (string.CompareOrdinal(uri.Authority, request.Url.Authority) != 0)
			{
				ULS.SendTraceTag(36234508u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "TeamsNoCk:OnLoad():Incoming destination url '{0}' does not belong to the current site '{1}'", new object[2] { uri.AbsoluteUri, request.Url });
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(36234509u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "TeamsNoCk:OnLoad(): destination uri is : '{0}'", new object[2] { uri.AbsoluteUri, request.Url });
			return uri;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!SPKillSwitch.IsActivated(KillPage, "2/13/2018", "Stop rendering this page"))
		{
			((UnsecuredLayoutsPageBase)this).OnLoad(e);
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null && local.ServerDebugFlags.Contains(53018))
			{
				CookieContainer cookieForToken = GetCookieForToken();
				RedirectWithCookies(cookieForToken);
			}
		}
	}

	private CookieContainer GetCookieForToken()
	{
		_ = HttpContext.Current.Request.Url;
		Uri uri = new Uri(SiteCollectionUri, "/_api/SP.OAuth.NativeClient/Authenticate");
		string authToken = AuthToken;
		CookieContainer cookieContainer = new CookieContainer();
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.AllowAutoRedirect = true;
		httpClientHandler.UseCookies = true;
		httpClientHandler.CookieContainer = cookieContainer;
		HttpClientHandler handler = httpClientHandler;
		HttpClient httpClient = new HttpClient(handler);
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
		HttpContent httpContent = new StringContent("{}");
		httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
		HttpResponseMessage result = httpClient.PostAsync(uri.AbsoluteUri, httpContent).Result;
		if (result.StatusCode == HttpStatusCode.OK)
		{
			ULS.SendTraceTag(36234510u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "TeamsNoCk:OnLoad():Successfully obtained cookie from token");
			return cookieContainer;
		}
		ULS.SendTraceTag(36234511u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "TeamsNoCk:OnLoad():Unable to get the cookie  for auth token: Error code '{0}', auth token length: '{1}'", new object[2] { result.StatusCode, authToken.Length });
		string text;
		using (StreamReader streamReader = new StreamReader(result.Content.ReadAsStreamAsync().Result, Encoding.ASCII))
		{
			text = streamReader.ReadToEnd();
		}
		ULS.SendTraceTag(36234512u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "TeamsNoCk:OnLoad():Response from the auth request : {0}", new object[1] { text });
		throw new HttpException((int)result.StatusCode, text);
	}

	private void RedirectWithCookies(CookieContainer cookieContainerFromAuthRequest)
	{
		Uri destinationUri = DestinationUri;
		HttpResponse response = HttpContext.Current.Response;
		HttpRequest request = HttpContext.Current.Request;
		string authority = request.Url.Authority;
		CookieCollection cookies = cookieContainerFromAuthRequest.GetCookies(new Uri(request.Url.Scheme + "://" + authority));
		if (cookies == null)
		{
			ULS.SendTraceTag(36234513u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "TeamsNoCk:OnLoad(): Insufficient cookies found");
			throw new ArgumentNullException("cookies");
		}
		if (cookies["SPOIDCRL"] == null)
		{
			ULS.SendTraceTag(36234514u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "TeamsNoCk:OnLoad(): SPOIDCRL cookie not found");
			throw new ArgumentNullException("cookies:SPOIDCRL");
		}
		response.Cookies.Add(new HttpCookie(cookies["SPOIDCRL"].Name, cookies["SPOIDCRL"].Value));
		ULS.SendTraceTag(36234516u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "TeamsNoCk:OnLoad():Redirecting to '{0}'", new object[1] { destinationUri.AbsoluteUri });
		response.Redirect(destinationUri.AbsoluteUri);
	}
}
