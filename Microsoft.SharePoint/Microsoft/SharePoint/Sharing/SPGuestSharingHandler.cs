using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens;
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

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001B43 RID: 6979
	internal static class SPGuestSharingHandler
	{
		// Token: 0x060115FA RID: 71162 RVA: 0x006C40FF File Offset: 0x006C22FF
		internal static string AcquireShareToken()
		{
			ULS.SendTraceTag(19269187U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AcquireShareToken: Feature not supported in on-premises.");
			throw new NotImplementedException();
		}

		// Token: 0x060115FB RID: 71163 RVA: 0x006C411C File Offset: 0x006C231C
		internal static byte[] AcquireShareTokenAsBytes()
		{
			return SPShareTokenHandler.AcquireTokenAsBytes();
		}

		// Token: 0x060115FC RID: 71164 RVA: 0x006C4123 File Offset: 0x006C2323
		internal static SPPrincipal GetSharePrincipal(SPWeb web, string token)
		{
			ULS.SendTraceTag(19269194U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetSharePrincipal: Feature not supported in on-premises.");
			throw new NotImplementedException();
		}

		// Token: 0x060115FD RID: 71165 RVA: 0x006C4140 File Offset: 0x006C2340
		internal static SPPrincipal GetSharePrincipal(SPWeb web, byte[] token)
		{
			ULS.SendTraceTag(20502337U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetSharePrincipal: Feature not supported in on-premises.");
			throw new NotImplementedException();
		}

		// Token: 0x060115FE RID: 71166 RVA: 0x006C415D File Offset: 0x006C235D
		internal static bool IsCurrentUserAnonymousGuest()
		{
			ULS.SendTraceTag(19269197U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsCurrentUserAnonymousGuest: Feature not supported in on-premises.");
			return false;
		}

		// Token: 0x060115FF RID: 71167 RVA: 0x006C4176 File Offset: 0x006C2376
		internal static void AuthenticateAnonymousGuest(SPWeb web, string token, string sharingLinkSessionId)
		{
			ULS.SendTraceTag(19269205U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuest: Feature not supported in on-premises.");
			throw new NotImplementedException();
		}

		// Token: 0x06011600 RID: 71168 RVA: 0x006C4193 File Offset: 0x006C2393
		internal static void AuthenticateAnonymousGuest(SPWeb web, byte[] token, string sharingLinkSessionId)
		{
			ULS.SendTraceTag(20502340U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuest: Feature not supported in on-premises.");
			throw new NotImplementedException();
		}

		// Token: 0x06011601 RID: 71169 RVA: 0x006C41B0 File Offset: 0x006C23B0
		internal static SPUser GetAnonymousGuestUser(SPWeb web, byte[] token)
		{
			ULS.SendTraceTag(20547079U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetAnonymousGuestUser: Feature not supported in on-premises.");
			throw new NotImplementedException();
		}

		// Token: 0x06011602 RID: 71170 RVA: 0x006C41CD File Offset: 0x006C23CD
		internal static void EnsureCurrentAnonymousGuestUser(this SPWeb web)
		{
			ULS.SendTraceTag(23213404U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetAnonymousGuestUser: Feature not supported in on-premises.");
			throw new NotImplementedException();
		}

		// Token: 0x06011603 RID: 71171 RVA: 0x006C41EC File Offset: 0x006C23EC
		internal static string NewSharingLinkSessionId()
		{
			byte[] array = Guid.NewGuid().ToByteArray();
			return Convert.ToBase64String(array).TrimEnd(new char[] { '=' });
		}

		// Token: 0x06011604 RID: 71172 RVA: 0x006C4224 File Offset: 0x006C2424
		private static SPShareTokenInfo GetTokenInfo(byte[] token)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20502341U), ULSCat.msoulscat_WSS_Auth, "token", token);
			SPShareTokenInfo spshareTokenInfo;
			try
			{
				spshareTokenInfo = SPShareTokenHandler.ValidateToken(token);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20502342U, ULSCat.msoulscat_WSS_Auth, ex, "GetTokenInfo: Invalid token, token: '{0}'.", new object[] { token });
				throw new InvalidOperationException();
			}
			return spshareTokenInfo;
		}

		// Token: 0x06011605 RID: 71173 RVA: 0x006C4290 File Offset: 0x006C2490
		private static SPShareTokenInfo GetTokenInfo(string token)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20502343U), ULSCat.msoulscat_WSS_Auth, "token", token);
			SPShareTokenInfo spshareTokenInfo;
			try
			{
				spshareTokenInfo = SPShareTokenHandler.ValidateToken(token);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20502344U, ULSCat.msoulscat_WSS_Auth, ex, "GetTokenInfo: Invalid token, token: '{0}'.", new object[] { token });
				throw new InvalidOperationException();
			}
			return spshareTokenInfo;
		}

		// Token: 0x06011606 RID: 71174 RVA: 0x006C42FC File Offset: 0x006C24FC
		private static string GetCurrentUsername()
		{
			string text = null;
			IClaimsPrincipal claimsPrincipal = Thread.CurrentPrincipal as IClaimsPrincipal;
			if (claimsPrincipal != null && claimsPrincipal.Identity != null && !string.IsNullOrEmpty(claimsPrincipal.Identity.Name))
			{
				text = SPGuestSharingHelper.DecodeUsername(claimsPrincipal.Identity.Name);
			}
			return text;
		}

		// Token: 0x06011607 RID: 71175 RVA: 0x006C4348 File Offset: 0x006C2548
		private static string HashToken(SPWeb web, byte[] token)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269206U), ULSCat.msoulscat_WSS_Auth, "web", web);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269207U), ULSCat.msoulscat_WSS_Auth, "token", token);
			string text = web.GenerateHash(token, SPGuestSharingHandler.hashType, SPGuestSharingHandler.hashStamp);
			byte[] array = Convert.FromBase64String(text);
			return BitConverter.ToString(array).Replace("-", string.Empty).ToLower();
		}

		// Token: 0x06011608 RID: 71176 RVA: 0x006C43C0 File Offset: 0x006C25C0
		private static string GenerateEncodedSharingClaim(SPWeb web, SPShareTokenInfo info)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269208U), ULSCat.msoulscat_WSS_Auth, "web", web);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269209U), ULSCat.msoulscat_WSS_Auth, "info", info);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269210U), ULSCat.msoulscat_WSS_Auth, "info.Bytes", info.Bytes);
			SPShareTokenType type = info.Type;
			if (type == SPShareTokenType.CryptoRandom16)
			{
				string text = SPGuestSharingHandler.HashToken(web, info.Bytes);
				SPClaim spclaim = new SPClaim(SPClaimTypes.Sharing, text, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, "tenant"));
				return spclaim.ToEncodedString();
			}
			ULS.SendTraceTag(19269211U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GenerateEncodedClaim: info.ShareType is invalid or not implemented.");
			throw new InvalidOperationException();
		}

		// Token: 0x06011609 RID: 71177 RVA: 0x006C4480 File Offset: 0x006C2680
		private static string GenerateLoginName(SPWeb web, SPShareTokenInfo info)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269212U), ULSCat.msoulscat_WSS_Auth, "web", web);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269213U), ULSCat.msoulscat_WSS_Auth, "info", info);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269214U), ULSCat.msoulscat_WSS_Auth, "info.Bytes", info.Bytes);
			SPShareTokenType type = info.Type;
			if (type == SPShareTokenType.CryptoRandom16)
			{
				string text = SPGuestSharingHandler.HashToken(web, info.Bytes);
				return string.Format(CultureInfo.CurrentCulture, "{0}{1}", new object[] { "urn:spo:anon#", text });
			}
			ULS.SendTraceTag(19269215U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GenerateLoginName: info.ShareType is invalid or not implemented.");
			throw new InvalidOperationException();
		}

		// Token: 0x0601160A RID: 71178 RVA: 0x006C4540 File Offset: 0x006C2740
		private static byte[] GetSidBytes(string claimUsername)
		{
			string fullUserKeyFromFullName = SPUtility.GetFullUserKeyFromFullName(claimUsername);
			return Encoding.ASCII.GetBytes(fullUserKeyFromFullName);
		}

		// Token: 0x0601160B RID: 71179 RVA: 0x006C4564 File Offset: 0x006C2764
		private static string GenerateClaimUsername(SPWeb web, SPShareTokenInfo info)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269216U), ULSCat.msoulscat_WSS_Auth, "web", web);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19269217U), ULSCat.msoulscat_WSS_Auth, "info", info);
			string text = SPGuestSharingHandler.GenerateLoginName(web, info);
			return SPGuestSharingHandler.AnonymousGuestUserNameToClaimUserName(text);
		}

		// Token: 0x0601160C RID: 71180 RVA: 0x006C45B4 File Offset: 0x006C27B4
		private static string AnonymousGuestUserNameToClaimUserName(string loginName)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23213405U), ULSCat.msoulscat_WSS_Auth, "loginName", loginName);
			SPClaim spclaim = new SPClaim(SPClaimTypes.UserLogonName, loginName, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, "membership"));
			return spclaim.ToEncodedString();
		}

		// Token: 0x0601160D RID: 71181 RVA: 0x006C4600 File Offset: 0x006C2800
		private static SPPrincipal EnsurePrincipals(SPWeb web, SPShareTokenInfo info)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20502345U), ULSCat.msoulscat_WSS_Auth, "web", web);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20502346U), ULSCat.msoulscat_WSS_Auth, "info", info);
			ULS.SendTraceTag(20502347U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "EnsurePrincipals: Ensuring principals.");
			string text = SPGuestSharingHandler.GenerateClaimUsername(web, info);
			string text2 = SPGuestSharingHandler.GenerateEncodedSharingClaim(web, info);
			SPPrincipal spprincipal = null;
			try
			{
				string @string = SPResource.GetString("SharingLinkAnonymousGuestUserDisplayName", new object[0]);
				byte[] sidBytes = SPGuestSharingHandler.GetSidBytes(text);
				web.SiteUsers.EnsureShareByLinkGuestUser(text, @string, sidBytes);
				spprincipal = web.EnsureUser(text2);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20502348U, ULSCat.msoulscat_WSS_Auth, ex, "EnsurePrincipals: Failed to ensure principals, encoded claim: '{0}'.", new object[] { text2 });
				throw new InvalidOperationException();
			}
			if (spprincipal == null)
			{
				ULS.SendTraceTag(20502349U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "EnsurePrincipals: Failed to ensure principals, encoded claim: '{0}'.", new object[] { text2 });
			}
			return spprincipal;
		}

		// Token: 0x0601160E RID: 71182 RVA: 0x006C4704 File Offset: 0x006C2904
		private static void SignOut()
		{
			if (AuthenticationMode.Forms == SPSecurity.AuthenticationMode)
			{
				ULS.SendTraceTag(19269218U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SignOut: Signing out the current authenticated anonymous guest user.");
				FormsAuthentication.SignOut();
				return;
			}
			ULS.SendTraceTag(19269219U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "SignOut: SPSecurity.AuthenticateMode is not Forms, this is not expected for anonymous guest users.");
			throw new InvalidOperationException();
		}

		// Token: 0x0601160F RID: 71183 RVA: 0x006C48E8 File Offset: 0x006C2AE8
		private static IEnumerable<JsonWebTokenClaim> GetImpersonationClaims(string loginName)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(19269248U), ULSCat.msoulscat_WSS_Auth, "loginName", loginName);
			if (!SPGuestSharingHelper.IsAnonymousGuestUsername(loginName))
			{
				ULS.SendTraceTag(19269249U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetImpersonationClaims: loginName is not of a valid format for anonymous guest users.");
				throw new InvalidOperationException();
			}
			yield return new JsonWebTokenClaim("upn", loginName);
			yield return new JsonWebTokenClaim("nameid", loginName);
			yield return new JsonWebTokenClaim("nii", "urn:federation:microsoftonline");
			yield return new JsonWebTokenClaim("isuser", "true");
			yield break;
		}

		// Token: 0x06011610 RID: 71184 RVA: 0x006C4940 File Offset: 0x006C2B40
		private static void AuthenticateAnonymousGuestWithToken(Uri context, JsonWebSecurityToken token, string sharingLinkSessionId)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(34936090U), ULSCat.msoulscat_WSS_Auth, "token", token);
			SecurityToken identityToken = null;
			Uri appliesTo = context;
			SecurityContext.RunAsProcess(delegate
			{
				identityToken = SPSecurityContext.SecurityTokenForAnonymousGuestUser(appliesTo, token, sharingLinkSessionId);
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
				ULS.SendTraceTag(34936091U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuestInternal: SPFederationAuthenticationModule not found");
				throw new InvalidOperationException();
			}
			SecurityContext.RunAsProcess(delegate
			{
				fam.SetPrincipalAndWriteSessionToken(genericXmlSecurityToken, SPSessionTokenWriteType.WriteSessionCookie);
			});
		}

		// Token: 0x06011611 RID: 71185 RVA: 0x006C4A64 File Offset: 0x006C2C64
		private static void AuthenticateAnonymousGuestInternal(string loginName, string sharingLinkSessionId)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(19269250U), ULSCat.msoulscat_WSS_Auth, "loginName", loginName);
			ULS.SendTraceTag(22836506U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Authenticate as anonymous guest user '{0}' with sharingLinkSessionId [{1}]", new object[]
			{
				loginName,
				sharingLinkSessionId ?? string.Empty
			});
			IEnumerable<JsonWebTokenClaim> impersonationClaims = SPGuestSharingHandler.GetImpersonationClaims(loginName);
			DateTime utcNow = DateTime.UtcNow;
			JsonWebSecurityToken jsonWebSecurityToken = new JsonWebSecurityToken("local", "local", utcNow, utcNow, impersonationClaims);
			JsonWebSecurityToken impersonationToken = SPOAuth2SecurityTokenManager.GetImpersonationToken(jsonWebSecurityToken);
			SecurityToken identityToken = null;
			Uri appliesTo = SPAlternateUrl.ContextUri;
			SecurityContext.RunAsProcess(delegate
			{
				identityToken = SPSecurityContext.SecurityTokenForAnonymousGuestUser(appliesTo, impersonationToken, sharingLinkSessionId);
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
				ULS.SendTraceTag(19269251U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuestInternal: SPFederationAuthenticationModule not found");
				throw new InvalidOperationException();
			}
			SecurityContext.RunAsProcess(delegate
			{
				fam.SetPrincipalAndWriteSessionToken(genericXmlSecurityToken, SPSessionTokenWriteType.WriteSessionCookie);
			});
		}

		// Token: 0x06011612 RID: 71186 RVA: 0x006C4BB8 File Offset: 0x006C2DB8
		private static void AuthenticateAnonymousGuestIfNeeded(SPWeb web, SPShareTokenInfo info, string sharingLinkSessionId)
		{
			bool flag = true;
			string text = SPGuestSharingHandler.GenerateLoginName(web, info);
			string currentUsername = SPGuestSharingHandler.GetCurrentUsername();
			if (!string.IsNullOrEmpty(currentUsername))
			{
				if (currentUsername.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(20502350U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "AuthenticateAnonymousGuestIfNeeded: Already authenticated as the desired anonymous guest user.");
					flag = false;
				}
				else
				{
					if (!SPGuestSharingHelper.IsAnonymousGuestUsername(currentUsername))
					{
						ULS.SendTraceTag(20502352U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AuthenticateAnonymousGuestIfNeeded: Already authenticated as an other kind of user, abort sign in and throw exception.");
						throw new InvalidOperationException();
					}
					ULS.SendTraceTag(20502351U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "AuthenticateAnonymousGuestIfNeeded: Already authenticated as an different anonymous guest user, sign out first.");
					SPGuestSharingHandler.SignOut();
				}
			}
			if (flag)
			{
				SPGuestSharingHandler.AuthenticateAnonymousGuestInternal(text, sharingLinkSessionId);
			}
		}

		// Token: 0x0400B74F RID: 46927
		private const string ClaimUsernameIssuerName = "membership";

		// Token: 0x0400B750 RID: 46928
		private const string NameIdIssuer = "urn:federation:microsoftonline";

		// Token: 0x0400B751 RID: 46929
		private const string PrimaryTokenIssuer = "local";

		// Token: 0x0400B752 RID: 46930
		private const string PrimaryTokenAudience = "local";

		// Token: 0x0400B753 RID: 46931
		private const string TokenCacheName = "Anonymous";

		// Token: 0x0400B754 RID: 46932
		private static readonly Guid hashType = Guid.Parse("0BDC0F35-A446-46D2-BDD7-66E3FC9F8B33");

		// Token: 0x0400B755 RID: 46933
		private static readonly DateTime hashStamp = DateTime.MaxValue;
	}
}
