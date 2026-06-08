using System;
using System.Web.Security;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

internal class SPClaimsAuthProviderUtility
{
	internal static MembershipProvider GetPassthroughMembershipProvider()
	{
		string text = null;
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
		if (settingsForContext != null && settingsForContext.UseFormsClaimsAuthenticationProvider)
		{
			text = settingsForContext.FormsClaimsAuthenticationProvider.MembershipProvider;
		}
		foreach (MembershipProvider provider in Membership.Providers)
		{
			if (!(provider is SPClaimsAuthMembershipProvider) && (string.IsNullOrEmpty(text) || string.Equals(text, provider.Name, StringComparison.OrdinalIgnoreCase)))
			{
				return provider;
			}
		}
		ULS.SendTraceTag(1735145574u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "GetPassthroughMembershipProvider could not find a matching provider to use. Please check your web.config settings.");
		throw new InvalidOperationException();
	}

	internal static RoleProvider GetPassthroughRoleProvider()
	{
		string text = null;
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
		if (settingsForContext != null && settingsForContext.UseFormsClaimsAuthenticationProvider)
		{
			text = settingsForContext.FormsClaimsAuthenticationProvider.RoleProvider;
		}
		foreach (RoleProvider provider in Roles.Providers)
		{
			if (!(provider is SPClaimsAuthRoleProvider) && (string.IsNullOrEmpty(text) || string.Equals(text, provider.Name, StringComparison.OrdinalIgnoreCase)))
			{
				return provider;
			}
		}
		ULS.SendTraceTag(1735145575u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "GetPassthroughRoleProvider could not find a matching provider to use. Please check your web.config settings.");
		throw new InvalidOperationException();
	}

	internal static string GetPassthroughPrincipalName(string userOrRole)
	{
		if (!string.IsNullOrEmpty(userOrRole))
		{
			try
			{
				SPClaim sPClaim = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(userOrRole);
				if (SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer) != SPOriginalIssuerType.Forms)
				{
					throw new InvalidOperationException();
				}
				userOrRole = sPClaim.Value;
			}
			catch (ArgumentException)
			{
			}
		}
		return userOrRole;
	}

	internal static string[] GetPassthroughPrincipalNames(string[] usersOrRoles)
	{
		if (usersOrRoles == null || usersOrRoles.Length == 0)
		{
			return usersOrRoles;
		}
		string[] array = new string[usersOrRoles.Length];
		for (int i = 0; i < usersOrRoles.Length; i++)
		{
			array[i] = GetPassthroughPrincipalName(usersOrRoles[i]);
		}
		return array;
	}
}
