using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class MyLinksUserControlHelpers
{
	internal static bool VisibleMySiteLink()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (!UserProfileApplicationProxy.IsAvailable(current))
		{
			return false;
		}
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
		if (string.IsNullOrEmpty(proxy.GetMySitePortalUrl((SPUrlZone)0, current)))
		{
			return false;
		}
		if (!proxy.CheckUserAccess(current, UserProfileApplicationUserRights.UsePersonalFeatures | UserProfileApplicationUserRights.CreatePersonalSite))
		{
			return false;
		}
		return true;
	}
}
