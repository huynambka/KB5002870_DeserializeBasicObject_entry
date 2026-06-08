using System;

namespace Microsoft.SharePoint.Sharing;

internal interface ISPShareableByLinkObject : ISPShareableObject
{
	SPListItem Item { get; }

	bool IsContainer { get; }

	SharingLinkInfo ShareByLink(SPShareSettings settings);

	string ShareByLink(bool isReadWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo);

	void UnshareLink(SharingLinkKind kind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options);

	void UnshareLink(bool isReadWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options);

	string GetSharingLink(bool isReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SharingLinkInfo sharingLinkInfo);

	SharingLinkInfo GetSharingLink(SharingLinkKind kind, Guid? shareId, SPRoleAssignmentCollection roleAssignments);

	bool CanManageSharingLink(bool isReadWrite);

	bool CanManageSharingLink(bool isReadWrite, SPShareByLinkHelper.SharingType type);

	bool CanManageSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink);

	bool CanGetSharingLink(bool isReadWrite);

	bool CanGetSharingLink(bool isReadWrite, SPShareByLinkHelper.SharingType type);

	bool CanGetSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink);
}
