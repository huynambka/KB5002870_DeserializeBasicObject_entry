using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal class SPSharingManager
{
	private SPWeb m_systemWeb;

	private SPSharingStorage m_sharingStorage;

	private Dictionary<int, SPUser> m_userCache;

	internal static readonly Guid PreventRetainingSharingLinkGroupsOnLinkDeletionKillswitchId = new Guid("54D64E0F-E99C-40A3-9F91-186C1097833D");

	private static readonly Guid PreventEmailInviteeFromBecomingUserPrincipalInResponseInviteesKillswitchId = new Guid("07C490BF-7AF4-429F-9A51-7AEC2E5AE126");

	internal static readonly Guid DeepReferenceStorageManagerKillswitchId = new Guid("FB84C133-8FA2-4420-9A12-79C69B6260D8");

	internal SPWeb SystemWeb => m_systemWeb;

	internal SPSharingStorage SharingStorage => m_sharingStorage;

	internal Dictionary<int, SPUser> UserCache => m_userCache;

	internal SPSharingManager(SPWeb systemWeb)
	{
		m_systemWeb = systemWeb;
		m_userCache = new Dictionary<int, SPUser>();
		m_sharingStorage = new SPSharingStorage(this);
	}

	internal static bool IsDeepReferenceStorageManagerKillswitchActive()
	{
		bool flag = SPKillSwitch.IsActivated(DeepReferenceStorageManagerKillswitchId, "3/21/2018", "Sharing_DeepReferenceStorageManager");
		ULS.SendTraceTag(36574465u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingManager::IsDeepReferenceStorageManagerKillswitchActive - {0}", flag);
		return flag;
	}

	internal static SPShareCollection OldGetSPShareCollection(ISPShareableByLinkObject shareableObject, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
	{
		return OldGetShares(shareableObject, null, 0, querySettings, systemWeb);
	}

	internal static SPShareCollection OldGetSPShareCollection(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
	{
		return OldGetShares(shareableObject, shareKind, 0, querySettings, systemWeb);
	}

	internal static SPShareCollection OldGetSPShareCollection(ISPShareableByLinkObject shareableObject, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
	{
		return OldGetShares(shareableObject, null, scopeToUserId, querySettings, systemWeb);
	}

	internal static SPShareCollection OldGetSPShareCollection(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
	{
		return OldGetShares(shareableObject, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	internal static SPShareCollection OldGetSPShareCollectionByObjectId(SPWeb web, Guid shareableObjectUniqueId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
	{
		return OldGetSharesByObjectId(web, shareableObjectUniqueId, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	internal static SPShareCollection OldGetSharesBySharingPrincipals(SPWeb web, List<Principal> sharingPrincipals, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (sharingPrincipals == null)
		{
			throw new ArgumentNullException("sharingPrincipals");
		}
		List<Guid> list = new List<Guid>();
		List<int> list2 = new List<int>();
		foreach (Principal sharingPrincipal in sharingPrincipals)
		{
			Guid sharedObjectId;
			Guid shareId;
			SharingLinkKind linkKind;
			if (sharingPrincipal.PrincipalType == SPPrincipalType.SharePointGroup)
			{
				if (SPSharingGroupProvider.GetSharingLinkDetailsFromSPGroupName(sharingPrincipal.Name, out sharedObjectId, out shareId, out linkKind) && (!shareKind.HasValue || shareKind == linkKind))
				{
					if (!list.Contains(sharedObjectId))
					{
						list.Add(sharedObjectId);
					}
					if (!list2.Contains(sharingPrincipal.Id))
					{
						list2.Add(sharingPrincipal.Id);
					}
				}
				continue;
			}
			bool isFormsLink = false;
			if (!SPShareByLinkHelper.GetLinkDetailsFromUserName(sharingPrincipal.Name, out sharedObjectId, out shareId, out linkKind, out isFormsLink))
			{
				continue;
			}
			if (isFormsLink)
			{
				ULS.SendTraceTag(23208134u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareingManager.GetSharesBySharingPrincipals : Unable to include forms links in SPShareCollection.");
			}
			else if (!shareKind.HasValue || shareKind == linkKind)
			{
				if (!list.Contains(sharedObjectId))
				{
					list.Add(sharedObjectId);
				}
				if (!list2.Contains(sharingPrincipal.Id))
				{
					list2.Add(sharingPrincipal.Id);
				}
			}
		}
		SPSharingStorage sPSharingStorage = new SPSharingStorage(null);
		return sPSharingStorage.GetSharesByObjectIdsAndSharingPrincipalIds(web, list, list2, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	internal static SPShareCollection OldGetSharesBySharedObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb)
	{
		SPSharingStorage sPSharingStorage = new SPSharingStorage(null);
		return sPSharingStorage.GetSharesByObjectIdsAndSharingPrincipalIds(web, sharedObjectIds, sharingPrincipalIds, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	internal static SPShareCollection OldGetSharesBySharedObjectsAndSharingPrincipalIds(SPWeb systemWeb, List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPSharingStorage sPSharingStorage = new SPSharingStorage(null);
		return sPSharingStorage.GetSharesByObjectsAndSharingPrincipalIds(systemWeb, sharedObjects, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
	}

	internal SPShareCollection GetSPShareCollection(ISPShareableByLinkObject shareableObject, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
	{
		return GetShares(shareableObject, null, 0, querySettings);
	}

	internal SPShareCollection GetSPShareCollection(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
	{
		return GetShares(shareableObject, shareKind, 0, querySettings);
	}

	internal SPShareCollection GetSPShareCollection(ISPShareableByLinkObject shareableObject, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
	{
		return GetShares(shareableObject, null, scopeToUserId, querySettings);
	}

	internal SPShareCollection GetSPShareCollection(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
	{
		return GetShares(shareableObject, shareKind, scopeToUserId, querySettings);
	}

	internal SPShareCollection GetSPShareCollectionByObjectId(SPWeb web, Guid shareableObjectUniqueId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
	{
		return GetSharesByObjectId(web, shareableObjectUniqueId, shareKind, scopeToUserId, querySettings);
	}

	internal SPShareCollection GetSharesBySharingPrincipals(SPWeb web, List<Principal> sharingPrincipals, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (sharingPrincipals == null)
		{
			throw new ArgumentNullException("sharingPrincipals");
		}
		List<Guid> list = new List<Guid>();
		List<int> list2 = new List<int>();
		foreach (Principal sharingPrincipal in sharingPrincipals)
		{
			Guid sharedObjectId;
			Guid shareId;
			SharingLinkKind linkKind;
			if (sharingPrincipal.PrincipalType == SPPrincipalType.SharePointGroup)
			{
				if (SPSharingGroupProvider.GetSharingLinkDetailsFromSPGroupName(sharingPrincipal.Name, out sharedObjectId, out shareId, out linkKind) && (!shareKind.HasValue || shareKind == linkKind))
				{
					if (!list.Contains(sharedObjectId))
					{
						list.Add(sharedObjectId);
					}
					if (!list2.Contains(sharingPrincipal.Id))
					{
						list2.Add(sharingPrincipal.Id);
					}
				}
				continue;
			}
			bool isFormsLink = false;
			if (!SPShareByLinkHelper.GetLinkDetailsFromUserName(sharingPrincipal.Name, out sharedObjectId, out shareId, out linkKind, out isFormsLink))
			{
				continue;
			}
			if (isFormsLink)
			{
				ULS.SendTraceTag(36574466u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareingManager.GetSharesBySharingPrincipals : Unable to include forms links in SPShareCollection.");
			}
			else if (!shareKind.HasValue || shareKind == linkKind)
			{
				if (!list.Contains(sharedObjectId))
				{
					list.Add(sharedObjectId);
				}
				if (!list2.Contains(sharingPrincipal.Id))
				{
					list2.Add(sharingPrincipal.Id);
				}
			}
		}
		SPWeb systemWeb = SystemWeb;
		return m_sharingStorage.GetSharesByObjectIdsAndSharingPrincipalIds(web, list, list2, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	internal SPShareCollection GetSharesBySharedObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPWeb systemWeb = SystemWeb;
		return m_sharingStorage.GetSharesByObjectIdsAndSharingPrincipalIds(web, sharedObjectIds, sharingPrincipalIds, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	internal SPShareCollection GetSharesBySharedObjectsAndSharingPrincipalIds(List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPWeb systemWeb = SystemWeb;
		return m_sharingStorage.GetSharesByObjectsAndSharingPrincipalIds(systemWeb, sharedObjects, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
	}

	private static SPShareCollection OldGetShares(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		SPSharingStorage sPSharingStorage = new SPSharingStorage(null);
		return sPSharingStorage.GetShares(shareableObject, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	private static SPShareCollection OldGetSharesByObjectId(SPWeb web, Guid shareableObjectUniqueId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		SPSharingStorage sPSharingStorage = new SPSharingStorage(null);
		return sPSharingStorage.GetSharesByObjectId(web, shareableObjectUniqueId, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	private SPShareCollection GetShares(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPWeb systemWeb = SystemWeb;
		return m_sharingStorage.GetShares(shareableObject, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	private SPShareCollection GetSharesByObjectId(SPWeb web, Guid shareableObjectUniqueId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPWeb systemWeb = SystemWeb;
		return m_sharingStorage.GetSharesByObjectId(web, shareableObjectUniqueId, shareKind, scopeToUserId, querySettings, systemWeb);
	}

	internal static SPShare OldGetSPShareById(ISPShareableByLinkObject shareableObject, Guid shareId, SPWeb systemWeb = null)
	{
		SPSharingStorage sPSharingStorage = new SPSharingStorage(null);
		return sPSharingStorage.GetShareById(shareableObject, shareId, systemWeb);
	}

	internal static SPShare OldGetSPShareByAuthKey(ISPShareableByLinkObject shareableObject, string authKey, SPWeb systemWeb = null)
	{
		SPSharingStorage sPSharingStorage = new SPSharingStorage(null);
		return sPSharingStorage.GetShareByAuthKey(shareableObject, authKey, systemWeb);
	}

	internal SPShare GetSPShareById(ISPShareableByLinkObject shareableObject, Guid shareId)
	{
		SPWeb systemWeb = SystemWeb;
		return m_sharingStorage.GetShareById(shareableObject, shareId, systemWeb);
	}

	internal SPShare GetSPShareByAuthKey(ISPShareableByLinkObject shareableObject, string authKey)
	{
		SPWeb systemWeb = SystemWeb;
		return m_sharingStorage.GetShareByAuthKey(shareableObject, authKey, systemWeb);
	}

	internal static SPShare OldCreateSPShare(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, DateTime? expiration)
	{
		return OldCreateSPShare(shareableObject, shareKind, null, null, expiration);
	}

	internal static SPShare OldCreateSPShare(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, SPGroup group, SPRoleDefinition groupRoleDefinition, DateTime? expiration)
	{
		SPUser currentUser = shareableObject.Web.CurrentUser;
		SPShareSettings sPShareSettings = new SPShareSettings(shareKind);
		sPShareSettings.CurrentUser = currentUser;
		sPShareSettings.Group = group;
		sPShareSettings.RoleDefinition = groupRoleDefinition;
		sPShareSettings.ExpirationDateTime = expiration;
		SPShareSettings settings = sPShareSettings;
		return OldCreateSPShare(shareableObject, settings);
	}

	internal static SPShare OldCreateSPShare(ISPShareableByLinkObject shareableObject, SPShareSettings settings)
	{
		return CreateSPShare(shareableObject, settings, null);
	}

	internal SPShare CreateSPShare(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, DateTime? expiration)
	{
		return CreateSPShare(shareableObject, shareKind, null, null, expiration);
	}

	internal SPShare CreateSPShare(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, SPGroup group, SPRoleDefinition groupRoleDefinition, DateTime? expiration)
	{
		SPUser currentUser = shareableObject.Web.CurrentUser;
		SPShareSettings sPShareSettings = new SPShareSettings(shareKind);
		sPShareSettings.CurrentUser = currentUser;
		sPShareSettings.Group = group;
		sPShareSettings.RoleDefinition = groupRoleDefinition;
		sPShareSettings.ExpirationDateTime = expiration;
		SPShareSettings settings = sPShareSettings;
		return CreateSPShare(shareableObject, settings);
	}

	internal SPShare CreateSPShare(ISPShareableByLinkObject shareableObject, SPShareSettings settings)
	{
		return CreateSPShare(shareableObject, settings, this);
	}

	internal static SPShare CreateSPShare(ISPShareableByLinkObject shareableObject, SPShareSettings settings, SPSharingManager sharingManager)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateSPShare", TaggingUtilities.ReserveTag(19755019u), TaggingUtilities.ReserveTag(19755020u), TaggingUtilities.ReserveTag(19755021u));
		if (shareableObject == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755022u), "shareableObject cannot be null");
			throw new ArgumentNullException("shareableObject");
		}
		if (settings == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22057105u), "settings cannot be null");
			throw new ArgumentNullException("settings");
		}
		SPSharedObjectType objectType = GetObjectType(shareableObject);
		if (objectType == SPSharedObjectType.Unknown)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755023u), "sharedObject is not a supported shareable by link type");
			throw new ArgumentException("sharedObject is not a supported shareable by link type", "shareableObject");
		}
		ULS.SendTraceTag(19755024u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingManager::CreateSPShare - ObjectId:{0}, ObjectType:{1}, ShareKind:{2}, GroupId:{3}, RoleDefId:{4}, Expiration:{5}", shareableObject.UniqueId.ToString(), objectType.ToString(), settings.ShareKind.ToString(), (settings.Group != null) ? settings.Group.ID : 0, (settings.RoleDefinition != null) ? settings.RoleDefinition.Id : 0, settings.ExpirationDateTime.HasValue ? settings.ExpirationDateTime.ToString() : "N/A");
		string empty = string.Empty;
		bool hasLinkClaim = false;
		bool flag = (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView) && SPShareByLinkHelper.IsFolder(shareableObject.Item);
		bool flag2 = (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView) && SPShareByLinkHelper.AnonymousFileLinkUseLinkClaim();
		byte[] authKeyBytes = SPGuestSharingHandler.AcquireShareTokenAsBytes();
		empty = SPShareTokenConverter.GetAuthKeyStringFromBytes(authKeyBytes);
		if (flag || flag2)
		{
			hasLinkClaim = true;
		}
		settings.AuthKey = empty;
		settings.HasLinkClaim = hasLinkClaim;
		SPShareOperationPipeline sPShareOperationPipeline = new SPShareOperationPipeline();
		sPShareOperationPipeline.Workspace.SharingManager = sharingManager;
		sPShareOperationPipeline.Workspace.SharedObject = shareableObject;
		sPShareOperationPipeline.Workspace.Settings = settings;
		SPShareOperationPipeline sPShareOperationPipeline2 = sPShareOperationPipeline;
		sPShareOperationPipeline2.Modules.Add(new SPShareObjectCreationModule());
		sPShareOperationPipeline2.Modules.Add(new SPSharingGroupProvider.SPSharingGroupCreationModule());
		sPShareOperationPipeline2.Modules.Add(new SPLinkClaimPrincipalProvider.SPLinkClaimPrincipalCreationModule());
		sPShareOperationPipeline2.Modules.Add(new SPSharePrincipalAclingModule(newShare: true));
		sPShareOperationPipeline2.Modules.Add(new SPShareObjectActivationModule());
		SPShareByLinkHelper.LogPerfTimeToULS("Start-CreateSPShare-Pipeline");
		if (!sPShareOperationPipeline2.Process())
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755025u), "Failure occured in pipeline while attempting to add the share.");
			ULS.SendTraceTag(19523019u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failure occured in pipeline while attempting to add the share.");
			return null;
		}
		SPShareByLinkHelper.LogPerfTimeToULS("End-CreateSPShare-Pipeline");
		sPReliabilityMonitor.Success();
		return sPShareOperationPipeline2.Workspace.Share;
	}

	internal static bool OldDeleteSPShare(SPShare share, bool retainExistingShareUsersAccess)
	{
		return DeleteSPShare(share, retainExistingShareUsersAccess, null);
	}

	internal bool DeleteSPShare(SPShare share, bool retainExistingShareUsersAccess)
	{
		return DeleteSPShare(share, retainExistingShareUsersAccess, this);
	}

	internal static bool DeleteSPShare(SPShare share, bool retainExistingShareUsersAccess, SPSharingManager sharingManager)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeleteSPShare", TaggingUtilities.ReserveTag(19755032u), TaggingUtilities.ReserveTag(19755033u), TaggingUtilities.ReserveTag(19755034u));
		if (share == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755035u), "share cannot be null");
			throw new ArgumentNullException("share");
		}
		ULS.SendTraceTag(19755036u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingManager::DeleteSPShare - ShareId:{0}, ObjectId:{1}, ShareKind:{2}, GroupId:{3}, RoleDefId:{4}", share.Id.ToString(), share.ShareableObjectUniqueId.ToString(), share.ShareKind.ToString(), share.SharingGroupId, share.SharingGroupRoleDefinitionId);
		SPShareSettings sPShareSettings = new SPShareSettings(share.ShareKind, share.Id);
		sPShareSettings.AuthKey = share.AuthKey;
		sPShareSettings.Group = share.SharingGroup;
		sPShareSettings.RoleDefinition = share.SharingGroupRoleDefinition;
		SPShareSettings settings = sPShareSettings;
		SPShareOperationPipeline sPShareOperationPipeline = new SPShareOperationPipeline();
		sPShareOperationPipeline.Workspace.SharingManager = sharingManager;
		sPShareOperationPipeline.Workspace.Share = share;
		sPShareOperationPipeline.Workspace.SharedObject = share.SharedObject;
		sPShareOperationPipeline.Workspace.Settings = settings;
		SPShareOperationPipeline sPShareOperationPipeline2 = sPShareOperationPipeline;
		if (!SPKillSwitch.IsActivated(PreventRetainingSharingLinkGroupsOnLinkDeletionKillswitchId, "2/6/2018", "Sharing_PreventRetainingSharingLinkGroupsOnLinkDeletion") || !retainExistingShareUsersAccess)
		{
			sPShareOperationPipeline2.Modules.Add(new SPSharingGroupProvider.SPSharingGroupRemovalModule());
		}
		sPShareOperationPipeline2.Modules.Add(new SPLinkClaimPrincipalProvider.SPLinkClaimPrincipalRemovalModule());
		sPShareOperationPipeline2.Modules.Add(new SPShareObjectDeletionModule());
		SPShareByLinkHelper.LogPerfTimeToULS("Start-DeleteSPShare-Pipeline");
		if (!sPShareOperationPipeline2.Process())
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755037u), "Failure occured in pipeline while attempting to delete the share.");
			ULS.SendTraceTag(19523021u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failure occured in pipeline while attempting to delete the share.");
			return false;
		}
		share = null;
		SPShareByLinkHelper.LogPerfTimeToULS("End-DeleteSPShare-Pipeline");
		sPReliabilityMonitor.Success();
		return true;
	}

	internal static bool OldUpdateSPShare(SPShare share, SPShareSettings settings)
	{
		return UpdateSPShare(share, settings, null);
	}

	internal bool UpdateSPShare(SPShare share, SPShareSettings settings)
	{
		return UpdateSPShare(share, settings, this);
	}

	internal static bool UpdateSPShare(SPShare share, SPShareSettings settings, SPSharingManager sharingManager)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdateSPShare", TaggingUtilities.ReserveTag(19755038u), TaggingUtilities.ReserveTag(19755039u), TaggingUtilities.ReserveTag(19755040u));
		if (share == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755041u), "share cannot be null");
			throw new ArgumentNullException("share");
		}
		if (settings == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22057106u), "settings cannot be null");
			throw new ArgumentNullException("settings");
		}
		ULS.SendTraceTag(19755042u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingManager::UpdateSPShare - ShareId:{0}, ObjectId:{1}, ShareKind:{2}, GroupId:{3}, RoleDefId:{4}, Expiration: {5}", share.Id.ToString(), share.ShareableObjectUniqueId.ToString(), share.ShareKind.ToString(), share.SharingGroupId, share.SharingGroupRoleDefinitionId, share.ExpirationDateTime.HasValue ? share.ExpirationDateTime.ToString() : "N/A");
		if (settings.ShareKind == SharingLinkKind.Flexible)
		{
			share.SharingGroupRoleDefinition = settings.RoleDefinition;
			share.AllowAnonymous = settings.AllowAnonymousAccess;
		}
		share.ExpirationDateTime = settings.ExpirationDateTime;
		SPShareOperationPipeline sPShareOperationPipeline = new SPShareOperationPipeline();
		sPShareOperationPipeline.Workspace.SharingManager = sharingManager;
		sPShareOperationPipeline.Workspace.Share = share;
		sPShareOperationPipeline.Workspace.SharedObject = share.SharedObject;
		sPShareOperationPipeline.Workspace.Settings = settings;
		SPShareOperationPipeline sPShareOperationPipeline2 = sPShareOperationPipeline;
		if ((share.ShareKind == SharingLinkKind.Flexible || share.ShareKind == SharingLinkKind.Direct) && !share.IsActive)
		{
			sPShareOperationPipeline2.Modules.Add(new SPSharingGroupProvider.SPSharingGroupRemovalModule());
			sPShareOperationPipeline2.Modules.Add(new SPLinkClaimPrincipalProvider.SPLinkClaimPrincipalRemovalModule());
			sPShareOperationPipeline2.Modules.Add(new SPShareObjectDeletionModule());
		}
		else
		{
			sPShareOperationPipeline2.Modules.Add(new SPSharingGroupProvider.SPSharingGroupCreationModule());
			sPShareOperationPipeline2.Modules.Add(new SPLinkClaimPrincipalProvider.SPLinkClaimPrincipalCreationModule());
			sPShareOperationPipeline2.Modules.Add(new SPSharePrincipalAclingModule(newShare: false));
			sPShareOperationPipeline2.Modules.Add(new SPShareObjectUpdateModule());
		}
		SPShareByLinkHelper.LogPerfTimeToULS("Start-UpdateSPShare-Pipeline");
		if (!sPShareOperationPipeline2.Process())
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755043u), "Failure occured in pipeline while attempting to update the share.");
			ULS.SendTraceTag(19523022u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failure occured in pipeline while attempting to update the share.");
			return false;
		}
		SPShareByLinkHelper.LogPerfTimeToULS("End-UpdateSPShare-Pipeline");
		sPReliabilityMonitor.Success();
		return true;
	}

	internal static SPSharedObjectType GetObjectType(object shareableObject)
	{
		if (shareableObject is SPFile)
		{
			return SPSharedObjectType.File;
		}
		if (shareableObject is SPFolder)
		{
			return SPSharedObjectType.Folder;
		}
		return SPSharedObjectType.Unknown;
	}

	internal static SharingLinkInfo GetSharingLinkInfoFromSPShare(SPShare share, bool populateUrl = false, bool populateInvitees = false)
	{
		bool flag = SPKillSwitch.IsActivated(SPShare.ReducePrincipalLookupsKillswitchId, "3/7/2018", "Sharing_ReducePrincipalLookups");
		if (share != null)
		{
			SharingLinkInfo sharingLinkInfo = new SharingLinkInfo(share.ShareKind, share.Id);
			sharingLinkInfo.ExpirationDateTime = share.ExpirationDateTime;
			sharingLinkInfo.ExpirationModifiedDate = share.ExpirationModifiedDateTime;
			sharingLinkInfo.Url = "";
			sharingLinkInfo.IsActive = share.IsActive;
			sharingLinkInfo.AllowsAnonymousAccess = share.AllowAnonymous;
			sharingLinkInfo.IsEditLink = share.ProvidesEditAccess;
			sharingLinkInfo.IsReviewLink = share.ProvidesReviewAccess;
			sharingLinkInfo.IsFormsLink = false;
			sharingLinkInfo.RestrictedShareMembership = share.RestrictShareMembership;
			sharingLinkInfo.RequiresPassword = share.RequiresPassword;
			sharingLinkInfo.HasExternalGuestInvitees = share.HasExternalGuestInvitees;
			sharingLinkInfo.CreatedBy = ((share.CreatedBy != null) ? new Principal(share.CreatedBy) : null);
			sharingLinkInfo.LastModifiedBy = ((share.LastModifiedBy != null) ? new Principal(share.LastModifiedBy) : null);
			sharingLinkInfo.CreatedDate = share.CreatedDate;
			sharingLinkInfo.LastModifiedDate = share.LastModifiedDate;
			SharingLinkInfo sharingLinkInfo2 = sharingLinkInfo;
			if (flag || share.SharingGroupId <= 0)
			{
				sharingLinkInfo2.SharingGroupId = share.SharingGroup?.ID ?? 0;
			}
			else
			{
				sharingLinkInfo2.SharingGroupId = share.SharingGroupId;
			}
			if (share.AllowAnonymous)
			{
				SPShareByLinkHelper.ValidateAnonymousLinkExpiration(share.Site.SiteSubscription, share.ExpirationDateTime, share.ExpirationModifiedDateTime, out var updatedShareExpirationDateTime);
				sharingLinkInfo2.ExpirationDateTime = updatedShareExpirationDateTime;
			}
			if (populateUrl)
			{
				Uri sharingLinkUri = SPLinkUriBuilder.GetSharingLinkUri(share);
				sharingLinkInfo2.Url = sharingLinkUri.AbsoluteUri;
			}
			if (populateInvitees)
			{
				sharingLinkInfo2.Invitations = new List<LinkInvitation>();
				foreach (Invitee invitee3 in share.Invitees)
				{
					SPUser userToReturn = null;
					Principal invitee = null;
					Principal invitedBy = null;
					if (flag)
					{
						switch (invitee3.Type)
						{
						case InviteeType.UserInvitee:
						{
							UserInvitee userInvitee = invitee3 as UserInvitee;
							SPUser byIDNoThrow2 = share.Web.SiteUsers.GetByIDNoThrow(userInvitee.PrincipalId);
							if (byIDNoThrow2 != null && !byIDNoThrow2.IsHiddenInUI)
							{
								invitee = ((byIDNoThrow2 != null) ? new Principal(byIDNoThrow2) : null);
							}
							break;
						}
						case InviteeType.GroupInvitee:
						{
							GroupInvitee groupInvitee = invitee3 as GroupInvitee;
							SPUser byIDNoThrow = share.Web.SiteUsers.GetByIDNoThrow(groupInvitee.PrincipalId);
							invitee = ((byIDNoThrow != null) ? new Principal(byIDNoThrow) : null);
							break;
						}
						case InviteeType.EmailInvitee:
						{
							EmailInvitee emailInvitee = invitee3 as EmailInvitee;
							if (SPKillSwitch.IsActivated(PreventEmailInviteeFromBecomingUserPrincipalInResponseInviteesKillswitchId, "2/18/2018", "Sharing_PreventEmailInviteeFromBecomingUserPrincipalInResponseInvitees"))
							{
								SPUser sPUser = null;
								try
								{
									sPUser = share.Web.SiteUsers.GetByEmailCore(emailInvitee.EmailAddress, bNoThrow: true);
								}
								catch (Exception)
								{
									sPUser = null;
								}
								invitee = ((sPUser != null) ? new Principal(sPUser) : new Principal(emailInvitee));
							}
							else
							{
								invitee = new Principal(emailInvitee);
							}
							break;
						}
						}
						userToReturn = share.Web.SiteUsers.GetByIDNoThrow(invitee3.InvitedBy);
					}
					else
					{
						switch (invitee3.Type)
						{
						case InviteeType.UserInvitee:
						case InviteeType.GroupInvitee:
						{
							SPUser userFromInvitee = share.GetUserFromInvitee(invitee3);
							if (userFromInvitee != null && !userFromInvitee.IsHiddenInUI)
							{
								invitee = ((userFromInvitee != null) ? new Principal(userFromInvitee) : null);
							}
							break;
						}
						case InviteeType.EmailInvitee:
						{
							EmailInvitee invitee2 = invitee3 as EmailInvitee;
							invitee = new Principal(invitee2);
							break;
						}
						}
						share.TryGetShareUserWithCache(invitee3.InvitedBy, out userToReturn);
					}
					if (userToReturn != null && !userToReturn.IsHiddenInUI)
					{
						invitedBy = new Principal(userToReturn);
					}
					string invitedOn = (invitee3.InvitedOn.HasValue ? invitee3.InvitedOn.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture) : string.Empty);
					LinkInvitation linkInvitation = new LinkInvitation();
					linkInvitation.Invitee = invitee;
					linkInvitation.InvitedBy = invitedBy;
					linkInvitation.InvitedOn = invitedOn;
					LinkInvitation item = linkInvitation;
					sharingLinkInfo2.Invitations.Add(item);
				}
			}
			return sharingLinkInfo2;
		}
		return null;
	}

	internal static List<SharingLinkInfo> GetSharingLinkInfoFromSPShareCollection(SPShareCollection shareCollection)
	{
		return shareCollection?.Select((SPShare share) => GetSharingLinkInfoFromSPShare(share)).ToList();
	}
}
