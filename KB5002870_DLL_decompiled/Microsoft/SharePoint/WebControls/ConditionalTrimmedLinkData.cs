using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class ConditionalTrimmedLinkData : PermissionTrimmedLinkData
{
	public delegate bool isEnabledDelegate(SPContext ctx);

	public isEnabledDelegate isEnabled;

	public ConditionalTrimmedLinkData(string id, string stringID, string url, int menuGroupId, int sequence, PermissionContext permissionContext, SPBasePermissions permissionsMask, isEnabledDelegate isEnabled)
		: base(id, stringID, url, menuGroupId, sequence, permissionContext, permissionsMask)
	{
		this.isEnabled = isEnabled;
	}
}
