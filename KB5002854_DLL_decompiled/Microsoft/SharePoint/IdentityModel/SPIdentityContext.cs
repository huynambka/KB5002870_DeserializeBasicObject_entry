using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IdentityModel.Claims;
using System.IdentityModel.Tokens;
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

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPIdentityContext
{
	private static class XmlElementNames
	{
		internal const string IdentityObject = "spi";

		internal const string WellKnownIdentity = "wni";

		internal const string UserKey = "uid";

		internal const string AppIdentity = "aid";

		internal const string AppliesTo = "ato";
	}

	private string _nameId;

	private string _nameIdIssuer;

	private string _appId;

	private string _userId;

	private string _alternateNameId;

	private string _alternateNameIdIssuer;

	private string _cacheKey;

	private string _objectId;

	private bool _isWindowsLegacyUser;

	private bool _isShareByLinkGuestUser;

	private string _binaryUserToken;

	private string _upn;

	private string _smtp;

	private string _sip;

	private static Guid ObjectIdKillSwitch = new Guid("32df9f15-2677-4cf1-9e4f-62e6197ebb78");

	private Uri _appliesTo;

	private static readonly SPIdentityContext Elevated = new SPIdentityContext
	{
		_nameId = "."
	};

	private static readonly SPIdentityContext Anonymous = new SPIdentityContext
	{
		_nameId = "@",
		_userId = "@"
	};

	private static readonly SPIdentityContext s_SystemTenant = new SPIdentityContext
	{
		_nameId = "system@"
	};

	public static SPIdentityContext SystemTenant => s_SystemTenant;

	public static SPIdentityContext Current
	{
		get
		{
			SPIdentityContext sPIdentityContext;
			if (IsThreadElevated)
			{
				sPIdentityContext = Elevated;
			}
			else
			{
				sPIdentityContext = Create(Thread.CurrentPrincipal);
				SPApplicationPrincipalIdentity applicationPrincipal = SPSecurity.ApplicationPrincipal;
				if (applicationPrincipal != null)
				{
					sPIdentityContext._appId = applicationPrincipal.Name;
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2168388u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Current identity context: '{0}'", (sPIdentityContext == null) ? "(null)" : sPIdentityContext.ToString());
			}
			return sPIdentityContext;
		}
	}

	internal bool IsElevated => this == Elevated;

	internal bool IsAnonymous => this == Anonymous;

	internal bool IsSystemTenant => this == s_SystemTenant;

	internal string UPN => _upn;

	public string ObjectId => _objectId;

	internal string NameId
	{
		get
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(_nameId))
			{
				result = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(_nameId);
			}
			return result;
		}
	}

	private bool IsLegacyWindowsUser => _isWindowsLegacyUser;

	internal bool IsShareByLinkGuestUser => _isShareByLinkGuestUser;

	internal static bool IsThreadElevated
	{
		get
		{
			if (Thread.CurrentPrincipal != null)
			{
				return SPSecurity.ImpersonatingSelf;
			}
			return true;
		}
	}

	internal bool IsAppOnly
	{
		get
		{
			if (_nameId == null)
			{
				return null != _appId;
			}
			return false;
		}
	}

	private SPIdentityContext()
	{
	}

	private static SPIdentityContext Create(IPrincipal principal)
	{
		IClaimsPrincipal val = (IClaimsPrincipal)((principal is IClaimsPrincipal) ? principal : null);
		if (val == null)
		{
			string text = ((principal == null) ? "(null)" : principal.GetType().Name);
			ULS.SendTraceTag(2168389u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Unsupported principal type: '{0}'", text);
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported principal type '{0}'. Ensure that Claims authentication mode is enabled.", new object[1] { text }));
		}
		if (1 != val.Identities.Count)
		{
			throw new ArgumentOutOfRangeException("principal", val.Identities.Count, "Claims principal must contain exactly one identity.");
		}
		IClaimsIdentity claimsIdentity = val.Identities[0];
		return Create(claimsIdentity);
	}

	internal static SPIdentityContext Create(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			throw new ArgumentNullException("claimsIdentity");
		}
		if (((IIdentity)claimsIdentity).IsAuthenticated)
		{
			if (claimsIdentity.BootstrapToken == null)
			{
				throw new InvalidOperationException("Claims identity must have a valid bootstrap token.");
			}
			return Create((IEnumerable<Claim>)claimsIdentity.Claims);
		}
		return Anonymous;
	}

	internal static SPIdentityContext DoNotCallThisTemporaryApi(SPOAuth2SecurityTokenType tokenType, IEnumerable<Claim> claims)
	{
		if (SPOAuth2SecurityTokenType.ApplicationOnly == tokenType)
		{
			return Elevated;
		}
		if (SPOAuth2SecurityTokenType.ApplicationAsUser == tokenType)
		{
			return Create(claims);
		}
		throw new ArgumentOutOfRangeException("tokenType", tokenType, "Unsupported token type.");
	}

	internal static SPIdentityContext DoNotCallThis_CreateFromClaimsIdentity(IClaimsIdentity identity, out string userPrincipalName)
	{
		userPrincipalName = string.Empty;
		SPIdentityContext sPIdentityContext = new SPIdentityContext();
		foreach (Claim claim in identity.Claims)
		{
			if (claim == null)
			{
				continue;
			}
			if (sPIdentityContext._nameId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.ProviderUserKey))
			{
				sPIdentityContext._nameId = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(claim.Value);
			}
			else if (sPIdentityContext._nameIdIssuer == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameIdIssuer))
			{
				sPIdentityContext._nameIdIssuer = claim.Value;
			}
			else if (sPIdentityContext._upn == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserLogonName))
			{
				sPIdentityContext._upn = claim.Value;
				sPIdentityContext._smtp = claim.Value;
				userPrincipalName = claim.Value;
			}
			else if (sPIdentityContext._appliesTo == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.ClaimProviderContext))
			{
				sPIdentityContext._appliesTo = new Uri(claim.Value);
			}
			else if (sPIdentityContext._userId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserIdentifier))
			{
				sPIdentityContext._userId = claim.Value;
			}
			else if (!SPKillSwitch.IsActivated(ObjectIdKillSwitch, "09/27/2016", "Object ID Property of user."))
			{
				if (sPIdentityContext._objectId == null && SPClaimTypes.Equals(claim.ClaimType, SPServerToServerProtocolConstants.ObjectIdClaimType))
				{
					ULS.SendTraceTag(20252830u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Identity Object ID: '{0}'", claim.Value);
					sPIdentityContext._objectId = claim.Value;
				}
				else if (sPIdentityContext._objectId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserObjectId))
				{
					ULS.SendTraceTag(20252831u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Identity Object ID: '{0}'", claim.Value);
					sPIdentityContext._objectId = claim.Value;
				}
			}
		}
		if (sPIdentityContext._nameId == null || sPIdentityContext._nameIdIssuer == null || sPIdentityContext._upn == null || sPIdentityContext._smtp == null || sPIdentityContext._appliesTo == null || sPIdentityContext._userId == null)
		{
			ULS.SendTraceTag(4571618u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPIdentityContext missing at least one expected field. (We expect nameId, nameIdIssuer, upn, smtp, appliesTo, and userId). SPIdentityContext: {0}", sPIdentityContext.ToString());
		}
		else
		{
			ULS.SendTraceTag(4571619u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Created SPIdentityContext from claims identity. SPIdentityContext: {0}", sPIdentityContext.ToString());
		}
		return sPIdentityContext;
	}

	private static SPIdentityContext Create(IEnumerable<Claim> claims)
	{
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		SPIdentityContext sPIdentityContext = new SPIdentityContext();
		Claim val = null;
		foreach (Claim claim in claims)
		{
			if (claim != null)
			{
				if (sPIdentityContext._nameId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameId))
				{
					sPIdentityContext._nameId = claim.Value;
				}
				else if (sPIdentityContext._nameIdIssuer == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameIdIssuer))
				{
					sPIdentityContext._nameIdIssuer = claim.Value;
				}
				else if (val == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.IdentityProvider))
				{
					val = claim;
				}
				else if (sPIdentityContext._upn == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserPrincipalName))
				{
					sPIdentityContext._upn = claim.Value;
				}
				else if (sPIdentityContext._upn == null && SPClaimTypes.Equals(claim.ClaimType, ClaimTypes.Upn))
				{
					sPIdentityContext._upn = claim.Value;
				}
				else if (sPIdentityContext._smtp == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.SMTP))
				{
					sPIdentityContext._smtp = claim.Value;
				}
				else if (sPIdentityContext._sip == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.SIP))
				{
					sPIdentityContext._sip = claim.Value;
				}
				else if (null == sPIdentityContext._appliesTo && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.ClaimProviderContext))
				{
					sPIdentityContext._appliesTo = new Uri(claim.Value);
				}
				else if (sPIdentityContext._userId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserIdentifier))
				{
					sPIdentityContext._userId = claim.Value;
				}
				else if (sPIdentityContext._alternateNameId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.AlternativeNameId))
				{
					sPIdentityContext._alternateNameId = claim.Value;
				}
				else if (sPIdentityContext._alternateNameIdIssuer == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.AlternativeNameIdIssuer))
				{
					sPIdentityContext._alternateNameIdIssuer = claim.Value;
				}
				else if (!SPKillSwitch.IsActivated(ObjectIdKillSwitch, "09/27/2016", "Object ID Property of user.") && sPIdentityContext._objectId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserObjectId))
				{
					ULS.SendTraceTag(20252832u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Identity Object ID: '{0}'", claim.Value);
					sPIdentityContext._objectId = claim.Value;
				}
				else if (!SPKillSwitch.IsActivated(ObjectIdKillSwitch, "09/27/2016", "Object ID Property of user.") && sPIdentityContext._objectId == null && SPClaimTypes.Equals(claim.ClaimType, SPServerToServerProtocolConstants.ObjectIdClaimType))
				{
					ULS.SendTraceTag(20252833u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Identity Object ID: '{0}'", claim.Value);
					sPIdentityContext._objectId = claim.Value;
				}
			}
		}
		if (sPIdentityContext._nameIdIssuer == null && val != null)
		{
			Claim val2 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(val);
			if (val2 != null && SPClaimTypes.Equals(val2.ClaimType, SPClaimTypes.NameIdIssuer))
			{
				sPIdentityContext._nameIdIssuer = val2.Value;
			}
		}
		if (sPIdentityContext._nameId != null && sPIdentityContext._nameId.Equals(SPApplicationOnlyIdentity.SharePointApplicationOnlyNameId.Value, StringComparison.OrdinalIgnoreCase))
		{
			sPIdentityContext._nameId = null;
			sPIdentityContext._nameIdIssuer = null;
		}
		if (sPIdentityContext._userId != null)
		{
			sPIdentityContext._cacheKey = SPClaimProviderManager.GetProviderUserKey(sPIdentityContext._userId);
		}
		return sPIdentityContext;
	}

	internal static SPIdentityContext Create(SPUser user)
	{
		if (user == null)
		{
			return Anonymous;
		}
		SPIdentityContext sPIdentityContext = Create(user.UserToken, user.IsShareByLinkGuestUser);
		if (user.IsShareByLinkGuestUser && !SPGuestSharingHelper.IsAnonymousGuestUsername(user.LoginName))
		{
			sPIdentityContext._isShareByLinkGuestUser = true;
			sPIdentityContext._binaryUserToken = Convert.ToBase64String(user.UserToken.BinaryToken);
			sPIdentityContext._userId = user.LoginName;
		}
		return sPIdentityContext;
	}

	private static SPIdentityContext Create(SPUserToken token, bool isShareByLinkGuestUser)
	{
		if (token == null)
		{
			ULS.SendTraceTag(24933004u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Cannot create SPIdentityContext with a null UserToken");
			throw new ArgumentNullException("token");
		}
		SPIdentityContext sPIdentityContext;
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
				sPIdentityContext = Anonymous;
			}
			else
			{
				sPIdentityContext = new SPIdentityContext();
				if (!TryFindClaimValue(token, SPClaimTypes.NameId, out sPIdentityContext._nameId))
				{
					TryFindClaimValue(token, SPClaimTypes.PrimarySid, out sPIdentityContext._nameId);
				}
				if (!TryFindClaimValue(token, SPClaimTypes.NameIdIssuer, out sPIdentityContext._nameIdIssuer) && TryFindClaim(token, SPClaimTypes.IdentityProvider, out var claim))
				{
					Claim val = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(claim.CreateClaim());
					if (val != null && SPClaimTypes.Equals(val.ClaimType, SPClaimTypes.NameIdIssuer))
					{
						sPIdentityContext._nameIdIssuer = val.Value;
					}
				}
				if (!TryFindClaimValue(token, SPClaimTypes.UserPrincipalName, out sPIdentityContext._upn))
				{
					TryFindClaimValue(token, ClaimTypes.Upn, out sPIdentityContext._upn);
				}
				TryFindClaimValue(token, SPClaimTypes.SMTP, out sPIdentityContext._smtp);
				TryFindClaimValue(token, SPClaimTypes.SIP, out sPIdentityContext._sip);
				SPAppPrincipalToken appPrincipalToken = SPUserToken.GetAppPrincipalToken(token.BinaryToken);
				if (appPrincipalToken != null)
				{
					sPIdentityContext._appId = appPrincipalToken.Name;
				}
				if (token.IsAppAccount)
				{
					if (string.IsNullOrEmpty(sPIdentityContext._appId))
					{
						throw new InvalidOperationException("Application-only SPUserToken does not specify an application identifier.");
					}
					sPIdentityContext._nameId = null;
					sPIdentityContext._nameIdIssuer = null;
				}
				if (TryFindClaimValue(token, SPClaimTypes.ClaimProviderContext, out var claimValue) && !string.IsNullOrEmpty(claimValue))
				{
					sPIdentityContext._appliesTo = new Uri(claimValue);
				}
				byte[] sid = token.GetSid();
				if (sid != null)
				{
					try
					{
						string accountName = SPUtility.GetAccountName(Encoding.UTF8.GetString(sid));
						if (!string.IsNullOrEmpty(accountName))
						{
							sPIdentityContext._cacheKey = accountName;
						}
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(2416650u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "UTF8Decoder failed to read token sid for identity: {0}, Exception: {1}", sPIdentityContext, ex);
					}
				}
				string claimsUserLoginName = token.GetClaimsUserLoginName();
				if (!string.IsNullOrEmpty(claimsUserLoginName))
				{
					sPIdentityContext._userId = SPUtility.GetAccountName(claimsUserLoginName);
				}
				TryFindClaimValue(token, SPClaimTypes.AlternativeNameId, out sPIdentityContext._alternateNameId);
				TryFindClaimValue(token, SPClaimTypes.AlternativeNameIdIssuer, out sPIdentityContext._alternateNameIdIssuer);
				if (!SPKillSwitch.IsActivated(ObjectIdKillSwitch, "09/27/2016", "Object ID Property of user."))
				{
					TryFindClaimValue(token, SPClaimTypes.UserObjectId, out sPIdentityContext._objectId);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(2466706u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex2, "Exception occurred while creating an SPIdentityContext from SPUserToken '{0}'.", HexStringConverter.FromByteArray(token.BinaryToken));
			throw;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2168390u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Created identity context from SPUserToken: {0}", (sPIdentityContext == null) ? "(null)" : sPIdentityContext.ToString());
		}
		return sPIdentityContext;
	}

	public static SPIdentityContext Create(SPUserToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		return Create(token, isShareByLinkGuestUser: false);
	}

	private static bool TryFindClaim(SPUserToken token, string claimType, out SPClaim claim)
	{
		claim = null;
		if (token.TryFindClaim(claimType, out var userEncodedClaim) && !string.IsNullOrEmpty(userEncodedClaim))
		{
			claim = SPClaimProviderManager.Local.DecodeClaim(userEncodedClaim);
		}
		return null != claim;
	}

	private static bool TryFindClaimValue(SPUserToken token, string claimType, out string claimValue)
	{
		if (!TryFindClaim(token, claimType, out var claim) || claim == null)
		{
			claimValue = null;
			return false;
		}
		claimValue = claim.Value;
		return true;
	}

	public IDisposable Impersonate()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		if (IsElevated)
		{
			ULS.SendTraceTag(7628562u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Cannot impersonate an elevated identity.");
			throw new InvalidOperationException("Cannot impersonate an elevated identity.");
		}
		if (IsAnonymous)
		{
			ULS.SendTraceTag(7628563u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Cannot impersonate an anonymous identity.");
			throw new InvalidOperationException("Cannot impersonate an anonymous identity.");
		}
		if (IsSystemTenant)
		{
			ULS.SendTraceTag(7628564u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "System tenant identity does not support impersonation.");
			throw new NotSupportedException("System tenant identity does not support impersonation.");
		}
		if (null == _appliesTo)
		{
			throw new NotSupportedException("Insufficient identity context for impersonation.");
		}
		IEnumerable<JsonWebTokenClaim> impersonationClaims = GetImpersonationClaims();
		DateTime utcNow = DateTime.UtcNow;
		JsonWebSecurityToken primaryToken = new JsonWebSecurityToken("local", "local", utcNow, utcNow, impersonationClaims);
		JsonWebSecurityToken impersonationToken = SPOAuth2SecurityTokenManager.GetImpersonationToken(primaryToken);
		SecurityToken identityToken = null;
		SecurityContext.RunAsProcess(delegate
		{
			identityToken = SPSecurityContext.SecurityTokenForApplicationAuthentication(_appliesTo, (SecurityToken)(object)impersonationToken);
		});
		IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(identityToken);
		claimsIdentityFromSecurityToken.BootstrapToken = identityToken;
		SPAppPrincipalToken appPrincipalToken = null;
		if (_appId != null)
		{
			appPrincipalToken = SPAppPrincipalToken.FromAppPrincipalName(_appId);
		}
		return SPSecurity.Impersonate(claimsIdentityFromSecurityToken, appPrincipalToken);
	}

	private IEnumerable<JsonWebTokenClaim> GetImpersonationClaims()
	{
		if (IsElevated)
		{
			yield return new JsonWebTokenClaim("nameid", SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier);
		}
		else if (_nameId != null)
		{
			yield return new JsonWebTokenClaim("nameid", _nameId);
			if (_nameIdIssuer != null)
			{
				yield return new JsonWebTokenClaim("nii", _nameIdIssuer);
			}
			yield return new JsonWebTokenClaim("isuser", "true");
			if (_upn != null)
			{
				yield return new JsonWebTokenClaim("upn", _upn);
			}
			if (_appId != null)
			{
				yield return new JsonWebTokenClaim("actor", _appId);
			}
		}
		else if (IsAppOnly)
		{
			yield return new JsonWebTokenClaim("nameid", _appId);
		}
	}

	internal IEnumerable<JsonWebTokenClaim> GetOutboundS2SClaims()
	{
		if (IsAppOnly)
		{
			ULS.SendTraceTag(7628565u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Do not create outbound claims for app only identity.");
			throw new NotSupportedException("Do not know how to create outbound claims for app only identity");
		}
		if (IsElevated)
		{
			ULS.SendTraceTag(7628566u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Return no outbound claims for the elevated identity.");
			yield break;
		}
		if (IsSystemTenant)
		{
			ULS.SendTraceTag(7628567u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Return no outbound claims for the system tenant identity.");
			yield break;
		}
		if (_nameId != null)
		{
			yield return new JsonWebTokenClaim("nameid", _nameId);
		}
		if (_nameIdIssuer != null)
		{
			yield return new JsonWebTokenClaim("nii", _nameIdIssuer);
		}
		if (_upn != null)
		{
			yield return new JsonWebTokenClaim("upn", _upn);
		}
		if (_smtp != null)
		{
			yield return new JsonWebTokenClaim("smtp", _smtp);
		}
		else if (_upn != null)
		{
			ULS.SendTraceTag(2168391u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Using UPN '{0}' for SMTP claim", _upn);
			yield return new JsonWebTokenClaim("smtp", _upn);
		}
		if (_sip != null)
		{
			yield return new JsonWebTokenClaim("sip", _sip);
		}
		if (!SPKillSwitch.IsActivated(SPServerToServerProtocolConstants.IPAddressClaimForOAuthOutgoing, "02/04/2018", "SPPOP_IPAddressClaimForOAuthOutgoingKillSwitch"))
		{
			SPOutgoingContext reqCtx = SPThreadContext.GetWithoutCreating<SPOutgoingContext>();
			if (reqCtx != null && !string.IsNullOrWhiteSpace(reqCtx.IPAddress))
			{
				ULS.SendTraceTag(35774994u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Add IP Address of user.");
				yield return new JsonWebTokenClaim(SPServerToServerProtocolConstants.IPAddressClaimType, reqCtx.IPAddress);
			}
		}
	}

	internal IEnumerable<Claim> GetIdentityResolverClaims()
	{
		if (IsElevated || IsAppOnly)
		{
			ULS.SendTraceTag(7628568u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Return no claims for the elevated identity.");
			yield break;
		}
		if (_nameId != null)
		{
			yield return new Claim(SPClaimTypes.NameId, _nameId);
		}
		if (_nameIdIssuer != null)
		{
			Claim niiClaim = new Claim(SPClaimTypes.NameIdIssuer, _nameIdIssuer);
			Claim idpClaim = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToInternal(niiClaim);
			if (idpClaim != null)
			{
				yield return idpClaim;
			}
		}
		if (_upn != null)
		{
			yield return new Claim(SPClaimTypes.UserPrincipalName, _upn);
		}
		if (_smtp != null)
		{
			yield return new Claim(SPClaimTypes.SMTP, _smtp);
		}
		if (_sip != null)
		{
			yield return new Claim(SPClaimTypes.SIP, _sip);
		}
	}

	internal IEnumerable<Claim> GetOutboundApplicationContextTokenClaims()
	{
		foreach (Claim userDelegationCreationClaim in GetUserDelegationCreationClaims())
		{
			yield return userDelegationCreationClaim;
		}
		if (IsElevated || IsAppOnly || IsAnonymous)
		{
			yield return new Claim("returnValue", "Token");
		}
		else
		{
			yield return new Claim("returnValue", "TokenWithRefreshToken");
		}
	}

	internal IEnumerable<Claim> GetUserDelegationCreationClaims()
	{
		if (IsElevated || IsAppOnly || IsAnonymous)
		{
			ULS.SendTraceTag(2397666u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityContext!GetDelegationCreationClaims: IsElevated: '{0}', IsAppOnly: '{1}', IsAnonymous: '{2}'. Not generating delegation creation claims", IsElevated, IsAppOnly, IsAnonymous);
			yield break;
		}
		if (!string.IsNullOrWhiteSpace(_nameId))
		{
			yield return new Claim("nameId", _nameId);
		}
		if (!string.IsNullOrWhiteSpace(_nameIdIssuer))
		{
			yield return new Claim("identityProvider", _nameIdIssuer);
		}
	}

	internal IEnumerable<Claim> GetAlternateNameIdentifierClaims()
	{
		if (IsElevated || IsAppOnly || IsAnonymous)
		{
			ULS.SendTraceTag(6834402u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityContext!GetAlternateUserDelegationCreationClaims_: IsElevated: '{0}', IsAppOnly: '{1}', IsAnonymous: '{2}'. Not generating delegation creation claims", IsElevated, IsAppOnly, IsAnonymous);
			yield break;
		}
		if (!string.IsNullOrWhiteSpace(_alternateNameId))
		{
			yield return new Claim(SPClaimTypes.AlternativeNameId, _alternateNameId);
		}
		if (!string.IsNullOrWhiteSpace(_alternateNameIdIssuer))
		{
			yield return new Claim(SPClaimTypes.AlternativeNameIdIssuer, _alternateNameIdIssuer);
		}
	}

	internal IEnumerable<Claim> GetImplicitFlowClaims()
	{
		if (IsElevated || IsAppOnly || IsAnonymous)
		{
			ULS.SendTraceTag(2462110u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityContext!GetImplicitFlowClaims: IsElevated: '{0}', IsAppOnly: '{1}', IsAnonymous: '{2}'. Can not generate Implicit flow token", IsElevated, IsAppOnly, IsAnonymous);
			throw new NotSupportedException("Cannot generate implicit flow for current identity");
		}
		if (!string.IsNullOrWhiteSpace(_nameId))
		{
			yield return new Claim("nameid", _nameId);
		}
		if (!string.IsNullOrWhiteSpace(_nameIdIssuer))
		{
			yield return new Claim("nii", _nameIdIssuer);
		}
	}

	internal IEnumerable<Claim> GetLoopbackClaims(bool allowAppOnly)
	{
		return GetLoopbackClaims(allowAppOnly, SPOAuthTokenScenario.Default);
	}

	internal IEnumerable<Claim> GetLoopbackClaims(bool allowAppOnly, SPOAuthTokenScenario scenario)
	{
		if (IsLegacyWindowsUser || IsElevated || (!allowAppOnly && IsAppOnly))
		{
			ULS.SendTraceTag(2397667u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Unsupported request for loopback token for user '{0}'. [IsLegacyWindowsUser: {1}], [IsElevated: {2}], [IsAppOnly: {3}]", _nameId, IsLegacyWindowsUser, IsElevated, IsAppOnly);
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Not supported in Windows Legacy authentication mode. [NameId: {0}] [UserId: {1}]", new object[2] { _nameId, _userId }));
		}
		if (_userId != null)
		{
			yield return new Claim("nameid", _userId);
		}
		yield return new Claim("nii", "microsoft.sharepoint");
		yield return new Claim("isuser", "true");
		if (_cacheKey != null)
		{
			yield return new Claim("cachekey", _cacheKey);
		}
		if (IsShareByLinkGuestUser && !SPGuestSharingHelper.IsAnonymousGuestUsername(_nameId))
		{
			yield return new Claim("isguestuser", "true");
			yield return new Claim("guestusertoken", _binaryUserToken);
		}
	}

	internal IEnumerable<Claim> GetVerificationLoopbackClaims(bool allowAppOnlyTokens)
	{
		if (IsLegacyWindowsUser || IsElevated || (!allowAppOnlyTokens && IsAppOnly))
		{
			ULS.SendTraceTag(6624845u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Unsupported request for loopback token for user '{0}'. [IsLegacyWindowsUser: {1}], [IsElevated: {2}], [IsAppOnly: {3}]", _nameId, IsLegacyWindowsUser, IsElevated, IsAppOnly);
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Not supported in Windows Legacy authentication mode or elevated-privileges/app-only identity context. [NameId: {0}] [UserId: {1}]", new object[2] { _nameId, _userId }));
		}
		if (_nameId != null)
		{
			string nameIdWithoutLiveDotComSuffix = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(_nameId);
			yield return new Claim("nameid", nameIdWithoutLiveDotComSuffix);
			yield return new Claim("nii", _nameIdIssuer);
		}
		if (IsAppOnly)
		{
			yield return new Claim("isuser", "false");
		}
		else
		{
			yield return new Claim("isuser", "true");
		}
		if (_cacheKey != null)
		{
			yield return new Claim("cachekey", _cacheKey);
		}
		if (IsShareByLinkGuestUser && !SPGuestSharingHelper.IsAnonymousGuestUsername(_nameId))
		{
			yield return new Claim("isguestuser", "true");
			yield return new Claim("guestusertoken", _binaryUserToken);
		}
	}

	internal IEnumerable<Claim> GetSmtpClaims()
	{
		if (_smtp != null)
		{
			ULS.SendTraceTag(3495187u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using '{0}' for SMTP claim", _smtp);
			yield return new Claim("smtp", _smtp);
		}
		else
		{
			ULS.SendTraceTag(3495189u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Context has no SMTP/UPN claims. IdentityContext: '{0}'", this);
		}
	}

	internal IEnumerable<Claim> GetUpnClaims()
	{
		if (_upn != null)
		{
			ULS.SendTraceTag(6423840u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Using UPN '{0}' for UPN claim", _upn);
			yield return new Claim("upn", _upn);
		}
		else
		{
			ULS.SendTraceTag(6423841u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Context has no UPN claims. IdentityContext: '{0}'", this);
		}
	}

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
		ULS.SendTraceTag(2168392u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Serializing identity context.");
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Serializing identity context");
		try
		{
			writer.WriteStartElement("spi", null);
			writer.WriteAttributeString("type", "object");
			if (IsSystemTenant)
			{
				writer.WriteElementString("wni", _nameId);
			}
			else if (IsElevated)
			{
				writer.WriteElementString("wni", _nameId);
			}
			else if (IsAnonymous)
			{
				writer.WriteElementString("wni", _nameId);
			}
			else
			{
				IEnumerable<Claim> identityResolverClaims = GetIdentityResolverClaims();
				byte[] identityKey = resolver.GetIdentityKey(identityResolverClaims);
				if (identityKey != null)
				{
					writer.WriteStartElement("uid");
					writer.WriteBase64(identityKey, 0, identityKey.Length);
					writer.WriteEndElement();
				}
				if (_appId != null)
				{
					writer.WriteElementString("aid", _appId);
				}
				if (null != _appliesTo)
				{
					writer.WriteElementString("ato", _appliesTo.ToString());
				}
			}
			writer.WriteEndElement();
			writer.Flush();
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.SerializeOAuthS2SCredentials, 1L);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.SerializeOAuthS2SCredentialsLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
		}
		catch (Exception ex)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.SerializeOAuthS2SCredentialsErrors, 1L);
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(2168393u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex);
			}
			throw;
		}
	}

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
		ULS.SendTraceTag(2168394u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Deserializing SPIdentityContext.");
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Deserializing SPIdentityContext");
		try
		{
			string a = null;
			byte[] array = null;
			string text = null;
			string text2 = null;
			if (reader.EOF)
			{
				ULS.SendTraceTag(2168395u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Reader is at EOF deserializing SPIdentityContext. Returning (null)");
				return null;
			}
			int depth = reader.Depth;
			reader.ReadStartElement("spi");
			while (!reader.EOF)
			{
				if (reader.NodeType == XmlNodeType.Element)
				{
					if (reader.LocalName == "wni")
					{
						a = reader.ReadElementContentAsString();
						continue;
					}
					if (reader.LocalName == "uid")
					{
						array = reader.ReadElementContentAsBase64();
						continue;
					}
					if (reader.LocalName == "aid")
					{
						text = reader.ReadElementContentAsString();
						continue;
					}
					if (reader.LocalName == "ato")
					{
						text2 = reader.ReadElementContentAsString();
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
			SPIdentityContext sPIdentityContext;
			if (string.Equals(a, s_SystemTenant._nameId, StringComparison.Ordinal))
			{
				sPIdentityContext = s_SystemTenant;
			}
			else if (string.Equals(a, Elevated._nameId, StringComparison.Ordinal))
			{
				sPIdentityContext = Elevated;
			}
			else if (string.Equals(a, Anonymous._nameId, StringComparison.Ordinal))
			{
				sPIdentityContext = Anonymous;
			}
			else
			{
				IEnumerable<Claim> claims = null;
				if (array != null)
				{
					claims = resolver.GetIdentityClaims(array);
				}
				sPIdentityContext = Create(claims);
				if (text != null)
				{
					sPIdentityContext._appId = text;
				}
				if (!string.IsNullOrEmpty(text2))
				{
					sPIdentityContext._appliesTo = new Uri(text2);
				}
				sPIdentityContext._nameId = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(sPIdentityContext._nameId);
			}
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.DeserializeOAuthS2SCredentials, 1L);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.DeserializeOAuthS2SCredentialsLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
			return sPIdentityContext;
		}
		catch (Exception ex)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.DeserializeOAuthS2SCredentialsErrors, 1L);
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(2168396u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex);
			}
			throw;
		}
	}

	public override string ToString()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream, Encoding.UTF8, ownsStream: false))
		{
			xmlDictionaryWriter.WriteStartElement("root", null);
			xmlDictionaryWriter.WriteAttributeString("type", "object");
			if (IsSystemTenant)
			{
				xmlDictionaryWriter.WriteElementString("systemTenant", "true");
			}
			if (IsElevated)
			{
				xmlDictionaryWriter.WriteElementString("elevated", "true");
			}
			if (IsAnonymous)
			{
				xmlDictionaryWriter.WriteElementString("anonymous", "true");
			}
			if (_nameId != null)
			{
				xmlDictionaryWriter.WriteElementString("nameid", _nameId);
			}
			if (_nameIdIssuer != null)
			{
				xmlDictionaryWriter.WriteElementString("nii", _nameIdIssuer);
			}
			if (_appId != null)
			{
				xmlDictionaryWriter.WriteElementString("appid", _appId);
			}
			if (_upn != null)
			{
				xmlDictionaryWriter.WriteElementString("upn", _upn);
			}
			if (_smtp != null)
			{
				xmlDictionaryWriter.WriteElementString("smtp", _smtp);
			}
			if (_sip != null)
			{
				xmlDictionaryWriter.WriteElementString("sip", _sip);
			}
			if (_objectId != null)
			{
				xmlDictionaryWriter.WriteElementString("objectid", _objectId);
			}
			if (_userId != null)
			{
				xmlDictionaryWriter.WriteElementString("userId", _userId);
			}
			if (null != _appliesTo)
			{
				xmlDictionaryWriter.WriteElementString("appliesTo", _appliesTo.AbsoluteUri);
			}
			xmlDictionaryWriter.WriteEndElement();
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}
}
