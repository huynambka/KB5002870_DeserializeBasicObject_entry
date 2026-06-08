using System;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices;

internal class SPApplicationOnlyIdentity
{
	internal const string SharePointApplicationOnlyIdentity = "app@sharepoint";

	private static Claim s_SharePointApplicationOnlyNameId;

	internal static Claim SharePointApplicationOnlyNameId
	{
		get
		{
			if (s_SharePointApplicationOnlyNameId == null)
			{
				s_SharePointApplicationOnlyNameId = CreateSharePointApplicationNameIdentifier();
			}
			return s_SharePointApplicationOnlyNameId;
		}
	}

	public static IClaimsIdentity Create(IClaimsIdentity actor)
	{
		if (actor == null)
		{
			throw new ArgumentNullException("actor");
		}
		IClaimsIdentity val = CreateSharePointApplicationIdentity(((IIdentity)actor).AuthenticationType);
		val.Actor = actor;
		return val;
	}

	private static bool IsServiceAssertedAppV1(ClaimCollection claims)
	{
		if (claims == null)
		{
			return false;
		}
		Claim singleClaim = claims.GetSingleClaim("ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("service_asserted_app_v1", StringComparison.InvariantCultureIgnoreCase);
	}

	public static IClaimsIdentity Create(IClaimsIdentity actor, ClaimCollection claims)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		IClaimsIdentity val = Create(actor);
		if (IsServiceAssertedAppV1(claims))
		{
			ULS.SendTraceTag(21084289u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Service Asserted App V1 token, Save claims for later use to set identity.");
			foreach (Claim claim in claims)
			{
				if (val.Claims.GetSingleClaim(claim.ClaimType) == null || string.IsNullOrEmpty(val.Claims.GetSingleClaim(claim.ClaimType).Value))
				{
					string sharePointApplicationName = SPApplicationPrincipalName.SharePointApplicationName;
					Claim val2 = new Claim(claim.ClaimType, claim.Value, SPClaimValueTypes.String, sharePointApplicationName, sharePointApplicationName);
					val.Claims.Add(val2);
				}
			}
		}
		return val;
	}

	public static IClaimsIdentity CreateIdentity(Claim nameIdentifierClaim, string authenticationType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (nameIdentifierClaim == null)
		{
			throw new ArgumentNullException("nameIdentifierClaim");
		}
		if (string.IsNullOrWhiteSpace(authenticationType))
		{
			throw new ArgumentException(null, "authenticationType");
		}
		IClaimsIdentity val = null;
		val = (IClaimsIdentity)new ClaimsIdentity(authenticationType);
		val.NameClaimType = nameIdentifierClaim.ClaimType;
		FillClaimsIdentity(val, nameIdentifierClaim);
		return val;
	}

	public static bool IsSharePointApplicationIdentity(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		Claim sharePointApplicationOnlyNameId = SharePointApplicationOnlyNameId;
		string name = ((IIdentity)identity).Name;
		if (!string.IsNullOrWhiteSpace(name))
		{
			return sharePointApplicationOnlyNameId.Value == name;
		}
		return false;
	}

	public static bool IsSharePointApplicationIdentity(SPUserToken userToken)
	{
		if (userToken == null)
		{
			throw new ArgumentNullException("userToken");
		}
		byte[] sid = userToken.GetSid();
		return SPManagedCodeInterop.IsSharePointAppOnlyAccount(sid);
	}

	public static bool IsApplicationOnlyIdentity(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		if (identity.Actor != null)
		{
			return false;
		}
		Claim singleClaim = identity.Claims.GetSingleClaim("isuser");
		if (singleClaim == null)
		{
			return true;
		}
		if (!bool.TryParse(singleClaim.Value, out var result))
		{
			return false;
		}
		return !result;
	}

	public static bool IsSharePointApplicationClaimUserName(string value)
	{
		if (value == null)
		{
			ULS.SendTraceTag(16798557u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(16798558u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		bool flag = false;
		string text = null;
		string text2 = null;
		try
		{
			text = SPUtility.GetProviderName(value);
			text2 = SPUtility.GetAccountName(value);
		}
		catch (Exception)
		{
			flag = false;
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(16798559u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The value is not a claims user name since it has no provider.");
			return false;
		}
		if (!string.Equals(text, "i", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(16798560u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The value is not a claims user name.");
			return false;
		}
		if (string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(16798561u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The value is not a claims user name.");
			return false;
		}
		try
		{
			SPClaim claim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(text2);
			return IsSharePointApplicationNameClaim(claim);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(16798562u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Exception decoding the claims user name.");
			return false;
		}
	}

	public static bool IsSharePointApplicationNameClaim(SPClaim claim)
	{
		if (claim == null)
		{
			ULS.SendTraceTag(6590752u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claim is null.");
			throw new ArgumentNullException("claim");
		}
		return IsSharePointApplicationNameClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	public static bool IsSharePointApplicationNameClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		if (claimType == null)
		{
			ULS.SendTraceTag(6590753u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimType is null.");
			throw new ArgumentNullException("claimType");
		}
		if (claimValue == null)
		{
			ULS.SendTraceTag(6590754u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimValue is null.");
			throw new ArgumentNullException("claimValue");
		}
		if (claimValueType == null)
		{
			ULS.SendTraceTag(6590755u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimValueType is null.");
			throw new ArgumentNullException("claimValueType");
		}
		if (claimOriginalIssuer == null)
		{
			ULS.SendTraceTag(6590784u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimOriginalIssuer is null.");
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		bool result = false;
		if (SPClaimTypes.Equals(SPServerToServerProtocolConstants.InternalNameIdClaimType, claimType) && SPClaim.EqualClaimValues("app@sharepoint", claimValue) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType))
		{
			string sharePointApplicationName = SPApplicationPrincipalName.SharePointApplicationName;
			string issuerOne = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, sharePointApplicationName);
			result = SPOriginalIssuers.Equals(issuerOne, claimOriginalIssuer);
		}
		return result;
	}

	private static void FillClaimsIdentity(IClaimsIdentity identity, Claim nameIdentifierClaim)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		if (nameIdentifierClaim == null)
		{
			throw new ArgumentNullException("nameIdentifierClaim");
		}
		string issuer = nameIdentifierClaim.Issuer;
		string internalNameIdClaimType = SPServerToServerProtocolConstants.InternalNameIdClaimType;
		string internalNameIdentifierIssuerClaimType = SPServerToServerProtocolConstants.InternalNameIdentifierIssuerClaimType;
		identity.NameClaimType = nameIdentifierClaim.ClaimType;
		Claim val = new Claim(internalNameIdClaimType, nameIdentifierClaim.Value, nameIdentifierClaim.ValueType, issuer, nameIdentifierClaim.OriginalIssuer);
		identity.Claims.Add(val);
		Claim val2 = new Claim(internalNameIdentifierIssuerClaimType, issuer, SPClaimValueTypes.String, issuer, nameIdentifierClaim.OriginalIssuer);
		identity.Claims.Add(val2);
		ULS.SendTraceTag(1951698u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIncomingIdentityHandler: Created a claims identity with identity claim:{0}, and an identity provider claim:{1}", ((object)val).ToString(), ((object)val2).ToString());
	}

	private static Claim CreateSharePointApplicationNameIdentifier()
	{
		return CreateLocallyIssuedNameIdentifier("app@sharepoint");
	}

	private static Claim CreateLocallyIssuedNameIdentifier(string value)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException(null, "value");
		}
		string sharePointApplicationName = SPApplicationPrincipalName.SharePointApplicationName;
		string claimOriginalIssuer = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, sharePointApplicationName);
		string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPServerToServerProtocolConstants.InternalNameIdClaimType, value, SPClaimValueTypes.String, claimOriginalIssuer);
		return new Claim(SPServerToServerProtocolConstants.InternalNameIdClaimType, text, SPClaimValueTypes.String, sharePointApplicationName, sharePointApplicationName);
	}

	private static IClaimsIdentity CreateSharePointApplicationIdentity(string authenticationType)
	{
		if (string.IsNullOrWhiteSpace(authenticationType))
		{
			throw new ArgumentException(null, "authenticationType");
		}
		Claim sharePointApplicationOnlyNameId = SharePointApplicationOnlyNameId;
		return CreateIdentity(sharePointApplicationOnlyNameId, authenticationType);
	}
}
