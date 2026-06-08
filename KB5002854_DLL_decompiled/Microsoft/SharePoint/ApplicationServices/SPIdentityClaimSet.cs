using System;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityServices;

namespace Microsoft.SharePoint.ApplicationServices;

internal class SPIdentityClaimSet
{
	private static Claim AnonymousNameId = new Claim(SPClaimTypes.NameId, "@", SPClaimValueTypes.String);

	private static Claim AppOnlyNameId = new Claim(SPClaimTypes.NameId, string.Empty, SPClaimValueTypes.String);

	private static Claim EmptyNameIdIssuer = new Claim(SPClaimTypes.NameIdIssuer, string.Empty, SPClaimValueTypes.String);

	public Claim NameId { get; private set; }

	public Claim Upn { get; private set; }

	public Claim Smtp { get; private set; }

	public Claim Sip { get; private set; }

	public Claim NameIdIssuer { get; private set; }

	private Claim EncodedUPN { get; set; }

	public bool IsAppOnly { get; private set; }

	public static SPIdentityClaimSet Current => CreateFromClaimsIdentity(SPSecurityContext.GetClaimsIdentityFromContext());

	private SPIdentityClaimSet()
	{
	}

	public static SPIdentityClaimSet CreateFromEncodedUpn(string encodedUpn)
	{
		if (string.IsNullOrWhiteSpace(encodedUpn))
		{
			throw new ArgumentNullException("encodedUpn");
		}
		SPIdentityClaimSet sPIdentityClaimSet = new SPIdentityClaimSet();
		sPIdentityClaimSet.InitializeFromEncodedUpnClaim(encodedUpn);
		return sPIdentityClaimSet;
	}

	public static SPIdentityClaimSet CreateFromClaimsIdentity(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			throw new ArgumentNullException("claimsIdentity");
		}
		SPIdentityClaimSet sPIdentityClaimSet = new SPIdentityClaimSet();
		sPIdentityClaimSet.InitializeFromClaimIdentity(claimsIdentity);
		return sPIdentityClaimSet;
	}

	private void InitializeFromEncodedUpnClaim(string encodedUpnSuffixClaim)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		if (encodedUpnSuffixClaim == null)
		{
			throw new ArgumentNullException("encodedUpnSuffixClaim");
		}
		if (string.IsNullOrWhiteSpace(encodedUpnSuffixClaim))
		{
			throw new ArgumentException(null, "encodedUpnSuffixClaim");
		}
		try
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(encodedUpnSuffixClaim);
			string providerUserKey = SPClaimProviderManager.GetProviderUserKey(encodedUpnSuffixClaim);
			SPClaim sPClaim2 = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(providerUserKey);
			NameId = new Claim(SPClaimTypes.NameId, sPClaim2.Value, SPClaimValueTypes.String, sPClaim.OriginalIssuer, sPClaim.OriginalIssuer);
			Claim val = new Claim(SPClaimTypes.IdentityProvider, sPClaim.OriginalIssuer, SPClaimValueTypes.String, sPClaim.OriginalIssuer, sPClaim.OriginalIssuer);
			NameIdIssuer = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(val);
			if (NameIdIssuer == null)
			{
				ULS.SendTraceTag(1951709u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Identity provider of claim type:'{0}' and claim value:'{1}' doesn't have any matching authentication claim mapping rules. Settting NameIdIssuer to un-mapped identityprovider claim", val.ClaimType, val.Value);
				NameIdIssuer = SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(val);
			}
			EncodedUPN = new Claim(SPClaimTypes.UserPrincipalName, encodedUpnSuffixClaim, SPClaimValueTypes.String, sPClaim.OriginalIssuer, sPClaim.OriginalIssuer);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1951710u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Failed to set NameId and NameIdIssuer. Exception:'{0}'", ex.ToString());
			throw;
		}
	}

	private void InitializeFromClaimIdentity(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		if (!((IIdentity)identity).IsAuthenticated)
		{
			NameId = AnonymousNameId;
			NameIdIssuer = EmptyNameIdIssuer;
			ULS.SendTraceTag(1951711u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Identity is not authenticated, setting NameId='{0}'", NameId);
			return;
		}
		if (SPApplicationOnlyIdentity.IsSharePointApplicationIdentity(identity))
		{
			IsAppOnly = true;
			NameId = AppOnlyNameId;
			NameIdIssuer = EmptyNameIdIssuer;
			ULS.SendTraceTag(1951712u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Identity is application only, setting NameId='{0}'", NameId);
			return;
		}
		foreach (Claim claim in identity.Claims)
		{
			if (NameId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameId))
			{
				NameId = claim;
			}
			else if (Upn == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserPrincipalName))
			{
				Upn = claim;
			}
			else if (Smtp == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.SMTP))
			{
				Smtp = claim;
			}
			else if (Sip == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.SIP))
			{
				Sip = claim;
			}
			else if (NameIdIssuer == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameIdIssuer))
			{
				NameIdIssuer = claim;
			}
		}
		if (NameId == null)
		{
			ULS.SendTraceTag(1951713u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", SPClaimTypes.NameId);
		}
		if (NameIdIssuer == null)
		{
			ULS.SendTraceTag(1951714u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", SPClaimTypes.NameIdIssuer);
		}
		if (Upn == null)
		{
			ULS.SendTraceTag(1951715u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", SPClaimTypes.UserPrincipalName);
		}
		if (Smtp == null)
		{
			ULS.SendTraceTag(1951744u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", SPClaimTypes.SMTP);
		}
		if (Sip == null)
		{
			ULS.SendTraceTag(1951745u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", SPClaimTypes.SIP);
		}
		EncodedUPN = identity.Claims.GetSingleClaim(identity.NameClaimType);
	}

	internal string CreateEncodedUpn()
	{
		if (EncodedUPN == null)
		{
			throw new InvalidOperationException("Encoded Upn is not set");
		}
		return EncodedUPN.Value;
	}
}
