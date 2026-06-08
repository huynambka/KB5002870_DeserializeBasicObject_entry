using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IdentityModel.Tokens;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Web;
using Microsoft.IdentityModel;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Configuration;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.SecurityTokenService;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FederatedDirectory;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.IdentityModel;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
internal sealed class SPSecurityTokenService : SecurityTokenService
{
	private enum SPClaimCopyIncludes
	{
		IncludeOriginalPrincipalClaims = 1,
		IncludeAugmentedClaims = 2,
		IncludeSharePointIdentityClaims = 4,
		IncludeAllClaims = 7
	}

	internal enum SPCallingIdentityType
	{
		User,
		Actor
	}

	internal const string Issuer = "SharePoint";

	internal const string LogMessagePrefix = "STS Call: ";

	private SigningCredentials m_SigningCredentials;

	private bool m_IsExternalService;

	private IClaimsIdentity m_OutputClaimsIdentity;

	private SPSecurityTokenRequestContext m_RequestInfo;

	private static readonly Guid SessionCookieLifetimeKillSwitch = new Guid("52365872-f379-4c7e-bee7-340398165247");

	private bool IsExternalService => m_IsExternalService;

	private static bool IsCookieEndpoint
	{
		get
		{
			bool result = false;
			if (OperationContext.Current != null && OperationContext.Current.EndpointDispatcher != null)
			{
				EndpointAddress endpointAddress = OperationContext.Current.EndpointDispatcher.EndpointAddress;
				if (null != endpointAddress && null != endpointAddress.Uri && endpointAddress.Uri.AbsolutePath.EndsWith("/_vti_bin/sts/spsecuritytokenservice.svc/cookie", StringComparison.OrdinalIgnoreCase))
				{
					result = true;
				}
			}
			return result;
		}
	}

