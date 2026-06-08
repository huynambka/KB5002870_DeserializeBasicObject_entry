using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

internal sealed class SPClaimProviderConvertUserToClaim : SPWebApplication.IMigrateUserCallback
{
	private bool IsAccountToRemainLegacyWindows(string oldUserID)
	{
		bool result = false;
		bool flag = false;
		string a = "S-1-0-0";
		if (oldUserID.IndexOf('\\') > 0)
		{
			flag = true;
			a = "SHAREPOINT\\system";
		}
		if (string.Equals(a, oldUserID, StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		else
		{
			string text = null;
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
			if (flag)
			{
				try
				{
					NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
					text = nTAccount.Value;
				}
				catch (Exception)
				{
					text = null;
				}
			}
			else
			{
				text = securityIdentifier.Value;
			}
			if (text != null && string.Equals(text, oldUserID, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
			}
		}
		return result;
	}

	private SPClaim ConvertFromOldWindowsUser(SPClaimProviderManager claimManager, string oldUserID, bool isGroup)
	{
		if (null == claimManager)
		{
			throw new ArgumentNullException("claimManager");
		}
		if (oldUserID == null)
		{
			throw new ArgumentNullException("oldUserID");
		}
		SPClaim sPClaim = null;
		string sid = oldUserID;
		bool flag = false;
		if (oldUserID.IndexOf('\\') > 0)
		{
			flag = true;
		}
		try
		{
			if (flag)
			{
				NTAccount nTAccount = new NTAccount(oldUserID);
				SecurityIdentifier securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
				sid = securityIdentifier.Value;
			}
			sPClaim = ConvertWindowsSidToClaim(claimManager, sid, isGroup);
			if (sPClaim != null)
			{
				ULS.SendTraceTag(1431307u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Converting {0} with {1} '{2}' to claim with type '{3}', value '{4}', value type '{5}' and original issuer '{6}'.", isGroup ? "group" : "user", flag ? "name" : "sid", oldUserID ?? string.Empty, sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, sPClaim.OriginalIssuer);
			}
			else
			{
				ULS.SendTraceTag(1431308u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not convert {0} with with {1} '{2}'.", isGroup ? "group" : "user", flag ? "name" : "sid", oldUserID ?? string.Empty);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1431309u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not convert {0} with with {1} '{2}': Exception '{3}'.", isGroup ? "group" : "user", flag ? "name" : "sid", oldUserID ?? string.Empty, ex);
			sPClaim = null;
		}
		return sPClaim;
	}

	public string ConvertFromOldUser(string oldUserID, SPWebApplication.AuthenticationMethod oldUserAuthType, bool oldUserIsGroup)
	{
		if (oldUserID == null)
		{
			throw new ArgumentNullException("oldUserID");
		}
		string text = null;
		SPClaim sPClaim = null;
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		if (SPWebApplication.AuthenticationMethod.Claims == oldUserAuthType || SPClaimProviderManager.IsEncodedClaim(oldUserID))
		{
			ULS.SendTraceTag(1431310u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "{0} with identifier '{1}' is already in claims mode.", oldUserIsGroup ? "Group" : "User", oldUserID ?? string.Empty);
			text = "skipUser";
		}
		else if (SPWebApplication.AuthenticationMethod.Forms == oldUserAuthType)
		{
			sPClaim = (oldUserIsGroup ? local.ConvertIdentifierToClaim(oldUserID, SPIdentifierTypes.FormsRole) : local.ConvertIdentifierToClaim(oldUserID, SPIdentifierTypes.FormsUser));
		}
		else if (oldUserAuthType == SPWebApplication.AuthenticationMethod.Windows)
		{
			if (IsAccountToRemainLegacyWindows(oldUserID))
			{
				text = "skipUser";
			}
			else
			{
				sPClaim = ConvertFromOldWindowsUser(local, oldUserID, oldUserIsGroup);
			}
		}
		if (sPClaim != null)
		{
			try
			{
				text = local.EncodeClaim(sPClaim);
				ULS.SendTraceTag(1431311u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Converting {0} with identifier '{1}' to identifier '{2}'.", oldUserIsGroup ? "group" : "user", oldUserID ?? string.Empty, text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1431312u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not convert {0} with identifier '{1}' to encoded claim: Exception '{2}'.", oldUserIsGroup ? "group" : "user", oldUserID ?? string.Empty, ex);
				text = null;
			}
		}
		return text;
	}

	internal SPClaim ConvertWindowsSidToClaim(SPClaimProviderManager claimManager, string sid, bool isGroup)
	{
		try
		{
			if (isGroup)
			{
				return claimManager.ConvertIdentifierToClaim(sid, SPIdentifierTypes.WindowsSecurityGroupSid);
			}
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(sid);
			if (!securityIdentifier.IsAccountSid())
			{
				return null;
			}
			NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
			return claimManager.ConvertIdentifierToClaim(nTAccount.ToString(), SPIdentifierTypes.WindowsSamAccountName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680879983u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ConvertWindowsSidToClaim() encountered error: {0}", ex.Message);
		}
		return null;
	}

	internal SPClaim ConvertWindowsSidToClaim(SPClaimProviderManager claimManager, byte[] sid, bool isGroup)
	{
		try
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(sid, 0);
			if (isGroup)
			{
				return claimManager.ConvertIdentifierToClaim(securityIdentifier.Value, SPIdentifierTypes.WindowsSecurityGroupSid);
			}
			if (!securityIdentifier.IsAccountSid())
			{
				return null;
			}
			NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
			return claimManager.ConvertIdentifierToClaim(nTAccount.ToString(), SPIdentifierTypes.WindowsSamAccountName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718826346u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ConvertWindowsSidToClaim() encountered error: {0}", ex.Message);
		}
		return null;
	}
}
