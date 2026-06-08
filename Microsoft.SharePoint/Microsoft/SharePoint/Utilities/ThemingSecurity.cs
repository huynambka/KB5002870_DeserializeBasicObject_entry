using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021E2 RID: 8674
	internal static class ThemingSecurity
	{
		// Token: 0x060154BA RID: 87226 RVA: 0x00834832 File Offset: 0x00832A32
		internal static void EnsurePermissions(SPWeb web)
		{
			if (!web.DoesUserHavePermissions(SPBasePermissions.ApplyThemeAndBorder))
			{
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x060154BB RID: 87227 RVA: 0x00834848 File Offset: 0x00832A48
		internal static void GrantReadAccess(Action action)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions))
			{
				action();
			}
		}

		// Token: 0x060154BC RID: 87228 RVA: 0x008348FC File Offset: 0x00832AFC
		internal static void ElevatePrivileges(SPWeb web, Action<SPWeb, SPSite> action)
		{
			ThemingSecurity.EnsurePermissions(web);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				SPSite spsite = null;
				SPWeb spweb = null;
				try
				{
					spsite = new SPSite(web.Site.ID);
					spweb = spsite.OpenWeb(web.ID);
					action(spweb, spsite);
				}
				finally
				{
					if (spweb != null)
					{
						spweb.Dispose();
					}
					if (spsite != null)
					{
						spsite.Dispose();
					}
				}
			});
		}
	}
}
