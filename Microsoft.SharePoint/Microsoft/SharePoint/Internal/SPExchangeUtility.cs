using System;
using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200204B RID: 8267
	internal static class SPExchangeUtility
	{
		// Token: 0x06014574 RID: 83316 RVA: 0x007DF05C File Offset: 0x007DD25C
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
						ULS.SendTraceTag(24498191U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "SPExchangeUtility.CreateWebRequest: Exchange domain is not configured in the web application.");
						throw new InvalidOperationException();
					}
					UriBuilder uriBuilder = new UriBuilder
					{
						Scheme = Uri.UriSchemeHttps,
						Host = text,
						Path = path
					};
					ULS.SendTraceTag(24498192U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPExchangeUtility.CreateWebRequest: Creating Webrequest for exchange endpoint");
					webRequest = WebRequest.Create(uriBuilder.Uri);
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
				ULS.SendTraceTag(24498193U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPExchangeUtility.CreateWebRequest: Exception while creating WebRequest {0}", new object[] { ex.ToString() });
				throw;
			}
			return webRequest;
		}

		// Token: 0x06014575 RID: 83317 RVA: 0x007DF180 File Offset: 0x007DD380
		public static ICredentials GetSPCredentialForUser(SPUserToken userToken, string scopes)
		{
			ULS.SendTraceTag(24498194U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPExchangeUtility.GetCredentialForUser: Generating the token for the Auth for exchange endpoint");
			ICredentials credentials = null;
			try
			{
				SPServiceContext spserviceContext = SPServiceContext.Current;
				string text;
				if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(spserviceContext, out text))
				{
					text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(spserviceContext);
				}
				SPIdentityContext spidentityContext = SPIdentityContext.Create(userToken);
				credentials = SPOAuth2BearerCredentials.CreateESTSCredential(spidentityContext, scopes, text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24498195U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPExchangeUtility.GetSPCredentialForUser: Exception while getting OAuth token for user: {0}", new object[] { ex.ToString() });
				throw;
			}
			return credentials;
		}

		// Token: 0x06014576 RID: 83318 RVA: 0x007DF218 File Offset: 0x007DD418
		public static string GetWebHeadersString(WebHeaderCollection headers)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (headers != null)
			{
				foreach (string text in headers.AllKeys)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{{{0}:{1}}}", new object[]
					{
						text,
						headers[text]
					});
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400D4FE RID: 54526
		private const int DefaultRequestTimeOutInMS = 3000;

		// Token: 0x0400D4FF RID: 54527
		private const string DefaultContentType = "application/json;odata.metadata=none";
	}
}
