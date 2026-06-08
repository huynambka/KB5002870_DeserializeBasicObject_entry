using System;
using System.Web.Security;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001DE0 RID: 7648
	internal class SPClaimsAuthProviderUtility
	{
		// Token: 0x06012E34 RID: 77364 RVA: 0x00744DFC File Offset: 0x00742FFC
		internal static MembershipProvider GetPassthroughMembershipProvider()
		{
			string text = null;
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
			if (settingsForContext != null && settingsForContext.UseFormsClaimsAuthenticationProvider)
			{
				text = settingsForContext.FormsClaimsAuthenticationProvider.MembershipProvider;
			}
			foreach (object obj in Membership.Providers)
			{
				MembershipProvider membershipProvider = (MembershipProvider)obj;
				if (!(membershipProvider is SPClaimsAuthMembershipProvider) && (string.IsNullOrEmpty(text) || string.Equals(text, membershipProvider.Name, StringComparison.OrdinalIgnoreCase)))
				{
					return membershipProvider;
				}
			}
			ULS.SendTraceTag(1735145574U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "GetPassthroughMembershipProvider could not find a matching provider to use. Please check your web.config settings.");
			throw new InvalidOperationException();
		}

		// Token: 0x06012E35 RID: 77365 RVA: 0x00744EB8 File Offset: 0x007430B8
		internal static RoleProvider GetPassthroughRoleProvider()
		{
			string text = null;
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
			if (settingsForContext != null && settingsForContext.UseFormsClaimsAuthenticationProvider)
			{
				text = settingsForContext.FormsClaimsAuthenticationProvider.RoleProvider;
			}
			foreach (object obj in Roles.Providers)
			{
				RoleProvider roleProvider = (RoleProvider)obj;
				if (!(roleProvider is SPClaimsAuthRoleProvider) && (string.IsNullOrEmpty(text) || string.Equals(text, roleProvider.Name, StringComparison.OrdinalIgnoreCase)))
				{
					return roleProvider;
				}
			}
			ULS.SendTraceTag(1735145575U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "GetPassthroughRoleProvider could not find a matching provider to use. Please check your web.config settings.");
			throw new InvalidOperationException();
		}

		// Token: 0x06012E36 RID: 77366 RVA: 0x00744F74 File Offset: 0x00743174
		internal static string GetPassthroughPrincipalName(string userOrRole)
		{
			if (!string.IsNullOrEmpty(userOrRole))
			{
				try
				{
					SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(userOrRole);
					if (SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer) != SPOriginalIssuerType.Forms)
					{
						throw new InvalidOperationException();
					}
					userOrRole = spclaim.Value;
				}
				catch (ArgumentException)
				{
				}
			}
			return userOrRole;
		}

		// Token: 0x06012E37 RID: 77367 RVA: 0x00744FC8 File Offset: 0x007431C8
		internal static string[] GetPassthroughPrincipalNames(string[] usersOrRoles)
		{
			if (usersOrRoles == null || usersOrRoles.Length == 0)
			{
				return usersOrRoles;
			}
			string[] array = new string[usersOrRoles.Length];
			for (int i = 0; i < usersOrRoles.Length; i++)
			{
				array[i] = SPClaimsAuthProviderUtility.GetPassthroughPrincipalName(usersOrRoles[i]);
			}
			return array;
		}
	}
}
