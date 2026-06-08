using System;
using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.Internal;

internal static class SPExchangeUtility
{
	private const int DefaultRequestTimeOutInMS = 3000;

	private const string DefaultContentType = "application/json;odata.metadata=none";

	public static WebRequest CreateWebRequest(string requestMethod, ICredentials credentials, string path)
	{
		WebRequest webRequest = null;
		try
		{
			if (SPContext.Current != null)
			{
				string text = SPContext.Current.Site.WebApplication.Properties["ExchangeAutodiscoverDomain"] as string;
				if (string.IsNullOrWhiteSpace(text))
				{
					ULS.SendTraceTag(24498191u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "SPExchangeUtility.CreateWebRequest: Exchange domain is not configured in the web application.");
					throw new InvalidOperationException();
				}
				UriBuilder uriBuilder = new UriBuilder();
				uriBuilder.Scheme = Uri.UriSchemeHttps;
				uriBuilder.Host = text;
				uriBuilder.Path = path;
				UriBuilder uriBuilder2 = uriBuilder;
				ULS.SendTraceTag(24498192u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPExchangeUtility.CreateWebRequest: Creating Webrequest for exchange endpoint");
				webRequest = WebRequest.Create(uriBuilder2.Uri);
				webRequest.Method = requestMethod;
				webRequest.Timeout = 3000;
				webRequest.ContentType = "application/json;odata.metadata=none";
				webRequest.Credentials = credentials;
				webRequest.PreAuthenticate = true;
				webRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24498193u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPExchangeUtility.CreateWebRequest: Exception while creating WebRequest {0}", ex.ToString());
			throw;
		}
		return webRequest;
	}

	public static ICredentials GetSPCredentialForUser(SPUserToken userToken, string scopes)
	{
		ULS.SendTraceTag(24498194u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPExchangeUtility.GetCredentialForUser: Generating the token for the Auth for exchange endpoint");
		ICredentials credentials = null;
		try
		{
			SPServiceContext current = SPServiceContext.Current;
			if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(current, out var authenticationRealm))
			{
				authenticationRealm = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(current);
			}
			SPIdentityContext identity = SPIdentityContext.Create(userToken);
			return SPOAuth2BearerCredentials.CreateESTSCredential(identity, scopes, authenticationRealm);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24498195u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPExchangeUtility.GetSPCredentialForUser: Exception while getting OAuth token for user: {0}", ex.ToString());
			throw;
		}
	}

	public static string GetWebHeadersString(WebHeaderCollection headers)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (headers != null)
		{
			string[] allKeys = headers.AllKeys;
			foreach (string text in allKeys)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{{{0}:{1}}}", new object[2]
				{
					text,
					headers[text]
				});
			}
		}
		return stringBuilder.ToString();
	}
}
