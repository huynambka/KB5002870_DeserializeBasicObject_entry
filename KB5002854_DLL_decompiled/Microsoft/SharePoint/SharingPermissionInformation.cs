using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SharingPermissionInformation", ServerTypeId = "1A97A9B7-5F9F-4DA3-9402-48324BCB9D9F", IsBeta = true)]
internal class SharingPermissionInformation
{
	[ClientCallableProperty(SetProperty = false)]
	internal SharingPermissionKind PermissionKind { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string PermissionName { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPRoleType PermissionRoleType { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string PermissionId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string PermissionDescription { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool IsDefaultPermission { get; set; }

	internal SharingPermissionInformation(SharingPermissionKind type, string name, string id)
	{
		PermissionKind = type;
		PermissionName = name;
		PermissionId = id;
	}

	internal SharingPermissionInformation(SharingPermissionKind type, string name, string id, string description)
		: this(type, name, id)
	{
		PermissionDescription = description;
	}

	internal SharingPermissionInformation(SharingPermissionKind type, string name, string id, string description, SPRoleType roleType)
		: this(type, name, id)
	{
		PermissionDescription = description;
		PermissionRoleType = roleType;
	}

	internal SharingPermissionInformation(SharingPermissionKind type, string name, string id, string description, bool IsDefaultPermission)
		: this(type, name, id, description)
	{
		this.IsDefaultPermission = IsDefaultPermission;
	}
}
