using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class PermissionTrimmedLinkData : LinkData
{
	public PermissionContext PermissionContext { get; private set; }

	public SPBasePermissions PermissionMask { get; private set; }

	public PermissionTrimmedLinkData(string id, string stringId, string url, int menuGroupId, int sequence, PermissionContext permissionContext, SPBasePermissions permissionsMask)
		: base(id, "wss", stringId, url, menuGroupId, sequence)
	{
		PermissionContext = permissionContext;
		PermissionMask = permissionsMask;
	}
}
