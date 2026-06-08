using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPrincipalTenantPermissionInfo
{
	internal SPAppPrincipalInfo AppPrincipal { get; private set; }

	public Guid ProviderTypeId { get; private set; }

	internal byte[] Perm { get; set; }

	internal DateTime? Created { get; set; }

	internal int? Version { get; set; }

	internal SPAppPrincipalTenantPermissionInfo(SPAppPrincipalInfo appPrincipal, Guid providerTypeId)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		AppPrincipal = appPrincipal;
		ProviderTypeId = providerTypeId;
	}

	public byte[] GetPermBinary()
	{
		if (Perm == null)
		{
			return null;
		}
		byte[] array = new byte[Perm.Length];
		Buffer.BlockCopy(Perm, 0, array, 0, Perm.Length);
		return array;
	}

	internal string GetPermBase64String()
	{
		if (Perm == null)
		{
			return string.Empty;
		}
		return Convert.ToBase64String(Perm);
	}
}
