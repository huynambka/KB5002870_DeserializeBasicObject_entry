using System;
using System.Net;
using System.Web.Services.Protocols;
using Microsoft.SharePoint.Client;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
public interface IAuthenticationManager
{
	AuthenticationType AuthenticationType { get; }

	bool IsAuthenticated { get; }

	string SiteUrl { get; }

	bool UsingDefaultWinCredentials { get; }

	event EventHandler<EventArgs> AuthenticationInfoChanged;

	bool Authenticate(string siteUrl);

	bool Authenticate(Uri siteUri);

	void AuthenticateWebService(SoapHttpClientProtocol webService);

	void AuthenticateWebService(SoapHttpClientProtocol webService, string siteUrl);

	void AuthenticateWebService(SoapHttpClientProtocol webService, Uri siteUri);

	bool ClearCookies();

	void Disconnect();

	ClientContext GetAuthenticatedClientContext(string siteUrl);

	ClientContext GetAuthenticatedClientContext(Uri siteUri);

	ClientContext GetAuthenticatedClientContext(Uri siteUrl, bool overrideUrl);

	string GetAuthenticatedUserName();

	HttpWebRequest GetAuthenticatedWebRequest(string siteUrl);

	HttpWebRequest GetAuthenticatedWebRequest(Uri siteUri);

	string GetWebBrowserAdditionalHeaders();

	void SetCookies();
}
