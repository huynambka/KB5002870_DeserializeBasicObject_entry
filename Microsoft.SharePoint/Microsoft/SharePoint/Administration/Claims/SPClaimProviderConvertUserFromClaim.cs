using System;
using System.IdentityModel.Claims;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B33 RID: 6963
	internal sealed class SPClaimProviderConvertUserFromClaim : SPWebApplication.IMigrateUserCallback
	{
		// Token: 0x060114D6 RID: 70870 RVA: 0x006BADA8 File Offset: 0x006B8FA8
		public string ConvertFromOldUser(string oldUserID, SPWebApplication.AuthenticationMethod oldUserAuthType, bool oldUserIsGroup)
		{
			if (oldUserID == null)
			{
				throw new ArgumentNullException("oldUserID");
			}
			string text = null;
			if (SPWebApplication.AuthenticationMethod.Claims == oldUserAuthType || (SPWebApplication.AuthenticationMethod.Forms == oldUserAuthType && SPClaimProviderManager.IsEncodedClaim(oldUserID)))
			{
				byte[] array = null;
				text = SPClaimProviderConvertUserFromClaim.ConvertWindowsClaimToWindowsPrincipalName(oldUserID, out array);
			}
			else if (SPWebApplication.AuthenticationMethod.Forms == oldUserAuthType || oldUserAuthType == SPWebApplication.AuthenticationMethod.Windows)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x060114D7 RID: 70871 RVA: 0x006BADEC File Offset: 0x006B8FEC
		internal static string ConvertWindowsClaimToWindowsPrincipalName(string encodedClaimValue, out byte[] binarySid)
		{
			if (!SPClaimProviderManager.IsEncodedClaim(encodedClaimValue))
			{
				binarySid = null;
				return null;
			}
			SecurityIdentifier securityIdentifier = null;
			string text = null;
			try
			{
				SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(encodedClaimValue);
				if (SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.UserLogonName))
				{
					NTAccount ntaccount = new NTAccount(spclaim.Value);
					securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
					text = ntaccount.Value;
				}
				else if (SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.PrimarySid))
				{
					securityIdentifier = new SecurityIdentifier(spclaim.Value);
					NTAccount ntaccount2 = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
					text = ntaccount2.Value;
				}
				else if (SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.GroupSid) || SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.PrimaryGroupSid))
				{
					securityIdentifier = new SecurityIdentifier(spclaim.Value);
					NTAccount ntaccount3 = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
					text = ntaccount3.Value;
				}
				else if (SPClaimTypes.Equals(spclaim.ClaimType, ClaimTypes.Name))
				{
					securityIdentifier = null;
				}
				else if (string.Equals(spclaim.ClaimType, SPClaimTypes.IdentityProvider, StringComparison.Ordinal) && string.Equals(spclaim.Value, SPIdentityProviderTypes.Windows, StringComparison.Ordinal))
				{
					securityIdentifier = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
					NTAccount ntaccount4 = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
					text = ntaccount4.Value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680879984U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ConvertWindowsClaimToWindowsPrincipalName() encountered error: {0}", new object[] { ex.Message });
			}
			if (securityIdentifier != null)
			{
				binarySid = new byte[securityIdentifier.BinaryLength];
				securityIdentifier.GetBinaryForm(binarySid, 0);
				return text;
			}
			binarySid = null;
			return null;
		}

		// Token: 0x060114D8 RID: 70872 RVA: 0x006BAFC0 File Offset: 0x006B91C0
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
				SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(encodedClaimValue);
				if (SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.UserLogonName))
				{
					NTAccount ntaccount = new NTAccount(spclaim.Value);
					securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
				}
				else if (SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.PrimarySid))
				{
					securityIdentifier = new SecurityIdentifier(spclaim.Value);
				}
				else if (SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.GroupSid) || SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.PrimaryGroupSid))
				{
					securityIdentifier = new SecurityIdentifier(spclaim.Value);
				}
				else if (SPClaimTypes.Equals(spclaim.ClaimType, ClaimTypes.Name))
				{
					securityIdentifier = null;
				}
				else if (string.Equals(spclaim.ClaimType, SPClaimTypes.IdentityProvider, StringComparison.Ordinal) && string.Equals(spclaim.Value, SPIdentityProviderTypes.Windows, StringComparison.Ordinal))
				{
					securityIdentifier = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(898129U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ConvertWindowsClaimToBinarySid() encountered error: {0}", new object[] { ex.Message });
			}
			if (null != securityIdentifier)
			{
				array = new byte[securityIdentifier.BinaryLength];
				securityIdentifier.GetBinaryForm(array, 0);
			}
			return array;
		}
	}
}
