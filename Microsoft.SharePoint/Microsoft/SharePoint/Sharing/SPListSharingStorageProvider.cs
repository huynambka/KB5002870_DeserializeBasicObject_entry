using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ED3 RID: 7891
	internal abstract class SPListSharingStorageProvider : SPSharingStorageProvider
	{
		// Token: 0x060138B1 RID: 80049 RVA: 0x0078E022 File Offset: 0x0078C222
		internal SPListSharingStorageProvider(SPSharingManager sharingManager)
			: base(sharingManager)
		{
		}

		// Token: 0x060138B2 RID: 80050 RVA: 0x0078E02C File Offset: 0x0078C22C
		internal static InternalSharingLinkInfo GetInternalSharingLinkInfoFromSPShare(SPShare share)
		{
			if (share != null)
			{
				return new InternalSharingLinkInfo(share.ShareKind, share.ExpirationDateTime, "", share.IsActive, share.SharingGroupId, share.Id, share.AuthKey, share.CreatedById, share.LastModifiedById, share.CreatedDate, share.LastModifiedDate, share.SharedObjectType, share.Flags, share.SharingGroupRoleDefinitionId, share.IsDeleted, share.HasLinkClaim, share.PasswordHash, share.PasswordLastChanged, share.PasswordLastChangedById, share.Invitees, share.PriorAssociatedUsers);
			}
			return null;
		}

		// Token: 0x060138B3 RID: 80051 RVA: 0x0078E0C8 File Offset: 0x0078C2C8
		internal static SPShare GetSPShareFromInternalSharingLinkInfo(ISPShareableByLinkObject sharedObject, InternalSharingLinkInfo internalSharingLinkInfo, SPSharingManager sharingManager)
		{
			if (sharedObject != null && internalSharingLinkInfo != null)
			{
				return new SPShare(sharingManager, sharedObject, internalSharingLinkInfo.ShareId, internalSharingLinkInfo.AuthKey, internalSharingLinkInfo.LinkKind, internalSharingLinkInfo.CreatedById, internalSharingLinkInfo.LastModifiedById, internalSharingLinkInfo.CreatedDate, internalSharingLinkInfo.LastModifiedDate, internalSharingLinkInfo.IsActive, internalSharingLinkInfo.IsDeleted, (SPShareFlags)internalSharingLinkInfo.Flags, internalSharingLinkInfo.GroupId, internalSharingLinkInfo.RoleDefinitionId, internalSharingLinkInfo.ExpirationDateTime, internalSharingLinkInfo.ExpirationModifiedDate, internalSharingLinkInfo.HasLinkClaim, internalSharingLinkInfo.PasswordHash, internalSharingLinkInfo.PasswordLastChanged, internalSharingLinkInfo.PasswordLastChangedById, internalSharingLinkInfo.Invitees, internalSharingLinkInfo.PriorAssociatedUsers);
			}
			return null;
		}

		// Token: 0x060138B4 RID: 80052 RVA: 0x0078E164 File Offset: 0x0078C364
		internal static SPShare GetSPShareFromInternalSharingLinkInfo(SPWeb web, Guid sharedObjectId, InternalSharingLinkInfo internalSharingLinkInfo, SPSharingManager sharingManager)
		{
			if (web != null && internalSharingLinkInfo != null)
			{
				return new SPShare(sharingManager, web, sharedObjectId, internalSharingLinkInfo.ObjectType, internalSharingLinkInfo.ShareId, internalSharingLinkInfo.AuthKey, internalSharingLinkInfo.LinkKind, internalSharingLinkInfo.CreatedById, internalSharingLinkInfo.LastModifiedById, internalSharingLinkInfo.CreatedDate, internalSharingLinkInfo.LastModifiedDate, internalSharingLinkInfo.IsActive, internalSharingLinkInfo.IsDeleted, (SPShareFlags)internalSharingLinkInfo.Flags, internalSharingLinkInfo.GroupId, internalSharingLinkInfo.RoleDefinitionId, internalSharingLinkInfo.ExpirationDateTime, internalSharingLinkInfo.ExpirationModifiedDate, internalSharingLinkInfo.HasLinkClaim, internalSharingLinkInfo.PasswordHash, internalSharingLinkInfo.PasswordLastChanged, internalSharingLinkInfo.PasswordLastChangedById, internalSharingLinkInfo.Invitees, internalSharingLinkInfo.PriorAssociatedUsers);
			}
			return null;
		}
	}
}
