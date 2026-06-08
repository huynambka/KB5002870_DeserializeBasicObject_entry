using System;
using System.Net;
using System.Security.Permissions;
using Microsoft.IdentityModel.S2S.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class OAuth2BearerCredentials : ICredentials
{
	internal Guid CorrelationId { get; private set; }

	public bool IsMultiTenantUrl { get; set; }

	static OAuth2BearerCredentials()
	{
		AuthenticationManager.Register(new OAuth2BearerAuthenticationModule());
	}

	internal OAuth2BearerCredentials()
	{
		CorrelationId = ULS.CorrelationGetVisibleID();
		IsMultiTenantUrl = true;
	}

	internal Authorization Authenticate(HttpAuthenticationChallenge[] challenges, WebRequest webRequest)
	{
		if (challenges == null)
		{
			throw new ArgumentNullException("challenges");
		}
		if (webRequest == null)
		{
			throw new ArgumentNullException("webRequest");
		}
		string bearerToken = GetBearerToken(challenges, webRequest);
		if (bearerToken == null)
		{
			return null;
		}
		string token = OAuth2ProtectedResourceUtility.WriteAuthorizationHeader(bearerToken);
		if (webRequest.Headers != null && string.IsNullOrEmpty(webRequest.Headers["client-request-id"]))
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			webRequest.Headers.Add("client-request-id", guid.ToString());
		}
		return new Authorization(token, finished: true);
	}

	internal abstract string GetBearerToken(HttpAuthenticationChallenge[] challenges, WebRequest webRequest);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public NetworkCredential GetCredential(Uri uri, string authType)
	{
		return null;
	}
}
