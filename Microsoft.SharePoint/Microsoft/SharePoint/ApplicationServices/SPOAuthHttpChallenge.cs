using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001006 RID: 4102
	internal class SPOAuthHttpChallenge
	{
		// Token: 0x0600A673 RID: 42611 RVA: 0x0043992F File Offset: 0x00437B2F
		private SPOAuthHttpChallenge()
		{
		}

		// Token: 0x17003293 RID: 12947
		// (get) Token: 0x0600A674 RID: 42612 RVA: 0x00439937 File Offset: 0x00437B37
		// (set) Token: 0x0600A675 RID: 42613 RVA: 0x0043993F File Offset: 0x00437B3F
		public string ClientId { get; set; }

		// Token: 0x17003294 RID: 12948
		// (get) Token: 0x0600A676 RID: 42614 RVA: 0x00439948 File Offset: 0x00437B48
		// (set) Token: 0x0600A677 RID: 42615 RVA: 0x00439950 File Offset: 0x00437B50
		public string Realm { get; set; }

		// Token: 0x17003295 RID: 12949
		// (get) Token: 0x0600A678 RID: 42616 RVA: 0x00439959 File Offset: 0x00437B59
		// (set) Token: 0x0600A679 RID: 42617 RVA: 0x00439961 File Offset: 0x00437B61
		public Uri AuthorizationEndPoint { get; set; }

		// Token: 0x17003296 RID: 12950
		// (get) Token: 0x0600A67A RID: 42618 RVA: 0x0043996A File Offset: 0x00437B6A
		// (set) Token: 0x0600A67B RID: 42619 RVA: 0x00439972 File Offset: 0x00437B72
		public Uri CookieEndPoint { get; set; }

		// Token: 0x17003297 RID: 12951
		// (get) Token: 0x0600A67C RID: 42620 RVA: 0x0043997B File Offset: 0x00437B7B
		public List<string> TrustedIssuers
		{
			get
			{
				if (this.m_TrustedIssuers == null)
				{
					this.m_TrustedIssuers = new List<string>();
				}
				return this.m_TrustedIssuers;
			}
		}

		// Token: 0x17003298 RID: 12952
		// (get) Token: 0x0600A67D RID: 42621 RVA: 0x00439996 File Offset: 0x00437B96
		public static SPOAuthHttpChallenge Local
		{
			get
			{
				return SPOAuthHttpChallenge.CreateOAuthHttpChallengeForCurrentContext();
			}
		}

		// Token: 0x0600A67E RID: 42622 RVA: 0x004399A0 File Offset: 0x00437BA0
		public static void SetOAuthChallenge(HttpResponse httpResponse)
		{
			if (httpResponse == null)
			{
				throw new ArgumentNullException("httpResponse");
			}
			httpResponse.StatusCode = 401;
			string text = SPOAuthHttpChallenge.Local.ToString();
			ULS.SendTraceTag(1951746U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Setting WWW-Authenticate header to:{0}", new object[] { text });
			bool isSPO = SPGlobal.GetIsSPO(true);
			if (!isSPO)
			{
				ULS.SendTraceTag(7090432U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Adding OAuth WWW-Authenticate challenge without clearing others.");
				HttpHeaderOverrideHelper.AddWWWAuthenticateHeader(text);
				return;
			}
			if (isSPO)
			{
				ULS.SendTraceTag(7090434U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Adding OAuth WWW-Authenticate challenge and clearing others.");
				HttpHeaderOverrideHelper.ClearWWWAuthenticateHeader();
				HttpHeaderOverrideHelper.AddWWWAuthenticateHeader(text);
				return;
			}
			ULS.SendTraceTag(7090435U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: Adding OAuth WWW-Authenticate challenge and clearing others.");
			HttpHeaderOverrideHelper.AddWWWAuthenticateHeader(text);
		}

		// Token: 0x0600A67F RID: 42623 RVA: 0x00439A5B File Offset: 0x00437C5B
		public override string ToString()
		{
			return this.EncodeBearerChallenge();
		}

		// Token: 0x0600A680 RID: 42624 RVA: 0x00439A64 File Offset: 0x00437C64
		private static SPOAuthHttpChallenge CreateOAuthHttpChallengeForCurrentContext()
		{
			SPOAuthHttpChallenge spoauthHttpChallenge = new SPOAuthHttpChallenge();
			spoauthHttpChallenge.ClientId = SPApplicationPrincipalName.SharePointApplicationName;
			spoauthHttpChallenge.Realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			foreach (SPTrustedSecurityTokenService sptrustedSecurityTokenService in localOrThrow.TrustedSecurityTokenServices)
			{
				if (!string.IsNullOrWhiteSpace(sptrustedSecurityTokenService.RegisteredIssuerName))
				{
					spoauthHttpChallenge.TrustedIssuers.Add(sptrustedSecurityTokenService.RegisteredIssuerName);
				}
			}
			spoauthHttpChallenge.TrustedIssuers.Add(localOrThrow.NameIdentifier);
			spoauthHttpChallenge.AuthorizationEndPoint = SPOAuthHttpChallenge.GetAuthorizationEndPoint(spoauthHttpChallenge.Realm);
			spoauthHttpChallenge.CookieEndPoint = SPOAuthHttpChallenge.GetCookieEndPoint();
			return spoauthHttpChallenge;
		}

		// Token: 0x0600A681 RID: 42625 RVA: 0x00439B20 File Offset: 0x00437D20
		private static Uri GetAuthorizationEndPoint(string realm)
		{
			Uri uri = null;
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			SPTrustedSecurityTokenService defaultTrustedSecurityTokenIssuer = localOrThrow.DefaultTrustedSecurityTokenIssuer;
			Uri uri2 = null;
			if (null != defaultTrustedSecurityTokenIssuer && null != (uri2 = defaultTrustedSecurityTokenIssuer.AuthorizationEndPointUri))
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenReturnTenantUriInAuthorizationUri) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenFeatureVersionHeader))
				{
					string text;
					if (!string.IsNullOrWhiteSpace(text = uri2.OriginalString))
					{
						try
						{
							if (HttpContext.Current != null && HttpContext.Current.Request != null && SPOAuthNativeClientAuthenticationService.IsCurrentAppRequestSupportTenantURI(HttpContext.Current.Request))
							{
								string text2 = string.Format(CultureInfo.InvariantCulture, "/{0}/", new object[] { "common" });
								string text3 = string.Format(CultureInfo.InvariantCulture, "/{0}/", new object[] { realm });
								text = text.Replace(text2, text3);
								Uri uri3 = null;
								if (Uri.TryCreate(text, UriKind.Absolute, out uri3))
								{
									ULS.SendTraceTag(6946816U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Successfully created tenant authorization uri: '{0}'.", new object[] { uri3 });
									uri = uri3;
								}
								else
								{
									ULS.SendTraceTag(6946817U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: Couldn't parse formed tenant authorization uri string into a valid Uri. Original String: '{0}', Formed String: '{1}'. Reverting to common endpoint", new object[] { uri2, text });
									uri = uri2;
								}
							}
							else
							{
								ULS.SendTraceTag(6946818U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Client doesn't support TenantURI, returning CommonURI in Authorization End Point.");
								uri = uri2;
							}
							return uri;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(6349273U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: Exception setting authorizationUri. Ex: {0}", new object[] { ex });
							return uri2;
						}
					}
					ULS.SendTraceTag(6349274U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: AuthorizationEndPoint is not null but Uri.OriginalString is.");
					uri = uri2;
				}
				else
				{
					ULS.SendTraceTag(6946819U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: SPServer doesn't enable TenantURI, returning CommonURI in Authorization End Point.");
					uri = uri2;
				}
			}
			return uri;
		}

		// Token: 0x0600A682 RID: 42626 RVA: 0x00439D10 File Offset: 0x00437F10
		private static Uri GetCookieEndPoint()
		{
			Uri uri = null;
			if (null != SPAlternateUrl.ContextUri && HttpContext.Current != null && HttpContext.Current.Request != null && SPOAuthNativeClientAuthenticationService.RequestRequiresCookieEndPoint(HttpContext.Current.Request))
			{
				uri = SPOAuthNativeClientAuthenticationService.EndPointsForCurrentRequestOrThrow.CookieUri;
			}
			return uri;
		}

		// Token: 0x0600A683 RID: 42627 RVA: 0x00439D5C File Offset: 0x00437F5C
		private string EncodeBearerChallenge()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0} ", "Bearer");
			this.AppendRealm(stringBuilder);
			this.AppendSeparator(stringBuilder);
			this.AppendClientId(stringBuilder);
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			if (localOrThrow.HybridStsSelectionEnabled)
			{
				this.AppendSeparator(stringBuilder);
				this.AppendTrustedIssuers(stringBuilder);
			}
			if (null != this.AuthorizationEndPoint)
			{
				this.AppendSeparator(stringBuilder);
				this.AppendAuthorizationUri(stringBuilder);
			}
			if (null != this.CookieEndPoint)
			{
				this.AppendSeparator(stringBuilder);
				this.AppendCookieEndPoint(stringBuilder);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600A684 RID: 42628 RVA: 0x00439DF0 File Offset: 0x00437FF0
		private void AppendCookieEndPoint(StringBuilder bearerChallenge)
		{
			if (!SPKillSwitch.IsActivated(SPOAuthHttpChallenge.CookieUriEncodingKillSwitch, "05/18/2017", "POP_AuthZen_OAuthBearerChallenge"))
			{
				bearerChallenge.AppendFormat("{0}={1}", "cookie_uri", SPOAuthHttpChallenge.EncodeForBearerChallenge(this.CookieEndPoint.AbsoluteUri));
				return;
			}
			bearerChallenge.AppendFormat("{0}={1}", "cookie_uri", SPOAuthHttpChallenge.EncodeForBearerChallenge(this.CookieEndPoint.ToString()));
		}

		// Token: 0x0600A685 RID: 42629 RVA: 0x00439E56 File Offset: 0x00438056
		private void AppendSeparator(StringBuilder bearerChallenge)
		{
			bearerChallenge.Append(',');
		}

		// Token: 0x0600A686 RID: 42630 RVA: 0x00439E61 File Offset: 0x00438061
		private void AppendAuthorizationUri(StringBuilder bearerChallenge)
		{
			bearerChallenge.AppendFormat("{0}={1}", "authorization_uri", SPOAuthHttpChallenge.EncodeForBearerChallenge(this.AuthorizationEndPoint.ToString()));
		}

		// Token: 0x0600A687 RID: 42631 RVA: 0x00439E84 File Offset: 0x00438084
		private void AppendRealm(StringBuilder bearerChallenge)
		{
			bearerChallenge.AppendFormat("{0}={1}", "realm", SPOAuthHttpChallenge.EncodeForBearerChallenge(this.Realm));
		}

		// Token: 0x0600A688 RID: 42632 RVA: 0x00439EA2 File Offset: 0x004380A2
		private void AppendClientId(StringBuilder bearerChallenge)
		{
			bearerChallenge.AppendFormat("{0}={1}", "client_id", SPOAuthHttpChallenge.EncodeForBearerChallenge(this.ClientId));
		}

		// Token: 0x0600A689 RID: 42633 RVA: 0x00439EC0 File Offset: 0x004380C0
		private void AppendTrustedIssuers(StringBuilder bearerChallenge)
		{
			bearerChallenge.AppendFormat("{0}=", "trusted_issuers");
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in this.TrustedIssuers)
			{
				if (flag)
				{
					stringBuilder.AppendFormat("{0}", text);
					flag = false;
				}
				else
				{
					stringBuilder.AppendFormat(",{0}", text);
				}
			}
			if (stringBuilder.Length == 0)
			{
				ULS.SendTraceTag(1951747U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: TrustedIssuers list is empty.");
				stringBuilder.Append("null");
			}
			bearerChallenge.Append(SPOAuthHttpChallenge.EncodeForBearerChallenge(stringBuilder.ToString()));
		}

		// Token: 0x0600A68A RID: 42634 RVA: 0x00439F84 File Offset: 0x00438184
		internal static string EncodeForBearerChallenge(string stringToEncode)
		{
			if (stringToEncode == null)
			{
				throw new ArgumentNullException("stringToEncode");
			}
			if (string.IsNullOrWhiteSpace(stringToEncode))
			{
				throw new ArgumentException(null, "stringToEncode");
			}
			return "\"" + stringToEncode.Trim(new char[] { '"' }) + "\"";
		}

		// Token: 0x04005FFD RID: 24573
		private List<string> m_TrustedIssuers;

		// Token: 0x04005FFE RID: 24574
		private static readonly Guid CookieUriEncodingKillSwitch = new Guid("a0d28f01-d32e-46c5-80df-a5e15427afd8");

		// Token: 0x02001007 RID: 4103
		internal class SPOAuthHttpChallengeConstants
		{
			// Token: 0x04006003 RID: 24579
			public const string RealmBearerHeader = "realm";

			// Token: 0x04006004 RID: 24580
			public const string ClientIdBearerHeader = "client_id";

			// Token: 0x04006005 RID: 24581
			public const string TrustedIssuersBearerHeader = "trusted_issuers";

			// Token: 0x04006006 RID: 24582
			public const string AuthorizationUriHeader = "authorization_uri";

			// Token: 0x04006007 RID: 24583
			public const string CookieUriHeader = "cookie_uri";

			// Token: 0x04006008 RID: 24584
			public const string NullBearerHeaderValue = "null";

			// Token: 0x04006009 RID: 24585
			public const string RealmAuthorizationEndPointTemplate = "/{0}/";

			// Token: 0x0400600A RID: 24586
			public const string CommonRealmValue = "common";
		}
	}
}
