using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B3F RID: 6975
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPClaimTypes
	{
		// Token: 0x170054AD RID: 21677
		// (get) Token: 0x0601159C RID: 71068 RVA: 0x006C125A File Offset: 0x006BF45A
		public static string UserIdentifier
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2009/08/claims/userid";
			}
		}

		// Token: 0x170054AE RID: 21678
		// (get) Token: 0x0601159D RID: 71069 RVA: 0x006C1261 File Offset: 0x006BF461
		public static string UserLogonName
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2009/08/claims/userlogonname";
			}
		}

		// Token: 0x170054AF RID: 21679
		// (get) Token: 0x0601159E RID: 71070 RVA: 0x006C1268 File Offset: 0x006BF468
		public static string IdentityProvider
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2009/08/claims/identityprovider";
			}
		}

		// Token: 0x170054B0 RID: 21680
		// (get) Token: 0x0601159F RID: 71071 RVA: 0x006C126F File Offset: 0x006BF46F
		public static string DistributionListClaimType
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2009/08/claims/distributionlistsid";
			}
		}

		// Token: 0x170054B1 RID: 21681
		// (get) Token: 0x060115A0 RID: 71072 RVA: 0x006C1276 File Offset: 0x006BF476
		public static string FarmId
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2009/08/claims/farmid";
			}
		}

		// Token: 0x170054B2 RID: 21682
		// (get) Token: 0x060115A1 RID: 71073 RVA: 0x006C127D File Offset: 0x006BF47D
		public static string IsAuthenticated
		{
			get
			{
				return "http://sharepoint.microsoft.com/claims/2009/08/isauthenticated";
			}
		}

		// Token: 0x170054B3 RID: 21683
		// (get) Token: 0x060115A2 RID: 71074 RVA: 0x006C1284 File Offset: 0x006BF484
		public static string ApplicationTokenCacheKey
		{
			get
			{
				return "http://sharepoint.microsoft.com/claims/2011/12/applicationtokencachekey";
			}
		}

		// Token: 0x170054B4 RID: 21684
		// (get) Token: 0x060115A3 RID: 71075 RVA: 0x006C128B File Offset: 0x006BF48B
		public static string TokenReference
		{
			get
			{
				return "http://sharepoint.microsoft.com/claims/2009/08/tokenreference";
			}
		}

		// Token: 0x170054B5 RID: 21685
		// (get) Token: 0x060115A4 RID: 71076 RVA: 0x006C1292 File Offset: 0x006BF492
		public static string ProviderUserKey
		{
			get
			{
				return "http://sharepoint.microsoft.com/claims/2009/08/provideruserkey";
			}
		}

		// Token: 0x170054B6 RID: 21686
		// (get) Token: 0x060115A5 RID: 71077 RVA: 0x006C1299 File Offset: 0x006BF499
		public static string ProofKey
		{
			get
			{
				return "http://sharepoint.microsoft.com/claims/2011/08/proofkey";
			}
		}

		// Token: 0x170054B7 RID: 21687
		// (get) Token: 0x060115A6 RID: 71078 RVA: 0x006C12A0 File Offset: 0x006BF4A0
		public static string NameId
		{
			get
			{
				return "http://schemas.microsoft.com/office/2012/01/nameid";
			}
		}

		// Token: 0x170054B8 RID: 21688
		// (get) Token: 0x060115A7 RID: 71079 RVA: 0x006C12A7 File Offset: 0x006BF4A7
		public static string UserPrincipalName
		{
			get
			{
				return "http://schemas.microsoft.com/office/2012/01/upn";
			}
		}

		// Token: 0x170054B9 RID: 21689
		// (get) Token: 0x060115A8 RID: 71080 RVA: 0x006C12AE File Offset: 0x006BF4AE
		public static string SMTP
		{
			get
			{
				return "http://schemas.microsoft.com/office/2012/01/smtp";
			}
		}

		// Token: 0x170054BA RID: 21690
		// (get) Token: 0x060115A9 RID: 71081 RVA: 0x006C12B5 File Offset: 0x006BF4B5
		public static string SIP
		{
			get
			{
				return "http://schemas.microsoft.com/office/2012/01/sip";
			}
		}

		// Token: 0x170054BB RID: 21691
		// (get) Token: 0x060115AA RID: 71082 RVA: 0x006C12BC File Offset: 0x006BF4BC
		public static string NameIdIssuer
		{
			get
			{
				return "http://schemas.microsoft.com/office/2012/01/nameidissuer";
			}
		}

		// Token: 0x170054BC RID: 21692
		// (get) Token: 0x060115AB RID: 71083 RVA: 0x006C12C3 File Offset: 0x006BF4C3
		public static string ClaimProviderContext
		{
			get
			{
				return "http://sharepoint.microsoft.com/claims/2012/02/claimprovidercontext";
			}
		}

		// Token: 0x170054BD RID: 21693
		// (get) Token: 0x060115AC RID: 71084 RVA: 0x006C12CA File Offset: 0x006BF4CA
		public static string ModernGroupClaimType
		{
			get
			{
				return "http://schemas.microsoft.com/office/2013/10/unifiedgroupid";
			}
		}

		// Token: 0x170054BE RID: 21694
		// (get) Token: 0x060115AD RID: 71085 RVA: 0x006C12D1 File Offset: 0x006BF4D1
		public static string FederatedDirectoryUserId
		{
			get
			{
				return "http://schemas.microsoft.com/office/2013/08/federateddirectoryuserid";
			}
		}

		// Token: 0x170054BF RID: 21695
		// (get) Token: 0x060115AE RID: 71086 RVA: 0x006C12D8 File Offset: 0x006BF4D8
		public static string AuthenticationValidFromUtc
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/online/2014/06/claims/authenticationvalidfromutc";
			}
		}

		// Token: 0x170054C0 RID: 21696
		// (get) Token: 0x060115AF RID: 71087 RVA: 0x006C12DF File Offset: 0x006BF4DF
		public static string AuthenticationInstantUtc
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/online/2014/06/claims/AuthenticationInstantutc";
			}
		}

		// Token: 0x170054C1 RID: 21697
		// (get) Token: 0x060115B0 RID: 71088 RVA: 0x006C12E6 File Offset: 0x006BF4E6
		public static string CookieAuthenticationValidFromUtc
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/online/2014/06/claims/cookieauthenticationvalidfromutc";
			}
		}

		// Token: 0x170054C2 RID: 21698
		// (get) Token: 0x060115B1 RID: 71089 RVA: 0x006C12ED File Offset: 0x006BF4ED
		public static string SPFormOperation
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/online/2015/02/claims/spformoperation";
			}
		}

		// Token: 0x170054C3 RID: 21699
		// (get) Token: 0x060115B2 RID: 71090 RVA: 0x006C12F4 File Offset: 0x006BF4F4
		public static string AlternativeNameId
		{
			get
			{
				return "http://schemas.microsoft.com/office/2012/01/altnameid";
			}
		}

		// Token: 0x170054C4 RID: 21700
		// (get) Token: 0x060115B3 RID: 71091 RVA: 0x006C12FB File Offset: 0x006BF4FB
		public static string AlternativeNameIdIssuer
		{
			get
			{
				return "http://schemas.microsoft.com/office/2012/01/altnameidissuer";
			}
		}

		// Token: 0x170054C5 RID: 21701
		// (get) Token: 0x060115B4 RID: 71092 RVA: 0x006C1302 File Offset: 0x006BF502
		public static string ReleaseProgram
		{
			get
			{
				return "http://schemas.microsoft.com/office/2015/06/releaseprogram";
			}
		}

		// Token: 0x170054C6 RID: 21702
		// (get) Token: 0x060115B5 RID: 71093 RVA: 0x006C1309 File Offset: 0x006BF509
		public static string GroupObjectId
		{
			get
			{
				return "http://schemas.microsoft.com/office/2015/11/groupobjectid";
			}
		}

		// Token: 0x170054C7 RID: 21703
		// (get) Token: 0x060115B6 RID: 71094 RVA: 0x006C1310 File Offset: 0x006BF510
		public static string Sharing
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/2016/06/claims/sharing";
			}
		}

		// Token: 0x170054C8 RID: 21704
		// (get) Token: 0x060115B7 RID: 71095 RVA: 0x006C1317 File Offset: 0x006BF517
		public static string UserObjectId
		{
			get
			{
				return "http://schemas.microsoft.com/office/2016/06/userobjectid";
			}
		}

		// Token: 0x170054C9 RID: 21705
		// (get) Token: 0x060115B8 RID: 71096 RVA: 0x006C131E File Offset: 0x006BF51E
		public static string Actor
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.xmlsoap.org/ws/2009/09/identity/claims/actor";
				}
				return "http://schemas.xmlsoap.org/ws/2009/09/identity/claims/actor";
			}
		}

		// Token: 0x170054CA RID: 21706
		// (get) Token: 0x060115B9 RID: 71097 RVA: 0x006C1332 File Offset: 0x006BF532
		public static string DenyOnlyPrimaryGroupSid
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.microsoft.com/ws/2008/06/identity/claims/denyonlyprimarygroupsid";
				}
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/denyonlyprimarygroupsid";
			}
		}

		// Token: 0x170054CB RID: 21707
		// (get) Token: 0x060115BA RID: 71098 RVA: 0x006C1346 File Offset: 0x006BF546
		public static string GroupSid
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid";
				}
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid";
			}
		}

		// Token: 0x170054CC RID: 21708
		// (get) Token: 0x060115BB RID: 71099 RVA: 0x006C135A File Offset: 0x006BF55A
		public static string PrimaryGroupSid
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarygroupsid";
				}
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarygroupsid";
			}
		}

		// Token: 0x170054CD RID: 21709
		// (get) Token: 0x060115BC RID: 71100 RVA: 0x006C136E File Offset: 0x006BF56E
		public static string PrimarySid
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid";
				}
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid";
			}
		}

		// Token: 0x170054CE RID: 21710
		// (get) Token: 0x060115BD RID: 71101 RVA: 0x006C1382 File Offset: 0x006BF582
		public static string WindowsAccountName
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname";
				}
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname";
			}
		}

		// Token: 0x170054CF RID: 21711
		// (get) Token: 0x060115BE RID: 71102 RVA: 0x006C1396 File Offset: 0x006BF596
		public static string Role
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
				}
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
			}
		}

		// Token: 0x170054D0 RID: 21712
		// (get) Token: 0x060115BF RID: 71103 RVA: 0x006C13AA File Offset: 0x006BF5AA
		public static string NameIdentifier
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";
				}
				return "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";
			}
		}

		// Token: 0x170054D1 RID: 21713
		// (get) Token: 0x060115C0 RID: 71104 RVA: 0x006C13BE File Offset: 0x006BF5BE
		public static string DefaultNameClaimType
		{
			get
			{
				if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					return "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";
				}
				return "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";
			}
		}

		// Token: 0x170054D2 RID: 21714
		// (get) Token: 0x060115C1 RID: 71105 RVA: 0x006C13D2 File Offset: 0x006BF5D2
		public static string SPUserPolicyAttributes
		{
			get
			{
				return "http://schemas.microsoft.com/sharepoint/online/2017/12/claims/spuserpolicyattributes";
			}
		}

		// Token: 0x060115C2 RID: 71106 RVA: 0x006C13DC File Offset: 0x006BF5DC
		public static bool IsValid(string claimType)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320590U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimType", claimType);
			bool flag = true;
			int num = claimType.LastIndexOf('/');
			if (num == -1 || num == 1 || claimType.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			else
			{
				string text = claimType.Substring(0, num);
				string text2 = claimType.Substring(num + 1);
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x060115C3 RID: 71107 RVA: 0x006C145C File Offset: 0x006BF65C
		public static bool Equals(string claimTypeOne, string claimTypeTwo)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320591U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimTypeOne", claimTypeOne);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320592U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimTypeTwo", claimTypeTwo);
			return string.Equals(claimTypeOne, claimTypeTwo, StringComparison.Ordinal);
		}
	}
}
