using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ObjectSharingInformationPropertyNames
{
	public const string AnonymousEditLink = "AnonymousEditLink";

	public const string AnonymousViewLink = "AnonymousViewLink";

	public const string CanBeShared = "CanBeShared";

	public const string CanBeUnshared = "CanBeUnshared";

	public const string CanManagePermissions = "CanManagePermissions";

	public const string HasPendingAccessRequests = "HasPendingAccessRequests";

	public const string HasPermissionLevels = "HasPermissionLevels";

	public const string IsFolder = "IsFolder";

	public const string IsSharedWithCurrentUser = "IsSharedWithCurrentUser";

	public const string IsSharedWithGuest = "IsSharedWithGuest";

	public const string IsSharedWithMany = "IsSharedWithMany";

	public const string IsSharedWithSecurityGroup = "IsSharedWithSecurityGroup";

	public const string PendingAccessRequestsLink = "PendingAccessRequestsLink";

	public const string SharingLinks = "SharingLinks";

	public const string TotalFileCount = "TotalFileCount";
}
