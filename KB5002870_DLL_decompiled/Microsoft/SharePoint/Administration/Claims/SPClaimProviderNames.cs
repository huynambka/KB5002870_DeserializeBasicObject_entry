using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPClaimProviderNames
{
	public static string ActiveDirectory => "AD";

	public static string Forms => "Forms";

	public static string System => "System";

	public static string AllUsers => "AllUsers";
}
