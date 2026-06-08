using System;

namespace Microsoft.SharePoint.Sharing;

internal abstract class SPListSharingStorageProvider : SPSharingStorageProvider
{
	internal SPListSharingStorageProvider(SPSharingManager sharingManager)
		: base(sharingManager)
	{
	}

	internal static InternalSharingLinkInfo GetInternalSharingLinkInfoFromSPShare(SPShare share)
	{
		if (share != null)
		{
			return new InternalSharingLinkInfo(share.ShareKind, share.ExpirationDateTime, "", share.IsActive, share.SharingGroupId, share.Id, share.AuthKey, share.CreatedById, share.LastModifiedById, share.CreatedDate, share.LastModifiedDate, share.SharedObjectType, share.Flags, share.SharingGroupRoleDefinitionId, share.IsDeleted, share.HasLinkClaim, share.PasswordHash, share.PasswordLastChanged, share.PasswordLastChangedById, share.Invitees, share.PriorAssociatedUsers);
		}
		return null;
	}

	internal static SPShare GetSPShareFromInternalSharingLinkInfo(ISPShareableByLinkObject sharedObject, InternalSharingLinkInfo internalSharingLinkInfo, SPSharingManager sharingManager)
	{
		if (sharedObject != null && internalSharingLinkInfo != null)
		{
			return new SPShare(sharingManager, sharedObject, internalSharingLinkInfo.ShareId, internalSharingLinkInfo.AuthKey, internalSharingLinkInfo.LinkKind, internalSharingLinkInfo.CreatedById, internalSharingLinkInfo.LastModifiedById, internalSharingLinkInfo.CreatedDate, internalSharingLinkInfo.LastModifiedDate, internalSharingLinkInfo.IsActive, internalSharingLinkInfo.IsDeleted, (SPShareFlags)internalSharingLinkInfo.Flags, internalSharingLinkInfo.GroupId, internalSharingLinkInfo.RoleDefinitionId, internalSharingLinkInfo.ExpirationDateTime, internalSharingLinkInfo.ExpirationModifiedDate, internalSharingLinkInfo.HasLinkClaim, internalSharingLinkInfo.PasswordHash, internalSharingLinkInfo.PasswordLastChanged, internalSharingLinkInfo.PasswordLastChangedById, internalSharingLinkInfo.Invitees, internalSharingLinkInfo.PriorAssociatedUsers);
		}
		return null;
	}

	internal static SPShare GetSPShareFromInternalSharingLinkInfo(SPWeb web, Guid sharedObjectId, InternalSharingLinkInfo internalSharingLinkInfo, SPSharingManager sharingManager)
	{
		if (web != null && internalSharingLinkInfo != null)
		{
			return new SPShare(sharingManager, web, sharedObjectId, internalSharingLinkInfo.ObjectType, internalSharingLinkInfo.ShareId, internalSharingLinkInfo.AuthKey, internalSharingLinkInfo.LinkKind, internalSharingLinkInfo.CreatedById, internalSharingLinkInfo.LastModifiedById, internalSharingLinkInfo.CreatedDate, internalSharingLinkInfo.LastModifiedDate, internalSharingLinkInfo.IsActive, internalSharingLinkInfo.IsDeleted, (SPShareFlags)internalSharingLinkInfo.Flags, internalSharingLinkInfo.GroupId, internalSharingLinkInfo.RoleDefinitionId, internalSharingLinkInfo.ExpirationDateTime, internalSharingLinkInfo.ExpirationModifiedDate, internalSharingLinkInfo.HasLinkClaim, internalSharingLinkInfo.PasswordHash, internalSharingLinkInfo.PasswordLastChanged, internalSharingLinkInfo.PasswordLastChangedById, internalSharingLinkInfo.Invitees, internalSharingLinkInfo.PriorAssociatedUsers);
		}
		return null;
	}
}
