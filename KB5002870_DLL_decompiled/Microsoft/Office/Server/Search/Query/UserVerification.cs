using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;

namespace Microsoft.Office.Server.Search.Query;

internal static class UserVerification
{
	internal static void ThrowIfNotSiteAdmin(SPSite site)
	{
		if (!IsSiteAdmin(site))
		{
			ULS.SendTraceTag(1684891445u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}", "The user does not have permission to perform this operation.");
			throw new UnauthorizedAccessException();
		}
	}

	internal static void ThrowIfNotSiteAuditor(SPSite site)
	{
		if (!IsSiteAuditor(site))
		{
			ULS.SendTraceTag(1684891446u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}", "The user does not have permission to perform this operation.");
			throw new UnauthorizedAccessException();
		}
	}

	internal static void ThrowIfNotSearchAdmin(IInternalSearchServiceApplication searchApp)
	{
		if (!IsSearchAdmin(searchApp))
		{
			ULS.SendTraceTag(1684891447u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}", "The user does not have permission to perform this operation.");
			throw new UnauthorizedAccessException();
		}
	}

	internal static void ThrowIfNotSearchAdminWithLeastPrivilege(SearchServiceApplication searchApp)
	{
		if (!searchApp.CheckAdministrationAccess((SPCentralAdministrationRights)72057594037927936L))
		{
			ULS.SendTraceTag(2098200u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}", "The user does not have permission to perform this operation.");
			throw new UnauthorizedAccessException();
		}
	}

	internal static bool IsAdminWithReadOnlyAccess(SearchServiceApplication searchApp)
	{
		if (searchApp.CheckAdministrationAccess((SPCentralAdministrationRights)72057594037927936L))
		{
			return !searchApp.CheckAdministrationAccess((SPCentralAdministrationRights)(-1));
		}
		return false;
	}

	internal static bool HostedScenarioNonAdmin(SearchServiceApplication searchApp)
	{
		if (SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)searchApp) == SPPartitionOptions.UnPartitioned)
		{
			return false;
		}
		if (IsSearchAdmin(searchApp))
		{
			return false;
		}
		return true;
	}

	internal static void ThrowIfNeitherSiteNorSearchAdmin(SPSite site, SearchServiceApplication searchApp)
	{
		if (!IsSearchAdmin(searchApp) && !IsSiteAdmin(site))
		{
			ULS.SendTraceTag(1684891448u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0}", "The user does not have permission to perform this operation.");
			throw new UnauthorizedAccessException();
		}
	}

	internal static bool IsSiteAdmin(SPSite site)
	{
		if (site == null)
		{
			return false;
		}
		try
		{
			return site.RootWeb.CurrentUser.IsSiteAdmin;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static bool IsWebAuditor(SPWeb web)
	{
		bool result = false;
		if (web != null && web.CurrentUser != null)
		{
			try
			{
				result = web.CurrentUser.IsSiteAuditor;
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return result;
	}

	internal static bool IsSiteAuditor(SPSite site)
	{
		if (site == null)
		{
			return false;
		}
		try
		{
			return site.RootWeb.CurrentUser.IsSiteAuditor;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684891449u, ULSCat.msoulscat_SEARCH_Admin, ex);
			return false;
		}
	}

	internal static bool IsSearchAdmin(IInternalSearchServiceApplication searchApp)
	{
		return searchApp.CheckAdministrationAccess((SPCentralAdministrationRights)(-1));
	}
}
