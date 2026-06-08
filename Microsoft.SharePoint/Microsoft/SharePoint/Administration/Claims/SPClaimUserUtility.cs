using System;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B41 RID: 6977
	public static class SPClaimUserUtility
	{
		// Token: 0x060115DE RID: 71134 RVA: 0x006C360C File Offset: 0x006C180C
		public static bool IsClaimUserName(string value)
		{
			if (value == null)
			{
				ULS.SendTraceTag(6366538U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(6366539U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			bool flag = false;
			string providerName = SPUtility.GetProviderName(value);
			string accountName = SPUtility.GetAccountName(value);
			if (!string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			else if (string.IsNullOrEmpty(accountName))
			{
				flag = false;
			}
			else
			{
				try
				{
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
					flag = SPClaimUserUtility.IsIdentityClaim(spclaim);
				}
				catch (Exception)
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x060115DF RID: 71135 RVA: 0x006C36CC File Offset: 0x006C18CC
		public static bool IsClaimWindowsUserName(string value)
		{
			if (value == null)
			{
				ULS.SendTraceTag(17372946U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(17372947U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			bool flag = false;
			string providerName = SPUtility.GetProviderName(value);
			string accountName = SPUtility.GetAccountName(value);
			if (!string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			else if (string.IsNullOrEmpty(accountName))
			{
				flag = false;
			}
			else
			{
				try
				{
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
					SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
					if (SPOriginalIssuerType.Windows == issuerType)
					{
						flag = true;
					}
				}
				catch (Exception)
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x060115E0 RID: 71136 RVA: 0x006C3798 File Offset: 0x006C1998
		public static bool IsClaimUserNameSuffix(string value)
		{
			if (value == null)
			{
				ULS.SendTraceTag(6366540U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(6366541U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			bool flag = false;
			try
			{
				SPClaim spclaim = null;
				if (!SPKillSwitch.IsActivated(SPClaimUserUtility.TryDecodeClaimFromFormsSuffixKillSwitch, "1/10/2018", "TryDecodeClaimFromFormsSuffix"))
				{
					flag = SPClaimEncodingManager.TryDecodeClaimFromFormsSuffix(value, out spclaim) && SPClaimUserUtility.IsIdentityClaim(spclaim);
				}
				else
				{
					spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(value);
					flag = SPClaimUserUtility.IsIdentityClaim(spclaim);
				}
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6366542U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception calling DecodeClaimFromFormsSuffix or IsIdentityClaim. Exception: '{0}'.", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060115E1 RID: 71137 RVA: 0x006C388C File Offset: 0x006C1A8C
		public static bool TryGetClaimsUserNameFromIdentity(IIdentity identity, out string claimUserName)
		{
			bool flag = false;
			claimUserName = null;
			try
			{
				IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
				if (identity == null)
				{
					ULS.SendTraceTag(7942933U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The identity is null.");
					flag = false;
				}
				else if (claimsIdentity == null)
				{
					ULS.SendTraceTag(7942934U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The identity is not a claims identity.");
					flag = false;
				}
				else if (!claimsIdentity.IsAuthenticated)
				{
					ULS.SendTraceTag(7942935U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The identity is not authenticated.");
					flag = false;
				}
				else if (null == SPClaimProviderManager.Local)
				{
					ULS.SendTraceTag(7942936U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get SPClaimProviderManager.");
					flag = false;
				}
				else
				{
					claimUserName = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(claimsIdentity);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7942937U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting claims user name from identity. Exception: {0}", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060115E2 RID: 71138 RVA: 0x006C3974 File Offset: 0x006C1B74
		public static bool DoesClaimUserNameMatchCurrentUserIdentity(string value, out IClaimsIdentity identity)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(22128732U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "value", value);
			identity = null;
			bool flag;
			if (!SPClaimUserUtility.IsClaimUserName(value))
			{
				ULS.SendTraceTag(22128733U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is not a claim username. Value: '{0}'.", new object[] { value });
				flag = false;
			}
			else
			{
				string accountName = SPUtility.GetAccountName(value);
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
				IClaimsIdentity claimsIdentity;
				if (HttpContext.Current != null && HttpContext.Current.User != null && (claimsIdentity = HttpContext.Current.User.Identity as IClaimsIdentity) != null && string.Equals(claimsIdentity.Name, accountName, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(22128734U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The value matches the HttpContext claim identity.");
					identity = claimsIdentity;
					flag = true;
				}
				else if (Thread.CurrentPrincipal != null && (claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity) != null && claimsIdentity.Claims.GetSingleClaim(spclaim.ClaimType, spclaim.OriginalIssuer) != null && string.Equals(claimsIdentity.Name, accountName, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(22128735U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The value matches the Thread claim identity.");
					identity = claimsIdentity;
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(22128736U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value matches neither the thread or the HttpContext identity.");
					identity = null;
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x060115E3 RID: 71139 RVA: 0x006C3AB8 File Offset: 0x006C1CB8
		public static bool IsIdentityClaim(SPClaim claim)
		{
			if (claim == null)
			{
				ULS.SendTraceTag(6366543U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claim is null.");
				throw new ArgumentNullException("claim");
			}
			return SPClaimUserUtility.IsIdentityClaim(claim.ClaimType, claim.OriginalIssuer);
		}

		// Token: 0x060115E4 RID: 71140 RVA: 0x006C3AFC File Offset: 0x006C1CFC
		internal static bool IsIdentityClaim(string claimType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				ULS.SendTraceTag(6366544U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claimType is null.");
				throw new ArgumentNullException("claimType");
			}
			if (string.IsNullOrEmpty(claimType))
			{
				ULS.SendTraceTag(6366545U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claimType is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "claimType");
			}
			if (claimOriginalIssuer == null)
			{
				ULS.SendTraceTag(6366546U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claimOriginalIssuer is null.");
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			if (string.IsNullOrEmpty(claimOriginalIssuer))
			{
				ULS.SendTraceTag(6366547U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claimOriginalIssuer is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "claimOriginalIssuer");
			}
			bool flag = false;
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claimOriginalIssuer);
			if ((SPOriginalIssuerType.Windows == issuerType || SPOriginalIssuerType.Forms == issuerType) && SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claimType))
			{
				flag = true;
			}
			else if (SPOriginalIssuerType.TrustedProvider == issuerType)
			{
				string issuerIdentifier;
				SPSecurityTokenServiceManager local;
				SPLoginProviderBase loginProviderByName;
				if ((issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(claimOriginalIssuer)) == null || string.IsNullOrEmpty(issuerIdentifier))
				{
					ULS.SendTraceTag(6366548U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get the trusted login provider name. Orginal Issuer Value: '{0}'.", new object[] { claimOriginalIssuer });
					flag = false;
				}
				else if (null == (local = SPSecurityTokenServiceManager.Local))
				{
					ULS.SendTraceTag(6366549U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get the SPSecurityTokenServiceManager");
					flag = false;
				}
				else if (null == (loginProviderByName = local.GetLoginProviderByName(issuerIdentifier)))
				{
					ULS.SendTraceTag(6366550U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unknown trusted login provider. Provider Name: '{0}'.", new object[] { issuerIdentifier });
					flag = false;
				}
				else if (SPClaimTypes.Equals(loginProviderByName.IdentityClaimTypeInformation.MappedClaimType, claimType))
				{
					flag = true;
				}
			}
			else
			{
				ULS.SendTraceTag(6366551U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unknown original issuer type. Orginal Issuer Value: '{0}'.", new object[] { claimOriginalIssuer });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060115E5 RID: 71141 RVA: 0x006C3CDC File Offset: 0x006C1EDC
		public static bool TryGetClaimsIdentityClaimFromIdentity(IIdentity identity, out SPClaim identityClaim)
		{
			bool flag = false;
			identityClaim = null;
			try
			{
				string text = null;
				if (!SPClaimUserUtility.TryGetClaimsUserNameFromIdentity(identity, out text))
				{
					flag = false;
				}
				else if (null == SPClaimProviderManager.Local)
				{
					ULS.SendTraceTag(7942938U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get SPClaimProviderManager.");
					flag = false;
				}
				else
				{
					identityClaim = SPClaimProviderManager.Local.DecodeClaim(text);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7942939U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting identity claim from identity. Exception: {0}", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060115E6 RID: 71142 RVA: 0x006C3D70 File Offset: 0x006C1F70
		public static bool TryGetIdentityClaimFromClaimUserName(string claimUserName, out SPClaim identityClaim)
		{
			bool flag = false;
			identityClaim = null;
			try
			{
				SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(19173583U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimUserName", claimUserName);
				string providerName = SPUtility.GetProviderName(claimUserName);
				string accountName = SPUtility.GetAccountName(claimUserName);
				if (!string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
				}
				else if (string.IsNullOrEmpty(accountName))
				{
					flag = false;
				}
				else
				{
					identityClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
					if (!SPClaimUserUtility.IsIdentityClaim(identityClaim))
					{
						identityClaim = null;
						flag = false;
					}
					else
					{
						flag = true;
					}
				}
			}
			catch (Exception)
			{
				identityClaim = null;
				flag = false;
			}
			return flag;
		}

		// Token: 0x060115E7 RID: 71143 RVA: 0x006C3E00 File Offset: 0x006C2000
		public static bool DoesClaimUserNameMatchCurrentUserIdentity(SPClaim claim, out IClaimsIdentity identity)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22128737U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claim", claim);
			identity = null;
			bool flag;
			IClaimsIdentity claimsIdentity;
			Claim claim2;
			if (!SPClaimUserUtility.IsIdentityClaim(claim))
			{
				ULS.SendTraceTag(22128738U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claim is not an identity claim. Claim: '{0}'.", new object[] { claim.ToString() });
				flag = false;
			}
			else if (HttpContext.Current != null && HttpContext.Current.User != null && (claimsIdentity = HttpContext.Current.User.Identity as IClaimsIdentity) != null && (claim2 = claimsIdentity.Claims.GetSingleClaim(claim.ClaimType, claim.OriginalIssuer)) != null && string.Equals(claim2.Value, claim.Value, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(22128739U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The claim matches the HttpContext claim identity.");
				identity = claimsIdentity;
				flag = true;
			}
			else if (Thread.CurrentPrincipal != null && (claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity) != null && (claim2 = claimsIdentity.Claims.GetSingleClaim(claim.ClaimType, claim.OriginalIssuer)) != null && string.Equals(claim2.Value, claim.Value, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(22128768U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "The claim matches the Thread claim identity.");
				identity = claimsIdentity;
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(22128769U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The claim matches neither the thread or the HttpContext identity.");
				identity = null;
				flag = false;
			}
			return flag;
		}

		// Token: 0x0400B74E RID: 46926
		internal static readonly Guid TryDecodeClaimFromFormsSuffixKillSwitch = new Guid("6e8fd6cf-4734-4c36-ab03-435f82e60e64");
	}
}
