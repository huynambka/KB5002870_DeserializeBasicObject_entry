using System;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SPSUserUtils
{
	internal static bool AreLoginNamesEqual(string spuser1LoginName, string spuser2LoginName)
	{
		if (string.IsNullOrEmpty(spuser1LoginName))
		{
			throw new ArgumentNullException("spuser1LoginName");
		}
		if (string.IsNullOrEmpty(spuser2LoginName))
		{
			throw new ArgumentNullException("spuser2LoginName");
		}
		string a = UserProfileGlobal.EnsureWindowsLegacyAndClaimsEquivalence(spuser1LoginName);
		string b = UserProfileGlobal.EnsureWindowsLegacyAndClaimsEquivalence(spuser2LoginName);
		return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
	}

	internal static string GetSiteOwnerLoginName(Guid siteId, SPUserToken tokenToCreateSPSite)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		string userLoginName = string.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			SPSite val = new SPSite(siteId, tokenToCreateSPSite);
			try
			{
				SPUser owner = val.Owner;
				userLoginName = ((SPPrincipal)owner).LoginName;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return userLoginName;
	}
}
