using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x0200143D RID: 5181
	internal interface ISPShareableByLinkObject : ISPShareableObject
	{
		// Token: 0x17003F2A RID: 16170
		// (get) Token: 0x0600CFDF RID: 53215
		SPListItem Item { get; }

		// Token: 0x17003F2B RID: 16171
		// (get) Token: 0x0600CFE0 RID: 53216
		bool IsContainer { get; }

		// Token: 0x0600CFE1 RID: 53217
		SharingLinkInfo ShareByLink(SPShareSettings settings);

		// Token: 0x0600CFE2 RID: 53218
		string ShareByLink(bool isReadWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo);

		// Token: 0x0600CFE3 RID: 53219
		void UnshareLink(SharingLinkKind kind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options);

		// Token: 0x0600CFE4 RID: 53220
		void UnshareLink(bool isReadWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options);

		// Token: 0x0600CFE5 RID: 53221
		string GetSharingLink(bool isReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SharingLinkInfo sharingLinkInfo);

		// Token: 0x0600CFE6 RID: 53222
		SharingLinkInfo GetSharingLink(SharingLinkKind kind, Guid? shareId, SPRoleAssignmentCollection roleAssignments);

		// Token: 0x0600CFE7 RID: 53223
		bool CanManageSharingLink(bool isReadWrite);

		// Token: 0x0600CFE8 RID: 53224
		bool CanManageSharingLink(bool isReadWrite, SPShareByLinkHelper.SharingType type);

		// Token: 0x0600CFE9 RID: 53225
		bool CanManageSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink);

		// Token: 0x0600CFEA RID: 53226
		bool CanGetSharingLink(bool isReadWrite);

		// Token: 0x0600CFEB RID: 53227
		bool CanGetSharingLink(bool isReadWrite, SPShareByLinkHelper.SharingType type);

		// Token: 0x0600CFEC RID: 53228
		bool CanGetSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink);
	}
}
