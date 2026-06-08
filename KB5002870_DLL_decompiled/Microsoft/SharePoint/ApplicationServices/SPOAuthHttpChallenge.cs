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

namespace Microsoft.SharePoint.ApplicationServices;

internal class SPOAuthHttpChallenge
{
	internal class SPOAuthHttpChallengeConstants
	{
		public const string RealmBearerHeader = "realm";

		public const string ClientIdBearerHeader = "client_id";

		public const string TrustedIssuersBearerHeader = "trusted_issuers";

		public const string AuthorizationUriHeader = "authorization_uri";

		public const string CookieUriHeader = "cookie_uri";

		public const string NullBearerHeaderValue = "null";

		public const string RealmAuthorizationEndPointTemplate = "/{0}/";

		public const string CommonRealmValue = "common";
	}

	private List<string> m_TrustedIssuers;

	private static readonly Guid CookieUriEncodingKillSwitch = new Guid("a0d28f01-d32e-46c5-80df-a5e15427afd8");

	public string ClientId { get; set; }

	public string Realm { get; set; }

	public Uri AuthorizationEndPoint { get; set; }

	public Uri CookieEndPoint { get; set; }

	public List<string> TrustedIssuers
	{
		get
		{
			if (m_TrustedIssuers == null)
			{
				m_TrustedIssuers = new List<string>();
			}
			return m_TrustedIssuers;
		}
	}

	public static SPOAuthHttpChallenge Local => CreateOAuthHttpChallengeForCurrentContext();

	private SPOAuthHttpChallenge()
	{
	}

