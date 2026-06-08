using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ObjectSharingSettings", ServerTypeId = "9CA08AFE-29FA-4FAF-86AF-5BCB06E41969", IsBeta = true)]
internal class ObjectSharingSettings
{
	internal List<SharingPermissionInformation> PermissionInformationCollection;

	[ClientCallableProperty(SetProperty = false)]
	internal string WebUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Guid ListId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string ItemId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string ItemName { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string ItemUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPObjectSharingInformation ObjectSharingInformation { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool AccessRequestMode { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool PermissionsOnlyMode { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string InheritingWebLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool ShareByEmailEnabled { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool IsGuestUser { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool HasEditRole { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool HasReadRole { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool IsPictureLibrary { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanShareFolder { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanSendEmail { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SharingLinkKind DefaultShareLinkType { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Role DefaultShareLinkPermission { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool SupportsAclPropagation { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserShareInternally { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserShareExternally { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool BlockPeoplePickerAndSharing { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserRetrieveReadonlyLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserManageReadonlyLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserRetrieveReadWriteLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserManageReadWriteLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserRetrieveOrganizationReadonlyLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserManageOrganizationReadonlyLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserRetrieveOrganizationReadWriteLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanCurrentUserManageOrganizationReadWriteLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool CanSendLink { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool ShowExternalSharingWarning { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPSharingPermissionInformationCollection SharingPermissions { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal IDictionary<string, string> SimplifiedRoles { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal IDictionary<string, string> GroupsList { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal IDictionary<string, string> Roles { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SharePointSharingSettings SharePointSettings { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool IsUserSiteAdmin { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal int RequiredAnonymousLinkExpirationInDays { get; set; }

	internal ObjectSharingSettings()
	{
		SharePointSettings = new SharePointSharingSettings();
		SimplifiedRoles = new Dictionary<string, string>();
		PermissionInformationCollection = new List<SharingPermissionInformation>();
		SharingPermissions = new SPSharingPermissionInformationCollection(PermissionInformationCollection);
		GroupsList = new Dictionary<string, string>();
		Roles = new Dictionary<string, string>();
	}
}