	public SPSecurityTokenService(SPSecurityTokenServiceConfiguration securityTokenServiceConfiguration)
		: base((SecurityTokenServiceConfiguration)(object)securityTokenServiceConfiguration)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		if (((SPTrustedProviderBase)local.LocalLoginProvider).SigningCertificate == null)
		{
			ULSEvent.eventSharedServices_Claim_NoLocalSigningCertificate.Send();
			throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceMissingSigningCertificate", new object[0]));
		}
		try
		{
			m_SigningCredentials = (SigningCredentials)new X509SigningCredentials(((SPTrustedProviderBase)local.LocalLoginProvider).SigningCertificate);
		}
		catch (Exception ex)
		{
			ULSEvent.eventSharedServices_Claim_CantCreateSigningCredential.Send(ex.Message);
			throw;
		}
		if (securityTokenServiceConfiguration is SPSecurityTokenServiceActiveConfiguration)
		{
			m_IsExternalService = true;
		}
	}

	private static void ValidateRequestType(string type, RequestSecurityToken request)
	{
		if (((WSTrustMessage)request).RequestType == null)
		{
			ULS.SendTraceTag(1431060u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Request type is null.");
			throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidRequestType", new object[1] { "null" }));
		}
		if (!string.Equals(type, ((WSTrustMessage)request).RequestType, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1431061u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Request type is not the expected type. Value: '{0}', Expected: '{1}'.", new object[2]
			{
				((WSTrustMessage)request).RequestType,
				type
			});
			throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceInvalidRequestType", new object[1] { ((WSTrustMessage)request).RequestType }));
		}
	}

	private static void ValidateRequestArguments(IClaimsPrincipal principal)
	{
		if (principal.Identities.Count == 0)
		{
			ULS.SendTraceTag(1431062u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Request principal has no identities.");
			throw new InvalidOperationException(SPResource.GetString("ClaimsPrincipalHasNoIdentities", new object[0]));
		}
	}

	private static void ValidateRequestContext(EndpointAddress endpointAddress)
	{
		if (null == endpointAddress)
		{
			ULS.SendTraceTag(1431063u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Request is missing enpoint address.");
			throw new UnauthorizedAccessException(SPResource.GetString("SecurityTokenServiceUnknownRequestSource", new object[0]));
		}
	}

	private static bool IsValidClaimsPrincipal(IClaimsPrincipal principal)
	{
		bool result = true;
		if (principal == null)
		{
			ULS.SendTraceTag(24786567u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "The principal is null.");
			result = false;
		}
		else if (principal.Identities == null)
		{
			ULS.SendTraceTag(24786568u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "The identity collection on the principal is null.");
			result = false;
		}
		else if (principal.Identities.Count == 0)
		{
			ULS.SendTraceTag(24786569u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "The identity collection on the principal is empty.");
			result = false;
		}
		else
		{
			IClaimsIdentity val = principal.Identities[0];
			if (val != null)
			{
				if (!((IIdentity)val).IsAuthenticated)
				{
					ULS.SendTraceTag(24786570u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "The identity is not authenticated. Identity: '{0}'.", new object[1] { ((IIdentity)val).Name ?? string.Empty });
					return false;
				}
				if (string.Equals(((IIdentity)val).AuthenticationType, "Signature", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(24786571u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "The authentication type is signature. Identity: '{0}'.", new object[1] { ((IIdentity)val).Name ?? string.Empty });
					result = false;
				}
			}
			else
			{
				ULS.SendTraceTag(24786572u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "The identity is null.");
			}
		}
		return result;
	}

	private void ValidateClaimsPrincipal(ref IClaimsPrincipal principal)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		if (!IsExternalService || !IsCookieEndpoint)
		{
			return;
		}
		bool flag = IsValidClaimsPrincipal(principal);
		if (!flag)
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				IPrincipal user = current.User;
				principal = (IClaimsPrincipal)((user is IClaimsPrincipal) ? user : null);
				flag = IsValidClaimsPrincipal(principal);
			}
			if (!flag)
			{
				ULS.SendTraceTag(24155083u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Throwing exception because claims principal is invalid.");
				throw new FaultException<FailedAuthenticationException>(new FailedAuthenticationException(), "Invalid claims principal.", new FaultCode("FailedAuthentication"));
			}
		}
	}

	private static Claim ApplyClaimTransform(SPSecurityTokenRequestContext requestInfo, SPTrustedClaimTypeInformation action, Claim claim)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		return new Claim(action.MappedClaimType, action.ApplyClaimValueModificationAction(claim.Value), SPClaimValueTypes.String, "SharePoint", requestInfo.OriginalIssuerForPrincipalClaims(action.MappedClaimType));
	}

	private static void ApplyClaimTransforms(SPSecurityTokenRequestContext requestInfo, ClaimCollection inputClaims, ClaimCollection outputClaims)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501572u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501573u), ULSCat.msoulscat_WSS_SecurityTokenService, "inputClaims", inputClaims);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501574u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputClaims", outputClaims);
		SPTrustedClaimTypeInformation val = null;
		string text = null;
		string logMessagePrefix = requestInfo.GetLogMessagePrefix();
		foreach (Claim inputClaim in inputClaims)
		{
			val = requestInfo.TrustedLoginProvider.GetClaimTypeInformationFromInputClaimType(inputClaim.ClaimType);
			text = string.Format(CultureInfo.InvariantCulture, "claim with type '{0}', value '{1}', value type '{2}', issuer '{3}' and original issuer '{4}'.", inputClaim.ClaimType, inputClaim.Value, inputClaim.ValueType, inputClaim.Issuer, inputClaim.OriginalIssuer);
			if (val == null)
			{
				ULS.SendTraceTag(1431064u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, logMessagePrefix + "No mapping for claim type '{0}' so skipping " + text, new object[1] { inputClaim.ClaimType });
				continue;
			}
			if (val.AcceptOnlyKnownClaimValues && !val.IsKnownClaimValue(inputClaim.Value))
			{
				ULS.SendTraceTag(1431065u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, logMessagePrefix + "Mapped claim type '{0}' does not have a known claim value '{0}' so skipping " + text, new object[2] { val.MappedClaimType, inputClaim.Value });
				continue;
			}
			Claim val2 = ApplyClaimTransform(requestInfo, val, inputClaim);
			ULS.SendTraceTag(1431066u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, logMessagePrefix + "Adding mapped claim with type '{0}', value '{1}', value type '{2}', issuer '{3}' and original issuer '{4}' mapped from " + text, new object[5] { val2.ClaimType, val2.Value, val2.ValueType, val2.Issuer, val2.OriginalIssuer });
			outputClaims.Add(val2);
		}
	}

	private static void AugmentProviderUserKeyClaimForForms(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity identity, ClaimCollection outputClaims)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		Claim val = null;
		SPClaim val2 = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(((IIdentity)identity).Name);
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(outputClaims, SPClaimTypes.NameId, SPOriginalIssuers.Format((SPOriginalIssuerType)115));
		SPClaim val3 = null;
		val3 = (SPClaim)((singleClaim != null) ? ((object)new SPClaim(SPClaimTypes.ProviderUserKey, SPSecurityTokenServiceManager.AddLiveDotComSuffixToNameIdentifier(singleClaim.Value), SPClaimValueTypes.String, val2.OriginalIssuer)) : ((object)SPClaimProviderManager.GetProviderUserKeyClaim(identity, val2)));
		if ((val = SPClaimCollectionExtensions.GetSingleClaim(outputClaims, val3.ClaimType, val3.OriginalIssuer)) == null)
		{
			val = SPSPClaimExtensions.CreateClaim(val3);
			outputClaims.Add(val);
		}
	}

	private static void AugmentProviderUserKeyClaimForTrusted(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity, SPClaim identityClaim)
	{
		SPLoginProviderBase trustedLoginProvider = requestInfo.TrustedLoginProvider;
		SPTrustedLoginProvider val = (SPTrustedLoginProvider)(object)((trustedLoginProvider is SPTrustedLoginProvider) ? trustedLoginProvider : null);
		SPClaimProvider val2 = null;
		SPClaim val3 = null;
		SPClaim val4 = null;
		Claim val5 = null;
		if (!((SPPersistedObject)null == (SPPersistedObject)(object)val))
		{
			if ((val2 = ((SPLoginProviderBase)val).ClaimProvider) != null && val2.SupportsUserKey)
			{
				val3 = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(identityClaim.Value);
				val4 = val2.UserKeyForEntity(identityClaim);
			}
			else
			{
				val3 = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(identityClaim.Value);
				val4 = SPClaimProviderManager.GetProviderUserKeyClaim(outputIdentity, val3);
			}
		}
		if (val4 != null && (val5 = SPClaimCollectionExtensions.GetSingleClaim(outputIdentity.Claims, val4.ClaimType, val4.OriginalIssuer)) == null)
		{
			val5 = SPSPClaimExtensions.CreateClaim(val4);
			outputIdentity.Claims.Add(val5);
		}
	}

	private static void CopyAllClaims(IClaimsIdentity sourceIdentity, IClaimsIdentity destinationIdentity)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501575u), ULSCat.msoulscat_WSS_SecurityTokenService, "sourceIdentity", sourceIdentity);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501576u), ULSCat.msoulscat_WSS_SecurityTokenService, "destinationIdentity", destinationIdentity);
		Claim val = null;
		foreach (Claim claim in sourceIdentity.Claims)
		{
			val = SPClaimExtensions.Clone(claim, claim.OriginalIssuer);
			destinationIdentity.Claims.Add(val);
		}
		if (sourceIdentity.Actor != null)
		{
			destinationIdentity.Actor = (IClaimsIdentity)new ClaimsIdentity();
			CopyAllClaims(sourceIdentity.Actor, destinationIdentity.Actor);
		}
	}

	private static void CopyClaims(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity sourceIdentity, IClaimsIdentity destinationIdentity, SPClaimCopyIncludes copyIncludes)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501577u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501578u), ULSCat.msoulscat_WSS_SecurityTokenService, "sourceIdentity", sourceIdentity);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501579u), ULSCat.msoulscat_WSS_SecurityTokenService, "destinationIdentity", destinationIdentity);
		Claim val = null;
		bool flag = false;
		foreach (Claim claim in sourceIdentity.Claims)
		{
			if (flag = IsClaimToBeCopied(requestInfo, claim, copyIncludes))
			{
				val = ((!requestInfo.IsLogonRequest) ? SPClaimExtensions.Clone(claim, claim.OriginalIssuer) : SPClaimExtensions.Clone(claim, requestInfo.OriginalIssuerForPrincipalClaims(claim.ClaimType)));
				destinationIdentity.Claims.Add(val);
			}
			ULS.SendTraceTag(1431067u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "We are {0}copying claim with type '{1}', value '{2}', value type '{3}', issuer '{4}' and original issuer '{5}'.", new object[6]
			{
				flag ? string.Empty : "not ",
				claim.ClaimType,
				claim.Value,
				claim.ValueType,
				claim.Issuer,
				(requestInfo.IsLogonRequest && flag) ? val.OriginalIssuer : claim.OriginalIssuer
			});
		}
		if (sourceIdentity.Actor != null)
		{
			destinationIdentity.Actor = (IClaimsIdentity)new ClaimsIdentity();
			CopyAllClaims(sourceIdentity.Actor, destinationIdentity.Actor);
		}
	}

	private static bool IsClaimIssuedByPrincipal(SPSecurityTokenRequestContext requestInfo, string claimOriginalIssuer)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501580u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501581u), ULSCat.msoulscat_WSS_SecurityTokenService, "claimOriginalIssuer", claimOriginalIssuer);
		bool result = false;
		if (requestInfo.IsLogonRequest && SPOriginalIssuers.Equals(claimOriginalIssuer, "LOCAL AUTHORITY"))
		{
			result = true;
		}
		else if (SPOriginalIssuers.Equals(claimOriginalIssuer, "SharePoint"))
		{
			result = true;
		}
		else
		{
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claimOriginalIssuer);
			SPOriginalIssuerType val = issuerType;
			if ((int)val == 102 || (int)val == 116 || (int)val == 119)
			{
				result = true;
			}
		}
		return result;
	}

	private static bool IsClaimIssuedByClaimProvider(string claimOriginalIssuer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501582u), ULSCat.msoulscat_WSS_SecurityTokenService, "claimOriginalIssuer", claimOriginalIssuer);
		bool result = false;
		if ((int)SPOriginalIssuers.GetIssuerType(claimOriginalIssuer) == 99)
		{
			result = true;
		}
		return result;
	}

	private static bool IsLocalSecurityGroupClaim(Claim claim)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501583u), ULSCat.msoulscat_WSS_SecurityTokenService, "claim", claim);
		bool result = false;
		string value = claim.Value;
		if (!SPClaimTypes.Equals(SPClaimTypes.PrimaryGroupSid, claim.ClaimType) && !SPClaimTypes.Equals(SPClaimTypes.GroupSid, claim.ClaimType) && !SPClaimTypes.Equals(SPClaimTypes.DenyOnlyPrimaryGroupSid, claim.ClaimType))
		{
			result = false;
		}
		else if (value.Equals("S-1-2", StringComparison.OrdinalIgnoreCase) || value.StartsWith("S-1-2-", StringComparison.OrdinalIgnoreCase) || (value.StartsWith("S-1-5-", StringComparison.OrdinalIgnoreCase) && (value.Equals("S-1-5-1", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-2", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-3", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-4", StringComparison.OrdinalIgnoreCase) || value.StartsWith("S-1-5-5-", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-6", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-7", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-8", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-9", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-10", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-12", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-13", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-14", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-15", StringComparison.OrdinalIgnoreCase) || value.StartsWith("S-1-5-32-", StringComparison.OrdinalIgnoreCase) || value.Equals("S-1-5-1000", StringComparison.OrdinalIgnoreCase))))
		{
			result = true;
		}
		return result;
	}

	private static bool IsClaimToBeCopied(SPSecurityTokenRequestContext requestInfo, Claim claim, SPClaimCopyIncludes copyIncludes)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501584u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501585u), ULSCat.msoulscat_WSS_SecurityTokenService, "claim", claim);
		bool flag = false;
		if (IsLocalSecurityGroupClaim(claim) || SPClaimTypes.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.CookieAuthenticationValidFromUtc, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.AuthenticationInstantUtc, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.SPFormOperation, claim.ClaimType))
		{
			return false;
		}
		if (SPClaimTypes.Equals(ClaimTypes.NameIdentifier, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.IsAuthenticated, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType) || SPClaimTypes.Equals(requestInfo.LogonIdentityClaimType, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.NameId, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.NameIdIssuer, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.UserPrincipalName, claim.ClaimType) || SPClaimTypes.Equals(SPClaimTypes.ClaimProviderContext, claim.ClaimType))
		{
			return (copyIncludes & SPClaimCopyIncludes.IncludeSharePointIdentityClaims) != 0;
		}
		if (IsClaimIssuedByPrincipal(requestInfo, claim.OriginalIssuer))
		{
			return (copyIncludes & SPClaimCopyIncludes.IncludeOriginalPrincipalClaims) != 0;
		}
		if (IsClaimIssuedByClaimProvider(claim.OriginalIssuer))
		{
			return (copyIncludes & SPClaimCopyIncludes.IncludeAugmentedClaims) != 0;
		}
		return false;
	}

	private SPSessionSecurityTokenCookieValue CreateCookieValueFromIdentity(SPSecurityTokenRequestContext context, IClaimsIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18985812u), ULSCat.msoulscat_WSS_SecurityTokenService, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18985813u), ULSCat.msoulscat_WSS_SecurityTokenService, "identity", identity);
		SPSessionSecurityTokenCookieValue cookieValueHandler = SPClaimsUtility.GetCookieValueHandler();
		if (cookieValueHandler == null)
		{
			ULS.SendTraceTag(18424642u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, context.GetLogMessagePrefix() + "Failed to get cookie value handler object.");
		}
		else
		{
			Lifetime cookieLifetime = GetCookieLifetime(context);
			DateTime value = cookieLifetime.Expires.Value;
			ULS.SendTraceTag(2482963u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, context.GetLogMessagePrefix() + "Setting cookie lifetime to. Expires: '{0}'.", new object[1] { value });
			cookieValueHandler.Initialize(identity, context, value);
		}
		return cookieValueHandler;
	}

	private string CreateTokenCacheReferenceFromUserId(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501586u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501587u), ULSCat.msoulscat_WSS_SecurityTokenService, "identity", identity);
		string text = null;
		SPSessionSecurityTokenCookieValue sPSessionSecurityTokenCookieValue = CreateCookieValueFromIdentity(requestInfo, identity);
		if (sPSessionSecurityTokenCookieValue == null)
		{
			ULS.SendTraceTag(914567u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, requestInfo.GetLogMessagePrefix() + "Failed to get cookie value handler object.");
			throw new InvalidOperationException();
		}
		AugmentNameIdClaim(identity, sPSessionSecurityTokenCookieValue.UserKey);
		return sPSessionSecurityTokenCookieValue.Value;
	}

	private static Lifetime GetCookieLifetime(SPSecurityTokenRequestContext context)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Invalid comparison between I8 and Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Invalid comparison between I8 and Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Invalid comparison between I8 and Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected O, but got Unknown
		Lifetime val = new Lifetime(DateTime.UtcNow, DateTime.UtcNow + SPSecurityTokenServiceManager.LocalOrThrow.CookieLifetime);
		try
		{
			if (context == null)
			{
				ULS.SendTraceTag(25180042u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "STS Call: No context for security token request.");
			}
			else if (SPClaimsOperationContext.Current == null)
			{
				ULS.SendTraceTag(25180043u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, context.GetLogMessagePrefix() + "No context for cookie lifetime operation.");
			}
			else if (SPKillSwitch.IsActivated(SessionCookieLifetimeKillSwitch, "10/13/2017", "AuthZen_SessionCookieLifetime"))
			{
				ULS.SendTraceTag(25180044u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, context.GetLogMessagePrefix() + "Killswitch AuthZen_SessionCookieLifetime is activated.");
			}
			else if (!SPClaimsOperationContext.Current.SiteSubscriptionId.HasValue)
			{
				ULSTraceLevel val2 = (ULSTraceLevel)100;
				if (SPGlobal.IsSPO)
				{
					val2 = (ULSTraceLevel)10;
				}
				ULS.SendTraceTag(25180045u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, val2, context.GetLogMessagePrefix() + "No site subscription on scope.");
			}
			else if (!Flighting.IsExpFeatureEnabledForSubscriptionId(ExpFeatureId.AuthZenSessionCookieLifetime, SPClaimsOperationContext.Current.SiteSubscriptionId.Value, false))
			{
				ULS.SendTraceTag(25180046u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, context.GetLogMessagePrefix() + "The AuthZenSessionCookieLifetime flight is not enabled in tenant. SiteSubscriptionId: '{0}'.", new object[1] { SPClaimsOperationContext.Current.SiteSubscriptionId });
			}
			else if (1 == (long)(context.SessionAttributes & 1))
			{
				ULS.SendTraceTag(25180047u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, context.GetLogMessagePrefix() + "The cookie is persistent.");
			}
			else if (32 == (long)(context.SessionAttributes & 0x20))
			{
				ULS.SendTraceTag(25180048u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, context.GetLogMessagePrefix() + "For Domain Joined Device, the cookie is persistent.");
			}
			else if (128 == (long)(context.SessionAttributes & 0x80))
			{
				ULS.SendTraceTag(25180049u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, context.GetLogMessagePrefix() + "For Compliant Device, the cookie is persistent.");
			}
			else
			{
				ULS.SendTraceTag(25180050u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, context.GetLogMessagePrefix() + "The cookie is session cookie.");
				val = new Lifetime(DateTime.UtcNow, DateTime.UtcNow + SPSecurityTokenServiceManager.LocalOrThrow.SessionCookieLifetime);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25180051u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "STS Call: Problem checking session cookie lifetime. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		ULS.SendTraceTag(25180052u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Call: Cookie Lifetime: '{0}'.", new object[1] { val });
		return val;
	}

	private static void AugmentNameIdClaim(IClaimsIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20059289u), ULSCat.msoulscat_WSS_SecurityTokenService, "identity", identity);
		string providerUserKey = SPClaimProviderManager.GetProviderUserKey(identity, ((IIdentity)identity).Name);
		if (string.IsNullOrEmpty(providerUserKey))
		{
			ULS.SendTraceTag(20059290u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Cannot augment NameId claim since userKey is null or empty.");
		}
		else
		{
			AugmentNameIdClaim(identity, providerUserKey);
		}
	}

	private static void AugmentNameIdClaim(IClaimsIdentity identity, string userKey)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501588u), ULSCat.msoulscat_WSS_SecurityTokenService, "identity", identity);
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(19501589u), ULSCat.msoulscat_WSS_SecurityTokenService, "userKey", userKey);
		SPClaim val = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(userKey);
		identity.Claims.Add(new Claim(SPClaimTypes.NameId, SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(val.Value), SPClaimValueTypes.String, SPOriginalIssuers.Format((SPOriginalIssuerType)115)));
	}

	private string CreateTokenCacheReferenceFromTokenSignature(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501590u), ULSCat.msoulscat_WSS_SecurityTokenService, "identity", identity);
		SecurityToken bootstrapToken = identity.BootstrapToken;
		if (bootstrapToken == null)
		{
			ULS.SendTraceTag(832259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, requestInfo.GetLogMessagePrefix() + "Identity does not have a bootstraptoken");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NullBootstrapToken", new object[0]));
		}
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((bootstrapToken is JsonWebSecurityToken) ? bootstrapToken : null);
		if (val == null)
		{
			ULS.SendTraceTag(1857116u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, requestInfo.GetLogMessagePrefix() + "Bootstrap token isn't of a supported type.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NullBootstrapToken", new object[0]));
		}
		string providerUserKey = SPClaimProviderManager.GetProviderUserKey(((IIdentity)identity).Name);
		AugmentNameIdClaim(identity, providerUserKey);
		return SPJsonWebSecurityBaseTokenHandler.GetTokenSignature(val);
	}

	private static SPClaim EnsureSharePointClaims(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity, SPCallingIdentityType callerType)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501591u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501592u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		SPClaim val = null;
		List<Claim> list = new List<Claim>();
		IClaimsIdentity identity = requestInfo.Identity;
		if (requestInfo.IsLogonRequest)
		{
			Claim logonIdentityClaim = GetLogonIdentityClaim(requestInfo, identity, outputIdentity, callerType);
			list = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid)) ? SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(logonIdentityClaim, ref val) : SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(logonIdentityClaim, identity, ref val));
			bool? isOAuthRequest = requestInfo.SPRequest.Properties.IsOAuthRequest;
			if (isOAuthRequest.HasValue && isOAuthRequest.Value)
			{
				SPIdentityClaimResolver.EnsureOriginalUserLogonClaims(((WSTrustMessage)requestInfo.SPRequest).AppliesTo.Uri, val, logonIdentityClaim, outputIdentity);
			}
		}
		else
		{
			Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(identity.Claims, SPClaimTypes.UserIdentifier);
			Claim item = new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", singleClaim.Value, SPClaimValueTypes.String, "SharePoint", SPOriginalIssuers.Format((SPOriginalIssuerType)115));
			list.Add(item);
			val = SPClaimExtensions.CreateSPClaim(singleClaim);
		}
		foreach (Claim item2 in list)
		{
			ULS.SendTraceTag(1431068u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Adding claim with type '{0}', value '{1}', value type '{2}', issuer '{3}' and original issuer '{4}'.", new object[5] { item2.ClaimType, item2.Value, item2.ValueType, item2.Issuer, item2.OriginalIssuer });
			outputIdentity.Claims.Add(item2);
		}
		return val;
	}

	private static void EnsureUpnClaimForWindows(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity inputIdentity, IClaimsIdentity outputIdentity)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501593u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501594u), ULSCat.msoulscat_WSS_SecurityTokenService, "inputIdentity", inputIdentity);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501595u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		if (requestInfo.Source != SPSecurityTokenRequestSource.Windows)
		{
			return;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(outputIdentity.Claims, ClaimTypes.Upn);
		if (singleClaim != null)
		{
			return;
		}
		try
		{
			WindowsIdentity windowsIdentity = (WindowsIdentity)(object)inputIdentity;
			using (windowsIdentity.Impersonate())
			{
				string userNameEx = SPSecur32.GetUserNameEx((EXTENDED_NAME_FORMAT)8);
				if (!string.IsNullOrEmpty(userNameEx))
				{
					Claim val = new Claim(ClaimTypes.Upn, userNameEx, SPClaimValueTypes.String, "SharePoint", requestInfo.OriginalIssuerForPrincipalClaims(ClaimTypes.Upn));
					ULS.SendTraceTag(1431069u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "We are adding upn claim with type '{0}', value '{1}', value type '{2}', issuer '{3}' and original issuer '{4}'.", new object[5] { val.ClaimType, val.Value, val.ValueType, val.Issuer, val.OriginalIssuer });
					outputIdentity.Claims.Add(val);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1719040055u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, requestInfo.GetLogMessagePrefix() + "Failed to lookup UPN for user. UserName: '{0}', Excepiton: '{1}'.", new object[2]
			{
				((IIdentity)inputIdentity).Name,
				ex.ToString()
			});
		}
	}

	private void AugmentClaimsIdentityWithClaimProviders(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity identity, SPClaim identityClaim)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501596u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501597u), ULSCat.msoulscat_WSS_SecurityTokenService, "identity", identity);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501598u), ULSCat.msoulscat_WSS_SecurityTokenService, "identityClaim", identityClaim);
		SPClaim[] claims = null;
		if (!((WSTrustMessage)requestInfo.SPRequest).AppliesTo.Uri.Equals("urn:schemas-microsoft-com:sharepoint:service"))
		{
			CodeToRun val = null;
			SPClaimProviderContext entityContext = new SPClaimProviderContext();
			bool? isOAuthRequest = requestInfo.SPRequest.Properties.IsOAuthRequest;
			if (isOAuthRequest.HasValue && isOAuthRequest.Value)
			{
				entityContext.IsFullyAugmentedToken = false;
			}
			else
			{
				entityContext.IsFullyAugmentedToken = true;
			}
			bool flag = true;
			if (SPApplicationOnlyIdentity.IsSharePointApplicationIdentity(identity))
			{
				flag = false;
				ULS.SendTraceTag(1713364u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, requestInfo.GetLogMessagePrefix() + "Claims augmentation skipped because input identity is an application only identity.");
			}
			if (flag)
			{
				if (val == null)
				{
					val = (CodeToRun)delegate
					{
						claims = SPClaimProviderOperations.ClaimsForEntity(((WSTrustMessage)requestInfo.SPRequest).AppliesTo.Uri, identityClaim, entityContext);
					};
				}
				SPClaimsIdentityContext.RunWithClaimsIdentityContext(identity, val);
			}
			else
			{
				claims = (SPClaim[])(object)new SPClaim[0];
			}
		}
		else
		{
			claims = SPClaimProviderOperations.ClaimsForEntity(((WSTrustMessage)requestInfo.SPRequest).AppliesTo.Uri, (SPClaimProviderOperationOptions)3, new string[1] { SPClaimProviderNames.System }, identityClaim);
		}
		SPClaim[] array = claims;
		foreach (SPClaim val2 in array)
		{
			if (val2 != null)
			{
				ULS.SendTraceTag(1431070u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Augmenting claim with type '{0}', value '{1}', value type '{2}', issuer '{3}' and original issuer '{4}'.", new object[5] { val2.ClaimType, val2.Value, val2.ValueType, "SharePoint", val2.OriginalIssuer });
				identity.Claims.Add(new Claim(val2.ClaimType, val2.Value, val2.ValueType, "SharePoint", val2.OriginalIssuer));
			}
		}
	}

	private void AugmentTokenCacheReferenceClaimIfNeeded(SPSecurityTokenRequestContext context, IClaimsIdentity identity)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18944988u), ULSCat.msoulscat_WSS_SecurityTokenService, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18944989u), ULSCat.msoulscat_WSS_SecurityTokenService, "identity", identity);
		string text = "";
		RequestSecurityToken sPRequest = (RequestSecurityToken)(object)context.SPRequest;
		SPRequestSecurityTokenProperties val = new SPRequestSecurityTokenProperties(((OpenObject)sPRequest).Properties);
		Claim val2 = null;
		if (val.CanStoreTokenReference.HasValue && !val.CanStoreTokenReference.Value)
		{
			text = CreateTokenCacheReferenceFromTokenSignature(context, identity);
			val2 = new Claim(SPClaimTypes.ApplicationTokenCacheKey, text, SPClaimValueTypes.String);
		}
		else
		{
			text = CreateTokenCacheReferenceFromUserId(context, identity);
			val2 = new Claim(SPClaimTypes.TokenReference, text, SPClaimValueTypes.String);
		}
		if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(1431071u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, context.GetLogMessagePrefix() + "Missing token reference value.");
		}
		if (val2 != null)
		{
			ULS.SendTraceTag(1431072u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, context.GetLogMessagePrefix() + "Adding a token reference claim with type '{0}', value '{1}', value type '{2}', issuer '{3}' and original issuer '{4}'.", new object[5] { val2.ClaimType, val2.Value, val2.ValueType, val2.Issuer, val2.OriginalIssuer });
			identity.Claims.Add(val2);
		}
	}

	private static void AugmentActorClaimsIdentity(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity actorIdentity, SPClaim identityClaim)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		SPClaim[] array = SPClaimProviderOperations.ClaimsForEntity(((WSTrustMessage)requestInfo.SPRequest).AppliesTo.Uri, (SPClaimProviderOperationOptions)3, new string[1] { SPClaimProviderNames.System }, identityClaim);
		SPClaim[] array2 = array;
		foreach (SPClaim val in array2)
		{
			if (val != null)
			{
				actorIdentity.Claims.Add(new Claim(val.ClaimType, val.Value, val.ValueType, "LOCAL AUTHORITY", val.OriginalIssuer));
			}
		}
	}

	private void AugmentOutputIdentityForRequest(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501599u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501600u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		SPClaim identityClaim = EnsureSharePointClaims(requestInfo, outputIdentity, SPCallingIdentityType.User);
		if (!IsExternalService && requestInfo.IsLogonRequest)
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(((IIdentity)outputIdentity).Name);
			if ((int)SPOriginalIssuers.GetIssuerType(val.OriginalIssuer) == 102)
			{
				AugmentProviderUserKeyClaimForForms(requestInfo, outputIdentity, outputIdentity.Claims);
			}
			AugmentClaimsIdentityWithClaimProviders(requestInfo, outputIdentity, identityClaim);
			EnsureUpnClaim(requestInfo, requestInfo.Identity, outputIdentity);
			AugmentTokenCacheReferenceClaimIfNeeded(requestInfo, outputIdentity);
			AugmentClaimsIdentityWithClaimProviderContext(requestInfo, outputIdentity);
			if (requestInfo.Source == SPSecurityTokenRequestSource.Trusted)
			{
				AugmentProviderUserKeyClaimForTrusted(requestInfo, outputIdentity, identityClaim);
			}
		}
	}

	private void AugmentClaimsIdentityWithClaimProviderContext(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501601u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501602u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		string text = ((WSTrustMessage)requestInfo.SPRequest).AppliesTo.Uri.GetLeftPart(UriPartial.Authority);
		if (string.IsNullOrEmpty(text))
		{
			text = ((WSTrustMessage)requestInfo.SPRequest).AppliesTo.Uri.ToString();
		}
		outputIdentity.Claims.Add(new Claim(SPClaimTypes.ClaimProviderContext, text, SPClaimValueTypes.String, SPOriginalIssuers.Format((SPOriginalIssuerType)115)));
	}

	[Obsolete]
	private static Claim GetIdentityProvider(IClaimsIdentity identity)
	{
		return SPClaimCollectionExtensions.GetSingleClaim(identity.Claims, SPClaimTypes.IdentityProvider);
	}

	[Obsolete]
	internal static string GetIdentityProviderValue(IClaimsIdentity identity)
	{
		string result = null;
		Claim identityProvider = GetIdentityProvider(identity);
		if (identityProvider != null)
		{
			result = identityProvider.Value;
		}
		return result;
	}

	private static IClaimsIdentity GetActorOutputIdentity(SPSecurityTokenRequestContext requestInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		IClaimsIdentity val = (IClaimsIdentity)new ClaimsIdentity();
		if (!requestInfo.SPRequest.Properties.IsOAuthRequest.HasValue || !requestInfo.SPRequest.Properties.IsOAuthRequest.Value)
		{
			if (requestInfo.Actor.Source == SPSecurityTokenRequestSource.Trusted)
			{
				ApplyClaimTransforms(requestInfo.Actor, requestInfo.Actor.Identity.Claims, val.Claims);
			}
			else
			{
				CopyClaims(requestInfo.Actor, requestInfo.Actor.Identity, val, SPClaimCopyIncludes.IncludeSharePointIdentityClaims);
			}
		}
		SPClaim identityClaim = EnsureSharePointClaims(requestInfo.Actor, val, SPCallingIdentityType.Actor);
		AugmentActorClaimsIdentity(requestInfo, val, identityClaim);
		return val;
	}

	private static Claim GetLogonIdentityClaim(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity inputIdentity, IClaimsIdentity outputIdentity, SPCallingIdentityType callerType)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501603u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501632u), ULSCat.msoulscat_WSS_SecurityTokenService, "inputIdentity", inputIdentity);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501633u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		Claim val = null;
		bool? isOAuthRequest = requestInfo.SPRequest.Properties.IsOAuthRequest;
		if (isOAuthRequest.HasValue && isOAuthRequest.Value)
		{
			ULS.SendTraceTag(1156299u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Incoming request is OAuth. Will try to get a logon identity claim accordingly.");
			SPMonitoredScope val2 = new SPMonitoredScope("Inside SPSecurityTokenService.GetLogonIdentityClaim; getting the identity claim from MapperOperations");
			try
			{
				val = SPIdentityClaimMapperOperations.GetIdentityClaim(((WSTrustMessage)requestInfo.SPRequest).AppliesTo.Uri, requestInfo.Identity.Claims, callerType);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (val == null)
			{
				ULS.SendTraceTag(1156301u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, requestInfo.GetLogMessagePrefix() + "Could not get an identity claim from the SPIdentityClaimMapperOperations.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoIdentityClaimMapped", new object[0]));
			}
			ULS.SendTraceTag(1156300u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "A user's logon identity was successfully mapped from the OAuth request.");
		}
		else
		{
			ULS.SendTraceTag(1156302u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Incoming request in NOT OAuth. Getting the logon identity claim accordingly.");
			Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(inputIdentity.Claims, requestInfo.LogonIdentityClaimType);
			if (SPSecurityTokenRequestSource.Trusted == requestInfo.Source)
			{
				val = SPClaimCollectionExtensions.GetSingleClaim(outputIdentity.Claims, requestInfo.TrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType);
			}
			else if (requestInfo.Source == SPSecurityTokenRequestSource.Windows || SPSecurityTokenRequestSource.Forms == requestInfo.Source)
			{
				val = new Claim(SPClaimTypes.UserLogonName, singleClaim.Value, singleClaim.ValueType, "SharePoint", requestInfo.OriginalIssuerForPrincipalClaims(SPClaimTypes.UserLogonName));
				outputIdentity.Claims.Add(val);
			}
			else
			{
				val = singleClaim;
			}
		}
		return val;
	}

	private Lifetime GetTokenLifetime(SPSecurityTokenRequestContext requestInfo, Lifetime requestLifetime)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501634u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		Lifetime val = null;
		SPMonitoredScope val2 = new SPMonitoredScope("SPSecurityTokenService.GetTokenLifetime()");
		try
		{
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			ULSTraceLevel val3 = (ULSTraceLevel)200;
			string text = null;
			if (requestInfo.IsActAs)
			{
				val = new Lifetime(DateTime.UtcNow, DateTime.UtcNow + local.ServiceTokenLifetime);
				text = requestInfo.GetLogMessagePrefix() + "Token lifetime set to '{0}'.";
			}
			else if (requestInfo.IsLogonRequest)
			{
				switch (requestInfo.Source)
				{
				case SPSecurityTokenRequestSource.Windows:
					val = new Lifetime(DateTime.UtcNow, DateTime.UtcNow + local.WindowsTokenLifetime);
					text = requestInfo.GetLogMessagePrefix() + "Token lifetime set to '{0}'.";
					break;
				case SPSecurityTokenRequestSource.Forms:
					val = new Lifetime(DateTime.UtcNow, DateTime.UtcNow + local.FormsTokenLifetime);
					text = requestInfo.GetLogMessagePrefix() + "Token lifetime set to '{0}'.";
					break;
				case SPSecurityTokenRequestSource.Trusted:
					if (IsOAuthRequest(requestInfo))
					{
						ULS.SendTraceTag(3526870u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "GetTokenLifetime: This is an OAuth Request, so we will look into the user identity to figure out the correct token lifetime.");
						val = GetTokenLifetimeForOAuthRequest();
					}
					else
					{
						SecurityToken securityToken = ((SecurityTokenService)this).Request.OnBehalfOf.GetSecurityToken();
						val = new Lifetime(securityToken.ValidFrom, securityToken.ValidTo);
					}
					text = requestInfo.GetLogMessagePrefix() + "Token lifetime set to incoming token lifetime '{0}'.";
					break;
				}
			}
			else
			{
				val = ((SecurityTokenService)this).GetTokenLifetime(requestLifetime);
				text = requestInfo.GetLogMessagePrefix() + "Token lifetime for unkown request type set to '{0}'.";
				val3 = (ULSTraceLevel)10;
			}
			string text2 = string.Empty;
			if (val.Expires.HasValue)
			{
				text2 = val.Expires.Value.ToString();
			}
			ULS.SendTraceTag(1431073u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, val3, text, new object[1] { text2 });
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1431074u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, requestInfo.GetLogMessagePrefix() + "Problem getting token lifetime. Exception: '{0}'.", new object[1] { ex.ToString() });
			throw;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private Lifetime GetTokenLifetimeForOAuthRequest()
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Invalid comparison between Unknown and I4
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Invalid comparison between Unknown and I4
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		bool flag = false;
		if (((SecurityTokenService)this).Principal == null)
		{
			ULS.SendTraceTag(3526871u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "GetTokenLifetime: Principal property is null.");
			flag = true;
		}
		if (((SecurityTokenService)this).Request == null)
		{
			ULS.SendTraceTag(3526872u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "GetTokenLifetime: Request property is null.");
			flag = true;
		}
		if (((SecurityTokenService)this).Scope == null)
		{
			ULS.SendTraceTag(3526873u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "GetTokenLifetime: Scope property is null.");
			flag = true;
		}
		Lifetime result = null;
		if (!flag)
		{
			IClaimsIdentity outputClaimsIdentity = ((SecurityTokenService)this).GetOutputClaimsIdentity(((SecurityTokenService)this).Principal, ((SecurityTokenService)this).Request, ((SecurityTokenService)this).Scope);
			Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(outputClaimsIdentity.Claims, SPClaimTypes.UserIdentifier);
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			if (singleClaim == null)
			{
				ULS.SendTraceTag(3526874u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "GetTokenLifetime: Couldn't find SPClaimTypes.UserIdentifier claim.");
				flag = true;
			}
			else
			{
				SPClaim val = SPClaimProviderManager.DecodeUserIdentifierClaim(singleClaim.ClaimType, singleClaim.Value, singleClaim.ValueType, singleClaim.OriginalIssuer);
				string originalIssuer = val.OriginalIssuer;
				SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(originalIssuer);
				DateTime utcNow = DateTime.UtcNow;
				SPOriginalIssuerType val2 = issuerType;
				if ((int)val2 != 102)
				{
					if ((int)val2 != 116)
					{
						if ((int)val2 != 119)
						{
							ULS.SendTraceTag(3526875u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "GetTokenLifetime: Unrecognized original issuer type '{0}', original issuer '{1}'.", new object[2] { issuerType, originalIssuer });
							throw new InvalidOperationException();
						}
						result = new Lifetime(utcNow, utcNow + localOrThrow.WindowsTokenLifetime);
					}
					else
					{
						result = new Lifetime(utcNow, utcNow + localOrThrow.TrustedTokenLifetime);
					}
				}
				else
				{
					result = new Lifetime(utcNow, utcNow + localOrThrow.FormsTokenLifetime);
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(3526876u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "GetTokenLifetime: Falling back to calculating token life time based on OnBehalfOf token lifetime.");
			SecurityToken securityToken = ((SecurityTokenService)this).Request.OnBehalfOf.GetSecurityToken();
			result = new Lifetime(securityToken.ValidFrom, securityToken.ValidTo);
		}
		return result;
	}

	private static bool IsOAuthRequest(SPSecurityTokenRequestContext requestInfo)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501635u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501636u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo.Request", requestInfo.Request);
		return IsOAuthRequest(requestInfo.Request);
	}

	internal static bool IsOAuthRequest(RequestSecurityToken requestSecurityToken)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501637u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestSecurityToken", requestSecurityToken);
		SPRequestSecurityToken val = (SPRequestSecurityToken)(object)((requestSecurityToken is SPRequestSecurityToken) ? requestSecurityToken : null);
		if (val == null)
		{
			ULS.SendTraceTag(19501638u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "The requestSecurityToken is not a SPRequestSecurityToken object.");
			throw new ArgumentOutOfRangeException("requestSecurityToken");
		}
		bool result = false;
		bool? isOAuthRequest = val.Properties.IsOAuthRequest;
		if (isOAuthRequest.HasValue && isOAuthRequest.Value)
		{
			result = true;
		}
		return result;
	}

	private SPSecurityTokenRequestContext GetRequestInfo(IClaimsPrincipal principal, RequestSecurityToken request)
	{
		SPSecurityTokenRequestContext sPSecurityTokenRequestContext = null;
		if (m_RequestInfo != null)
		{
			return m_RequestInfo;
		}
		ULS.SendTraceTag(24749273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Creating SPSecurityTokenRequestContext object for request identity. This should not happen.");
		return new SPSecurityTokenRequestContext(principal, request);
	}

	private IClaimsIdentity GetOutputClaimsIdentityForOnPrem(IClaimsPrincipal principal, RequestSecurityToken request)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		IClaimsIdentity val = null;
		SPSecurityTokenRequestContext sPSecurityTokenRequestContext = null;
		string text = "STS Call: ";
		try
		{
			val = (IClaimsIdentity)new ClaimsIdentity();
			ValidateRequestContext(((WSTrustMessage)request).AppliesTo);
			if (IsExternalService && IsCookieEndpoint)
			{
				ULS.SendTraceTag(1431118u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, text + "Request to cookie endpoint.");
				CopyAllClaims((IClaimsIdentity)((IPrincipal)principal).Identity, val);
			}
			else
			{
				sPSecurityTokenRequestContext = GetRequestInfo(principal, request);
				text = sPSecurityTokenRequestContext.GetLogMessagePrefix();
				PopulateOutputIdentityForRequest(sPSecurityTokenRequestContext, val);
				AugmentOutputIdentityForRequest(sPSecurityTokenRequestContext, val);
				LogRequestMessage(sPSecurityTokenRequestContext, val);
				ValidatePostAugmentation(sPSecurityTokenRequestContext, val);
			}
		}
		catch (Exception ex)
		{
			if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
			{
				ULS.SendTraceTag(6889795u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, text + "Request for entity claims failed with sign-in exception. Exception: '{0}'.", new object[1] { ex.ToString() });
			}
			else
			{
				ULS.SendTraceTag(1431119u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, text + "Problem getting output claims identity. Exception: '{0}'.", new object[1] { ex.ToString() });
			}
			throw;
		}
		return val;
	}

	private IClaimsIdentity GetOutputClaimsIdentityForExternalService(IClaimsPrincipal principal)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		IClaimsIdentity val = (IClaimsIdentity)new ClaimsIdentity();
		ULS.SendTraceTag(18424646u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Call: Request to cookie endpoint.");
		CopyAllClaims((IClaimsIdentity)((IPrincipal)principal).Identity, val);
		return val;
	}

	private IClaimsIdentity GetOutputClaimsIdentityForCookieRenewalOrUpdate(RequestSecurityToken request, SPSecurityTokenRequestContext context)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18985814u), ULSCat.msoulscat_WSS_SecurityTokenService, "request", request);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18985815u), ULSCat.msoulscat_WSS_SecurityTokenService, "context", context);
		IClaimsIdentity val = (IClaimsIdentity)new ClaimsIdentity();
		SPRequestSecurityToken val2 = (SPRequestSecurityToken)(object)((request is SPRequestSecurityToken) ? request : null);
		if (val2.Properties.CanStoreTokenReference.HasValue && !val2.Properties.CanStoreTokenReference.Value)
		{
			ULS.SendTraceTag(18424647u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "STS Call: CanStoreTokenReference is false. Shouldn't call GetOutputClaimsIdentityForCookieRenew.");
			throw new InvalidOperationException();
		}
		if (val2.Properties.ShouldGenerateCookie.HasValue && !val2.Properties.ShouldGenerateCookie.Value)
		{
			ULS.SendTraceTag(18944991u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "STS Call: ShouldGenerateCookie is false. Shouldn't call GetOutputClaimsIdentityForCookieRenew.");
			throw new InvalidOperationException("ShouldGenerateCookie is false.");
		}
		SPSessionSecurityTokenCookieValue sPSessionSecurityTokenCookieValue = CreateCookieValueFromIdentity(context, context.Identity);
		if (sPSessionSecurityTokenCookieValue == null)
		{
			ULS.SendTraceTag(18424648u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, context.GetLogMessagePrefix() + "Missing token reference value.");
			throw new InvalidOperationException();
		}
		if (string.IsNullOrWhiteSpace(sPSessionSecurityTokenCookieValue.Value))
		{
			ULS.SendTraceTag(18424649u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, context.GetLogMessagePrefix() + "Missing token reference value.");
			throw new InvalidOperationException();
		}
		Claim val3 = new Claim(SPClaimTypes.TokenReference, sPSessionSecurityTokenCookieValue.Value, SPClaimValueTypes.String);
		val.Claims.Add(val3);
		ULS.SendTraceTag(18424650u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, context.GetLogMessagePrefix() + "Adding a token reference claim with type '{0}', value '{1}', value type '{2}', issuer '{3}' and original issuer '{4}'.", new object[5] { val3.ClaimType, val3.Value, val3.ValueType, val3.Issuer, val3.OriginalIssuer });
		return val;
	}

	private IClaimsIdentity GetOutputClaimsIdentityForRegularTokenRequest(SPSecurityTokenRequestContext requestInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		IClaimsIdentity val = (IClaimsIdentity)new ClaimsIdentity();
		PopulateOutputIdentityForRequest(requestInfo, val);
		AugmentOutputIdentityForRequest(requestInfo, val);
		LogRequestMessage(requestInfo, val);
		ValidatePostAugmentation(requestInfo, val);
		return val;
	}

	private void LogRequestMessage(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501639u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501640u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		ULSTraceLevel val = (ULSTraceLevel)50;
		string text = null;
		string name = ((IIdentity)requestInfo.Identity).Name;
		if (string.IsNullOrEmpty(name))
		{
			name = ((IIdentity)outputIdentity).Name;
		}
		if (requestInfo.IsActAs)
		{
			text = string.Format(CultureInfo.InvariantCulture, "Successfully requested {0}claim identity acting as user '{1}'.", new object[2]
			{
				requestInfo.IsLogonRequest ? "sign-in " : string.Empty,
				name
			});
		}
		else if (requestInfo.IsOnBehalfOf)
		{
			SPRequestSecurityToken sPRequest = requestInfo.SPRequest;
			bool? isOAuthRequest = sPRequest.Properties.IsOAuthRequest;
			if (!isOAuthRequest.HasValue || !isOAuthRequest.Value)
			{
				text = string.Format(CultureInfo.InvariantCulture, "Successfully requested {0}claim identity on behalf of user '{1}'.", new object[2]
				{
					requestInfo.IsLogonRequest ? "sign-in " : string.Empty,
					name
				});
			}
			else if (isOAuthRequest.HasValue && isOAuthRequest.Value)
			{
				text = string.Format(CultureInfo.InvariantCulture, "Successfully requested oauth claim identity.");
			}
		}
		else if (requestInfo.IsLogonRequest)
		{
			text = string.Format(CultureInfo.InvariantCulture, "Successfully requested {0}claim identity for user '{1}'.", new object[2]
			{
				requestInfo.IsLogonRequest ? "sign-in " : string.Empty,
				name
			});
		}
		else
		{
			text = string.Format(CultureInfo.InvariantCulture, "Unkown request type for user '{0}'.", new object[1] { name });
			val = (ULSTraceLevel)10;
		}
		ULS.SendTraceTag(1431075u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, val, requestInfo.GetLogMessagePrefix() + text);
	}

	private void PopulateOutputIdentityForActAs(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity)
	{
		IClaimsIdentity identity = requestInfo.Identity;
		if (requestInfo.IsLogonRequest)
		{
			PopulateOutputIdentityForLogonRequest(requestInfo, outputIdentity);
		}
		else
		{
			ULS.SendTraceTag(1431104u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Copying claims from input identity.");
			CopyClaims(requestInfo, identity, outputIdentity, SPClaimCopyIncludes.IncludeAllClaims);
			ULS.SendTraceTag(1431105u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Successfully copied claims from input identity.");
		}
		outputIdentity.Actor = identity.Actor;
		IClaimsIdentity val = outputIdentity;
		while (val.Actor != null)
		{
			val = val.Actor;
		}
		val.Actor = GetActorOutputIdentity(requestInfo);
	}

	private static void PopulateOutputIdentityForOnBehalfOf(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity)
	{
		bool? isOAuthRequest = requestInfo.SPRequest.Properties.IsOAuthRequest;
		if (!isOAuthRequest.HasValue || !isOAuthRequest.Value)
		{
			IClaimsIdentity identity = requestInfo.Identity;
			if (requestInfo.Source == SPSecurityTokenRequestSource.Trusted)
			{
				ULS.SendTraceTag(1431106u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Performing claim mapping.");
				ApplyClaimTransforms(requestInfo, identity.Claims, outputIdentity.Claims);
				ULS.SendTraceTag(1431107u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Succesfully performed claim mapping.");
			}
			else
			{
				ULS.SendTraceTag(1431108u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Copying claims from input identity.");
				CopyClaims(requestInfo, identity, outputIdentity, (SPClaimCopyIncludes)5);
				ULS.SendTraceTag(1431109u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Successfully copied claims from input identity.");
			}
		}
		if (requestInfo.Actor != null && requestInfo.Actor.Actor != null)
		{
			outputIdentity.Actor = GetActorOutputIdentity(requestInfo);
		}
	}

	private static void PopulateOutputIdentityForLogonRequest(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501641u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501642u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		IClaimsIdentity identity = requestInfo.Identity;
		if (requestInfo.Source == SPSecurityTokenRequestSource.Trusted)
		{
			ULS.SendTraceTag(1431110u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Performing claim mapping.");
			ApplyClaimTransforms(requestInfo, identity.Claims, outputIdentity.Claims);
			ULS.SendTraceTag(1431111u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Succesfully performed claim mapping.");
		}
		else
		{
			ULS.SendTraceTag(1431112u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Copying claims from input identity.");
			CopyClaims(requestInfo, identity, outputIdentity, (SPClaimCopyIncludes)5);
			EnsureUpnClaimForWindows(requestInfo, identity, outputIdentity);
			ULS.SendTraceTag(1431113u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, requestInfo.GetLogMessagePrefix() + "Successfully copied claims from input identity.");
		}
	}

	private static void EnsureUpnClaim(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity inputIdentity, IClaimsIdentity outputIdentity)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501643u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501644u), ULSCat.msoulscat_WSS_SecurityTokenService, "inputIdentity", inputIdentity);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501645u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		string text = string.Empty;
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(outputIdentity.Claims, ClaimTypes.Upn);
		if (singleClaim != null)
		{
			text = singleClaim.Value;
		}
		if (requestInfo.Source == SPSecurityTokenRequestSource.Windows)
		{
			if (singleClaim == null)
			{
				ULS.SendTraceTag(1951695u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "By the time EnsureUpnClaim is called, there should be a upn claim for windows populated. Expect Server To Server outbound OAuth to fail. This is expected if this is a WCF call for anonymous user");
			}
		}
		else if (singleClaim == null)
		{
			singleClaim = SPClaimCollectionExtensions.GetSingleClaim(outputIdentity.Claims, ClaimTypes.NameIdentifier);
			if (singleClaim != null)
			{
				text = singleClaim.Value;
			}
			else
			{
				ULS.SendTraceTag(1951696u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "By the time EnsureUpnClaim is called, there should be a nameidentifier claim populated. Expect Server To Server outbound OAuth to fail.");
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			Claim val = new Claim(SPClaimTypes.UserPrincipalName, text, SPClaimValueTypes.String, "SharePoint", SPOriginalIssuers.Format((SPOriginalIssuerType)115));
			outputIdentity.Claims.Add(val);
		}
	}

	private void PopulateOutputIdentityForRequest(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity outputIdentity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501646u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501647u), ULSCat.msoulscat_WSS_SecurityTokenService, "outputIdentity", outputIdentity);
		if (requestInfo.IsActAs)
		{
			if (((SecurityTokenService)this).Request.ActAs != null && outputIdentity.BootstrapToken == null)
			{
				outputIdentity.BootstrapToken = ((SecurityTokenService)this).Request.ActAs.GetSecurityToken();
			}
			PopulateOutputIdentityForActAs(requestInfo, outputIdentity);
			return;
		}
		if (requestInfo.IsOnBehalfOf)
		{
			if (((SecurityTokenService)this).Request.OnBehalfOf != null && outputIdentity.BootstrapToken == null)
			{
				outputIdentity.BootstrapToken = ((SecurityTokenService)this).Request.OnBehalfOf.GetSecurityToken();
			}
			PopulateOutputIdentityForOnBehalfOf(requestInfo, outputIdentity);
			return;
		}
		if (requestInfo.IsLogonRequest)
		{
			PopulateOutputIdentityForLogonRequest(requestInfo, outputIdentity);
			return;
		}
		ULS.SendTraceTag(1431114u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Unkown claims request type.");
		throw new InvalidOperationException();
	}

	protected override void ValidateRequest(RequestSecurityToken request)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SPSecurityTokenService.ValidateRequest");
		try
		{
			ULS.SendTraceTag(1714582900u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "STS Call: Validating request to security token.");
			string requestType = ((WSTrustMessage)request).RequestType;
			((WSTrustMessage)request).RequestType = "http://schemas.microsoft.com/idfx/requesttype/issue";
			((SecurityTokenService)this).ValidateRequest(request);
			ULS.SendTraceTag(1431115u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "STS Call: Success validating request to security token.");
			((WSTrustMessage)request).RequestType = requestType;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override Scope GetScope(IClaimsPrincipal principal, RequestSecurityToken request)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501648u), ULSCat.msoulscat_WSS_SecurityTokenService, "principal", principal);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501649u), ULSCat.msoulscat_WSS_SecurityTokenService, "request", request);
		Scope val = null;
		SPMonitoredScope val2 = new SPMonitoredScope("SPSecurityTokenService.GetScope()");
		try
		{
			val = new Scope(((WSTrustMessage)request).AppliesTo.Uri.AbsoluteUri, m_SigningCredentials);
			val.ReplyToAddress = val.AppliesToAddress;
			val.TokenEncryptionRequired = false;
			ULS.SendTraceTag(1431116u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "STS Call: Scope created with applies to. Value: '{0}'.", new object[1] { val.AppliesToAddress });
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1431117u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Problem getting scope. Exception: '{0}'.", new object[1] { ex.ToString() });
			throw;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	protected override IClaimsIdentity GetOutputClaimsIdentity(IClaimsPrincipal principal, RequestSecurityToken request, Scope scope)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501650u), ULSCat.msoulscat_WSS_SecurityTokenService, "scope", scope);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501651u), ULSCat.msoulscat_WSS_SecurityTokenService, "principal", principal);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501652u), ULSCat.msoulscat_WSS_SecurityTokenService, "request", request);
		if (m_OutputClaimsIdentity == null)
		{
			SPMonitoredScope val = new SPMonitoredScope("SPSecurityTokenService.GetOutputClaimsIdentity()");
			try
			{
				m_OutputClaimsIdentity = GetOutputClaimsIdentityForOnPrem(principal, request);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return m_OutputClaimsIdentity;
	}

	private void ValidatePostAugmentation(SPSecurityTokenRequestContext requestInfo, IClaimsIdentity claimsIdentity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(7996688u), ULSCat.msoulscat_WSS_SecurityTokenService, "requestInfo", requestInfo);
		ULS.SendTraceTag(21305172u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Validating the requestor based on the token after augmentation.");
		bool flag = false;
		DateTime? tokenAvfUtc = null;
		if (!TryGetTokenAvfFromOutputClaims(claimsIdentity, out tokenAvfUtc))
		{
			ULS.SendTraceTag(7996689u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "No token AVF in output claims identity.");
		}
		else if (requestInfo.OperationType == SPSecurityTokenServiceOperationType.FormsRebuild)
		{
			ULS.SendTraceTag(6157139u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Forms user token rebuild. Comparing new token AVF with incoming cookie AVF. Token AVF: '{0}' Cookie AVF: '{1}'.", new object[2] { tokenAvfUtc, requestInfo.AuthenticationValidFromTimeUtc });
			flag = !requestInfo.AuthenticationValidFromTimeUtc.HasValue || requestInfo.AuthenticationValidFromTimeUtc.Value < tokenAvfUtc.Value;
		}
		else
		{
			SPSecurityTokenServiceOperationType? operationType = requestInfo.OperationType;
			if ((operationType.GetValueOrDefault() == SPSecurityTokenServiceOperationType.FormsSignIn && operationType.HasValue) || requestInfo.OperationType == SPSecurityTokenServiceOperationType.OAuthRequest)
			{
				DateTime? sessionRevocationTokenValidFromTime = requestInfo.SessionRevocationTokenValidFromTime;
				ULS.SendTraceTag(20992840u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Comparing new token AVF with incoming token valid from value. Token AVF: '{0}' IncomingTokenTime: '{1}' Operation: '{2}'.", new object[3]
				{
					SPUtility.GetDateTimeString(tokenAvfUtc),
					SPUtility.GetDateTimeString(sessionRevocationTokenValidFromTime),
					requestInfo.OperationType
				});
				if (requestInfo.SessionRevocationTokenValidFromTime.HasValue)
				{
					flag = sessionRevocationTokenValidFromTime.Value <= tokenAvfUtc.Value;
				}
				else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.FailSignInWithNoAuthInstant))
				{
					flag = true;
				}
			}
			else
			{
				ULS.SendTraceTag(7702728u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Operation does not require a check for session revocation. Operation: '{0}'.", new object[1] { requestInfo.OperationType });
			}
		}
		if (flag)
		{
			SPSecurityTokenServiceFailureUtilities.ThrowTokenIssuanceFailureException("http://schemas.microsoft.com/sharepoint/2014/06/signin/failure", "SessionRevokedByIdentityProvider");
		}
		else
		{
			ULS.SendTraceTag(6157140u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Post augmentation validation success! Proceeding with token generation.");
		}
	}

	private bool TryGetTokenAvfFromOutputClaims(IClaimsIdentity claimsIdentity, out DateTime? tokenAvfUtc)
	{
		bool result = false;
		tokenAvfUtc = DateTime.MinValue;
		try
		{
			if (claimsIdentity == null)
			{
				ULS.SendTraceTag(7996692u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Supplied claimsIdentity was null.");
			}
			else if (claimsIdentity.Claims == null)
			{
				ULS.SendTraceTag(7996693u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Supplied claimsIdentity.Claims was null.");
			}
			else
			{
				Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimsIdentity.Claims, SPClaimTypes.AuthenticationValidFromUtc);
				if (singleClaim == null)
				{
					ULS.SendTraceTag(7996694u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "AVF claim not present. Claim type: '{0}'.", new object[1] { SPClaimTypes.AuthenticationValidFromUtc });
				}
				else if (!SPClaimExtensions.TryGetValueAsFileTimeUtc(singleClaim, ref tokenAvfUtc))
				{
					ULS.SendTraceTag(7996695u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to parse AVF from claim. Claim type: '{0}'.", new object[1] { SPClaimTypes.AuthenticationValidFromUtc });
				}
				else
				{
					result = true;
					ULS.SendTraceTag(7996696u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Got AVF from claim. Claim type: '{0}', AVF: '{1}'.", new object[2]
					{
						SPClaimTypes.AuthenticationValidFromUtc,
						tokenAvfUtc
					});
				}
			}
		}
		catch (Exception ex)
		{
			result = false;
			tokenAvfUtc = DateTime.MinValue;
			ULS.SendTraceTag(7996697u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to get token AVF from output claims. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	private bool TryGetNameFromOutputClaimsIdentity(IClaimsIdentity claimsIdentity, out string userName)
	{
		bool result = false;
		userName = null;
		try
		{
			if (claimsIdentity == null)
			{
				ULS.SendTraceTag(7996700u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Supplied claimsIdentity was null.");
			}
			else if (string.IsNullOrEmpty(((IIdentity)claimsIdentity).Name))
			{
				ULS.SendTraceTag(7996701u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Supplied claimsIdentity.Name was null or empty. Value: '{0}'.", new object[1] { ((IIdentity)claimsIdentity).Name ?? "Null" });
			}
			else
			{
				ULS.SendTraceTag(7996702u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Got user name from claimsIdentity.Name. Value: '{0}'.", new object[1] { ((IIdentity)claimsIdentity).Name });
				result = true;
				userName = ((IIdentity)claimsIdentity).Name;
			}
		}
		catch (Exception ex)
		{
			result = false;
			userName = null;
			ULS.SendTraceTag(7996703u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to get username from output claims. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	protected override Lifetime GetTokenLifetime(Lifetime requestLifetime)
	{
		SPClaimsOperationContextScope val = CreateClaimOperationContextScopeOrDefault(((SecurityTokenService)this).Request);
		try
		{
			SPSecurityTokenRequestContext requestInfo = GetRequestInfo(((SecurityTokenService)this).Principal, ((SecurityTokenService)this).Request);
			return GetTokenLifetime(requestInfo, requestLifetime);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override RequestSecurityTokenResponse Issue(IClaimsPrincipal principal, RequestSecurityToken request)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SPSecurityTokenService.Issue");
		try
		{
			ULS.SendTraceTag(1714582901u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Call: Issuing new security token.");
			RequestSecurityTokenResponse result = null;
			SPClaimsOperationContextScope val2 = CreateClaimOperationContextScopeOrDefault(request);
			try
			{
				ValidateClaimsPrincipal(ref principal);
				ValidateRequestType("http://schemas.microsoft.com/idfx/requesttype/issue", request);
				ValidateRequestArguments(principal);
				ULS.SendTraceTag(24749274u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Creating SPSecurityTokenRequestContext object for security token service Issue request.");
				m_RequestInfo = new SPSecurityTokenRequestContext(principal, request);
				result = ((SecurityTokenService)this).Issue(principal, request);
				ULS.SendTraceTag(1431120u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Call: Successfully issued new security token.");
			}
			catch (Exception ex)
			{
				if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
				{
					ULS.SendTraceTag(8443481u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Call: Failed to issue new security token with sign-in exception. Exception: '{0}'.", new object[1] { ex.ToString() });
				}
				else
				{
					ULS.SendTraceTag(1718563188u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "STS Call: Failed to issue new security token. Exception: '{0}'.", new object[1] { ex.ToString() });
				}
				throw;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private SPClaimsOperationContextScope CreateClaimOperationContextScopeOrDefault(RequestSecurityToken request)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		SPClaimsOperationContextScope result = null;
		try
		{
			Uri uri;
			if (SPClaimsOperationContext.Current != null)
			{
				ULS.SendTraceTag(4486029u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Not creating SPClaimsOperationContext since there is one on the thread already. Uri: '{0}'.", new object[1] { ULSSanitizer.SanitizeAbsoluteUri(SPClaimsOperationContext.Current.Uri) });
			}
			else if (request == null)
			{
				ULS.SendTraceTag(4486030u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Call: Not creating SPClaimsOperationContext since request is null.");
			}
			else if (null == ((WSTrustMessage)request).AppliesTo || null == (uri = ((WSTrustMessage)request).AppliesTo.Uri))
			{
				ULS.SendTraceTag(4486031u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Call: Not creating SPClaimsOperationContext since AppliesTo is null or empty.");
			}
			else if (uri.Equals("urn:schemas-microsoft-com:sharepoint:service"))
			{
				ULS.SendTraceTag(4486032u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Call: Not creating SPClaimsOperationContext since AppliesTo point to Service Aplication. Value: '{0}'.", new object[1] { uri });
			}
			else
			{
				ULS.SendTraceTag(4486033u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Call: Creating Claims Operations Scope for Applies To Uri: '{0}'.", new object[1] { uri });
				result = new SPClaimsOperationContextScope(SPClaimsOperationContext.Create(uri));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4486034u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Couldn't create claims operation from claims identity. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	public override RequestSecurityTokenResponse Renew(IClaimsPrincipal principal, RequestSecurityToken request)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SPSecurityTokenService.Renew");
		try
		{
			ULS.SendTraceTag(1714582902u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Call: Renewing security token.");
			RequestSecurityTokenResponse val2 = null;
			try
			{
				ValidateClaimsPrincipal(ref principal);
				ValidateRequestType("http://schemas.microsoft.com/idfx/requesttype/renew", request);
				ValidateRequestArguments(principal);
				ULS.SendTraceTag(24749275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Creating SPSecurityTokenRequestContext object for security token service Renew request.");
				m_RequestInfo = new SPSecurityTokenRequestContext(principal, request);
				val2 = ((SecurityTokenService)this).Issue(principal, request);
				ULS.SendTraceTag(1431121u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "STS Call: Successfully renewed security token.");
			}
			catch (Exception ex)
			{
				if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
				{
					ULS.SendTraceTag(8443482u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "STS Call: Failed to renew security token with sign-in exception. Exception: '{0}'.", new object[1] { ex.ToString() });
				}
				else
				{
					ULS.SendTraceTag(1718563189u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "STS Call: Failed to renew security token. Exception: '{0}'.", new object[1] { ex.ToString() });
				}
				throw;
			}
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
