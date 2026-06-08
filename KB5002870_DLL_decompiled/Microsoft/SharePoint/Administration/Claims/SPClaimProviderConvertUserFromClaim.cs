using System;
using System.IdentityModel.Claims;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

internal sealed class SPClaimProviderConvertUserFromClaim : SPWebApplication.IMigrateUserCallback
{
	public string ConvertFromOldUser(string oldUserID, SPWebApplication.AuthenticationMethod oldUserAuthType, bool oldUserIsGroup)
	{
		if (oldUserID == null)
		{
			throw new ArgumentNullException("oldUserID");
		}
		string result = null;
		if (SPWebApplication.AuthenticationMethod.Claims == oldUserAuthType || (SPWebApplication.AuthenticationMethod.Forms == oldUserAuthType && SPClaimProviderManager.IsEncodedClaim(oldUserID)))
		{
			byte[] binarySid = null;
			result = ConvertWindowsClaimToWindowsPrincipalName(oldUserID, out binarySid);
		}
		else if (SPWebApplication.AuthenticationMethod.Forms == oldUserAuthType || oldUserAuthType == SPWebApplication.AuthenticationMethod.Windows)
		{
			result = null;
		}
		return result;
	}

	internal static string ConvertWindowsClaimToWindowsPrincipalName(string encodedClaimValue, out byte[] binarySid)
	{
		if (!SPClaimProviderManager.IsEncodedClaim(encodedClaimValue))
		{
			binarySid = null;
			return null;
		}
		SecurityIdentifier securityIdentifier = null;
		string result = null;
		try
		{
			SPClaim sPClaim = SPClaimProviderManager.Local.DecodeClaim(encodedClaimValue);
			if (SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.UserLogonName))
			{
				NTAccount nTAccount = new NTAccount(sPClaim.Value);
				securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
				result = nTAccount.Value;
			}
			else if (SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.PrimarySid))
			{
				securityIdentifier = new SecurityIdentifier(sPClaim.Value);
				NTAccount nTAccount2 = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
				result = nTAccount2.Value;
			}
			else if (SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.GroupSid) || SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.PrimaryGroupSid))
			{
				securityIdentifier = new SecurityIdentifier(sPClaim.Value);
				NTAccount nTAccount3 = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
				result = nTAccount3.Value;
			}
			else if (SPClaimTypes.Equals(sPClaim.ClaimType, ClaimTypes.Name))
			{
				securityIdentifier = null;
			}
			else if (string.Equals(sPClaim.ClaimType, SPClaimTypes.IdentityProvider, StringComparison.Ordinal) && string.Equals(sPClaim.Value, SPIdentityProviderTypes.Windows, StringComparison.Ordinal))
			{
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
				NTAccount nTAccount4 = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
				result = nTAccount4.Value;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680879984u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ConvertWindowsClaimToWindowsPrincipalName() encountered error: {0}", ex.Message);
		}
		if (securityIdentifier != null)
		{
			binarySid = new byte[securityIdentifier.BinaryLength];
			securityIdentifier.GetBinaryForm(binarySid, 0);
			return result;
		}
		binarySid = null;
		return null;
	}

	internal static byte[] ConvertWindowsClaimToBinarySid(string encodedClaimValue)
	{
		if (!SPClaimProviderManager.IsEncodedClaim(encodedClaimValue))
		{
			return null;
		}
		SecurityIdentifier securityIdentifier = null;
		byte[] array = null;
		try
		{
			SPClaim sPClaim = SPClaimProviderManager.Local.DecodeClaim(encodedClaimValue);
			if (SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.UserLogonName))
			{
				NTAccount nTAccount = new NTAccount(sPClaim.Value);
				securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
			}
			else if (SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.PrimarySid))
			{
				securityIdentifier = new SecurityIdentifier(sPClaim.Value);
			}
			else if (SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.GroupSid) || SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.PrimaryGroupSid))
			{
				securityIdentifier = new SecurityIdentifier(sPClaim.Value);
			}
			else if (SPClaimTypes.Equals(sPClaim.ClaimType, ClaimTypes.Name))
			{
				securityIdentifier = null;
			}
			else if (string.Equals(sPClaim.ClaimType, SPClaimTypes.IdentityProvider, StringComparison.Ordinal) && string.Equals(sPClaim.Value, SPIdentityProviderTypes.Windows, StringComparison.Ordinal))
			{
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(898129u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ConvertWindowsClaimToBinarySid() encountered error: {0}", ex.Message);
		}
		if (null != securityIdentifier)
		{
			array = new byte[securityIdentifier.BinaryLength];
			securityIdentifier.GetBinaryForm(array, 0);
		}
		return array;
	}
}
