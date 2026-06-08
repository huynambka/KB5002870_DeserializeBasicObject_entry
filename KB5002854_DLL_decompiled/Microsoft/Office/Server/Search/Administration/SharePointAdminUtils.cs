using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class SharePointAdminUtils
{
	public static string GetSystemTenant()
	{
		return SPFarm.Local.SystemTenantRealm;
	}
}
