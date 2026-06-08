using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public static class SPIdentityProofTokenManager
{
	private static Guid InvariantToLower = new Guid("18086852-a3d1-4e7c-93b1-8b0f284b8700");

	private static readonly Guid HashedProofTokenSeed = new Guid("1c72c686-570f-4747-8f78-4af2cffd3156");

	private static Guid AddCorrelationIdInProofToken = new Guid("734e3dfb-477f-489c-a344-ec4e905fcc64");

	private static Guid AppPermission = new Guid("d6583bf1-5f75-4653-8f0a-ac84b7bbd204");

	private static Guid ProofTokenTypeClaimKillSwitch = new Guid("48279d87-4568-4a8e-9530-f5a2c1d9028d");

	private static Guid AppDisplayNameClaim = new Guid("d39d13cc-4750-4bc9-9824-74743cd59ffc");

	private static Guid ControlClaimsinLoopBackToken = new Guid("8a8b63fd-fe7e-4e8c-9ca2-eb0992e42748");

	public static string IssueIdentityProofTokenString(OAuth2EndpointIdentity endpoint, SPIdentityContext identityContext, SPProofTokenCacheItem proofToken)
	{
		if ((OAuth2EndpointIdentity)null == endpoint)
		{
			throw new ArgumentNullException("endpoint");
		}
		if (identityContext == null)
		{
			throw new ArgumentNullException("identityContext");
		}
		if (proofToken == null)
		{
			throw new ArgumentNullException("proofToken");
		}
		ULS.SendTraceTag(3536836u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Identity token using Proof token request. EndPoint: '{0}', IdentityContext: '{1}', ProofToken: '{2}'", new object[3] { endpoint, identityContext, proofToken });
		return CreateIdentityTokenString(((object)endpoint).ToString(), proofToken.SecurityKey, GetOutboundClaimsForExternal(identityContext), GetDefaultExpiry());
	}

	internal static string IssueIdentityProofTokenStringForSelf(OAuth2EndpointIdentity endpoint, SPIdentityContext identityContext, SPProofTokenCacheItem proofToken, SPOAuthTokenScenario scenario)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return IssueIdentityProofTokenStringForSelf(endpoint, identityContext, proofToken, null, GetDefaultExpiry(), scenario);
	}

	internal static string IssueIdentityProofTokenStringForSelf(OAuth2EndpointIdentity endpoint, SPIdentityContext identityContext, SPProofTokenCacheItem proofToken, string endPointUrl)
	{
		return IssueIdentityProofTokenStringForSelf(endpoint, identityContext, proofToken, endPointUrl, GetDefaultExpiry());
	}

	internal static string IssueIdentityProofTokenStringForSelf(OAuth2EndpointIdentity endpoint, SPIdentityContext identityContext, SPProofTokenCacheItem proofToken, string endPointUrl, DateTime expiry)
	{
		return IssueIdentityProofTokenStringForSelf(endpoint, identityContext, proofToken, endPointUrl, expiry, (SPOAuthTokenScenario)0);
	}

	internal static string IssueIdentityProofTokenStringForSelf(OAuth2EndpointIdentity endpoint, SPIdentityContext identityContext, SPProofTokenCacheItem proofToken, string endPointUrl, DateTime expiry, SPOAuthTokenScenario scenario)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		if ((OAuth2EndpointIdentity)null == endpoint)
		{
			throw new ArgumentNullException("endpoint");
		}
		if (identityContext == null)
		{
			throw new ArgumentNullException("identityContext");
		}
		if (proofToken == null)
		{
			throw new ArgumentNullException("proofToken");
		}
		if (proofToken.Expiry <= expiry)
		{
			throw new SecurityTokenExpiredException("Refresh Proof Token");
		}
		if (expiry < DateTime.UtcNow)
		{
			throw new ArgumentException("Expiry parameter is less than current datetime.");
		}
		SPAppRequestContext current = SPAppRequestContext.Current;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyProofToken) && current != null && current.IsAppOnlyRequest)
		{
			ULS.SendTraceTag(21845636u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Incoming context is AppOnly, Issue AppOnly Proof token.");
			return IssueAppOnlyIdentityProofTokenStringForSelf(endpoint, current.ClientId, proofToken, endPointUrl, expiry);
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppPlusUserProofToken) && current != null && !current.IsAppOnlyRequest)
		{
			ULS.SendTraceTag(23393163u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Incoming context is AppPlusUser, Issue AppPlusOnly Proof token.");
			return IssueAppPlusUserIdentityProofTokenStringForSelf(endpoint, identityContext, current.ClientId, proofToken, endPointUrl, expiry);
		}
		ULS.SendTraceTag(3536837u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Identity token using Proof token request. EndPoint: '{0}', IdentityContext: '{1}', ProofToken: '{2}'", new object[3] { endpoint, identityContext, proofToken });
		return CreateIdentityTokenString(((object)endpoint).ToString(), proofToken.SecurityKey, GetOutboundClaimsForLoopback(identityContext, endPointUrl, scenario, (SPOAuthProofTokenTypes)0), expiry);
	}

	internal static string IssueAppOnlyIdentityProofTokenStringForSelf(OAuth2EndpointIdentity endpoint, string appId, SPProofTokenCacheItem proofToken, string endPointUrl, DateTime expiry)
	{
		if ((OAuth2EndpointIdentity)null == endpoint)
		{
			throw new ArgumentNullException("endpoint");
		}
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (proofToken == null)
		{
			throw new ArgumentNullException("proofToken");
		}
		if (proofToken.Expiry <= expiry)
		{
			throw new SecurityTokenExpiredException("Refresh Proof Token");
		}
		if (expiry < DateTime.UtcNow)
		{
			throw new ArgumentException("Expiry parameter is less than current datetime.");
		}
		ULS.SendTraceTag(21377687u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Identity token using Proof token request. EndPoint: '{0}', ProofToken: '{1}' AppId: '{2}'", new object[3] { endpoint, proofToken, appId });
		return CreateIdentityTokenString(((object)endpoint).ToString(), proofToken.SecurityKey, GetOutboundClaimsForLoopback(null, endPointUrl, (SPOAuthTokenScenario)0, (SPOAuthProofTokenTypes)1, null, endpoint, appId), expiry);
	}

	internal static string IssueAppPlusUserIdentityProofTokenStringForSelf(OAuth2EndpointIdentity endpoint, SPIdentityContext identityContext, string appId, SPProofTokenCacheItem proofToken, string endPointUrl, DateTime expiry)
	{
		if ((OAuth2EndpointIdentity)null == endpoint)
		{
			throw new ArgumentNullException("endpoint");
		}
		if (identityContext == null)
		{
			throw new ArgumentNullException("identityContext");
		}
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (proofToken == null)
		{
			throw new ArgumentNullException("proofToken");
		}
		if (proofToken.Expiry <= expiry)
		{
			throw new SecurityTokenExpiredException("Refresh Proof Token");
		}
		if (expiry < DateTime.UtcNow)
		{
			throw new ArgumentException("Expiry parameter is less than current datetime.");
		}
		ULS.SendTraceTag(23393164u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Identity token using Proof token request. EndPoint: '{0}', AppId: '{2}'", new object[2] { endpoint, appId });
		return CreateIdentityTokenString(((object)endpoint).ToString(), proofToken.SecurityKey, GetOutboundClaimsForLoopback(identityContext, endPointUrl, (SPOAuthTokenScenario)0, (SPOAuthProofTokenTypes)2, null, endpoint, appId), expiry);
	}

	public static string IssueHashedProofToken(OAuth2EndpointIdentity endpoint, SPWeb web, SPIdentityContext identityContext, string endPointUrl, DateTime expiry, bool bypassWebUrlValidation = false, bool readonlyProofToken = false)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		if ((OAuth2EndpointIdentity)null == endpoint)
		{
			throw new ArgumentNullException("endpoint");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.Site == null)
		{
			throw new ArgumentNullException("Site");
		}
		if (string.IsNullOrEmpty(web.Url))
		{
			throw new ArgumentNullException("Web Url");
		}
		if (identityContext == null)
		{
			throw new ArgumentNullException("identityContext");
		}
		if (expiry < DateTime.UtcNow)
		{
			throw new ArgumentException("Expiry parameter is less than current datetime.");
		}
		string encodedSiteId = SPHttpUtility.Base64UrlEncode(web.Site.SiteId.ToString());
		string leftPart = web.Path.ToUri().GetLeftPart(UriPartial.Path);
		string leftPart2 = web.Site.Path.ToUri().GetLeftPart(UriPartial.Path);
		ULS.SendTraceTag(21559505u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Proof token with Hash. EndPoint Url: '{0}', Web Url: '{1}', Site Url: {2}", new object[3] { endPointUrl, leftPart, leftPart2 });
		if (!bypassWebUrlValidation && !endPointUrl.StartsWith(leftPart, StringComparison.InvariantCultureIgnoreCase))
		{
			ULS.SendTraceTag(21559506u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Web URL and endpoint does not match");
			throw new ArgumentException("Web URL and endpoint does not match");
		}
		SPAppRequestContext current = SPAppRequestContext.Current;
		SPOAuthProofTokenTypes proofTokenType = (SPOAuthProofTokenTypes)0;
		string appId = string.Empty;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyProofToken) && current != null && current.IsAppOnlyRequest)
		{
			ULS.SendTraceTag(23393165u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Incoming context is AppOnly, Issue AppOnly Proof token.");
			proofTokenType = (SPOAuthProofTokenTypes)1;
			appId = current.ClientId;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppPlusUserProofToken))
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenPreAuthProofTokenUrl) && readonlyProofToken)
			{
				ULS.SendTraceTag(35393675u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: ReadOnly proof token request.");
				if (current != null && !IsAppAllowedForReadOnlyProofToken(current.ClientId))
				{
					ULS.SendTraceTag(35393676u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPIdentityProofTokenManager: ReadOnly proof token request but appContext is not null.");
					throw new ArgumentException("ReadOnly proof token request but incoming context was not user only.");
				}
				proofTokenType = (SPOAuthProofTokenTypes)2;
			}
			else if (current != null && !current.IsAppOnlyRequest)
			{
				ULS.SendTraceTag(23393166u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Incoming context is App+user, Issue AppPlusOnly Proof token.");
				proofTokenType = (SPOAuthProofTokenTypes)2;
				appId = current.ClientId;
			}
		}
		try
		{
			ULS.SendTraceTag(37003293u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Issue Hashed Proof Token.");
			if (!SPClaimsUtility.IsEnableOldHashedProofTokenFormat())
			{
				return CreateSignedHashedProofToken(web, ((object)endpoint).ToString(), GetOutboundClaimsForLoopback(identityContext, endPointUrl, (SPOAuthTokenScenario)3, proofTokenType, encodedSiteId, endpoint, appId, readonlyProofToken), expiry);
			}
			string text = CreateProofToken(((object)endpoint).ToString(), GetOutboundClaimsForLoopback(identityContext, endPointUrl, (SPOAuthTokenScenario)3, proofTokenType, encodedSiteId, endpoint, appId, readonlyProofToken), expiry);
			byte[] bytes = Encoding.UTF8.GetBytes(text.ToLowerInvariant());
			string text2 = web.GenerateHash(bytes, HashedProofTokenSeed);
			return text + text2;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(37003294u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			throw;
		}
	}

	internal static string CreateSignedHashedProofToken(SPWeb web, string audience, IEnumerable<JsonWebTokenClaim> claims, DateTime expiry)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrWhiteSpace(audience))
		{
			throw new ArgumentNullException("audience");
		}
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		if (expiry <= DateTime.UtcNow)
		{
			throw new ArgumentException("Expiry parameter is less than current datetime.");
		}
		SPMonitoredScope val = new SPMonitoredScope("CreateSignedHashedProofToken", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPHashedProofToken sPHashedProofToken = new SPHashedProofToken(audience, claims, expiry, web.Site.SiteId);
			return new JsonWebSecurityTokenHandler().WriteTokenAsString((SecurityToken)(object)sPHashedProofToken.GetJsonWebSecurityToken());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool ValidateHashedProofToken(string endpointUrl, string token, string hash, string encodedSiteId)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		if (string.IsNullOrEmpty(endpointUrl))
		{
			throw new ArgumentNullException("endpointUrl");
		}
		if (string.IsNullOrEmpty(token))
		{
			throw new ArgumentNullException("token");
		}
		if (string.IsNullOrEmpty(hash))
		{
			throw new ArgumentNullException("hash");
		}
		string text = SPHttpUtility.Base64UrlDecode(encodedSiteId);
		ULS.SendTraceTag(21559507u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Validating Proof Token: endpoint Url: '{0}', site Id: {1}, Decoded Site Id: {2}", new object[3] { endpointUrl, encodedSiteId, text });
		byte[] bytes = Encoding.UTF8.GetBytes(token.ToLowerInvariant());
		bool flag = false;
		Guid guid = new Guid(text);
		SPSite val = new SPSite(guid);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				return val2.ValidateHash(hash, bytes, HashedProofTokenSeed);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool IsAppAllowedForReadOnlyProofToken(string appid)
	{
		List<string> list = new List<string>();
		list.Add("5e3ce6c0-2b1f-4285-8d4b-75ee78787346");
		list.Add("1fec8e78-bce4-4aaf-ab1b-5451cc387264");
		return list.Any((string s) => s.Equals(appid, StringComparison.OrdinalIgnoreCase));
	}

	private static string CreateProofToken(string audience, IEnumerable<JsonWebTokenClaim> claims, DateTime expiry)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(audience))
		{
			throw new ArgumentNullException("audience");
		}
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		string text = "00000003-0000-0ff1-ce00-000000000000";
		DateTime utcNow = DateTime.UtcNow;
		JsonWebSecurityToken val = new JsonWebSecurityToken(text, audience, utcNow, expiry, claims);
		string text2 = new JsonWebSecurityTokenHandler().WriteTokenAsString((SecurityToken)(object)val);
		ULS.SendTraceTag(21559508u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Issued proof token with hash. Token: '{0}'", new object[1] { SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(text2) });
		return text2;
	}

	private static DateTime GetDefaultExpiry()
	{
		return DateTime.UtcNow + SPSecurityTokenServiceManager.LocalOrThrow.IdentityTokenLifetime;
	}

	private static string CreateIdentityTokenString(string audience, SymmetricSecurityKey securityKey, IEnumerable<JsonWebTokenClaim> claims, DateTime expiry)
	{
		if (string.IsNullOrWhiteSpace(audience))
		{
			throw new ArgumentNullException("audience");
		}
		if (securityKey == null)
		{
			throw new ArgumentNullException("securityKey");
		}
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		string issuer = "00000003-0000-0ff1-ce00-000000000000";
		DateTime utcNow = DateTime.UtcNow;
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)new SPIntegerDatesWritingJsonWebSecurityToken(issuer, audience, utcNow, expiry, claims, new SigningCredentials(securityKey, "http://www.w3.org/2001/04/xmldsig-more#hmac-sha256", "http://www.w3.org/2001/04/xmlenc#sha256"));
		string text = ((JsonWebSecurityTokenHandler)new SPIntegerDatesWritingJsonWebSecurityTokenHandler()).WriteTokenAsString((SecurityToken)(object)val);
		ULS.SendTraceTag(3536838u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Issued Identity token. Token: '{0}'", new object[1] { SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(text) });
		return text;
	}

	public static string GetHashValue(string endpointUrl)
	{
		if (string.IsNullOrEmpty(endpointUrl))
		{
			ULS.SendTraceTag(19273950u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Endpoint URL is null or empty.");
			throw new ArgumentNullException("endpointUrl");
		}
		byte[] buffer = (SPKillSwitch.IsActivated(InvariantToLower, "01/23/2017", "SPPOP_AuthInvariantToLower") ? Encoding.UTF8.GetBytes(endpointUrl.ToLower()) : Encoding.UTF8.GetBytes(endpointUrl.ToLowerInvariant()));
		string text = null;
		using SHA256 sHA = SHA256.Create();
		byte[] inArray = sHA.ComputeHash(buffer);
		return Convert.ToBase64String(inArray);
	}

	private static IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForLoopback(SPIdentityContext identityContext, string endPointUrl, SPOAuthTokenScenario scenario, SPOAuthProofTokenTypes proofTokenType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return GetOutboundClaimsForLoopback(identityContext, endPointUrl, scenario, proofTokenType, null, null, null);
	}

	private static IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForLoopback(SPIdentityContext identityContext, string endPointUrl, SPOAuthTokenScenario scenario, SPOAuthProofTokenTypes proofTokenType, string encodedSiteId, OAuth2EndpointIdentity endpoint, string appId, bool readonlyProofToken = false)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(endPointUrl))
		{
			ULS.SendTraceTag(19399372u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Endpoint URL Value: '{0}'", new object[1] { endPointUrl });
			endPointUrl = HttpUtility.UrlDecode(endPointUrl);
			ULS.SendTraceTag(19399373u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Html Decoded Value: '{0}'", new object[1] { endPointUrl });
			string hashValue = GetHashValue(endPointUrl);
			if (string.IsNullOrEmpty(hashValue))
			{
				throw new ArgumentNullException("EndpointUrl hashValue");
			}
			ULS.SendTraceTag(18116635u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: EndpointUrl: '{0}' Hash Value: '{1}'", new object[2] { endPointUrl, hashValue });
			yield return new JsonWebTokenClaim("endpointurl", hashValue);
			yield return new JsonWebTokenClaim("endpointurlLength", endPointUrl.Length.ToString());
		}
		yield return new JsonWebTokenClaim("isloopback", true.ToString());
		bool readonlyProofTokenFlightEnabled = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenPreAuthProofTokenUrl);
		if ((int)scenario == 3)
		{
			if (!SPKillSwitch.IsActivated(AddCorrelationIdInProofToken, "07/06/2017", "SPPOP_AuthAddCorrelationIdInProofToken"))
			{
				yield return new JsonWebTokenClaim(SPServerToServerProtocolConstants.CorrelationIdClaimType, SPHttpUtility.Base64UrlEncode(ULS.CorrelationGetVisibleID().ToString()));
			}
			yield return new JsonWebTokenClaim("ver", SPServerToServerProtocolConstants.HashedProofToken);
			if (!string.IsNullOrEmpty(encodedSiteId))
			{
				yield return new JsonWebTokenClaim(SPServerToServerProtocolConstants.SiteIdClaimType, encodedSiteId);
			}
			if (!SPKillSwitch.IsActivated(AppDisplayNameClaim, "10/30/2017", "SPPOP_AuthAppDisplayNameClaim"))
			{
				SPSharedRequestContext context = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
				if (context == null && (!readonlyProofTokenFlightEnabled || !readonlyProofToken))
				{
					ULS.SendTraceTag(25289175u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "There is no SPSharedRequestContext in the thread context");
				}
				else
				{
					_ = string.Empty;
					string displayName;
					if (readonlyProofTokenFlightEnabled && readonlyProofToken)
					{
						ULS.SendTraceTag(25289176u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Readonly Proof Token request, use SPO App Display Name");
						appId = SPServerToServerProtocolConstants.SharepointReadOnlyApp;
						displayName = SPServerToServerProtocolConstants.SharepointReadOnlyAppDisplayName;
					}
					else
					{
						displayName = ((!string.IsNullOrEmpty(context.ClientAppDisplayNameClaim)) ? context.ClientAppDisplayNameClaim : context.AppDisplayNameClaim);
					}
					if (string.IsNullOrEmpty(displayName))
					{
						ULS.SendTraceTag(35393677u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "The display name claim was not found or was empty in the SPSharedRequestContext");
					}
					else
					{
						yield return new JsonWebTokenClaim("app_displayname", displayName);
					}
				}
			}
		}
		bool appOnlyProofTokenFlight = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyProofToken);
		bool appPlusUserProofTokenFlightEnabled = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppPlusUserProofToken);
		_ = string.Empty;
		if (appOnlyProofTokenFlight && (int)proofTokenType == 1)
		{
			ULS.SendTraceTag(21377688u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Create AppOnly Proof Token");
			if (endpoint == (OAuth2EndpointIdentity)null)
			{
				throw new ArgumentNullException("OAuth2EndpointIdentity");
			}
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			string endpointIdentity = ((object)endpoint).ToString();
			string[] endpointArray = endpointIdentity.Split('@');
			if (endpointArray.Length < 2)
			{
				ULS.SendTraceTag(21377689u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: endpointIdentity: '{0}' does not contain realm", new object[1] { endpointIdentity });
			}
			string realm = endpointArray[1];
			ULS.SendTraceTag(21377690u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Realm from endpoint identity: '{0}' ", new object[1] { realm });
			string namdId = appId + "@" + realm;
			yield return new JsonWebTokenClaim("nameid", namdId);
			if ((int)scenario != 3)
			{
				yield return new JsonWebTokenClaim("ver", "apponlyprooftoken");
			}
			if (!SPKillSwitch.IsActivated(AppPermission, "05/22/2017", "SPPOP_AuthAppPermission"))
			{
				if (SPAppRequestContext.Current != null && !string.IsNullOrEmpty(SPAppRequestContext.Current.AppPrincipalPermission))
				{
					yield return new JsonWebTokenClaim("roles", SPAppRequestContext.Current.AppPrincipalPermission);
				}
				else
				{
					ULS.SendTraceTag(23393167u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: App principal permission is empty, so not adding role claim in proof token.");
				}
			}
			else
			{
				SPOutgoingContext reqCtx = SPThreadContext.GetWithoutCreating<SPOutgoingContext>();
				if (reqCtx != null && !string.IsNullOrEmpty(reqCtx.RoleClaim))
				{
					yield return new JsonWebTokenClaim("roles", reqCtx.RoleClaim);
				}
				else
				{
					ULS.SendTraceTag(22053659u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: No Role claim present on outgoing context, so not adding role claim in proof token.");
				}
			}
		}
		else if (appPlusUserProofTokenFlightEnabled && (int)proofTokenType == 2)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			if (string.IsNullOrEmpty(identityContext.UPN))
			{
				ULS.SendTraceTag(23393168u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPIdentityProofTokenManager: User UPN property does not exist.");
				throw new ArgumentNullException("UPN");
			}
			if (string.IsNullOrEmpty(identityContext.NameId))
			{
				ULS.SendTraceTag(23393169u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPIdentityProofTokenManager: User NameId property does not exist.");
				throw new ArgumentNullException("NameId");
			}
			string realm = GetRealm(endpoint);
			if (string.IsNullOrEmpty(realm))
			{
				string text = "Realm not found from endpoint.";
				ULS.SendTraceTag(23393170u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPIdentityProofTokenManager: {0}", new object[1] { text });
				throw new InvalidOperationException(text);
			}
			ULS.SendTraceTag(23393171u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: appId: '{0}' realm: '{1}'", new object[2] { appId, realm });
			yield return new JsonWebTokenClaim("appid", appId);
			yield return new JsonWebTokenClaim("tid", realm);
			yield return new JsonWebTokenClaim("upn", identityContext.UPN);
			yield return new JsonWebTokenClaim("puid", identityContext.NameId);
			if (readonlyProofTokenFlightEnabled && readonlyProofToken)
			{
				ULS.SendTraceTag(35393678u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Readonly Proof Token, Use readonly permission");
				yield return new JsonWebTokenClaim("scp", SPServerToServerProtocolConstants.ReadonlyProofTokenScope);
			}
			else if (SPAppRequestContext.Current != null && !string.IsNullOrEmpty(SPAppRequestContext.Current.AppPrincipalPermission))
			{
				yield return new JsonWebTokenClaim("scp", SPAppRequestContext.Current.AppPrincipalPermission);
			}
			else
			{
				ULS.SendTraceTag(23393172u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: App principal permission is empty, so not adding scope claim in proof token.");
			}
		}
		else
		{
			foreach (Claim claim in identityContext.GetLoopbackClaims(false, scenario))
			{
				yield return new JsonWebTokenClaim(claim.ClaimType, claim.Value);
			}
		}
		if (!SPKillSwitch.IsActivated(ProofTokenTypeClaimKillSwitch, "06/12/2017", "SPPOP_AuthProofTokenTypeClaim"))
		{
			yield return new JsonWebTokenClaim(SPServerToServerProtocolConstants.ProofTokenTypeClaimType, ((Enum)proofTokenType).ToString("D"));
		}
		yield return new JsonWebTokenClaim("usePersistentCookie", GetIsPersistentCookieValue());
		uint posixTime = 0u;
		if ((int)scenario == 2 && TryGetCurrentAuthTimeInPosixFormat(out posixTime))
		{
			yield return new JsonWebTokenClaim("auth_time", posixTime.ToString(CultureInfo.InvariantCulture));
		}
	}

	private static string GetRealm(OAuth2EndpointIdentity endpoint)
	{
		if (endpoint == (OAuth2EndpointIdentity)null)
		{
			throw new ArgumentNullException("OAuth2EndpointIdentity");
		}
		string text = ((object)endpoint).ToString();
		ULS.SendTraceTag(23393173u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: endpointIdentity: '{0}'", new object[1] { text });
		string[] array = text.Split('@');
		if (array.Length < 2)
		{
			ULS.SendTraceTag(23393174u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: endpointIdentity: '{0}' does not contain realm", new object[1] { text });
		}
		return array[1];
	}

	private static IEnumerable<JsonWebTokenClaim> GetOutboundClaimsForExternal(SPIdentityContext identityContext)
	{
		if (identityContext == null)
		{
			throw new ArgumentNullException("identityContext");
		}
		return identityContext.GetOutboundS2SClaims();
	}

	private static string GetIsPersistentCookieValue()
	{
		string text = "0";
		if (HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.ServerVariables != null)
		{
			text = HttpContext.Current.Request.ServerVariables["usePersistentCookie"];
			ULS.SendTraceTag(3536839u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPIdentityProofTokenManager: Retrieved Persistent Cookie Option Claim Type. Value: '{0}'", new object[1] { text });
		}
		else
		{
			ULS.SendTraceTag(3536840u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Could not retrieve Persistent Cookie Option Claim Type");
		}
		return text;
	}

	internal static SPProofTokenCacheItem GetOrIssueIdentityProofToken(bool refreshCache = false)
	{
		SPProofTokenCacheItem sPProofTokenCacheItem = null;
		try
		{
			sPProofTokenCacheItem = SPIdentityProofTokenCache.Local.GetSelfIssued();
			if (sPProofTokenCacheItem != null && refreshCache)
			{
				ULS.SendTraceTag(18116636u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Expire existing proof token.");
				DateTime expiry = DateTime.UtcNow.AddHours(-1.0);
				SPIdentityProofTokenCache.Local.SetSelfIssued(sPProofTokenCacheItem.ProofTokenString, sPProofTokenCacheItem.SecurityKey, expiry);
				sPProofTokenCacheItem = SPIdentityProofTokenCache.Local.GetSelfIssued();
				if (sPProofTokenCacheItem != null)
				{
					ULS.SendTraceTag(18116637u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Proof Token is not expired. CurrentTime: {0} , Expiration Time: {1}.", new object[2]
					{
						DateTime.UtcNow.ToString(),
						sPProofTokenCacheItem.Expiry.ToString()
					});
				}
			}
		}
		catch (SPProofTokenCacheItemNotFoundException)
		{
			ULS.SendTraceTag(3536841u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Self-Issued proof token doesn't exist or has expired.");
			sPProofTokenCacheItem = null;
		}
		if (sPProofTokenCacheItem == null)
		{
			SymmetricSecurityKey securityKey = default(SymmetricSecurityKey);
			DateTime expiry2 = default(DateTime);
			string text = SPOAuth2SecurityTokenManager.IssueProofTokenString((Uri)null, ref securityKey, ref expiry2);
			ULS.SendTraceTag(3536842u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Issued proof token '{0}'.", new object[1] { SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(text) });
			SPIdentityProofTokenCache.Local.SetSelfIssued(text, securityKey, expiry2);
			sPProofTokenCacheItem = SPIdentityProofTokenCache.Local.GetSelfIssued();
		}
		else
		{
			ULS.SendTraceTag(19224737u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Return existing Proof Token. CurrentTime: {0} , Expiration Time: {1}.", new object[2]
			{
				DateTime.UtcNow.ToString(),
				sPProofTokenCacheItem.Expiry.ToString()
			});
		}
		return sPProofTokenCacheItem;
	}

	private static bool TryGetCurrentAuthTimeInPosixFormat(out uint posixTime)
	{
		posixTime = 0u;
		return false;
	}
}
