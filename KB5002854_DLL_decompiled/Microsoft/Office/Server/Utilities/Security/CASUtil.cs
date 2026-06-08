using System.Security;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Utilities.Security;

internal class CASUtil
{
	internal static readonly FileIOPermission AllLocalFilesPathDiscoveryFileIOPermission;

	internal static readonly FileIOPermission AllFilesPathDiscoveryFileIOPermission;

	internal static readonly SecurityPermission UnmanagedCodeSecurityPermission;

	internal static readonly PermissionSet FullTrustPermissionSet;

	internal static readonly EnvironmentPermission UsernameReadEnvironmentPermission;

	static CASUtil()
	{
		AllLocalFilesPathDiscoveryFileIOPermission = new FileIOPermission(PermissionState.None);
		AllFilesPathDiscoveryFileIOPermission = new FileIOPermission(PermissionState.None);
		UnmanagedCodeSecurityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
		FullTrustPermissionSet = new PermissionSet(PermissionState.Unrestricted);
		UsernameReadEnvironmentPermission = new EnvironmentPermission(EnvironmentPermissionAccess.Read, "USERNAME");
		AllLocalFilesPathDiscoveryFileIOPermission.AllLocalFiles = FileIOPermissionAccess.PathDiscovery;
		AllFilesPathDiscoveryFileIOPermission.AllFiles = FileIOPermissionAccess.PathDiscovery;
	}
}
