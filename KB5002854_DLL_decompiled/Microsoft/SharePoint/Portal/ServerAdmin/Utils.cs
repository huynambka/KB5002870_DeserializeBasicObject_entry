using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.ServerAdmin;

internal static class Utils
{
	internal static void CheckUserRight(HttpContext context)
	{
		if (!IsAdminUser())
		{
			SPUtility.Redirect("AccessDeniedError.aspx", (SPRedirectFlags)0, context);
		}
	}

	private static bool IsAdminUser()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPGlobalAdmin val = new SPGlobalAdmin();
		try
		{
			return val.IsCurrentUserGlobalAdmin() || val.IsCurrentUserMachineAdmin();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
