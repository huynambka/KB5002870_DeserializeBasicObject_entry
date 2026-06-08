using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B32 RID: 6962
	internal sealed class SPClaimProviderConvertUserToClaim : SPWebApplication.IMigrateUserCallback
	{
		// Token: 0x060114D0 RID: 70864 RVA: 0x006BA898 File Offset: 0x006B8A98
		private bool IsAccountToRemainLegacyWindows(string oldUserID)
		{
			bool flag = false;
			bool flag2 = false;
			string text = "S-1-0-0";
			if (oldUserID.IndexOf('\\') > 0)
			{
				flag2 = true;
				text = "SHAREPOINT\\system";
			}
			if (string.Equals(text, oldUserID, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else
			{
				string text2 = null;
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
				if (flag2)
				{
					try
					{
						NTAccount ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
						text2 = ntaccount.Value;
						goto IL_0069;
					}
					catch (Exception)
					{
						text2 = null;
						goto IL_0069;
					}
				}
				text2 = securityIdentifier.Value;
				IL_0069:
				if (text2 != null && string.Equals(text2, oldUserID, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060114D1 RID: 70865 RVA: 0x006BA930 File Offset: 0x006B8B30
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
			SPClaim spclaim = null;
			string text = oldUserID;
			bool flag = false;
			if (oldUserID.IndexOf('\\') > 0)
			{
				flag = true;
			}
			try
			{
				if (flag)
				{
					NTAccount ntaccount = new NTAccount(oldUserID);
					SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
					text = securityIdentifier.Value;
				}
				spclaim = this.ConvertWindowsSidToClaim(claimManager, text, isGroup);
				if (spclaim != null)
				{
					ULS.SendTraceTag(1431307U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Converting {0} with {1} '{2}' to claim with type '{3}', value '{4}', value type '{5}' and original issuer '{6}'.", new object[]
					{
						isGroup ? "group" : "user",
						flag ? "name" : "sid",
						oldUserID ?? string.Empty,
						spclaim.ClaimType,
						spclaim.Value,
						spclaim.ValueType,
						spclaim.OriginalIssuer
					});
				}
				else
				{
					ULS.SendTraceTag(1431308U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not convert {0} with with {1} '{2}'.", new object[]
					{
						isGroup ? "group" : "user",
						flag ? "name" : "sid",
						oldUserID ?? string.Empty
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1431309U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not convert {0} with with {1} '{2}': Exception '{3}'.", new object[]
				{
					isGroup ? "group" : "user",
					flag ? "name" : "sid",
					oldUserID ?? string.Empty,
					ex
				});
				spclaim = null;
			}
			return spclaim;
		}

		// Token: 0x060114D2 RID: 70866 RVA: 0x006BAB00 File Offset: 0x006B8D00
		public string ConvertFromOldUser(string oldUserID, SPWebApplication.AuthenticationMethod oldUserAuthType, bool oldUserIsGroup)
		{
			if (oldUserID == null)
			{
				throw new ArgumentNullException("oldUserID");
			}
			string text = null;
			SPClaim spclaim = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			if (SPWebApplication.AuthenticationMethod.Claims == oldUserAuthType || SPClaimProviderManager.IsEncodedClaim(oldUserID))
			{
				ULS.SendTraceTag(1431310U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "{0} with identifier '{1}' is already in claims mode.", new object[]
				{
					oldUserIsGroup ? "Group" : "User",
					oldUserID ?? string.Empty
				});
				text = "skipUser";
			}
			else if (SPWebApplication.AuthenticationMethod.Forms == oldUserAuthType)
			{
				if (!oldUserIsGroup)
				{
					spclaim = local.ConvertIdentifierToClaim(oldUserID, SPIdentifierTypes.FormsUser);
				}
				else
				{
					spclaim = local.ConvertIdentifierToClaim(oldUserID, SPIdentifierTypes.FormsRole);
				}
			}
			else if (oldUserAuthType == SPWebApplication.AuthenticationMethod.Windows)
			{
				if (this.IsAccountToRemainLegacyWindows(oldUserID))
				{
					text = "skipUser";
				}
				else
				{
					spclaim = this.ConvertFromOldWindowsUser(local, oldUserID, oldUserIsGroup);
				}
			}
			if (spclaim != null)
			{
				try
				{
					text = local.EncodeClaim(spclaim);
					ULS.SendTraceTag(1431311U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Converting {0} with identifier '{1}' to identifier '{2}'.", new object[]
					{
						oldUserIsGroup ? "group" : "user",
						oldUserID ?? string.Empty,
						text
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1431312U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not convert {0} with identifier '{1}' to encoded claim: Exception '{2}'.", new object[]
					{
						oldUserIsGroup ? "group" : "user",
						oldUserID ?? string.Empty,
						ex
					});
					text = null;
				}
			}
			return text;
		}

		// Token: 0x060114D3 RID: 70867 RVA: 0x006BAC70 File Offset: 0x006B8E70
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
				NTAccount ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
				return claimManager.ConvertIdentifierToClaim(ntaccount.ToString(), SPIdentifierTypes.WindowsSamAccountName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680879983U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ConvertWindowsSidToClaim() encountered error: {0}", new object[] { ex.Message });
			}
			return null;
		}

		// Token: 0x060114D4 RID: 70868 RVA: 0x006BAD04 File Offset: 0x006B8F04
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
				NTAccount ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
				return claimManager.ConvertIdentifierToClaim(ntaccount.ToString(), SPIdentifierTypes.WindowsSamAccountName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1718826346U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ConvertWindowsSidToClaim() encountered error: {0}", new object[] { ex.Message });
			}
			return null;
		}
	}
}
