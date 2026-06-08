using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities.Security;

internal abstract class SecurityUtilities
{
	public static void RunWithAllowUnsafeUpdates(SPWeb web, Action secureCode)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (secureCode == null)
		{
			throw new ArgumentNullException("secureCode");
		}
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllowUnsafeUpdates = true;
			secureCode();
		}
		catch
		{
			throw;
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal static bool DoesUserHaveAccessToWebProperties(SPWeb web)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			_ = web.Properties;
			return true;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool DoesUserHaveAccessToRootwebProperties(SPSite site)
	{
		if (DoesUserHaveAccessToWebProperties(site.RootWeb))
		{
			return true;
		}
		ULS.SendTraceTag(1719152756u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "The user doesn't have permission to access the properties of the RootWeb.");
		return false;
	}
}
