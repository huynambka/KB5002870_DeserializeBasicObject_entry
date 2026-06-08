using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml.Linq;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("fcaec196-a98c-4f8f-b60f-e1a82272a6d2")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSocialPermissionProvider_renamed_to_avoid_apps_calls : SPAppPermissionProvider
{
	internal class PermissionsBypassScope : Microsoft.Office.Server.UserProfiles.ScopedRequestSingleton
	{
		public static bool ExistsInCurrentScope
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		public PermissionsBypassScope(string reason)
		{
		}
	}

	internal const int AppPrincipalPermKind_Mask = 65535;

	internal const string PrivateAPITypeId = "a2ccc2e2-1703-4bd9-955f-77b2550d6f0d";

	internal const string ScopeAliasTenant = "AllProfiles";

	internal const string ScopeListPubFeed = "http://sharepoint/social/microfeed";

	internal const string ScopeListSocial = "http://sharepoint/social/core";

	internal const string ScopeSocialTrimming = "http://sharepoint/social/trimming";

	internal const string ScopeTenant = "http://sharepoint/social/tenant";

	internal const string SocialTrimmingTypeId = "17a6290f-30a3-49fd-8b2b-5f4da225c424";

	internal const string TypeId = "fcaec196-a98c-4f8f-b60f-e1a82272a6d2";

	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static IEnumerable<string> PermissionScopes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static IDisposable ElevateSocialPermissions(string reason)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.SocialPermissionScope GetPermissionScope(string permissionScope)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.SocialPermissionScope GetPermissionScope(Uri permissionScope)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void GrantPermissionsWithoutConsent(SPAppPermissionRequestContext permRequestContext)
	{
	}

	public override void GrantPermissionsWithoutConsentFromToken(SPAppPermissionRequestContext permRequestContext)
	{
	}

	public static bool VerifyPrivateAPIAccess()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool VerifySocialTrimmingAccess()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool VerifyAppAccess(SPAppPrincipalPermissionKind permissionRequired)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool VerifyAppAccess(SPServiceContext serviceContext, SPAppPrincipalPermissionKind permissionRequired, bool requireAll = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool VerifyAppAccess(Guid typeId, SPServiceContext serviceContext, SPAppPrincipalPermissionKind permissionRequired, bool requireAll = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override IEnumerable<Guid> GetFeatureDependencies(Uri permissionRequestScope)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override IEnumerable<string> CheckUsageRightForCurrentUser(Uri permissionRequestScope, SPWeb hostWeb)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override IEnumerable<string> GetMissingServiceDependencyNames(Uri permissionRequestScope, SPWeb hostWeb)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override IEnumerable<SPCapability> GetMissingCustomDependencies(Uri permissionRequestScope, SPWeb hostWeb)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override Control CreateControl(SPAppPermissionRequestContext permissionRequestContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void GeneratePermissionDescriptionHtml(XElement permissionRequestXml, HtmlTextWriter writer)
	{
	}

	public override string[] GeneratePermissionDescriptionStrings(XElement permissionRequestXml)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override bool CanHandle(Uri scope)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void GrantPermission(SPWeb hostWeb, SPAppPermissionRequestContext context, SPAppPrincipal appPrincipal, Microsoft.Office.Server.UserProfiles.SPSocialAppPermission[] permissions)
	{
	}

	public override void RemovePermission(SPWeb hostWeb, string appId)
	{
	}

	internal static void RemovePermissionInternal(SPWeb hostWeb, string appId)
	{
	}

	internal static void RemovePermissionInternal(SPWeb hostWeb, SPAppPrincipal appPrincipal)
	{
	}

	public override IEnumerable<string> GetSupportedAppPermissionsFromToken(IEnumerable<string> appPermissions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
