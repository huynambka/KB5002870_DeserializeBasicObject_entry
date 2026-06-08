using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D43 RID: 7491
	internal sealed class OAuth2BearerAuthenticationModule : IAuthenticationModule
	{
		// Token: 0x060128A8 RID: 75944 RVA: 0x0071BCD1 File Offset: 0x00719ED1
		private static SPWeakReferenceMruCache<object, HttpAuthenticationChallenge[]> InitializePreAuthenticationCache()
		{
			return new SPWeakReferenceMruCache<object, HttpAuthenticationChallenge[]>("OAuth2PreAuthenticationCache", 500, 100000);
		}

		// Token: 0x060128A9 RID: 75945 RVA: 0x0071BCE7 File Offset: 0x00719EE7
		internal OAuth2BearerAuthenticationModule()
		{
		}

		// Token: 0x17005A06 RID: 23046
		// (get) Token: 0x060128AA RID: 75946 RVA: 0x0071BCEF File Offset: 0x00719EEF
		public string AuthenticationType
		{
			get
			{
				return "Bearer";
			}
		}

		// Token: 0x17005A07 RID: 23047
		// (get) Token: 0x060128AB RID: 75947 RVA: 0x0071BCF6 File Offset: 0x00719EF6
		public bool CanPreAuthenticate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060128AC RID: 75948 RVA: 0x0071BCFC File Offset: 0x00719EFC
		public Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials)
		{
			OAuth2BearerCredentials oauth2BearerCredentials = credentials as OAuth2BearerCredentials;
			if (oauth2BearerCredentials == null)
			{
				return null;
			}
			Authorization authorization2;
			using (OAuth2BearerAuthenticationModule.CreateDiagnosticsContext(oauth2BearerCredentials))
			{
				ULS.SendTraceTag(1591300U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Authenticating OAuth2 Bearer challenge.");
				using (new SPMonitoredScope("Authenticate OAuth2 Bearer challenge"))
				{
					Authorization authorization = null;
					try
					{
						authorization = this.InternalAuthenticate(challenge, request, oauth2BearerCredentials);
					}
					catch (Exception ex)
					{
						if (SPUtility.FIsFatalException(ex))
						{
							throw;
						}
						ULS.SendTraceTag(4542795U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Authenticating OAuth2 Bearer Challenge failed. Exception: {0}", new object[] { ex.ToString() });
					}
					authorization2 = authorization;
				}
			}
			return authorization2;
		}

		// Token: 0x060128AD RID: 75949 RVA: 0x0071BDCC File Offset: 0x00719FCC
		public Authorization PreAuthenticate(WebRequest request, ICredentials credentials)
		{
			OAuth2BearerCredentials oauth2BearerCredentials = credentials as OAuth2BearerCredentials;
			if (oauth2BearerCredentials == null)
			{
				return null;
			}
			Authorization authorization2;
			using (OAuth2BearerAuthenticationModule.CreateDiagnosticsContext(oauth2BearerCredentials))
			{
				ULS.SendTraceTag(1591301U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Pre-authenticating OAuth2 Bearer credentials.");
				using (new SPMonitoredScope("Pre-authenticate OAuth2 Bearer credentials"))
				{
					Authorization authorization = null;
					try
					{
						authorization = this.InternalAuthenticate(null, request, oauth2BearerCredentials);
					}
					catch (Exception ex)
					{
						if (SPUtility.FIsFatalException(ex))
						{
							throw;
						}
						ULS.SendTraceTag(4542796U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Pre-Authenticating OAuth2 Bearer Challenge failed. Exception: {0}", new object[] { ex.ToString() });
					}
					authorization2 = authorization;
				}
			}
			return authorization2;
		}

		// Token: 0x060128AE RID: 75950 RVA: 0x0071BE9C File Offset: 0x0071A09C
		private Authorization InternalAuthenticate(string challenge, WebRequest request, OAuth2BearerCredentials oauthCredentials)
		{
			if (request == null)
			{
				return null;
			}
			if (oauthCredentials == null)
			{
				return null;
			}
			ULS.SendTraceTag(5645466U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Authenticating using cached prefixes. Request: '{0}' Challenge: '{1}' Credentials: {2}", new object[] { request.RequestUri, challenge, oauthCredentials });
			return this.InternalAuthenticateUsingCachePrefix(challenge, request, oauthCredentials);
		}

		// Token: 0x060128AF RID: 75951 RVA: 0x0071BEEC File Offset: 0x0071A0EC
		private Authorization InternalAuthenticateUsingCachePrefix(string challenge, WebRequest request, OAuth2BearerCredentials oauthCredentials)
		{
			HttpAuthenticationChallenge[] array = null;
			if (request == null)
			{
				return null;
			}
			if (oauthCredentials == null)
			{
				return null;
			}
			if (null == request.RequestUri)
			{
				return null;
			}
			bool flag = SPKillSwitch.IsActivated(OAuth2BearerAuthenticationModule.OAuth401ChallengeKillSwitch, "10/16/2017", "SPPOP_401Challenge");
			if (challenge == null)
			{
				if (!flag && !oauthCredentials.IsMultiTenantUrl)
				{
					if (OAuth2BearerAuthenticationModule._PreAuthenticationCache.TryGetValue(request.RequestUri.Authority, out array))
					{
						ULS.SendTraceTag(25179155U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Found challenge in cache (via Authority lookup). Request: '{0}' Challenge: '{1}' Credentials: {2} Uri: {3}", new object[]
						{
							request.RequestUri,
							challenge,
							oauthCredentials,
							request.RequestUri.Authority
						});
					}
				}
				else
				{
					array = null;
					foreach (string text in this.GetPreAuthenticateRequestParts(request.RequestUri))
					{
						if (OAuth2BearerAuthenticationModule._PreAuthenticationCache.TryGetValue(text, out array))
						{
							ULS.SendTraceTag(5645468U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Found challenge in cache. Request: '{0}' Challenge: '{1}' Credentials: {2} Uri: {3}", new object[] { request.RequestUri, challenge, oauthCredentials, text });
							break;
						}
					}
				}
				if (array == null)
				{
					ULS.SendTraceTag(5645469U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Failed to find challenge in cache. Request: '{0}' Challenge: '{1}' Credentials: {2}", new object[] { request.RequestUri, challenge, oauthCredentials });
				}
			}
			else
			{
				HttpAuthenticationResponseHeader httpAuthenticationResponseHeader = HttpAuthenticationResponseHeader.Parse(challenge);
				if (httpAuthenticationResponseHeader != null)
				{
					array = httpAuthenticationResponseHeader.FindChallenges("Bearer").ToArray<HttpAuthenticationChallenge>();
				}
				if (array != null)
				{
					string[] preAuthenticateRequestParts2 = this.GetPreAuthenticateRequestParts(request.RequestUri);
					ULS.SendTraceTag(5645470U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Adding challenge to cache. Request: '{0}' Challenge: '{1}' Credentials: {2} Uri: {3}", new object[]
					{
						request.RequestUri,
						challenge,
						oauthCredentials,
						preAuthenticateRequestParts2[0]
					});
					if (!flag && !oauthCredentials.IsMultiTenantUrl)
					{
						OAuth2BearerAuthenticationModule._PreAuthenticationCache.Add(request.RequestUri.Authority, array, DateTime.UtcNow + TimeSpan.FromDays(1.0));
					}
					else
					{
						OAuth2BearerAuthenticationModule._PreAuthenticationCache.Add(preAuthenticateRequestParts2[0], array, DateTime.UtcNow + TimeSpan.FromDays(1.0));
					}
				}
			}
			if (array == null)
			{
				ULS.SendTraceTag(5645471U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "No challenge found in cache. Request: '{0}' Challenge: '{1}' Credentials: {2}", new object[] { request.RequestUri, challenge, oauthCredentials });
				return null;
			}
			Authorization authorization = oauthCredentials.Authenticate(array, request);
			if (authorization == null)
			{
				ULS.SendTraceTag(5645472U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "No authorization return for OAuth2 Bearer credentials. Request: '{0}' Challenge: '{1}' Credentials: {2}", new object[] { request.RequestUri, challenge, oauthCredentials });
			}
			return authorization;
		}

		// Token: 0x060128B0 RID: 75952 RVA: 0x0071C198 File Offset: 0x0071A398
		private string[] GetPreAuthenticateRequestParts(Uri uri)
		{
			string text = uri.GetComponents(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port, UriFormat.UriEscaped);
			Stack<string> stack = new Stack<string>(uri.Segments.Length);
			for (int i = 0; i < uri.Segments.Length; i++)
			{
				text += uri.Segments[i];
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
				stack.Push(text);
			}
			return stack.ToArray();
		}

		// Token: 0x060128B1 RID: 75953 RVA: 0x0071C208 File Offset: 0x0071A408
		private static SPAsyncThreadDiagnosticsContext CreateDiagnosticsContext(OAuth2BearerCredentials oauthCredentials)
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			Guid guid2 = ((oauthCredentials != null) ? oauthCredentials.CorrelationId : Guid.Empty);
			SPAsyncThreadDiagnosticsContext spasyncThreadDiagnosticsContext = null;
			if (guid.CompareTo(Guid.Empty) != 0 && guid.CompareTo(guid2) == 0)
			{
				ULS.SendTraceTag(6095758U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "CreateDiagnosticsContext: Correlation id from oauth credentials is already set, returning null.");
				return null;
			}
			try
			{
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
				if (!ULS.GetOverrideTraceLevel(ref ulstraceLevel))
				{
					ulstraceLevel = ULSTraceLevel.Unexpected;
				}
				Guid guid3 = Guid.Empty;
				if (guid2.CompareTo(Guid.Empty) != 0)
				{
					guid3 = guid2;
					ULS.SendTraceTag(6095759U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "CreateDiagnosticsContext: Correlation id '{0}' from oauth credentials will be used to create diagnostics context. Correlation id in current thread: {1}", new object[] { guid3, guid });
				}
				else if (guid.CompareTo(Guid.Empty) == 0)
				{
					guid3 = SPMonitoredScope.CreateUlsCorrelationId(false);
					ULS.SendTraceTag(6095760U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "CreateDiagnosticsContext: New correlation id '{0}' will be used to create diagnostics context.", new object[] { guid3 });
				}
				if (guid3.CompareTo(Guid.Empty) != 0)
				{
					ULS.SendTraceTag(6095761U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Creating SPAsyncThreadDiagnosticsContext with correlation id: '{0}'", new object[] { guid3 });
					spasyncThreadDiagnosticsContext = new SPAsyncThreadDiagnosticsContext(guid2, ulstraceLevel);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6095762U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Failed to create SPAsyncThreadDiagnosticsContext: {0}", new object[] { ex.ToString() });
			}
			return spasyncThreadDiagnosticsContext;
		}

		// Token: 0x0400C36F RID: 50031
		private static readonly SPWeakReferenceMruCache<object, HttpAuthenticationChallenge[]> _PreAuthenticationCache = OAuth2BearerAuthenticationModule.InitializePreAuthenticationCache();

		// Token: 0x0400C370 RID: 50032
		private static readonly Guid OAuth401ChallengeKillSwitch = new Guid("13756103-f777-4aa4-9cc6-be6be35f513b");
	}
}
