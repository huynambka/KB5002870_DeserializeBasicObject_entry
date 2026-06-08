using System;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public static class SPClaimUserUtility
{
	internal static readonly Guid TryDecodeClaimFromFormsSuffixKillSwitch = new Guid("6e8fd6cf-4734-4c36-ab03-435f82e60e64");

	public static bool IsClaimUserName(string value)
	{
		if (value == null)
		{
			ULS.SendTraceTag(6366538u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(6366539u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		bool flag = false;
		string providerName = SPUtility.GetProviderName(value);
		string accountName = SPUtility.GetAccountName(value);
		if (!string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (string.IsNullOrEmpty(accountName))
		{
			return false;
		}
		try
		{
			SPClaim claim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
			return IsIdentityClaim(claim);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool IsClaimWindowsUserName(string value)
	{
		if (value == null)
		{
			ULS.SendTraceTag(17372946u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(17372947u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		bool result = false;
		string providerName = SPUtility.GetProviderName(value);
		string accountName = SPUtility.GetAccountName(value);
		if (!string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
		{
			result = false;
		}
		else if (string.IsNullOrEmpty(accountName))
		{
			result = false;
		}
		else
		{
			try
			{
				SPClaim sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
				SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer);
				if (SPOriginalIssuerType.Windows == issuerType)
				{
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
		}
		return result;
	}

	public static bool IsClaimUserNameSuffix(string value)
	{
		if (value == null)
		{
			ULS.SendTraceTag(6366540u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(6366541u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		bool flag = false;
		try
		{
			SPClaim decodedClaim = null;
			if (!SPKillSwitch.IsActivated(TryDecodeClaimFromFormsSuffixKillSwitch, "1/10/2018", "TryDecodeClaimFromFormsSuffix"))
			{
				return SPClaimEncodingManager.TryDecodeClaimFromFormsSuffix(value, out decodedClaim) && IsIdentityClaim(decodedClaim);
			}
			decodedClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(value);
			return IsIdentityClaim(decodedClaim);
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(6366542u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception calling DecodeClaimFromFormsSuffix or IsIdentityClaim. Exception: '{0}'.", ex2);
			return false;
		}
	}

	public static bool TryGetClaimsUserNameFromIdentity(IIdentity identity, out string claimUserName)
	{
		bool flag = false;
		claimUserName = null;
		IClaimsIdentity val = null;
		try
		{
			val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (identity == null)
			{
				ULS.SendTraceTag(7942933u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is null.");
				return false;
			}
			if (val == null)
			{
				ULS.SendTraceTag(7942934u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The identity is not a claims identity.");
				return false;
			}
			if (!((IIdentity)val).IsAuthenticated)
			{
				ULS.SendTraceTag(7942935u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The identity is not authenticated.");
				return false;
			}
			if (null == SPClaimProviderManager.Local)
			{
				ULS.SendTraceTag(7942936u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get SPClaimProviderManager.");
				return false;
			}
			claimUserName = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim((IIdentity)val);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7942937u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting claims user name from identity. Exception: {0}", ex);
			return false;
		}
	}

	public static bool DoesClaimUserNameMatchCurrentUserIdentity(string value, out IClaimsIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(22128732u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "value", value);
		bool flag = false;
		identity = null;
		if (!IsClaimUserName(value))
		{
			ULS.SendTraceTag(22128733u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is not a claim username. Value: '{0}'.", value);
			return false;
		}
		string accountName = SPUtility.GetAccountName(value);
		SPClaim sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
		IClaimsIdentity val = null;
		if (HttpContext.Current != null && HttpContext.Current.User != null && (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) != null && string.Equals(((IIdentity)val).Name, accountName, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(22128734u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The value matches the HttpContext claim identity.");
			identity = val;
			return true;
		}
		if (Thread.CurrentPrincipal != null && (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) != null && val.Claims.GetSingleClaim(sPClaim.ClaimType, sPClaim.OriginalIssuer) != null && string.Equals(((IIdentity)val).Name, accountName, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(22128735u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The value matches the Thread claim identity.");
			identity = val;
			return true;
		}
		ULS.SendTraceTag(22128736u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value matches neither the thread or the HttpContext identity.");
		identity = null;
		return false;
	}

	public static bool IsIdentityClaim(SPClaim claim)
	{
		if (claim == null)
		{
			ULS.SendTraceTag(6366543u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claim is null.");
			throw new ArgumentNullException("claim");
		}
		return IsIdentityClaim(claim.ClaimType, claim.OriginalIssuer);
	}

	internal static bool IsIdentityClaim(string claimType, string claimOriginalIssuer)
	{
		if (claimType == null)
		{
			ULS.SendTraceTag(6366544u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claimType is null.");
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrEmpty(claimType))
		{
			ULS.SendTraceTag(6366545u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claimType is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "claimType");
		}
		if (claimOriginalIssuer == null)
		{
			ULS.SendTraceTag(6366546u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claimOriginalIssuer is null.");
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		if (string.IsNullOrEmpty(claimOriginalIssuer))
		{
			ULS.SendTraceTag(6366547u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claimOriginalIssuer is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "claimOriginalIssuer");
		}
		bool result = false;
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claimOriginalIssuer);
		if ((SPOriginalIssuerType.Windows == issuerType || SPOriginalIssuerType.Forms == issuerType) && SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claimType))
		{
			result = true;
		}
		else if (SPOriginalIssuerType.TrustedProvider == issuerType)
		{
			string text = null;
			SPSecurityTokenServiceManager sPSecurityTokenServiceManager = null;
			SPLoginProviderBase sPLoginProviderBase = null;
			if ((text = SPOriginalIssuers.GetIssuerIdentifier(claimOriginalIssuer)) == null || string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(6366548u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get the trusted login provider name. Orginal Issuer Value: '{0}'.", claimOriginalIssuer);
				result = false;
			}
			else if (null == (sPSecurityTokenServiceManager = SPSecurityTokenServiceManager.Local))
			{
				ULS.SendTraceTag(6366549u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get the SPSecurityTokenServiceManager");
				result = false;
			}
			else if (null == (sPLoginProviderBase = sPSecurityTokenServiceManager.GetLoginProviderByName(text)))
			{
				ULS.SendTraceTag(6366550u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unknown trusted login provider. Provider Name: '{0}'.", text);
				result = false;
			}
			else if (SPClaimTypes.Equals(sPLoginProviderBase.IdentityClaimTypeInformation.MappedClaimType, claimType))
			{
				result = true;
			}
		}
		else
		{
			ULS.SendTraceTag(6366551u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unknown original issuer type. Orginal Issuer Value: '{0}'.", claimOriginalIssuer);
			result = false;
		}
		return result;
	}

	public static bool TryGetClaimsIdentityClaimFromIdentity(IIdentity identity, out SPClaim identityClaim)
	{
		bool flag = false;
		identityClaim = null;
		try
		{
			string claimUserName = null;
			if (!TryGetClaimsUserNameFromIdentity(identity, out claimUserName))
			{
				return false;
			}
			if (null == SPClaimProviderManager.Local)
			{
				ULS.SendTraceTag(7942938u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get SPClaimProviderManager.");
				return false;
			}
			identityClaim = SPClaimProviderManager.Local.DecodeClaim(claimUserName);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7942939u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting identity claim from identity. Exception: {0}", ex);
			return false;
		}
	}

	public static bool TryGetIdentityClaimFromClaimUserName(string claimUserName, out SPClaim identityClaim)
	{
		bool flag = false;
		identityClaim = null;
		try
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(19173583u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimUserName", claimUserName);
			string providerName = SPUtility.GetProviderName(claimUserName);
			string accountName = SPUtility.GetAccountName(claimUserName);
			if (!string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (string.IsNullOrEmpty(accountName))
			{
				return false;
			}
			identityClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
			if (!IsIdentityClaim(identityClaim))
			{
				identityClaim = null;
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			identityClaim = null;
			return false;
		}
	}

	public static bool DoesClaimUserNameMatchCurrentUserIdentity(SPClaim claim, out IClaimsIdentity identity)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22128737u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claim", claim);
		bool flag = false;
		identity = null;
		if (!IsIdentityClaim(claim))
		{
			ULS.SendTraceTag(22128738u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claim is not an identity claim. Claim: '{0}'.", claim.ToString());
			return false;
		}
		IClaimsIdentity val = null;
		Claim val2 = null;
		if (HttpContext.Current != null && HttpContext.Current.User != null && (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) != null && (val2 = val.Claims.GetSingleClaim(claim.ClaimType, claim.OriginalIssuer)) != null && string.Equals(val2.Value, claim.Value, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(22128739u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The claim matches the HttpContext claim identity.");
			identity = val;
			return true;
		}
		if (Thread.CurrentPrincipal != null && (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) != null && (val2 = val.Claims.GetSingleClaim(claim.ClaimType, claim.OriginalIssuer)) != null && string.Equals(val2.Value, claim.Value, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(22128768u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The claim matches the Thread claim identity.");
			identity = val;
			return true;
		}
		ULS.SendTraceTag(22128769u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claim matches neither the thread or the HttpContext identity.");
		identity = null;
		return false;
	}
}
