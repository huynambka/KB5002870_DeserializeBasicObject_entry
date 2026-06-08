using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class SPSocialAppPermission
{
	public string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPAppPrincipalPermissionKind PermissionKind
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.SocialPermissionScope PermissionScope
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected SPSocialAppPermission(Microsoft.Office.Server.UserProfiles.SocialPermissionScope permission, string displayName, SPAppPrincipalPermissionKind permissionKind)
	{
	}

	public void Grant(SPWeb web, SPAppPrincipalPermissionsManager mgr, SPAppPrincipal appPrincipal, SPAppPermissionRequestContext context)
	{
	}

	public static Microsoft.Office.Server.UserProfiles.SPSocialAppPermission Create(string scope, SPAppPrincipalPermissionKind permissionKind)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool CanHandle(string scope)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
