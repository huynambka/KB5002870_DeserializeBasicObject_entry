using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPClaimExtensionMethods
{
	public static bool NameEquals(this IClaimsIdentity self, object claimsIdentity)
	{
		IClaimsIdentity val = (IClaimsIdentity)((claimsIdentity is IClaimsIdentity) ? claimsIdentity : null);
		if (self == null || val == null)
		{
			return false;
		}
		return ((IIdentity)self).Name.Equals(((IIdentity)val).Name, StringComparison.OrdinalIgnoreCase);
	}

	public static string GetDisplayName(this IClaimsIdentity self)
	{
		if (self == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(((IIdentity)self).Name))
		{
			return ((IIdentity)self).Name;
		}
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		string userIdentifierEncodedClaim = local.GetUserIdentifierEncodedClaim((IIdentity)self);
		return local.DecodeClaim(userIdentifierEncodedClaim).Value;
	}

	internal static SPOriginalIssuerType GetOriginalIssuerType(this IClaimsIdentity self)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		string originalIssueName = null;
		return self.GetOriginalIssuerType(out originalIssueName);
	}

	internal static SPOriginalIssuerType GetOriginalIssuerType(this IClaimsIdentity self, out string originalIssueName)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		SPClaim sPClaim = null;
		if ((sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(((IIdentity)self).Name)) == null)
		{
			ULS.SendTraceTag(5325900u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User is unknown type. Identity Name '{0}'.", ((IIdentity)self).Name);
			throw new ArgumentException(null, "self");
		}
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer);
		originalIssueName = SPOriginalIssuers.GetIssuerIdentifier(sPClaim.OriginalIssuer);
		return issuerType;
	}

	internal static SPTrustedLoginProvider GetTrustedLoginProvider(this IClaimsIdentity self)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		SPTrustedLoginProvider result = null;
		string originalIssueName = null;
		SPSecurityTokenServiceManager sPSecurityTokenServiceManager = null;
		SPOriginalIssuerType originalIssuerType = self.GetOriginalIssuerType(out originalIssueName);
		if (SPOriginalIssuerType.TrustedProvider != originalIssuerType)
		{
			ULS.SendTraceTag(5325901u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "IDFXClaims.Claim identity is not from a trusted login provider. Identity Name '{0}'.", ((IIdentity)self).Name);
		}
		else
		{
			if (null == (sPSecurityTokenServiceManager = SPSecurityTokenServiceManager.Local))
			{
				ULS.SendTraceTag(5325902u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get SPSecurityTokenServiceManager. Identity Name '{0}'.", ((IIdentity)self).Name);
				throw new InvalidOperationException();
			}
			if (null == (result = sPSecurityTokenServiceManager.TrustedLoginProviders.GetProviderByName(originalIssueName)))
			{
				ULS.SendTraceTag(5325903u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No trusted login provider matches name. Identity Name '{0}', Login Provider Name '{1}'.", ((IIdentity)self).Name, originalIssueName);
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(5325904u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found trusted login provider. Identity Name '{0}', Login Provider Name '{1}'.", ((IIdentity)self).Name, originalIssueName);
		}
		return result;
	}

	internal static string GetIssuerName(this IClaimsIdentity self)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		string result = null;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (Claim claim in self.Claims)
		{
			hashSet.Add(claim.Issuer);
		}
		if (hashSet.Count == 1)
		{
			result = hashSet.ElementAt(0);
		}
		return result;
	}
}
