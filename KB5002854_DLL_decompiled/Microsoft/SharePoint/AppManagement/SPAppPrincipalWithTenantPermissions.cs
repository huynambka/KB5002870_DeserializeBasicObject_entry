using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPrincipalWithTenantPermissions
{
	internal SPAppPrincipalInfo AppPrincipal { get; private set; }

	internal SPAppPrincipalInstallationMetadata InstallationMetadata { get; private set; }

	public ReadOnlyCollection<SPAppPrincipalTenantPermissionInfo> Permissions { get; private set; }

	internal Guid? AppInstanceId { get; set; }

	internal string DeploymentData { get; set; }

	public bool HasFullControl { get; internal set; }

	internal SPAppPrincipalPermissionKind PermissionForCurrentWeb { get; private set; }

	internal SPAppPrincipalWithTenantPermissions(SPAppPrincipalInfo appPrincipal, SPAppPrincipalInstallationMetadata installationMetadata, ReadOnlyCollection<SPAppPrincipalTenantPermissionInfo> perms, bool grantPermissionToCurrentWeb)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		if (installationMetadata == null)
		{
			throw new ArgumentNullException("installationMetadata");
		}
		if (perms == null)
		{
			throw new ArgumentNullException("perms");
		}
		AppPrincipal = appPrincipal;
		InstallationMetadata = installationMetadata;
		Permissions = perms;
		if (grantPermissionToCurrentWeb)
		{
			PermissionForCurrentWeb = SPAppPrincipalPermissionKind.Guest;
		}
		else
		{
			PermissionForCurrentWeb = SPAppPrincipalPermissionKind.None;
		}
	}
}
