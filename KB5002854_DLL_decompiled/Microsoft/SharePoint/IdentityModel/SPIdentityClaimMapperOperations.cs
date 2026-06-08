using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPIdentityClaimMapperOperations
{
	internal static Claim GetIdentityClaim(Uri contextUri, ClaimCollection inputClaims, SPSecurityTokenService.SPCallingIdentityType callerType)
	{
		if (null == contextUri)
		{
			throw new ArgumentNullException("contextUri");
		}
		if (inputClaims == null)
		{
			throw new ArgumentException(null, "inputClaims");
		}
		Claim result = null;
		switch (callerType)
		{
		case SPSecurityTokenService.SPCallingIdentityType.Actor:
			result = ResolveApplicationIdentityClaim(contextUri, inputClaims);
			break;
		case SPSecurityTokenService.SPCallingIdentityType.User:
			result = ResolveUserIdentityClaim(contextUri, inputClaims);
			break;
		}
		return result;
	}

	internal static Claim ResolveApplicationIdentityClaim(Uri contextUri, ClaimCollection inputClaims)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		if (null == contextUri)
		{
			throw new ArgumentNullException("contextUri");
		}
		if (inputClaims == null)
		{
			throw new ArgumentNullException("inputClaims");
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(inputClaims, SPServerToServerProtocolConstants.InternalNameIdClaimType);
		if (singleClaim == null)
		{
			return null;
		}
		SPAppPrincipalIdentityProviderType appPrincipalIdentityProviderType = GetAppPrincipalIdentityProviderType(inputClaims);
		string text = (((int)appPrincipalIdentityProviderType != 2) ? SPOriginalIssuers.Format((SPOriginalIssuerType)116, "ms.sp.ext") : SPOriginalIssuers.Format((SPOriginalIssuerType)116, "ms.sp.ntv"));
		return new Claim(singleClaim.ClaimType, singleClaim.Value, singleClaim.ValueType, singleClaim.Issuer, text);
	}

	private static SPAppPrincipalIdentityProviderType GetAppPrincipalIdentityProviderType(ClaimCollection inputClaims)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (inputClaims == null)
		{
			throw new ArgumentNullException("inputClaims");
		}
		SPAppPrincipalIdentityProviderType result = (SPAppPrincipalIdentityProviderType)1;
		int claimValue = 0;
		if (TryReadIntClaimValue(inputClaims, "appidacr", out claimValue) && IsNativeApp(claimValue))
		{
			result = (SPAppPrincipalIdentityProviderType)2;
		}
		return result;
	}

	private static Claim ResolveUserIdentityClaim(Uri contextUri, ClaimCollection inputClaims)
	{
		Claim result = null;
		string identityProviderValue = string.Empty;
		bool flag = false;
		if (SPIdentityClaimResolver.TryGetIdentityProviderValue(inputClaims, out identityProviderValue))
		{
			if (identityProviderValue.Equals("AccessToken", StringComparison.OrdinalIgnoreCase) || IsSharePointIssuedIdentity(inputClaims, identityProviderValue))
			{
				result = GetIdentityClaimFromEncodedNameIdentifier(inputClaims);
			}
			else
			{
				ULS.SendTraceTag(1156259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The mapper will be called.");
				flag = true;
			}
		}
		else
		{
			ULS.SendTraceTag(1156288u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The mapper will be called.");
			flag = true;
		}
		if (flag)
		{
			result = GetClaimFromExternalMapper(contextUri, ((IEnumerable<Claim>)inputClaims).ToList());
		}
		return result;
	}

	private static Claim GetIdentityClaimFromEncodedNameIdentifier(ClaimCollection inputClaims)
	{
		if (inputClaims == null)
		{
			throw new ArgumentNullException("inputClaims");
		}
		Claim val = null;
		ULS.SendTraceTag(1156255u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "An AccessToken request was found. Will try to get the encoded identity claim.");
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(inputClaims, SPServerToServerProtocolConstants.InternalNameIdClaimType);
		if (singleClaim != null)
		{
			try
			{
				SPClaim val2 = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(singleClaim.Value);
				val = SPSPClaimExtensions.CreateClaim(val2);
				ULS.SendTraceTag(1156256u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Getting the encoded identity from the AccessToken request succeeded. [nameId: {0}]", new object[1] { singleClaim.Value });
				return val;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1156257u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Exception while trying to decode the Access Token's Name Identifier in SPIdentityClaimMapperOperations GetIdentityClaim: [nameId: {0}], Exception: {1}", new object[2] { singleClaim.Value, ex });
				throw;
			}
		}
		ULS.SendTraceTag(1156258u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "A Name Identifier claim could not be found in the SP or AccessToken");
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoEncodedIdentityClaimFound", new object[0]));
	}

	private static bool IsNativeApp(int appIdAcr)
	{
		return appIdAcr == 0;
	}

	private static bool IsSharePointIssuedIdentity(ClaimCollection inputClaims, string identityProviderValue)
	{
		if (inputClaims == null)
		{
			throw new ArgumentNullException("inputClaims");
		}
		if (string.IsNullOrWhiteSpace(identityProviderValue))
		{
			throw new ArgumentException(null, "identityProviderValue");
		}
		if (inputClaims.Count == 0)
		{
			return false;
		}
		bool flag = identityProviderValue.Equals(SPIdentityProviderStringConstants.SharePointIdentityProviderValue, StringComparison.OrdinalIgnoreCase);
		flag |= identityProviderValue.Equals("00000003-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase);
		bool flag2 = inputClaims[0].Issuer.Equals("microsoft.sharepoint", StringComparison.OrdinalIgnoreCase);
		flag2 |= inputClaims[0].Issuer.Equals("00000003-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase);
		if (flag)
		{
			return flag2;
		}
		return false;
	}

	private static Claim GetClaimFromExternalMapper(Uri contextUri, List<Claim> claims)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (null == contextUri)
		{
			throw new ArgumentNullException("contextUri");
		}
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		Claim val = null;
		SPIdentityClaimMapperManager local = SPIdentityClaimMapperManager.Local;
		SPIdentityClaimMapper mapper = local.Mapper;
		if (mapper != null)
		{
			try
			{
				ULS.SendTraceTag(1156289u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Calling the registered mapper.");
				SPMonitoredScope val2 = new SPMonitoredScope("Inside SPIdentityClaimMapperOperations.GetClaimFromExternalMapper(); calling the registered SPIdentityClaimMapper");
				try
				{
					return mapper.GetMappedIdentityClaim(contextUri, (IEnumerable<Claim>)claims);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1156290u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "The registered mappered failed to resolve to one identity claim. Exception: {0}", new object[1] { ex });
				throw;
			}
		}
		ULS.SendTraceTag(1156291u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Mapping operations are not supported. There is no registered mapper");
		throw new NotSupportedException(SPResource.GetString(CultureInfo.InvariantCulture, "NoSupportForIdentityClaimMapping", new object[0]));
	}

	private static bool TryReadIntClaimValue(ClaimCollection claims, string claimType, out int claimValue)
	{
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		if (string.IsNullOrEmpty(claimType))
		{
			throw new ArgumentNullException("claimType");
		}
		claimValue = 0;
		bool result = false;
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claims, claimType);
		if (singleClaim != null && int.TryParse(singleClaim.Value, out claimValue))
		{
			result = true;
		}
		return result;
	}

	private static bool TryReadBooleanClaimValue(ClaimCollection claims, string claimType, out bool claimValue)
	{
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		if (string.IsNullOrEmpty(claimType))
		{
			throw new ArgumentNullException("claimType");
		}
		claimValue = false;
		bool result = false;
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claims, claimType);
		if (singleClaim != null && bool.TryParse(singleClaim.Value, out claimValue))
		{
			result = true;
		}
		return result;
	}
}
