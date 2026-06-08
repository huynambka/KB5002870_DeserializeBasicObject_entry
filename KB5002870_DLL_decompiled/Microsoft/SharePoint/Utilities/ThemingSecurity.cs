using System;

namespace Microsoft.SharePoint.Utilities;

internal static class ThemingSecurity
{
	internal static void EnsurePermissions(SPWeb web)
	{
		if (!web.DoesUserHavePermissions(SPBasePermissions.ApplyThemeAndBorder))
		{
			throw new UnauthorizedAccessException();
		}
	}

	internal static void GrantReadAccess(Action action)
	{
		SPBasePermissions permsAdded = SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(permsAdded))
		{
			action();
		}
	}

	internal static void ElevatePrivileges(SPWeb web, Action<SPWeb, SPSite> action)
	{
		EnsurePermissions(web);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			SPSite sPSite = null;
			SPWeb sPWeb = null;
			try
			{
				sPSite = new SPSite(web.Site.ID);
				sPWeb = sPSite.OpenWeb(web.ID);
				action(sPWeb, sPSite);
			}
			finally
			{
				sPWeb?.Dispose();
				sPSite?.Dispose();
			}
		});
	}
}
