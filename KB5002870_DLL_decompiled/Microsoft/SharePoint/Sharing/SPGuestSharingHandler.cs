using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Web.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal static class SPGuestSharingHandler
{
	private const string ClaimUsernameIssuerName = "membership";

	private const string NameIdIssuer = "urn:federation:microsoftonline";

	private const string PrimaryTokenIssuer = "local";

	private const string PrimaryTokenAudience = "local";

	private const string TokenCacheName = "Anonymous";

	private static readonly Guid hashType = Guid.Parse("0BDC0F35-A446-46D2-BDD7-66E3FC9F8B33");

	private static readonly DateTime hashStamp = DateTime.MaxValue;

	internal static string AcquireShareToken()
	{
		ULS.SendTraceTag(19269187u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AcquireShareToken: Feature not supported in on-premises.");
		throw new NotImplementedException();
	}

	internal static byte[] AcquireShareTokenAsBytes()
	{
		return SPShareTokenHandler.AcquireTokenAsBytes();
	}

	internal static SPPrincipal GetSharePrincipal(SPWeb web, string token)
	{
		ULS.SendTraceTag(19269194u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetSharePrincipal: Feature not supported in on-premises.");
		throw new NotImplementedException();
	}

	internal static SPPrincipal GetSharePrincipal(SPWeb web, byte[] token)
	{
		ULS.SendTraceTag(20502337u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetSharePrincipal: Feature not supported in on-premises.");
		throw new NotImplementedException();
	}

	internal static bool IsCurrentUserAnonymousGuest()
	{
		ULS.SendTraceTag(19269197u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsCurrentUserAnonymousGuest: Feature not supported in on-premises.");
		return false;
	}

	internal static void AuthenticateAnonymousGuest(SPWeb web, string token, string sharingLinkSessionId)
	{
		ULS.SendTraceTag(19269205u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuest: Feature not supported in on-premises.");
		throw new NotImplementedException();
	}

	internal static void AuthenticateAnonymousGuest(SPWeb web, byte[] token, string sharingLinkSessionId)
	{
		ULS.SendTraceTag(20502340u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuest: Feature not supported in on-premises.");
		throw new NotImplementedException();
	}

	internal static SPUser GetAnonymousGuestUser(SPWeb web, byte[] token)
	{
		ULS.SendTraceTag(20547079u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetAnonymousGuestUser: Feature not supported in on-premises.");
		throw new NotImplementedException();
	}

	internal static void EnsureCurrentAnonymousGuestUser(this SPWeb web)
	{
		ULS.SendTraceTag(23213404u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetAnonymousGuestUser: Feature not supported in on-premises.");
		throw new NotImplementedException();
	}

	internal static string NewSharingLinkSessionId()
	{
		string text = null;
		byte[] inArray = Guid.NewGuid().ToByteArray();
		return Convert.ToBase64String(inArray).TrimEnd('=');
	}

	private static SPShareTokenInfo GetTokenInfo(byte[] token)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20502341u), ULSCat.msoulscat_WSS_Auth, "token", token);
		try
		{
			return SPShareTokenHandler.ValidateToken(token);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20502342u, ULSCat.msoulscat_WSS_Auth, ex, "GetTokenInfo: Invalid token, token: '{0}'.", token);
			throw new InvalidOperationException();
		}
	}

	private static SPShareTokenInfo GetTokenInfo(string token)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20502343u), ULSCat.msoulscat_WSS_Auth, "token", token);
		try
		{
			return SPShareTokenHandler.ValidateToken(token);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20502344u, ULSCat.msoulscat_WSS_Auth, ex, "GetTokenInfo: Invalid token, token: '{0}'.", token);
			throw new InvalidOperationException();
		}
	}

	private static string GetCurrentUsername()
	{
		string result = null;
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		IClaimsPrincipal val = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
		if (val != null && ((IPrincipal)val).Identity != null && !string.IsNullOrEmpty(((IPrincipal)val).Identity.Name))
		{
			result = SPGuestSharingHelper.DecodeUsername(((IPrincipal)val).Identity.Name);
		}
		return result;
	}

	private static string HashToken(SPWeb web, byte[] token)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269206u), ULSCat.msoulscat_WSS_Auth, "web", web);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269207u), ULSCat.msoulscat_WSS_Auth, "token", token);
		string text = null;
		text = web.GenerateHash(token, hashType, hashStamp);
		byte[] array = Convert.FromBase64String(text);
		return BitConverter.ToString(array).Replace("-", string.Empty).ToLower();
	}

	private static string GenerateEncodedSharingClaim(SPWeb web, SPShareTokenInfo info)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269208u), ULSCat.msoulscat_WSS_Auth, "web", web);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269209u), ULSCat.msoulscat_WSS_Auth, "info", info);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269210u), ULSCat.msoulscat_WSS_Auth, "info.Bytes", info.Bytes);
		string text = null;
		SPShareTokenType type = info.Type;
		if (type == SPShareTokenType.CryptoRandom16)
		{
			string value = HashToken(web, info.Bytes);
			SPClaim sPClaim = new SPClaim(SPClaimTypes.Sharing, value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, "tenant"));
			return sPClaim.ToEncodedString();
		}
		ULS.SendTraceTag(19269211u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GenerateEncodedClaim: info.ShareType is invalid or not implemented.");
		throw new InvalidOperationException();
	}

	private static string GenerateLoginName(SPWeb web, SPShareTokenInfo info)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269212u), ULSCat.msoulscat_WSS_Auth, "web", web);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269213u), ULSCat.msoulscat_WSS_Auth, "info", info);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269214u), ULSCat.msoulscat_WSS_Auth, "info.Bytes", info.Bytes);
		string text = null;
		SPShareTokenType type = info.Type;
		if (type == SPShareTokenType.CryptoRandom16)
		{
			string text2 = HashToken(web, info.Bytes);
			return string.Format(CultureInfo.CurrentCulture, "{0}{1}", new object[2] { "urn:spo:anon#", text2 });
		}
		ULS.SendTraceTag(19269215u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GenerateLoginName: info.ShareType is invalid or not implemented.");
		throw new InvalidOperationException();
	}

	private static byte[] GetSidBytes(string claimUsername)
	{
		string fullUserKeyFromFullName = SPUtility.GetFullUserKeyFromFullName(claimUsername);
		return Encoding.ASCII.GetBytes(fullUserKeyFromFullName);
	}

	private static string GenerateClaimUsername(SPWeb web, SPShareTokenInfo info)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269216u), ULSCat.msoulscat_WSS_Auth, "web", web);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269217u), ULSCat.msoulscat_WSS_Auth, "info", info);
		string loginName = GenerateLoginName(web, info);
		return AnonymousGuestUserNameToClaimUserName(loginName);
	}

	private static string AnonymousGuestUserNameToClaimUserName(string loginName)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23213405u), ULSCat.msoulscat_WSS_Auth, "loginName", loginName);
		SPClaim sPClaim = new SPClaim(SPClaimTypes.UserLogonName, loginName, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, "membership"));
		return sPClaim.ToEncodedString();
	}

	private static SPPrincipal EnsurePrincipals(SPWeb web, SPShareTokenInfo info)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20502345u), ULSCat.msoulscat_WSS_Auth, "web", web);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20502346u), ULSCat.msoulscat_WSS_Auth, "info", info);
		ULS.SendTraceTag(20502347u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "EnsurePrincipals: Ensuring principals.");
		string text = GenerateClaimUsername(web, info);
		string text2 = GenerateEncodedSharingClaim(web, info);
		SPPrincipal sPPrincipal = null;
		try
		{
			string displayName = SPResource.GetString("SharingLinkAnonymousGuestUserDisplayName");
			byte[] sidBytes = GetSidBytes(text);
			web.SiteUsers.EnsureShareByLinkGuestUser(text, displayName, sidBytes);
			sPPrincipal = web.EnsureUser(text2);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20502348u, ULSCat.msoulscat_WSS_Auth, ex, "EnsurePrincipals: Failed to ensure principals, encoded claim: '{0}'.", text2);
			throw new InvalidOperationException();
		}
		if (sPPrincipal == null)
		{
			ULS.SendTraceTag(20502349u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "EnsurePrincipals: Failed to ensure principals, encoded claim: '{0}'.", text2);
		}
		return sPPrincipal;
	}

	private static void SignOut()
	{
		if (AuthenticationMode.Forms == SPSecurity.AuthenticationMode)
		{
			ULS.SendTraceTag(19269218u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SignOut: Signing out the current authenticated anonymous guest user.");
			FormsAuthentication.SignOut();
			return;
		}
		ULS.SendTraceTag(19269219u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "SignOut: SPSecurity.AuthenticateMode is not Forms, this is not expected for anonymous guest users.");
		throw new InvalidOperationException();
	}

	private static IEnumerable<JsonWebTokenClaim> GetImpersonationClaims(string loginName)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(19269248u), ULSCat.msoulscat_WSS_Auth, "loginName", loginName);
		if (!SPGuestSharingHelper.IsAnonymousGuestUsername(loginName))
		{
			ULS.SendTraceTag(19269249u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetImpersonationClaims: loginName is not of a valid format for anonymous guest users.");
			throw new InvalidOperationException();
		}
		yield return new JsonWebTokenClaim("upn", loginName);
		yield return new JsonWebTokenClaim("nameid", loginName);
		yield return new JsonWebTokenClaim("nii", "urn:federation:microsoftonline");
		yield return new JsonWebTokenClaim("isuser", "true");
	}

	private static void AuthenticateAnonymousGuestWithToken(Uri context, JsonWebSecurityToken token, string sharingLinkSessionId)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(34936090u), ULSCat.msoulscat_WSS_Auth, "token", token);
		SecurityToken identityToken = null;
		Uri appliesTo = context;
		SecurityContext.RunAsProcess(delegate
		{
			identityToken = SPSecurityContext.SecurityTokenForAnonymousGuestUser(appliesTo, (SecurityToken)(object)token, sharingLinkSessionId);
		});
		IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(identityToken);
		GenericXmlSecurityToken genericXmlSecurityToken = identityToken as GenericXmlSecurityToken;
		if (genericXmlSecurityToken != null)
		{
			identityToken = SPSecurityContext.GetSecurityToken(genericXmlSecurityToken);
		}
		claimsIdentityFromSecurityToken.BootstrapToken = identityToken;
		SPFederationAuthenticationModule fam = FederatedAuthentication.WSFederationAuthenticationModule as SPFederationAuthenticationModule;
		if (fam == null)
		{
			ULS.SendTraceTag(34936091u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuestInternal: SPFederationAuthenticationModule not found");
			throw new InvalidOperationException();
		}
		SecurityContext.RunAsProcess(delegate
		{
			fam.SetPrincipalAndWriteSessionToken(genericXmlSecurityToken, SPSessionTokenWriteType.WriteSessionCookie);
		});
	}

	private static void AuthenticateAnonymousGuestInternal(string loginName, string sharingLinkSessionId)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(19269250u), ULSCat.msoulscat_WSS_Auth, "loginName", loginName);
		ULS.SendTraceTag(22836506u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Authenticate as anonymous guest user '{0}' with sharingLinkSessionId [{1}]", loginName, sharingLinkSessionId ?? string.Empty);
		IEnumerable<JsonWebTokenClaim> impersonationClaims = GetImpersonationClaims(loginName);
		DateTime utcNow = DateTime.UtcNow;
		JsonWebSecurityToken primaryToken = new JsonWebSecurityToken("local", "local", utcNow, utcNow, impersonationClaims);
		JsonWebSecurityToken impersonationToken = SPOAuth2SecurityTokenManager.GetImpersonationToken(primaryToken);
		SecurityToken identityToken = null;
		Uri appliesTo = SPAlternateUrl.ContextUri;
		SecurityContext.RunAsProcess(delegate
		{
			identityToken = SPSecurityContext.SecurityTokenForAnonymousGuestUser(appliesTo, (SecurityToken)(object)impersonationToken, sharingLinkSessionId);
		});
		IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(identityToken);
		GenericXmlSecurityToken genericXmlSecurityToken = identityToken as GenericXmlSecurityToken;
		if (genericXmlSecurityToken != null)
		{
			identityToken = SPSecurityContext.GetSecurityToken(genericXmlSecurityToken);
		}
		claimsIdentityFromSecurityToken.BootstrapToken = identityToken;
		SPFederationAuthenticationModule fam = FederatedAuthentication.WSFederationAuthenticationModule as SPFederationAuthenticationModule;
		if (fam == null)
		{
			ULS.SendTraceTag(19269251u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuestInternal: SPFederationAuthenticationModule not found");
			throw new InvalidOperationException();
		}
		SecurityContext.RunAsProcess(delegate
		{
			fam.SetPrincipalAndWriteSessionToken(genericXmlSecurityToken, SPSessionTokenWriteType.WriteSessionCookie);
		});
	}

	private static void AuthenticateAnonymousGuestIfNeeded(SPWeb web, SPShareTokenInfo info, string sharingLinkSessionId)
	{
		bool flag = true;
		string text = GenerateLoginName(web, info);
		string currentUsername = GetCurrentUsername();
		if (!string.IsNullOrEmpty(currentUsername))
		{
			if (currentUsername.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20502350u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "AuthenticateAnonymousGuestIfNeeded: Already authenticated as the desired anonymous guest user.");
				flag = false;
			}
			else
			{
				if (!SPGuestSharingHelper.IsAnonymousGuestUsername(currentUsername))
				{
					ULS.SendTraceTag(20502352u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuestIfNeeded: Already authenticated as an other kind of user, abort sign in and throw exception.");
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(20502351u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "AuthenticateAnonymousGuestIfNeeded: Already authenticated as an different anonymous guest user, sign out first.");
				SignOut();
			}
		}
		if (flag)
		{
			AuthenticateAnonymousGuestInternal(text, sharingLinkSessionId);
		}
	}
}