	public static void SetOAuthChallenge(HttpResponse httpResponse)
	{
		if (httpResponse == null)
		{
			throw new ArgumentNullException("httpResponse");
		}
		httpResponse.StatusCode = 401;
		string text = Local.ToString();
		ULS.SendTraceTag(1951746u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Setting WWW-Authenticate header to:{0}", text);
		bool isSPO = SPGlobal.GetIsSPO(defaultValue: true);
		if (!isSPO)
		{
			ULS.SendTraceTag(7090432u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Adding OAuth WWW-Authenticate challenge without clearing others.");
			HttpHeaderOverrideHelper.AddWWWAuthenticateHeader(text);
		}
		else if (isSPO)
		{
			ULS.SendTraceTag(7090434u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Adding OAuth WWW-Authenticate challenge and clearing others.");
			HttpHeaderOverrideHelper.ClearWWWAuthenticateHeader();
			HttpHeaderOverrideHelper.AddWWWAuthenticateHeader(text);
		}
		else
		{
			ULS.SendTraceTag(7090435u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: Adding OAuth WWW-Authenticate challenge and clearing others.");
			HttpHeaderOverrideHelper.AddWWWAuthenticateHeader(text);
		}
	}

	public override string ToString()
	{
		return EncodeBearerChallenge();
	}

	private static SPOAuthHttpChallenge CreateOAuthHttpChallengeForCurrentContext()
	{
		SPOAuthHttpChallenge sPOAuthHttpChallenge = new SPOAuthHttpChallenge();
		sPOAuthHttpChallenge.ClientId = SPApplicationPrincipalName.SharePointApplicationName;
		sPOAuthHttpChallenge.Realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		foreach (SPTrustedSecurityTokenService trustedSecurityTokenService in localOrThrow.TrustedSecurityTokenServices)
		{
			if (!string.IsNullOrWhiteSpace(trustedSecurityTokenService.RegisteredIssuerName))
			{
				sPOAuthHttpChallenge.TrustedIssuers.Add(trustedSecurityTokenService.RegisteredIssuerName);
			}
		}
		sPOAuthHttpChallenge.TrustedIssuers.Add(localOrThrow.NameIdentifier);
		sPOAuthHttpChallenge.AuthorizationEndPoint = GetAuthorizationEndPoint(sPOAuthHttpChallenge.Realm);
		sPOAuthHttpChallenge.CookieEndPoint = GetCookieEndPoint();
		return sPOAuthHttpChallenge;
	}

	private static Uri GetAuthorizationEndPoint(string realm)
	{
		Uri result = null;
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		SPTrustedSecurityTokenService defaultTrustedSecurityTokenIssuer = localOrThrow.DefaultTrustedSecurityTokenIssuer;
		Uri uri = null;
		string text = null;
		if (null != defaultTrustedSecurityTokenIssuer && null != (uri = defaultTrustedSecurityTokenIssuer.AuthorizationEndPointUri))
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenReturnTenantUriInAuthorizationUri) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenFeatureVersionHeader))
			{
				if (!string.IsNullOrWhiteSpace(text = uri.OriginalString))
				{
					try
					{
						if (HttpContext.Current != null && HttpContext.Current.Request != null && SPOAuthNativeClientAuthenticationService.IsCurrentAppRequestSupportTenantURI(HttpContext.Current.Request))
						{
							string oldValue = string.Format(CultureInfo.InvariantCulture, "/{0}/", new object[1] { "common" });
							string newValue = string.Format(CultureInfo.InvariantCulture, "/{0}/", new object[1] { realm });
							text = text.Replace(oldValue, newValue);
							Uri result2 = null;
							if (Uri.TryCreate(text, UriKind.Absolute, out result2))
							{
								ULS.SendTraceTag(6946816u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Successfully created tenant authorization uri: '{0}'.", result2);
								result = result2;
							}
							else
							{
								ULS.SendTraceTag(6946817u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: Couldn't parse formed tenant authorization uri string into a valid Uri. Original String: '{0}', Formed String: '{1}'. Reverting to common endpoint", uri, text);
								result = uri;
							}
						}
						else
						{
							ULS.SendTraceTag(6946818u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: Client doesn't support TenantURI, returning CommonURI in Authorization End Point.");
							result = uri;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6349273u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: Exception setting authorizationUri. Ex: {0}", ex);
						result = uri;
					}
				}
				else
				{
					ULS.SendTraceTag(6349274u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: AuthorizationEndPoint is not null but Uri.OriginalString is.");
					result = uri;
				}
			}
			else
			{
				ULS.SendTraceTag(6946819u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPOAuthHttpChallenge: SPServer doesn't enable TenantURI, returning CommonURI in Authorization End Point.");
				result = uri;
			}
		}
		return result;
	}

	private static Uri GetCookieEndPoint()
	{
		Uri result = null;
		if (null != SPAlternateUrl.ContextUri && HttpContext.Current != null && HttpContext.Current.Request != null && SPOAuthNativeClientAuthenticationService.RequestRequiresCookieEndPoint(HttpContext.Current.Request))
		{
			result = SPOAuthNativeClientAuthenticationService.EndPointsForCurrentRequestOrThrow.CookieUri;
		}
		return result;
	}

	private string EncodeBearerChallenge()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} ", "Bearer");
		AppendRealm(stringBuilder);
		AppendSeparator(stringBuilder);
		AppendClientId(stringBuilder);
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		if (localOrThrow.HybridStsSelectionEnabled)
		{
			AppendSeparator(stringBuilder);
			AppendTrustedIssuers(stringBuilder);
		}
		if (null != AuthorizationEndPoint)
		{
			AppendSeparator(stringBuilder);
			AppendAuthorizationUri(stringBuilder);
		}
		if (null != CookieEndPoint)
		{
			AppendSeparator(stringBuilder);
			AppendCookieEndPoint(stringBuilder);
		}
		return stringBuilder.ToString();
	}

	private void AppendCookieEndPoint(StringBuilder bearerChallenge)
	{
		if (!SPKillSwitch.IsActivated(CookieUriEncodingKillSwitch, "05/18/2017", "POP_AuthZen_OAuthBearerChallenge"))
		{
			bearerChallenge.AppendFormat("{0}={1}", "cookie_uri", EncodeForBearerChallenge(CookieEndPoint.AbsoluteUri));
		}
		else
		{
			bearerChallenge.AppendFormat("{0}={1}", "cookie_uri", EncodeForBearerChallenge(CookieEndPoint.ToString()));
		}
	}

	private void AppendSeparator(StringBuilder bearerChallenge)
	{
		bearerChallenge.Append(',');
	}

	private void AppendAuthorizationUri(StringBuilder bearerChallenge)
	{
		bearerChallenge.AppendFormat("{0}={1}", "authorization_uri", EncodeForBearerChallenge(AuthorizationEndPoint.ToString()));
	}

	private void AppendRealm(StringBuilder bearerChallenge)
	{
		bearerChallenge.AppendFormat("{0}={1}", "realm", EncodeForBearerChallenge(Realm));
	}

	private void AppendClientId(StringBuilder bearerChallenge)
	{
		bearerChallenge.AppendFormat("{0}={1}", "client_id", EncodeForBearerChallenge(ClientId));
	}

	private void AppendTrustedIssuers(StringBuilder bearerChallenge)
	{
		bearerChallenge.AppendFormat("{0}=", "trusted_issuers");
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string trustedIssuer in TrustedIssuers)
		{
			if (flag)
			{
				stringBuilder.AppendFormat("{0}", trustedIssuer);
				flag = false;
			}
			else
			{
				stringBuilder.AppendFormat(",{0}", trustedIssuer);
			}
		}
		if (stringBuilder.Length == 0)
		{
			ULS.SendTraceTag(1951747u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthHttpChallenge: TrustedIssuers list is empty.");
			stringBuilder.Append("null");
		}
		bearerChallenge.Append(EncodeForBearerChallenge(stringBuilder.ToString()));
	}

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
		return "\"" + stringToEncode.Trim('"') + "\"";
	}
}
