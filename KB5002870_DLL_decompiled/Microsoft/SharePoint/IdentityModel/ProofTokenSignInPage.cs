using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Threading;
using System.Web.UI;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.IdentityModel.Pages;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityModel;

public class ProofTokenSignInPage : FormsSignInPage
{
	private const string RedirectUriQueryStringParameter = "redirect_uri";

	private const string ProofTokenFormParameter = "ProofToken";

	private const string IdentityTokenFormParameter = "IdentityToken";

	private const int DisableFilterSilentRedirect = 53502;

	private const int RevertRedirectFixinProofTokenSigninPage = 53020;

	private static readonly Guid BlockPreAuthProofTokenKillSwitchId = new Guid("ba709097-8408-4c4a-81ba-72e93e2f0a85");

	private string m_ProofTokenString;

	private string m_IdentityTokenString;

	protected override bool AllowAnonymousAccess => true;

	private bool IsFeatureEnabled => SPSecurityTokenServiceManager.LocalOrThrow.BypassIdentityProviderForAppWebs;

	private Uri RedirectUri
	{
		get
		{
			Uri result = null;
			string text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "redirect_uri", (SPRequestParameterSource)0);
			if (!string.IsNullOrWhiteSpace(text))
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "RedirectUriFlags", (SPRequestParameterSource)0);
				if (!string.IsNullOrWhiteSpace(value) && TryResolveRedirectUriUsingFlags(text, value, out var result2))
				{
					ULS.SendTraceTag(4834306u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: RedirectUri after apply flag is {0}", new object[1] { result2 });
					text = result2;
				}
			}
			if (string.IsNullOrWhiteSpace(text) || !Uri.TryCreate(text, UriKind.Absolute, out result))
			{
				ULS.SendTraceTag(3536774u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "ProofTokenSignIn: Redirect Uri is null, empty or not a valid uri. The value is {0}", new object[1] { text });
			}
			return result;
		}
	}

	public string FormActionValue
	{
		get
		{
			bool flag = (SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null && SPFarm.Local.ServerDebugFlags.Contains(53502);
			Uri uri = RedirectUri;
			if (flag && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SilentRedirect))
			{
				if (!(uri == null))
				{
					return uri.OriginalString;
				}
				return string.Empty;
			}
			if (!ShouldRedirectWithProofToken())
			{
				uri = null;
			}
			if (!(uri == null))
			{
				return uri.OriginalString;
			}
			return string.Empty;
		}
	}

	public string ProofTokenString
	{
		get
		{
			string empty = string.Empty;
			if (m_ProofTokenString != null)
			{
				empty = m_ProofTokenString;
				ULS.SendTraceTag(3536775u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "ProofTokenSignIn: Proof token string read from local variable. Token: '{0}'.", new object[1] { SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(empty) });
			}
			else
			{
				empty = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ProofToken", (SPRequestParameterSource)1);
				ULS.SendTraceTag(3536776u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "ProofTokenSignIn: Proof token string read from form parameters. Token: '{0}'.", new object[1] { SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(empty) });
			}
			return empty;
		}
	}

	public string IdentityTokenString
	{
		get
		{
			string empty = string.Empty;
			if (m_IdentityTokenString != null)
			{
				empty = m_IdentityTokenString;
				ULS.SendTraceTag(3536777u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "ProofTokenSignIn: Identity token string read from local variable. Token: '{0}'.", new object[1] { SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(empty) });
			}
			else
			{
				empty = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "IdentityToken", (SPRequestParameterSource)1);
				ULS.SendTraceTag(3536778u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "ProofTokenSignIn: Identity token string read from form parameters. Token: '{0}'.", new object[1] { SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(empty) });
			}
			return empty;
		}
	}

	private string ProofTokenStringSafeForLogging
	{
		get
		{
			string result = string.Empty;
			if (!string.IsNullOrWhiteSpace(ProofTokenString))
			{
				result = SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(ProofTokenString);
			}
			return result;
		}
	}

	private string IdentityTokenStringSafeForLogging
	{
		get
		{
			string empty = string.Empty;
			if (!string.IsNullOrWhiteSpace(IdentityTokenString))
			{
				return SPJsonWebSecurityTokenHelper.GetSafeForLoggingTokenString(IdentityTokenString);
			}
			return empty;
		}
	}

	private string DiagnosticString => string.Format(CultureInfo.InvariantCulture, "RedirectUri: '{0}', IdentityToken: '{1}', ProofToken: '{2}'", new object[3]
	{
		(null == RedirectUri) ? string.Empty : RedirectUri.OriginalString,
		IdentityTokenStringSafeForLogging,
		ProofTokenStringSafeForLogging
	});

	protected override void OnLoad(EventArgs e)
	{
		bool flag = (SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null && SPFarm.Local.ServerDebugFlags.Contains(53502);
		try
		{
			((Control)(object)this).Context.Items.Add(SPRequestModule.AllowFramingFlag, "1");
			if (IsFeatureEnabled)
			{
				if (HasToken())
				{
					ULS.SendTraceTag(3536779u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Request has proof and identity tokens, will try to authenticate. Diagnostic: '{0}'.", new object[1] { DiagnosticString });
					SignInAppWeb();
					ULS.SendTraceTag(3536780u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Authentication finished successfully for user:{0} and actor:{1}", new object[2]
					{
						SPApplicationAuthenticationModule.SPApplicationAuthenticationHelper.GetLoggedInUserNameOrDefault(),
						SPApplicationAuthenticationModule.SPApplicationAuthenticationHelper.GetLoggedInActorNameOrDefault()
					});
					return;
				}
				if (ShouldRedirectWithProofToken())
				{
					ULS.SendTraceTag(3536781u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Request has correct information to start the authentication flow. Diagnostic: '{0}'.", new object[1] { DiagnosticString });
					OnLogOnRequestToAppWeb();
					return;
				}
				ULS.SendTraceTag(3536782u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ProofTokenSignIn: Request doesn't have correct sufficient information to start an authentication flow. Diagnostic: '{0}'.", new object[1] { DiagnosticString });
				if (flag && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SilentRedirect))
				{
					ULS.SendTraceTag(508123223u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "ProofTokenSignIn: disable filter silent redirect: '{0}'.", new object[1] { DiagnosticString });
					PassThrough();
				}
			}
			else
			{
				ULS.SendTraceTag(3536783u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Feature is not enabled, passing through. Diagnostic: '{0}'.", new object[1] { DiagnosticString });
				if (flag && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SilentRedirect))
				{
					PassThrough();
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is ThreadAbortException)
			{
				return;
			}
			ULS.SendTraceTag(3536784u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ProofTokenSignIn: Something went wrong, will try to return a 302 to redirect uri. Diagnostic: '{0}', Exception: '{1}'.", new object[2]
			{
				DiagnosticString,
				ex.ToString()
			});
			if (!flag || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SilentRedirect))
			{
				return;
			}
			try
			{
				PassThrough();
			}
			catch (Exception ex2)
			{
				if (!(ex2 is ThreadAbortException))
				{
					ULS.SendTraceTag(3536785u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ProofTokenSignIn: Something went wrong, failing. Diagnostic: '{0}', Exception: '{1}'.", new object[2]
					{
						DiagnosticString,
						ex2.ToString()
					});
					throw;
				}
			}
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	private void PassThrough()
	{
		try
		{
			Uri redirectUri = RedirectUri;
			if (null != redirectUri)
			{
				Redirect(redirectUri.OriginalString, (SPRedirectFlags)2);
				return;
			}
			ULS.SendTraceTag(3536786u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ProofTokenSignIn: No Redirect Uri provided, failed to pass through. Diagnostic: '{0}'.", new object[1] { DiagnosticString });
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(3536787u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ProofTokenSignIn: Failed to pass through. Diagnostic: '{0}', Exception: '{1}'.", new object[2]
				{
					DiagnosticString,
					ex.ToString()
				});
			}
		}
	}

	private void Redirect(string url, SPRedirectFlags redirectFlags)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(24486337u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "url", url);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(24486338u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "Context", ((Control)(object)this).Context);
		try
		{
			ULS.SendTraceTag(3536788u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "ProofTokenSignIn: Request is being redirected. RedirectionUri: '{0}', Flags: '{1}'.", new object[2] { url, redirectFlags });
			SPUtility.Redirect(url, redirectFlags, ((Control)(object)this).Context);
		}
		catch (ThreadAbortException)
		{
			ULS.SendTraceTag(3536789u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Request was redirected to: '{0}'.", new object[1] { url });
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(3536790u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, ex2);
			throw;
		}
	}

	protected virtual void OnLogOnRequestToAppWeb()
	{
		try
		{
			string text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
			string text2 = "00000003-0000-0ff1-ce00-000000000000";
			OAuth2EndpointIdentity endpoint = OAuth2EndpointIdentity.Create(text, text2, RedirectUri);
			SPProofTokenCacheItem orIssueIdentityProofToken = SPIdentityProofTokenManager.GetOrIssueIdentityProofToken();
			m_IdentityTokenString = SPIdentityProofTokenManager.IssueIdentityProofTokenStringForSelf(endpoint, SPIdentityContext.Current, orIssueIdentityProofToken, (SPOAuthTokenScenario)2);
			m_ProofTokenString = orIssueIdentityProofToken.ProofTokenString;
			ULS.SendTraceTag(3536791u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Generated Identity and Proof tokens. Diagnostic: '{0}'.", new object[1] { DiagnosticString });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3536792u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ProofTokenSignIn: Failed to generate identity/proof tokens. Diagnostic: '{0}', Exception: '{1}'.", new object[2]
			{
				DiagnosticString,
				ex.ToString()
			});
			throw;
		}
	}

	protected bool ShouldRedirectWithProofToken()
	{
		bool result = false;
		if (null != RedirectUri)
		{
			result = IsAllowedRedirectUrl(RedirectUri);
			if ((!((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null) || !SPFarm.Local.ServerDebugFlags.Contains(53020)) && !string.IsNullOrEmpty(RedirectUri.Fragment))
			{
				ULS.SendTraceTag(505250142u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "[ProofTokenSignInPage] Hash parameter is not allowed.");
				result = false;
			}
		}
		return result;
	}

	private void SetIdentityUsingProofToken(SPIdentityProofToken token)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(24486339u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "token", token);
		BlockPreAuthProofToken(token);
		ULS.SendTraceTag(3536793u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Exchanging proof token with a locally issued token.");
		SPAuthenticationSessionAttributes? sessionAttributesFromToken = GetSessionAttributesFromToken(token);
		SecurityToken securityToken = SPSecurityContext.SecurityTokenForProofTokenAuthentication(token.IdentityToken, token.ProofToken, sessionAttributesFromToken);
		ULS.SendTraceTag(3536794u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "ProofTokenSignIn: Exchanged proof token with a locally issued token.");
		SPSessionTokenWriteType sessionTokenWriteType = GetSessionTokenWriteType(token.IdentityToken);
		base.EstablishSessionWithToken(securityToken, sessionTokenWriteType);
		ULS.SendTraceTag(3536795u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Successfully logged the user in. SessionTokenWriteType: '{0}'.", new object[1] { sessionTokenWriteType.ToString() });
	}

	private void BlockPreAuthProofToken(SPIdentityProofToken token)
	{
		if (SPKillSwitch.IsActivated(BlockPreAuthProofTokenKillSwitchId, "01/24/2017", "SPPOP_AuthBlockPreAuthProofToken"))
		{
			return;
		}
		SecurityToken identityToken = token.IdentityToken;
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((identityToken is JsonWebSecurityToken) ? identityToken : null);
		if (val != null && val.Claims != null)
		{
			JsonWebTokenClaim singleClaim = val.Claims.GetSingleClaim("endpointurl");
			if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
			{
				ULS.SendTraceTag(21377601u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ProofTokenSignIn: Token is pre-auth proof token so throwing");
				throw new Exception();
			}
			ULS.SendTraceTag(21377602u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Token is not pre-auth proof token.");
		}
		else
		{
			ULS.SendTraceTag(21377603u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "ProofTokenSignIn: Identity Token is null.");
		}
	}

	private SPAuthenticationSessionAttributes? GetSessionAttributesFromToken(SPIdentityProofToken token)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		SPAuthenticationSessionAttributes? val = null;
		ClaimsIdentityCollection identityCollection = null;
		if (token.IdentityToken == null)
		{
			ULS.SendTraceTag(20833792u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "GetSessionAttributesFromToken: Identity token is null.");
		}
		else if (!TryParseJwtClaims(token.IdentityToken, out identityCollection))
		{
			ULS.SendTraceTag(20833793u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "GetSessionAttributesFromToken: Failed to parse jwt identity token.");
		}
		else
		{
			try
			{
				SPIncomingTokenContext sPIncomingTokenContext = new SPIncomingTokenContext((SecurityToken)(object)token, identityCollection);
				val = (SPAuthenticationSessionAttributes)(sPIncomingTokenContext.SessionAttributes | 2);
				ULS.SendTraceTag(20833794u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "GetSessionAttributesFromToken: Extracted the following session attributes from the proof token: '{0}'.", new object[1] { val });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20833795u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "GetSessionAttributesFromToken: Failed to parse identity token. Ex: '{0}'.", new object[1] { ex.ToString() });
			}
		}
		return val;
	}

	private bool TryParseJwtClaims(SecurityToken token, out ClaimsIdentityCollection identityCollection)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		bool result = false;
		identityCollection = null;
		try
		{
			JsonWebSecurityToken val;
			if ((val = (JsonWebSecurityToken)(object)((token is JsonWebSecurityToken) ? token : null)) == null)
			{
				ULS.SendTraceTag(20833796u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "TryParseJwtClaims: Given token is not a JWT token.");
			}
			else if (val.Claims == null || val.Claims.Count <= 0)
			{
				ULS.SendTraceTag(20833797u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "TryParseJwtClaims: Current token does not have any claims.");
			}
			else
			{
				IEnumerable<Claim> enumerable = val.Claims.Where((JsonWebTokenClaim claim) => claim != null).Select((Func<JsonWebTokenClaim, Claim>)((JsonWebTokenClaim claim) => new Claim(claim.ClaimType, claim.Value))).ToList();
				identityCollection = new ClaimsIdentityCollection();
				identityCollection.Add((IClaimsIdentity)new ClaimsIdentity(enumerable));
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20833798u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "TryParseJwtClaims: Exception encountered: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	private SPSessionTokenWriteType GetSessionTokenWriteType(SecurityToken securityToken)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(24486340u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "securityToken", securityToken);
		SPSessionTokenWriteType result = SPSessionTokenWriteType.WriteDefaultCookie;
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
		if (val == null)
		{
			ULS.SendTraceTag(3536796u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Token is not JWT token");
		}
		else
		{
			JsonWebTokenClaim singleClaim = val.Claims.GetSingleClaim("usePersistentCookie");
			if (singleClaim != null)
			{
				string value = singleClaim.Value;
				if (int.TryParse(value, out var result2))
				{
					if (Enum.IsDefined(typeof(SPSessionTokenWriteType), result2))
					{
						result = (SPSessionTokenWriteType)result2;
					}
					else
					{
						ULS.SendTraceTag(3536797u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Value of the claim is not a valid SPSessionTokenWriteType. Value: '{0}'.", new object[1] { value });
					}
				}
				else
				{
					ULS.SendTraceTag(3536798u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Value of the claim is not a valid integer. Value: '{0}'.", new object[1] { value });
				}
			}
			else
			{
				ULS.SendTraceTag(3536799u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Token doesn't have psersistent cookie claim.");
			}
		}
		return result;
	}

	private bool HasToken()
	{
		if (!string.IsNullOrEmpty(ProofTokenString))
		{
			return !string.IsNullOrEmpty(IdentityTokenString);
		}
		return false;
	}

	private void SignInAppWeb()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(24486341u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "RedirectUri", RedirectUri);
		SPMonitoredScope val = new SPMonitoredScope("Login with Proof Token", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			string proofTokenString = ProofTokenString;
			string identityTokenString = IdentityTokenString;
			string originalString = RedirectUri.OriginalString;
			ULS.SendTraceTag(3536800u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Parsing incoming tokens.");
			SPIdentityProofToken val2 = SPIdentityProofTokenUtilities.CreateFromJsonWebToken(proofTokenString, identityTokenString);
			if (val2 != null)
			{
				SetIdentityUsingProofToken(val2);
			}
			Redirect(originalString, (SPRedirectFlags)2);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool TryResolveRedirectUriUsingFlags(string redirectUri, string redirectUriFlags, out string result)
	{
		result = redirectUri;
		if (string.IsNullOrWhiteSpace(redirectUriFlags))
		{
			ULS.SendTraceTag(4834307u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: There is no RedirectUriFlag");
			return false;
		}
		if (!int.TryParse(redirectUriFlags, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			ULS.SendTraceTag(4834308u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "ProofTokenSignIn: RedirectUriFlag={0} and it's not valid", new object[1] { redirectUriFlags });
			return false;
		}
		if ((2 & result2) != 0)
		{
			try
			{
				redirectUri = SPHttpUtility.Base64UrlDecode(redirectUri);
				ULS.SendTraceTag(4834309u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: RedirectUri after Base64UrlDecode is {0}", new object[1] { redirectUri });
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(4834310u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "ProofTokenSignIn: Unable to decode the redirect uri {0}", new object[1] { redirectUri });
				return false;
			}
		}
		if ((1 & result2) != 0)
		{
			ULS.SendTraceTag(4834311u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Use web-relative redirect url {0}", new object[1] { redirectUri });
			SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(4834312u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "The redirect uri is web relative, but there is no context web");
				return false;
			}
			redirectUri = SPUrlUtility.CombineUrl(contextWeb.Url, redirectUri);
			if (!Uri.TryCreate(redirectUri, UriKind.Absolute, out var _))
			{
				ULS.SendTraceTag(4834313u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "The redirect uri not a valid uri. Value={0}", new object[1] { redirectUri });
				return false;
			}
		}
		result = redirectUri;
		return true;
	}

	private static bool IsAllowedRedirectUrl(Uri redirectUri)
	{
		SPArgumentHelper.LogAndThrowOnRelative(TaggingUtilities.ReserveTag(24486342u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "redirectUri", redirectUri);
		bool flag = false;
		if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null && SPFarm.Local.ServerDebugFlags.Contains(53502))
		{
			Guid guid = LookupSiteSubscriptionId(redirectUri);
			Guid currentSiteSubscriptionId = GetCurrentSiteSubscriptionId();
			flag = guid == currentSiteSubscriptionId;
			ULS.SendTraceTag(508123222u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: no FilterSilentRedirect IsAllowedRedirectUrl: " + flag);
		}
		else
		{
			Guid retSiteSubscriptionId = Guid.Empty;
			Guid currentSiteSubscriptionId2 = GetCurrentSiteSubscriptionId();
			flag = TryLookupSiteSubscriptionId(redirectUri, out retSiteSubscriptionId) && retSiteSubscriptionId == currentSiteSubscriptionId2;
			ULS.SendTraceTag(508123221u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: with FilterSilentRedirect IsAllowedRedirectUrl: " + flag);
		}
		return flag;
	}

	private static Guid GetCurrentSiteSubscriptionId()
	{
		Guid result = Guid.Empty;
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			if (SPContext.Current.SiteSubscription != null && (SPSiteSubscriptionIdentifier)null != SPContext.Current.SiteSubscription.Id)
			{
				result = SPContext.Current.Site.SiteSubscription.Id.Id;
			}
			else
			{
				ULS.SendTraceTag(3536801u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Site doesn't have a site subscription.");
			}
		}
		else
		{
			ULS.SendTraceTag(3536802u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Couldn't retrieve SPContext Site, defaulting to empty guid for the site subscriptionId.");
		}
		return result;
	}

	private static Guid LookupSiteSubscriptionId(Uri redirectUri)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(24486343u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "redirectUri", redirectUri);
		Guid empty = Guid.Empty;
		Guid empty2 = Guid.Empty;
		Guid empty3 = Guid.Empty;
		Guid empty4 = Guid.Empty;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		try
		{
			SPFarm farm = ((SPPersistedObject)SPContext.Current.Site.WebApplication).Farm;
			SPUrlZone val = default(SPUrlZone);
			string text5 = default(string);
			Uri uri = default(Uri);
			SPSite.LookupSiteInfo(farm, false, false, ref redirectUri, ref flag, ref empty, ref empty2, ref empty3, ref empty4, ref val, ref text5, ref flag2, ref flag3, ref text, ref text2, ref text3, ref text4, ref uri);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(3536803u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "LookupSiteInfo failed. Uri: '{0}'.", new object[1] { redirectUri });
		}
		return empty4;
	}

	private static bool TryLookupSiteSubscriptionId(Uri redirectUri, out Guid retSiteSubscriptionId)
	{
		bool result = false;
		retSiteSubscriptionId = Guid.Empty;
		try
		{
			SPArgumentHelper.LogAndThrowOnRelative(TaggingUtilities.ReserveTag(508123220u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "redirectUri", redirectUri);
			Uri uri = redirectUri;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			SPFarm farm = ((SPPersistedObject)SPContext.Current.Site.WebApplication).Farm;
			SPUrlZone val = default(SPUrlZone);
			string text5 = default(string);
			Uri uri2 = default(Uri);
			SPSite.LookupSiteInfo(farm, false, false, ref uri, ref flag, ref empty, ref empty2, ref empty3, ref empty4, ref val, ref text5, ref flag2, ref flag3, ref text, ref text2, ref text3, ref text4, ref uri2);
			retSiteSubscriptionId = empty4;
			result = true;
			ULS.SendTraceTag(508123219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ProofTokenSignIn: Successfully looked up site: '{0}'.", new object[1] { redirectUri });
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(508123218u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "No site at redireciton Uri. Value: '{0}'.", new object[1] { redirectUri });
		}
		catch (Exception)
		{
			ULS.SendTraceTag(508123217u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "Exception looking up site data at redireciton Uri. Value: '{0}'.", new object[1] { redirectUri });
		}
		return result;
	}
}
