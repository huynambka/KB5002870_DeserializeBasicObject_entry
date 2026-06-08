using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPIdentityProviderTypes
{
	public static string Windows => "windows";

	public static string Forms => "forms";

	public static string Trusted => "trusted";
}
