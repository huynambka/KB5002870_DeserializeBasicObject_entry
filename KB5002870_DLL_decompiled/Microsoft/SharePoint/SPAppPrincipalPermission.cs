using System;

namespace Microsoft.SharePoint;

internal class SPAppPrincipalPermission
{
	private SPAppPrincipalPermissionKind m_permissionKind;

	public SPAppPrincipalPermissionKind PermissionKind => m_permissionKind;

	public SPAppPrincipalPermission(SPAppPrincipalPermissionKind permissionKind)
	{
		m_permissionKind = permissionKind;
	}

	internal int ToStorage()
	{
		return (int)m_permissionKind;
	}

	internal static SPAppPrincipalPermission FromStorage(int perm)
	{
		SPAppPrincipalPermissionKind permissionKind = (SPAppPrincipalPermissionKind)(perm & 0xFFFF);
		return new SPAppPrincipalPermission(permissionKind);
	}

	internal byte[] ToBinary()
	{
		int value = ToStorage();
		return BitConverter.GetBytes(value);
	}

	internal static SPAppPrincipalPermission FromBinary(byte[] binary)
	{
		int perm = BitConverter.ToInt32(binary, 0);
		return FromStorage(perm);
	}
}
