using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IdentityModel.Tokens;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B00 RID: 6912
	public sealed class SPIdentityContext
	{
		// Token: 0x0601131A RID: 70426 RVA: 0x006AB35F File Offset: 0x006A955F
		private SPIdentityContext()
		{
		}

		// Token: 0x17005421 RID: 21537
		// (get) Token: 0x0601131B RID: 70427 RVA: 0x006AB367 File Offset: 0x006A9567
		public static SPIdentityContext SystemTenant
		{
			get
			{
				return SPIdentityContext.s_SystemTenant;
			}
		}

		// Token: 0x17005422 RID: 21538
		// (get) Token: 0x0601131C RID: 70428 RVA: 0x006AB370 File Offset: 0x006A9570
		public static SPIdentityContext Current
		{
			get
			{
				SPIdentityContext spidentityContext;
				if (SPIdentityContext.IsThreadElevated)
				{
					spidentityContext = SPIdentityContext.Elevated;
				}
				else
				{
					spidentityContext = SPIdentityContext.Create(Thread.CurrentPrincipal);
					SPApplicationPrincipalIdentity applicationPrincipal = SPSecurity.ApplicationPrincipal;
					if (applicationPrincipal != null)
					{
						spidentityContext._appId = applicationPrincipal.Name;
					}
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2168388U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Current identity context: '{0}'", new object[] { (spidentityContext == null) ? "(null)" : spidentityContext.ToString() });
				}
				return spidentityContext;
			}
		}

		// Token: 0x0601131D RID: 70429 RVA: 0x006AB3EC File Offset: 0x006A95EC
		private static SPIdentityContext Create(IPrincipal principal)
		{
			IClaimsPrincipal claimsPrincipal = principal as IClaimsPrincipal;
			if (claimsPrincipal == null)
			{
				string text = ((principal == null) ? "(null)" : principal.GetType().Name);
				ULS.SendTraceTag(2168389U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Unsupported principal type: '{0}'", new object[] { text });
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported principal type '{0}'. Ensure that Claims authentication mode is enabled.", new object[] { text }));
			}
			if (1 != claimsPrincipal.Identities.Count)
			{
				throw new ArgumentOutOfRangeException("principal", claimsPrincipal.Identities.Count, "Claims principal must contain exactly one identity.");
			}
			IClaimsIdentity claimsIdentity = claimsPrincipal.Identities[0];
			return SPIdentityContext.Create(claimsIdentity);
		}

		// Token: 0x0601131E RID: 70430 RVA: 0x006AB4A0 File Offset: 0x006A96A0
		internal static SPIdentityContext Create(IClaimsIdentity claimsIdentity)
		{
			if (claimsIdentity == null)
			{
				throw new ArgumentNullException("claimsIdentity");
			}
			SPIdentityContext spidentityContext;
			if (claimsIdentity.IsAuthenticated)
			{
				if (claimsIdentity.BootstrapToken == null)
				{
					throw new InvalidOperationException("Claims identity must have a valid bootstrap token.");
				}
				spidentityContext = SPIdentityContext.Create(claimsIdentity.Claims);
			}
			else
			{
				spidentityContext = SPIdentityContext.Anonymous;
			}
			return spidentityContext;
		}

		// Token: 0x0601131F RID: 70431 RVA: 0x006AB4EB File Offset: 0x006A96EB
		internal static SPIdentityContext DoNotCallThisTemporaryApi(SPOAuth2SecurityTokenType tokenType, IEnumerable<Microsoft.IdentityModel.Claims.Claim> claims)
		{
			if (SPOAuth2SecurityTokenType.ApplicationOnly == tokenType)
			{
				return SPIdentityContext.Elevated;
			}
			if (SPOAuth2SecurityTokenType.ApplicationAsUser == tokenType)
			{
				return SPIdentityContext.Create(claims);
			}
			throw new ArgumentOutOfRangeException("tokenType", tokenType, "Unsupported token type.");
		}

		// Token: 0x06011320 RID: 70432 RVA: 0x006AB518 File Offset: 0x006A9718
		internal static SPIdentityContext DoNotCallThis_CreateFromClaimsIdentity(IClaimsIdentity identity, out string userPrincipalName)
		{
			userPrincipalName = string.Empty;
			SPIdentityContext spidentityContext = new SPIdentityContext();
			foreach (Microsoft.IdentityModel.Claims.Claim claim in identity.Claims)
			{
				if (claim != null)
				{
					if (spidentityContext._nameId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.ProviderUserKey))
					{
						spidentityContext._nameId = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(claim.Value);
					}
					else if (spidentityContext._nameIdIssuer == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameIdIssuer))
					{
						spidentityContext._nameIdIssuer = claim.Value;
					}
					else if (spidentityContext._upn == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserLogonName))
					{
						spidentityContext._upn = claim.Value;
						spidentityContext._smtp = claim.Value;
						userPrincipalName = claim.Value;
					}
					else if (spidentityContext._appliesTo == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.ClaimProviderContext))
					{
						spidentityContext._appliesTo = new Uri(claim.Value);
					}
					else if (spidentityContext._userId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserIdentifier))
					{
						spidentityContext._userId = claim.Value;
					}
					else if (!SPKillSwitch.IsActivated(SPIdentityContext.ObjectIdKillSwitch, "09/27/2016", "Object ID Property of user."))
					{
						if (spidentityContext._objectId == null && SPClaimTypes.Equals(claim.ClaimType, SPServerToServerProtocolConstants.ObjectIdClaimType))
						{
							ULS.SendTraceTag(20252830U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Identity Object ID: '{0}'", new object[] { claim.Value });
							spidentityContext._objectId = claim.Value;
						}
						else if (spidentityContext._objectId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserObjectId))
						{
							ULS.SendTraceTag(20252831U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Identity Object ID: '{0}'", new object[] { claim.Value });
							spidentityContext._objectId = claim.Value;
						}
					}
				}
			}
			if (spidentityContext._nameId == null || spidentityContext._nameIdIssuer == null || spidentityContext._upn == null || spidentityContext._smtp == null || spidentityContext._appliesTo == null || spidentityContext._userId == null)
			{
				ULS.SendTraceTag(4571618U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPIdentityContext missing at least one expected field. (We expect nameId, nameIdIssuer, upn, smtp, appliesTo, and userId). SPIdentityContext: {0}", new object[] { spidentityContext.ToString() });
			}
			else
			{
				ULS.SendTraceTag(4571619U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Created SPIdentityContext from claims identity. SPIdentityContext: {0}", new object[] { spidentityContext.ToString() });
			}
			return spidentityContext;
		}

		// Token: 0x06011321 RID: 70433 RVA: 0x006AB7C4 File Offset: 0x006A99C4
		private static SPIdentityContext Create(IEnumerable<Microsoft.IdentityModel.Claims.Claim> claims)
		{
			if (claims == null)
			{
				throw new ArgumentNullException("claims");
			}
			SPIdentityContext spidentityContext = new SPIdentityContext();
			Microsoft.IdentityModel.Claims.Claim claim = null;
			foreach (Microsoft.IdentityModel.Claims.Claim claim2 in claims)
			{
				if (claim2 != null)
				{
					if (spidentityContext._nameId == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.NameId))
					{
						spidentityContext._nameId = claim2.Value;
					}
					else if (spidentityContext._nameIdIssuer == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.NameIdIssuer))
					{
						spidentityContext._nameIdIssuer = claim2.Value;
					}
					else if (claim == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.IdentityProvider))
					{
						claim = claim2;
					}
					else if (spidentityContext._upn == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.UserPrincipalName))
					{
						spidentityContext._upn = claim2.Value;
					}
					else if (spidentityContext._upn == null && SPClaimTypes.Equals(claim2.ClaimType, global::System.IdentityModel.Claims.ClaimTypes.Upn))
					{
						spidentityContext._upn = claim2.Value;
					}
					else if (spidentityContext._smtp == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.SMTP))
					{
						spidentityContext._smtp = claim2.Value;
					}
					else if (spidentityContext._sip == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.SIP))
					{
						spidentityContext._sip = claim2.Value;
					}
					else if (null == spidentityContext._appliesTo && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.ClaimProviderContext))
					{
						spidentityContext._appliesTo = new Uri(claim2.Value);
					}
					else if (spidentityContext._userId == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.UserIdentifier))
					{
						spidentityContext._userId = claim2.Value;
					}
					else if (spidentityContext._alternateNameId == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.AlternativeNameId))
					{
						spidentityContext._alternateNameId = claim2.Value;
					}
					else if (spidentityContext._alternateNameIdIssuer == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.AlternativeNameIdIssuer))
					{
						spidentityContext._alternateNameIdIssuer = claim2.Value;
					}
					else if (!SPKillSwitch.IsActivated(SPIdentityContext.ObjectIdKillSwitch, "09/27/2016", "Object ID Property of user.") && spidentityContext._objectId == null && SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.UserObjectId))
					{
						ULS.SendTraceTag(20252832U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Identity Object ID: '{0}'", new object[] { claim2.Value });
						spidentityContext._objectId = claim2.Value;
					}
					else if (!SPKillSwitch.IsActivated(SPIdentityContext.ObjectIdKillSwitch, "09/27/2016", "Object ID Property of user.") && spidentityContext._objectId == null && SPClaimTypes.Equals(claim2.ClaimType, SPServerToServerProtocolConstants.ObjectIdClaimType))
					{
						ULS.SendTraceTag(20252833U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Identity Object ID: '{0}'", new object[] { claim2.Value });
						spidentityContext._objectId = claim2.Value;
					}
				}
			}
			if (spidentityContext._nameIdIssuer == null && claim != null)
			{
				Microsoft.IdentityModel.Claims.Claim claim3 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(claim);
				if (claim3 != null && SPClaimTypes.Equals(claim3.ClaimType, SPClaimTypes.NameIdIssuer))
				{
					spidentityContext._nameIdIssuer = claim3.Value;
				}
			}
			if (spidentityContext._nameId != null && spidentityContext._nameId.Equals(SPApplicationOnlyIdentity.SharePointApplicationOnlyNameId.Value, StringComparison.OrdinalIgnoreCase))
			{
				spidentityContext._nameId = null;
				spidentityContext._nameIdIssuer = null;
			}
			if (spidentityContext._userId != null)
			{
				spidentityContext._cacheKey = SPClaimProviderManager.GetProviderUserKey(spidentityContext._userId);
			}
			return spidentityContext;
		}

		// Token: 0x06011322 RID: 70434 RVA: 0x006ABB58 File Offset: 0x006A9D58
		internal static SPIdentityContext Create(SPUser user)
		{
			if (user == null)
			{
				return SPIdentityContext.Anonymous;
			}
			SPIdentityContext spidentityContext = SPIdentityContext.Create(user.UserToken, user.IsShareByLinkGuestUser);
			if (user.IsShareByLinkGuestUser && !SPGuestSharingHelper.IsAnonymousGuestUsername(user.LoginName))
			{
				spidentityContext._isShareByLinkGuestUser = true;
				spidentityContext._binaryUserToken = Convert.ToBase64String(user.UserToken.BinaryToken);
				spidentityContext._userId = user.LoginName;
			}
			return spidentityContext;
		}

		// Token: 0x06011323 RID: 70435 RVA: 0x006ABBC0 File Offset: 0x006A9DC0
		private static SPIdentityContext Create(SPUserToken token, bool isShareByLinkGuestUser)
		{
			if (token == null)
			{
				ULS.SendTraceTag(24933004U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Cannot create SPIdentityContext with a null UserToken");
				throw new ArgumentNullException("token");
			}
			SPIdentityContext spidentityContext;
			try
			{
				if (!isShareByLinkGuestUser && token.IsWindowsAuthentication)
				{
					throw new NotSupportedException("Not supported in Windows authentication mode.");
				}
				if (token.IsSystemAccount)
				{
					throw new NotSupportedException("Can not create an identity context for system account user token.");
				}
				if (token.IsAnonymous)
				{
					spidentityContext = SPIdentityContext.Anonymous;
				}
				else
				{
					spidentityContext = new SPIdentityContext();
					if (!SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.NameId, out spidentityContext._nameId))
					{
						SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.PrimarySid, out spidentityContext._nameId);
					}
					SPClaim spclaim;
					if (!SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.NameIdIssuer, out spidentityContext._nameIdIssuer) && SPIdentityContext.TryFindClaim(token, SPClaimTypes.IdentityProvider, out spclaim))
					{
						Microsoft.IdentityModel.Claims.Claim claim = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(spclaim.CreateClaim());
						if (claim != null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameIdIssuer))
						{
							spidentityContext._nameIdIssuer = claim.Value;
						}
					}
					if (!SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.UserPrincipalName, out spidentityContext._upn))
					{
						SPIdentityContext.TryFindClaimValue(token, global::System.IdentityModel.Claims.ClaimTypes.Upn, out spidentityContext._upn);
					}
					SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.SMTP, out spidentityContext._smtp);
					SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.SIP, out spidentityContext._sip);
					SPAppPrincipalToken appPrincipalToken = SPUserToken.GetAppPrincipalToken(token.BinaryToken);
					if (appPrincipalToken != null)
					{
						spidentityContext._appId = appPrincipalToken.Name;
					}
					if (token.IsAppAccount)
					{
						if (string.IsNullOrEmpty(spidentityContext._appId))
						{
							throw new InvalidOperationException("Application-only SPUserToken does not specify an application identifier.");
						}
						spidentityContext._nameId = null;
						spidentityContext._nameIdIssuer = null;
					}
					string text;
					if (SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.ClaimProviderContext, out text) && !string.IsNullOrEmpty(text))
					{
						spidentityContext._appliesTo = new Uri(text);
					}
					byte[] sid = token.GetSid();
					if (sid != null)
					{
						try
						{
							string accountName = SPUtility.GetAccountName(Encoding.UTF8.GetString(sid));
							if (!string.IsNullOrEmpty(accountName))
							{
								spidentityContext._cacheKey = accountName;
							}
						}
						catch (ArgumentException ex)
						{
							ULS.SendTraceTag(2416650U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "UTF8Decoder failed to read token sid for identity: {0}, Exception: {1}", new object[] { spidentityContext, ex });
						}
					}
					string claimsUserLoginName = token.GetClaimsUserLoginName();
					if (!string.IsNullOrEmpty(claimsUserLoginName))
					{
						spidentityContext._userId = SPUtility.GetAccountName(claimsUserLoginName);
					}
					SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.AlternativeNameId, out spidentityContext._alternateNameId);
					SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.AlternativeNameIdIssuer, out spidentityContext._alternateNameIdIssuer);
					if (!SPKillSwitch.IsActivated(SPIdentityContext.ObjectIdKillSwitch, "09/27/2016", "Object ID Property of user."))
					{
						SPIdentityContext.TryFindClaimValue(token, SPClaimTypes.UserObjectId, out spidentityContext._objectId);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(2466706U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex2, "Exception occurred while creating an SPIdentityContext from SPUserToken '{0}'.", new object[] { HexStringConverter.FromByteArray(token.BinaryToken) });
				throw;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2168390U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Created identity context from SPUserToken: {0}", new object[] { (spidentityContext == null) ? "(null)" : spidentityContext.ToString() });
			}
			return spidentityContext;
		}

		// Token: 0x06011324 RID: 70436 RVA: 0x006ABED8 File Offset: 0x006AA0D8
		public static SPIdentityContext Create(SPUserToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			return SPIdentityContext.Create(token, false);
		}

		// Token: 0x06011325 RID: 70437 RVA: 0x006ABEF0 File Offset: 0x006AA0F0
		private static bool TryFindClaim(SPUserToken token, string claimType, out SPClaim claim)
		{
			claim = null;
			string text;
			if (token.TryFindClaim(claimType, out text) && !string.IsNullOrEmpty(text))
			{
				claim = SPClaimProviderManager.Local.DecodeClaim(text);
			}
			return null != claim;
		}

		// Token: 0x06011326 RID: 70438 RVA: 0x006ABF28 File Offset: 0x006AA128
		private static bool TryFindClaimValue(SPUserToken token, string claimType, out string claimValue)
		{
			SPClaim spclaim;
			if (!SPIdentityContext.TryFindClaim(token, claimType, out spclaim) || spclaim == null)
			{
				claimValue = null;
				return false;
			}
			claimValue = spclaim.Value;
			return true;
		}

		// Token: 0x17005423 RID: 21539
		// (get) Token: 0x06011327 RID: 70439 RVA: 0x006ABF51 File Offset: 0x006AA151
		internal bool IsElevated
		{
			get
			{
				return this == SPIdentityContext.Elevated;
			}
		}

		// Token: 0x17005424 RID: 21540
		// (get) Token: 0x06011328 RID: 70440 RVA: 0x006ABF5B File Offset: 0x006AA15B
		internal bool IsAnonymous
		{
			get
			{
				return this == SPIdentityContext.Anonymous;
			}
		}

		// Token: 0x17005425 RID: 21541
		// (get) Token: 0x06011329 RID: 70441 RVA: 0x006ABF65 File Offset: 0x006AA165
		internal bool IsSystemTenant
		{
			get
			{
				return this == SPIdentityContext.s_SystemTenant;
			}
		}

		// Token: 0x17005426 RID: 21542
		// (get) Token: 0x0601132A RID: 70442 RVA: 0x006ABF6F File Offset: 0x006AA16F
		internal string UPN
		{
			get
			{
				return this._upn;
			}
		}

		// Token: 0x17005427 RID: 21543
		// (get) Token: 0x0601132B RID: 70443 RVA: 0x006ABF77 File Offset: 0x006AA177
		public string ObjectId
		{
			get
			{
				return this._objectId;
			}
		}

		// Token: 0x17005428 RID: 21544
		// (get) Token: 0x0601132C RID: 70444 RVA: 0x006ABF80 File Offset: 0x006AA180
		internal string NameId
		{
			get
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(this._nameId))
				{
					text = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(this._nameId);
				}
				return text;
			}
		}

		// Token: 0x17005429 RID: 21545
		// (get) Token: 0x0601132D RID: 70445 RVA: 0x006ABFAD File Offset: 0x006AA1AD
		private bool IsLegacyWindowsUser
		{
			get
			{
				return this._isWindowsLegacyUser;
			}
		}

		// Token: 0x1700542A RID: 21546
		// (get) Token: 0x0601132E RID: 70446 RVA: 0x006ABFB5 File Offset: 0x006AA1B5
		internal bool IsShareByLinkGuestUser
		{
			get
			{
				return this._isShareByLinkGuestUser;
			}
		}

		// Token: 0x1700542B RID: 21547
		// (get) Token: 0x0601132F RID: 70447 RVA: 0x006ABFBD File Offset: 0x006AA1BD
		internal static bool IsThreadElevated
		{
			get
			{
				return Thread.CurrentPrincipal == null || SPSecurity.ImpersonatingSelf;
			}
		}

		// Token: 0x1700542C RID: 21548
		// (get) Token: 0x06011330 RID: 70448 RVA: 0x006ABFCD File Offset: 0x006AA1CD
		internal bool IsAppOnly
		{
			get
			{
				return this._nameId == null && null != this._appId;
			}
		}

		// Token: 0x06011331 RID: 70449 RVA: 0x006AC00C File Offset: 0x006AA20C
		public IDisposable Impersonate()
		{
			if (this.IsElevated)
			{
				ULS.SendTraceTag(7628562U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Cannot impersonate an elevated identity.");
				throw new InvalidOperationException("Cannot impersonate an elevated identity.");
			}
			if (this.IsAnonymous)
			{
				ULS.SendTraceTag(7628563U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Cannot impersonate an anonymous identity.");
				throw new InvalidOperationException("Cannot impersonate an anonymous identity.");
			}
			if (this.IsSystemTenant)
			{
				ULS.SendTraceTag(7628564U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "System tenant identity does not support impersonation.");
				throw new NotSupportedException("System tenant identity does not support impersonation.");
			}
			if (null == this._appliesTo)
			{
				throw new NotSupportedException("Insufficient identity context for impersonation.");
			}
			IEnumerable<JsonWebTokenClaim> impersonationClaims = this.GetImpersonationClaims();
			DateTime utcNow = DateTime.UtcNow;
			JsonWebSecurityToken jsonWebSecurityToken = new JsonWebSecurityToken("local", "local", utcNow, utcNow, impersonationClaims);
			JsonWebSecurityToken impersonationToken = SPOAuth2SecurityTokenManager.GetImpersonationToken(jsonWebSecurityToken);
			SecurityToken identityToken = null;
			SecurityContext.RunAsProcess(delegate
			{
				identityToken = SPSecurityContext.SecurityTokenForApplicationAuthentication(this._appliesTo, impersonationToken, false);
			});
			IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(identityToken);
			claimsIdentityFromSecurityToken.BootstrapToken = identityToken;
			SPAppPrincipalToken spappPrincipalToken = null;
			if (this._appId != null)
			{
				spappPrincipalToken = SPAppPrincipalToken.FromAppPrincipalName(this._appId);
			}
			return SPSecurity.Impersonate(claimsIdentityFromSecurityToken, spappPrincipalToken);
		}

		// Token: 0x06011332 RID: 70450 RVA: 0x006AC384 File Offset: 0x006AA584
		private IEnumerable<JsonWebTokenClaim> GetImpersonationClaims()
		{
			if (this.IsElevated)
			{
				yield return new JsonWebTokenClaim("nameid", SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier);
			}
			else if (this._nameId != null)
			{
				yield return new JsonWebTokenClaim("nameid", this._nameId);
				if (this._nameIdIssuer != null)
				{
					yield return new JsonWebTokenClaim("nii", this._nameIdIssuer);
				}
				yield return new JsonWebTokenClaim("isuser", "true");
				if (this._upn != null)
				{
					yield return new JsonWebTokenClaim("upn", this._upn);
				}
				if (this._appId != null)
				{
					yield return new JsonWebTokenClaim("actor", this._appId);
				}
			}
			else if (this.IsAppOnly)
			{
				yield return new JsonWebTokenClaim("nameid", this._appId);
			}
			yield break;
		}

		// Token: 0x06011333 RID: 70451 RVA: 0x006AC6E4 File Offset: 0x006AA8E4
		internal IEnumerable<JsonWebTokenClaim> GetOutboundS2SClaims()
		{
			if (this.IsAppOnly)
			{
				ULS.SendTraceTag(7628565U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Do not create outbound claims for app only identity.");
				throw new NotSupportedException("Do not know how to create outbound claims for app only identity");
			}
			if (this.IsElevated)
			{
				ULS.SendTraceTag(7628566U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Return no outbound claims for the elevated identity.");
			}
			else if (this.IsSystemTenant)
			{
				ULS.SendTraceTag(7628567U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Return no outbound claims for the system tenant identity.");
			}
			else
			{
				if (this._nameId != null)
				{
					yield return new JsonWebTokenClaim("nameid", this._nameId);
				}
				if (this._nameIdIssuer != null)
				{
					yield return new JsonWebTokenClaim("nii", this._nameIdIssuer);
				}
				if (this._upn != null)
				{
					yield return new JsonWebTokenClaim("upn", this._upn);
				}
				if (this._smtp != null)
				{
					yield return new JsonWebTokenClaim("smtp", this._smtp);
				}
				else if (this._upn != null)
				{
					ULS.SendTraceTag(2168391U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Using UPN '{0}' for SMTP claim", new object[] { this._upn });
					yield return new JsonWebTokenClaim("smtp", this._upn);
				}
				if (this._sip != null)
				{
					yield return new JsonWebTokenClaim("sip", this._sip);
				}
				if (!SPKillSwitch.IsActivated(SPServerToServerProtocolConstants.IPAddressClaimForOAuthOutgoing, "02/04/2018", "SPPOP_IPAddressClaimForOAuthOutgoingKillSwitch"))
				{
					SPOutgoingContext reqCtx = SPThreadContext.GetWithoutCreating<SPOutgoingContext>();
					if (reqCtx != null && !string.IsNullOrWhiteSpace(reqCtx.IPAddress))
					{
						ULS.SendTraceTag(35774994U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Add IP Address of user.");
						yield return new JsonWebTokenClaim(SPServerToServerProtocolConstants.IPAddressClaimType, reqCtx.IPAddress);
					}
				}
			}
			yield break;
		}

		// Token: 0x06011334 RID: 70452 RVA: 0x006AC934 File Offset: 0x006AAB34
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetIdentityResolverClaims()
		{
			if (this.IsElevated || this.IsAppOnly)
			{
				ULS.SendTraceTag(7628568U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Return no claims for the elevated identity.");
			}
			else
			{
				if (this._nameId != null)
				{
					yield return new Microsoft.IdentityModel.Claims.Claim(SPClaimTypes.NameId, this._nameId);
				}
				if (this._nameIdIssuer != null)
				{
					Microsoft.IdentityModel.Claims.Claim niiClaim = new Microsoft.IdentityModel.Claims.Claim(SPClaimTypes.NameIdIssuer, this._nameIdIssuer);
					Microsoft.IdentityModel.Claims.Claim idpClaim = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToInternal(niiClaim);
					if (idpClaim != null)
					{
						yield return idpClaim;
					}
				}
				if (this._upn != null)
				{
					yield return new Microsoft.IdentityModel.Claims.Claim(SPClaimTypes.UserPrincipalName, this._upn);
				}
				if (this._smtp != null)
				{
					yield return new Microsoft.IdentityModel.Claims.Claim(SPClaimTypes.SMTP, this._smtp);
				}
				if (this._sip != null)
				{
					yield return new Microsoft.IdentityModel.Claims.Claim(SPClaimTypes.SIP, this._sip);
				}
			}
			yield break;
		}

		// Token: 0x06011335 RID: 70453 RVA: 0x006ACB70 File Offset: 0x006AAD70
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetOutboundApplicationContextTokenClaims()
		{
			foreach (Microsoft.IdentityModel.Claims.Claim userIdentityClaim in this.GetUserDelegationCreationClaims())
			{
				yield return userIdentityClaim;
			}
			if (this.IsElevated || this.IsAppOnly || this.IsAnonymous)
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("returnValue", "Token");
			}
			else
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("returnValue", "TokenWithRefreshToken");
			}
			yield break;
		}

		// Token: 0x06011336 RID: 70454 RVA: 0x006ACD3C File Offset: 0x006AAF3C
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetUserDelegationCreationClaims()
		{
			if (this.IsElevated || this.IsAppOnly || this.IsAnonymous)
			{
				ULS.SendTraceTag(2397666U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityContext!GetDelegationCreationClaims: IsElevated: '{0}', IsAppOnly: '{1}', IsAnonymous: '{2}'. Not generating delegation creation claims", new object[] { this.IsElevated, this.IsAppOnly, this.IsAnonymous });
			}
			else
			{
				if (!string.IsNullOrWhiteSpace(this._nameId))
				{
					yield return new Microsoft.IdentityModel.Claims.Claim("nameId", this._nameId);
				}
				if (!string.IsNullOrWhiteSpace(this._nameIdIssuer))
				{
					yield return new Microsoft.IdentityModel.Claims.Claim("identityProvider", this._nameIdIssuer);
				}
			}
			yield break;
		}

		// Token: 0x06011337 RID: 70455 RVA: 0x006ACF08 File Offset: 0x006AB108
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetAlternateNameIdentifierClaims()
		{
			if (this.IsElevated || this.IsAppOnly || this.IsAnonymous)
			{
				ULS.SendTraceTag(6834402U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityContext!GetAlternateUserDelegationCreationClaims_: IsElevated: '{0}', IsAppOnly: '{1}', IsAnonymous: '{2}'. Not generating delegation creation claims", new object[] { this.IsElevated, this.IsAppOnly, this.IsAnonymous });
			}
			else
			{
				if (!string.IsNullOrWhiteSpace(this._alternateNameId))
				{
					yield return new Microsoft.IdentityModel.Claims.Claim(SPClaimTypes.AlternativeNameId, this._alternateNameId);
				}
				if (!string.IsNullOrWhiteSpace(this._alternateNameIdIssuer))
				{
					yield return new Microsoft.IdentityModel.Claims.Claim(SPClaimTypes.AlternativeNameIdIssuer, this._alternateNameIdIssuer);
				}
			}
			yield break;
		}

		// Token: 0x06011338 RID: 70456 RVA: 0x006AD0E0 File Offset: 0x006AB2E0
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetImplicitFlowClaims()
		{
			if (this.IsElevated || this.IsAppOnly || this.IsAnonymous)
			{
				ULS.SendTraceTag(2462110U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityContext!GetImplicitFlowClaims: IsElevated: '{0}', IsAppOnly: '{1}', IsAnonymous: '{2}'. Can not generate Implicit flow token", new object[] { this.IsElevated, this.IsAppOnly, this.IsAnonymous });
				throw new NotSupportedException("Cannot generate implicit flow for current identity");
			}
			if (!string.IsNullOrWhiteSpace(this._nameId))
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("nameid", this._nameId);
			}
			if (!string.IsNullOrWhiteSpace(this._nameIdIssuer))
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("nii", this._nameIdIssuer);
			}
			yield break;
		}

		// Token: 0x06011339 RID: 70457 RVA: 0x006AD0FD File Offset: 0x006AB2FD
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetLoopbackClaims(bool allowAppOnly)
		{
			return this.GetLoopbackClaims(allowAppOnly, SPOAuthTokenScenario.Default);
		}

		// Token: 0x0601133A RID: 70458 RVA: 0x006AD3D4 File Offset: 0x006AB5D4
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetLoopbackClaims(bool allowAppOnly, SPOAuthTokenScenario scenario)
		{
			if (this.IsLegacyWindowsUser || this.IsElevated || (!allowAppOnly && this.IsAppOnly))
			{
				ULS.SendTraceTag(2397667U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Unsupported request for loopback token for user '{0}'. [IsLegacyWindowsUser: {1}], [IsElevated: {2}], [IsAppOnly: {3}]", new object[] { this._nameId, this.IsLegacyWindowsUser, this.IsElevated, this.IsAppOnly });
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Not supported in Windows Legacy authentication mode. [NameId: {0}] [UserId: {1}]", new object[] { this._nameId, this._userId }));
			}
			if (this._userId != null)
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("nameid", this._userId);
			}
			yield return new Microsoft.IdentityModel.Claims.Claim("nii", "microsoft.sharepoint");
			yield return new Microsoft.IdentityModel.Claims.Claim("isuser", "true");
			if (this._cacheKey != null)
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("cachekey", this._cacheKey);
			}
			if (this.IsShareByLinkGuestUser && !SPGuestSharingHelper.IsAnonymousGuestUsername(this._nameId))
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("isguestuser", "true");
				yield return new Microsoft.IdentityModel.Claims.Claim("guestusertoken", this._binaryUserToken);
			}
			yield break;
		}

		// Token: 0x0601133B RID: 70459 RVA: 0x006AD714 File Offset: 0x006AB914
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetVerificationLoopbackClaims(bool allowAppOnlyTokens)
		{
			if (this.IsLegacyWindowsUser || this.IsElevated || (!allowAppOnlyTokens && this.IsAppOnly))
			{
				ULS.SendTraceTag(6624845U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Unsupported request for loopback token for user '{0}'. [IsLegacyWindowsUser: {1}], [IsElevated: {2}], [IsAppOnly: {3}]", new object[] { this._nameId, this.IsLegacyWindowsUser, this.IsElevated, this.IsAppOnly });
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Not supported in Windows Legacy authentication mode or elevated-privileges/app-only identity context. [NameId: {0}] [UserId: {1}]", new object[] { this._nameId, this._userId }));
			}
			if (this._nameId != null)
			{
				string nameIdWithoutLiveDotComSuffix = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(this._nameId);
				yield return new Microsoft.IdentityModel.Claims.Claim("nameid", nameIdWithoutLiveDotComSuffix);
				yield return new Microsoft.IdentityModel.Claims.Claim("nii", this._nameIdIssuer);
			}
			if (this.IsAppOnly)
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("isuser", "false");
			}
			else
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("isuser", "true");
			}
			if (this._cacheKey != null)
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("cachekey", this._cacheKey);
			}
			if (this.IsShareByLinkGuestUser && !SPGuestSharingHelper.IsAnonymousGuestUsername(this._nameId))
			{
				yield return new Microsoft.IdentityModel.Claims.Claim("isguestuser", "true");
				yield return new Microsoft.IdentityModel.Claims.Claim("guestusertoken", this._binaryUserToken);
			}
			yield break;
		}

		// Token: 0x0601133C RID: 70460 RVA: 0x006AD874 File Offset: 0x006ABA74
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetSmtpClaims()
		{
			if (this._smtp != null)
			{
				ULS.SendTraceTag(3495187U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using '{0}' for SMTP claim", new object[] { this._smtp });
				yield return new Microsoft.IdentityModel.Claims.Claim("smtp", this._smtp);
			}
			else
			{
				ULS.SendTraceTag(3495189U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Context has no SMTP/UPN claims. IdentityContext: '{0}'", new object[] { this });
			}
			yield break;
		}

		// Token: 0x0601133D RID: 70461 RVA: 0x006AD9D0 File Offset: 0x006ABBD0
		internal IEnumerable<Microsoft.IdentityModel.Claims.Claim> GetUpnClaims()
		{
			if (this._upn != null)
			{
				ULS.SendTraceTag(6423840U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using UPN '{0}' for UPN claim", new object[] { this._upn });
				yield return new Microsoft.IdentityModel.Claims.Claim("upn", this._upn);
			}
			else
			{
				ULS.SendTraceTag(6423841U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Context has no UPN claims. IdentityContext: '{0}'", new object[] { this });
			}
			yield break;
		}

		// Token: 0x0601133E RID: 70462 RVA: 0x006AD9F0 File Offset: 0x006ABBF0
		internal void WriteTo(XmlDictionaryWriter writer, IIdentityClaimsResolver resolver)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (resolver == null)
			{
				throw new ArgumentNullException("resolver");
			}
			ULS.SendTraceTag(2168392U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Serializing identity context.");
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Serializing identity context"))
			{
				try
				{
					writer.WriteStartElement("spi", null);
					writer.WriteAttributeString("type", "object");
					if (this.IsSystemTenant)
					{
						writer.WriteElementString("wni", this._nameId);
					}
					else if (this.IsElevated)
					{
						writer.WriteElementString("wni", this._nameId);
					}
					else if (this.IsAnonymous)
					{
						writer.WriteElementString("wni", this._nameId);
					}
					else
					{
						IEnumerable<Microsoft.IdentityModel.Claims.Claim> identityResolverClaims = this.GetIdentityResolverClaims();
						byte[] identityKey = resolver.GetIdentityKey(identityResolverClaims);
						if (identityKey != null)
						{
							writer.WriteStartElement("uid");
							writer.WriteBase64(identityKey, 0, identityKey.Length);
							writer.WriteEndElement();
						}
						if (this._appId != null)
						{
							writer.WriteElementString("aid", this._appId);
						}
						if (null != this._appliesTo)
						{
							writer.WriteElementString("ato", this._appliesTo.ToString());
						}
					}
					writer.WriteEndElement();
					writer.Flush();
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.SerializeOAuthS2SCredentials, 1L);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.SerializeOAuthS2SCredentialsLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
				}
				catch (Exception ex)
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.SerializeOAuthS2SCredentialsErrors, 1L);
					if (!(ex is ThreadAbortException))
					{
						ULS.SendExceptionTag(2168393U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex);
					}
					throw;
				}
			}
		}

		// Token: 0x0601133F RID: 70463 RVA: 0x006ADBC8 File Offset: 0x006ABDC8
		internal static SPIdentityContext ReadFrom(XmlDictionaryReader reader, IIdentityClaimsResolver resolver)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (resolver == null)
			{
				throw new ArgumentNullException("resolver");
			}
			ULS.SendTraceTag(2168394U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Deserializing SPIdentityContext.");
			SPIdentityContext spidentityContext;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Deserializing SPIdentityContext"))
			{
				try
				{
					string text = null;
					byte[] array = null;
					string text2 = null;
					string text3 = null;
					if (reader.EOF)
					{
						ULS.SendTraceTag(2168395U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Reader is at EOF deserializing SPIdentityContext. Returning (null)");
						spidentityContext = null;
					}
					else
					{
						int depth = reader.Depth;
						reader.ReadStartElement("spi");
						while (!reader.EOF)
						{
							if (reader.NodeType == XmlNodeType.Element)
							{
								if (reader.LocalName == "wni")
								{
									text = reader.ReadElementContentAsString();
									continue;
								}
								if (reader.LocalName == "uid")
								{
									array = reader.ReadElementContentAsBase64();
									continue;
								}
								if (reader.LocalName == "aid")
								{
									text2 = reader.ReadElementContentAsString();
									continue;
								}
								if (reader.LocalName == "ato")
								{
									text3 = reader.ReadElementContentAsString();
									continue;
								}
							}
							else if (reader.Depth == depth)
							{
								reader.ReadEndElement();
								break;
							}
							reader.Read();
						}
						SPIdentityContext spidentityContext2;
						if (string.Equals(text, SPIdentityContext.s_SystemTenant._nameId, StringComparison.Ordinal))
						{
							spidentityContext2 = SPIdentityContext.s_SystemTenant;
						}
						else if (string.Equals(text, SPIdentityContext.Elevated._nameId, StringComparison.Ordinal))
						{
							spidentityContext2 = SPIdentityContext.Elevated;
						}
						else if (string.Equals(text, SPIdentityContext.Anonymous._nameId, StringComparison.Ordinal))
						{
							spidentityContext2 = SPIdentityContext.Anonymous;
						}
						else
						{
							IEnumerable<Microsoft.IdentityModel.Claims.Claim> enumerable = null;
							if (array != null)
							{
								enumerable = resolver.GetIdentityClaims(array);
							}
							spidentityContext2 = SPIdentityContext.Create(enumerable);
							if (text2 != null)
							{
								spidentityContext2._appId = text2;
							}
							if (!string.IsNullOrEmpty(text3))
							{
								spidentityContext2._appliesTo = new Uri(text3);
							}
							spidentityContext2._nameId = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(spidentityContext2._nameId);
						}
						SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.DeserializeOAuthS2SCredentials, 1L);
						SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.DeserializeOAuthS2SCredentialsLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
						spidentityContext = spidentityContext2;
					}
				}
				catch (Exception ex)
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.DeserializeOAuthS2SCredentialsErrors, 1L);
					if (!(ex is ThreadAbortException))
					{
						ULS.SendExceptionTag(2168396U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex);
					}
					throw;
				}
			}
			return spidentityContext;
		}

		// Token: 0x06011340 RID: 70464 RVA: 0x006ADE44 File Offset: 0x006AC044
		public override string ToString()
		{
			string @string;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream, Encoding.UTF8, false))
				{
					xmlDictionaryWriter.WriteStartElement("root", null);
					xmlDictionaryWriter.WriteAttributeString("type", "object");
					if (this.IsSystemTenant)
					{
						xmlDictionaryWriter.WriteElementString("systemTenant", "true");
					}
					if (this.IsElevated)
					{
						xmlDictionaryWriter.WriteElementString("elevated", "true");
					}
					if (this.IsAnonymous)
					{
						xmlDictionaryWriter.WriteElementString("anonymous", "true");
					}
					if (this._nameId != null)
					{
						xmlDictionaryWriter.WriteElementString("nameid", this._nameId);
					}
					if (this._nameIdIssuer != null)
					{
						xmlDictionaryWriter.WriteElementString("nii", this._nameIdIssuer);
					}
					if (this._appId != null)
					{
						xmlDictionaryWriter.WriteElementString("appid", this._appId);
					}
					if (this._upn != null)
					{
						xmlDictionaryWriter.WriteElementString("upn", this._upn);
					}
					if (this._smtp != null)
					{
						xmlDictionaryWriter.WriteElementString("smtp", this._smtp);
					}
					if (this._sip != null)
					{
						xmlDictionaryWriter.WriteElementString("sip", this._sip);
					}
					if (this._objectId != null)
					{
						xmlDictionaryWriter.WriteElementString("objectid", this._objectId);
					}
					if (this._userId != null)
					{
						xmlDictionaryWriter.WriteElementString("userId", this._userId);
					}
					if (null != this._appliesTo)
					{
						xmlDictionaryWriter.WriteElementString("appliesTo", this._appliesTo.AbsoluteUri);
					}
					xmlDictionaryWriter.WriteEndElement();
				}
				@string = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			return @string;
		}

		// Token: 0x0400B69B RID: 46747
		private string _nameId;

		// Token: 0x0400B69C RID: 46748
		private string _nameIdIssuer;

		// Token: 0x0400B69D RID: 46749
		private string _appId;

		// Token: 0x0400B69E RID: 46750
		private string _userId;

		// Token: 0x0400B69F RID: 46751
		private string _alternateNameId;

		// Token: 0x0400B6A0 RID: 46752
		private string _alternateNameIdIssuer;

		// Token: 0x0400B6A1 RID: 46753
		private string _cacheKey;

		// Token: 0x0400B6A2 RID: 46754
		private string _objectId;

		// Token: 0x0400B6A3 RID: 46755
		private bool _isWindowsLegacyUser;

		// Token: 0x0400B6A4 RID: 46756
		private bool _isShareByLinkGuestUser;

		// Token: 0x0400B6A5 RID: 46757
		private string _binaryUserToken;

		// Token: 0x0400B6A6 RID: 46758
		private string _upn;

		// Token: 0x0400B6A7 RID: 46759
		private string _smtp;

		// Token: 0x0400B6A8 RID: 46760
		private string _sip;

		// Token: 0x0400B6A9 RID: 46761
		private static Guid ObjectIdKillSwitch = new Guid("32df9f15-2677-4cf1-9e4f-62e6197ebb78");

		// Token: 0x0400B6AA RID: 46762
		private Uri _appliesTo;

		// Token: 0x0400B6AB RID: 46763
		private static readonly SPIdentityContext Elevated = new SPIdentityContext
		{
			_nameId = "."
		};

		// Token: 0x0400B6AC RID: 46764
		private static readonly SPIdentityContext Anonymous = new SPIdentityContext
		{
			_nameId = "@",
			_userId = "@"
		};

		// Token: 0x0400B6AD RID: 46765
		private static readonly SPIdentityContext s_SystemTenant = new SPIdentityContext
		{
			_nameId = "system@"
		};

		// Token: 0x02001B01 RID: 6913
		private static class XmlElementNames
		{
			// Token: 0x0400B6AE RID: 46766
			internal const string IdentityObject = "spi";

			// Token: 0x0400B6AF RID: 46767
			internal const string WellKnownIdentity = "wni";

			// Token: 0x0400B6B0 RID: 46768
			internal const string UserKey = "uid";

			// Token: 0x0400B6B1 RID: 46769
			internal const string AppIdentity = "aid";

			// Token: 0x0400B6B2 RID: 46770
			internal const string AppliesTo = "ato";
		}
	}
}
