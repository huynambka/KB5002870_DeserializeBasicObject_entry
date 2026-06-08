using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ED6 RID: 7894
	internal class SPSharingManager
	{
		// Token: 0x17005EC0 RID: 24256
		// (get) Token: 0x060138D8 RID: 80088 RVA: 0x0078FB95 File Offset: 0x0078DD95
		internal SPWeb SystemWeb
		{
			get
			{
				return this.m_systemWeb;
			}
		}

		// Token: 0x17005EC1 RID: 24257
		// (get) Token: 0x060138D9 RID: 80089 RVA: 0x0078FB9D File Offset: 0x0078DD9D
		internal SPSharingStorage SharingStorage
		{
			get
			{
				return this.m_sharingStorage;
			}
		}

		// Token: 0x17005EC2 RID: 24258
		// (get) Token: 0x060138DA RID: 80090 RVA: 0x0078FBA5 File Offset: 0x0078DDA5
		internal Dictionary<int, SPUser> UserCache
		{
			get
			{
				return this.m_userCache;
			}
		}

		// Token: 0x060138DB RID: 80091 RVA: 0x0078FBAD File Offset: 0x0078DDAD
		internal SPSharingManager(SPWeb systemWeb)
		{
			this.m_systemWeb = systemWeb;
			this.m_userCache = new Dictionary<int, SPUser>();
			this.m_sharingStorage = new SPSharingStorage(this);
		}

		// Token: 0x060138DC RID: 80092 RVA: 0x0078FBD4 File Offset: 0x0078DDD4
		internal static bool IsDeepReferenceStorageManagerKillswitchActive()
		{
			bool flag = SPKillSwitch.IsActivated(SPSharingManager.DeepReferenceStorageManagerKillswitchId, "3/21/2018", "Sharing_DeepReferenceStorageManager");
			ULS.SendTraceTag(36574465U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingManager::IsDeepReferenceStorageManagerKillswitchActive - {0}", new object[] { flag });
			return flag;
		}

		// Token: 0x060138DD RID: 80093 RVA: 0x0078FC20 File Offset: 0x0078DE20
		internal static SPShareCollection OldGetSPShareCollection(ISPShareableByLinkObject shareableObject, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
		{
			return SPSharingManager.OldGetShares(shareableObject, null, 0, querySettings, systemWeb);
		}

		// Token: 0x060138DE RID: 80094 RVA: 0x0078FC3F File Offset: 0x0078DE3F
		internal static SPShareCollection OldGetSPShareCollection(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
		{
			return SPSharingManager.OldGetShares(shareableObject, shareKind, 0, querySettings, systemWeb);
		}

		// Token: 0x060138DF RID: 80095 RVA: 0x0078FC4C File Offset: 0x0078DE4C
		internal static SPShareCollection OldGetSPShareCollection(ISPShareableByLinkObject shareableObject, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
		{
			return SPSharingManager.OldGetShares(shareableObject, null, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138E0 RID: 80096 RVA: 0x0078FC6B File Offset: 0x0078DE6B
		internal static SPShareCollection OldGetSPShareCollection(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
		{
			return SPSharingManager.OldGetShares(shareableObject, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138E1 RID: 80097 RVA: 0x0078FC78 File Offset: 0x0078DE78
		internal static SPShareCollection OldGetSPShareCollectionByObjectId(SPWeb web, Guid shareableObjectUniqueId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares, SPWeb systemWeb = null)
		{
			return SPSharingManager.OldGetSharesByObjectId(web, shareableObjectUniqueId, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138E2 RID: 80098 RVA: 0x0078FC88 File Offset: 0x0078DE88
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
			foreach (Principal principal in sharingPrincipals)
			{
				if (principal.PrincipalType == SPPrincipalType.SharePointGroup)
				{
					Guid guid;
					Guid guid2;
					SharingLinkKind sharingLinkKind;
					if (SPSharingGroupProvider.GetSharingLinkDetailsFromSPGroupName(principal.Name, out guid, out guid2, out sharingLinkKind) && (shareKind == null || shareKind == sharingLinkKind))
					{
						if (!list.Contains(guid))
						{
							list.Add(guid);
						}
						if (!list2.Contains(principal.Id))
						{
							list2.Add(principal.Id);
						}
					}
				}
				else
				{
					bool flag = false;
					Guid guid;
					Guid guid2;
					SharingLinkKind sharingLinkKind;
					if (SPShareByLinkHelper.GetLinkDetailsFromUserName(principal.Name, out guid, out guid2, out sharingLinkKind, out flag))
					{
						if (flag)
						{
							ULS.SendTraceTag(23208134U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareingManager.GetSharesBySharingPrincipals : Unable to include forms links in SPShareCollection.");
						}
						else if (shareKind == null || shareKind == sharingLinkKind)
						{
							if (!list.Contains(guid))
							{
								list.Add(guid);
							}
							if (!list2.Contains(principal.Id))
							{
								list2.Add(principal.Id);
							}
						}
					}
				}
			}
			SPSharingStorage spsharingStorage = new SPSharingStorage(null);
			return spsharingStorage.GetSharesByObjectIdsAndSharingPrincipalIds(web, list, list2, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138E3 RID: 80099 RVA: 0x0078FE24 File Offset: 0x0078E024
		internal static SPShareCollection OldGetSharesBySharedObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb)
		{
			SPSharingStorage spsharingStorage = new SPSharingStorage(null);
			return spsharingStorage.GetSharesByObjectIdsAndSharingPrincipalIds(web, sharedObjectIds, sharingPrincipalIds, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138E4 RID: 80100 RVA: 0x0078FE48 File Offset: 0x0078E048
		internal static SPShareCollection OldGetSharesBySharedObjectsAndSharingPrincipalIds(SPWeb systemWeb, List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPSharingStorage spsharingStorage = new SPSharingStorage(null);
			return spsharingStorage.GetSharesByObjectsAndSharingPrincipalIds(systemWeb, sharedObjects, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
		}

		// Token: 0x060138E5 RID: 80101 RVA: 0x0078FE6C File Offset: 0x0078E06C
		internal SPShareCollection GetSPShareCollection(ISPShareableByLinkObject shareableObject, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
		{
			return this.GetShares(shareableObject, null, 0, querySettings);
		}

		// Token: 0x060138E6 RID: 80102 RVA: 0x0078FE8B File Offset: 0x0078E08B
		internal SPShareCollection GetSPShareCollection(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
		{
			return this.GetShares(shareableObject, shareKind, 0, querySettings);
		}

		// Token: 0x060138E7 RID: 80103 RVA: 0x0078FE98 File Offset: 0x0078E098
		internal SPShareCollection GetSPShareCollection(ISPShareableByLinkObject shareableObject, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
		{
			return this.GetShares(shareableObject, null, scopeToUserId, querySettings);
		}

		// Token: 0x060138E8 RID: 80104 RVA: 0x0078FEB7 File Offset: 0x0078E0B7
		internal SPShareCollection GetSPShareCollection(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
		{
			return this.GetShares(shareableObject, shareKind, scopeToUserId, querySettings);
		}

		// Token: 0x060138E9 RID: 80105 RVA: 0x0078FEC4 File Offset: 0x0078E0C4
		internal SPShareCollection GetSPShareCollectionByObjectId(SPWeb web, Guid shareableObjectUniqueId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings = SPShareCollectionQuerySettings.ActiveShares)
		{
			return this.GetSharesByObjectId(web, shareableObjectUniqueId, shareKind, scopeToUserId, querySettings);
		}

		// Token: 0x060138EA RID: 80106 RVA: 0x0078FED4 File Offset: 0x0078E0D4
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
			foreach (Principal principal in sharingPrincipals)
			{
				if (principal.PrincipalType == SPPrincipalType.SharePointGroup)
				{
					Guid guid;
					Guid guid2;
					SharingLinkKind sharingLinkKind;
					if (SPSharingGroupProvider.GetSharingLinkDetailsFromSPGroupName(principal.Name, out guid, out guid2, out sharingLinkKind) && (shareKind == null || shareKind == sharingLinkKind))
					{
						if (!list.Contains(guid))
						{
							list.Add(guid);
						}
						if (!list2.Contains(principal.Id))
						{
							list2.Add(principal.Id);
						}
					}
				}
				else
				{
					bool flag = false;
					Guid guid;
					Guid guid2;
					SharingLinkKind sharingLinkKind;
					if (SPShareByLinkHelper.GetLinkDetailsFromUserName(principal.Name, out guid, out guid2, out sharingLinkKind, out flag))
					{
						if (flag)
						{
							ULS.SendTraceTag(36574466U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareingManager.GetSharesBySharingPrincipals : Unable to include forms links in SPShareCollection.");
						}
						else if (shareKind == null || shareKind == sharingLinkKind)
						{
							if (!list.Contains(guid))
							{
								list.Add(guid);
							}
							if (!list2.Contains(principal.Id))
							{
								list2.Add(principal.Id);
							}
						}
					}
				}
			}
			SPWeb systemWeb = this.SystemWeb;
			return this.m_sharingStorage.GetSharesByObjectIdsAndSharingPrincipalIds(web, list, list2, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138EB RID: 80107 RVA: 0x00790074 File Offset: 0x0078E274
		internal SPShareCollection GetSharesBySharedObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPWeb systemWeb = this.SystemWeb;
			return this.m_sharingStorage.GetSharesByObjectIdsAndSharingPrincipalIds(web, sharedObjectIds, sharingPrincipalIds, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138EC RID: 80108 RVA: 0x007900A0 File Offset: 0x0078E2A0
		internal SPShareCollection GetSharesBySharedObjectsAndSharingPrincipalIds(List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPWeb systemWeb = this.SystemWeb;
			return this.m_sharingStorage.GetSharesByObjectsAndSharingPrincipalIds(systemWeb, sharedObjects, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
		}

		// Token: 0x060138ED RID: 80109 RVA: 0x007900C8 File Offset: 0x0078E2C8
		private static SPShareCollection OldGetShares(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			SPSharingStorage spsharingStorage = new SPSharingStorage(null);
			return spsharingStorage.GetShares(shareableObject, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138EE RID: 80110 RVA: 0x007900E8 File Offset: 0x0078E2E8
		private static SPShareCollection OldGetSharesByObjectId(SPWeb web, Guid shareableObjectUniqueId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			SPSharingStorage spsharingStorage = new SPSharingStorage(null);
			return spsharingStorage.GetSharesByObjectId(web, shareableObjectUniqueId, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138EF RID: 80111 RVA: 0x0079010C File Offset: 0x0078E30C
		private SPShareCollection GetShares(ISPShareableByLinkObject shareableObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPWeb systemWeb = this.SystemWeb;
			return this.m_sharingStorage.GetShares(shareableObject, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138F0 RID: 80112 RVA: 0x00790134 File Offset: 0x0078E334
		private SPShareCollection GetSharesByObjectId(SPWeb web, Guid shareableObjectUniqueId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPWeb systemWeb = this.SystemWeb;
			return this.m_sharingStorage.GetSharesByObjectId(web, shareableObjectUniqueId, shareKind, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x060138F1 RID: 80113 RVA: 0x0079015C File Offset: 0x0078E35C
		internal static SPShare OldGetSPShareById(ISPShareableByLinkObject shareableObject, Guid shareId, SPWeb systemWeb = null)
		{
			SPSharingStorage spsharingStorage = new SPSharingStorage(null);
			return spsharingStorage.GetShareById(shareableObject, shareId, systemWeb);
		}

		// Token: 0x060138F2 RID: 80114 RVA: 0x0079017C File Offset: 0x0078E37C
		internal static SPShare OldGetSPShareByAuthKey(ISPShareableByLinkObject shareableObject, string authKey, SPWeb systemWeb = null)
		{
			SPSharingStorage spsharingStorage = new SPSharingStorage(null);
			return spsharingStorage.GetShareByAuthKey(shareableObject, authKey, systemWeb);
		}

		// Token: 0x060138F3 RID: 80115 RVA: 0x0079019C File Offset: 0x0078E39C
		internal SPShare GetSPShareById(ISPShareableByLinkObject shareableObject, Guid shareId)
		{
			SPWeb systemWeb = this.SystemWeb;
			return this.m_sharingStorage.GetShareById(shareableObject, shareId, systemWeb);
		}

		// Token: 0x060138F4 RID: 80116 RVA: 0x007901C0 File Offset: 0x0078E3C0
		internal SPShare GetSPShareByAuthKey(ISPShareableByLinkObject shareableObject, string authKey)
		{
			SPWeb systemWeb = this.SystemWeb;
			return this.m_sharingStorage.GetShareByAuthKey(shareableObject, authKey, systemWeb);
		}

		// Token: 0x060138F5 RID: 80117 RVA: 0x007901E2 File Offset: 0x0078E3E2
		internal static SPShare OldCreateSPShare(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, DateTime? expiration)
		{
			return SPSharingManager.OldCreateSPShare(shareableObject, shareKind, null, null, expiration);
		}

		// Token: 0x060138F6 RID: 80118 RVA: 0x007901F0 File Offset: 0x0078E3F0
		internal static SPShare OldCreateSPShare(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, SPGroup group, SPRoleDefinition groupRoleDefinition, DateTime? expiration)
		{
			SPUser currentUser = shareableObject.Web.CurrentUser;
			SPShareSettings spshareSettings = new SPShareSettings(shareKind)
			{
				CurrentUser = currentUser,
				Group = group,
				RoleDefinition = groupRoleDefinition,
				ExpirationDateTime = expiration
			};
			return SPSharingManager.OldCreateSPShare(shareableObject, spshareSettings);
		}

		// Token: 0x060138F7 RID: 80119 RVA: 0x00790236 File Offset: 0x0078E436
		internal static SPShare OldCreateSPShare(ISPShareableByLinkObject shareableObject, SPShareSettings settings)
		{
			return SPSharingManager.CreateSPShare(shareableObject, settings, null);
		}

		// Token: 0x060138F8 RID: 80120 RVA: 0x00790240 File Offset: 0x0078E440
		internal SPShare CreateSPShare(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, DateTime? expiration)
		{
			return this.CreateSPShare(shareableObject, shareKind, null, null, expiration);
		}

		// Token: 0x060138F9 RID: 80121 RVA: 0x00790250 File Offset: 0x0078E450
		internal SPShare CreateSPShare(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, SPGroup group, SPRoleDefinition groupRoleDefinition, DateTime? expiration)
		{
			SPUser currentUser = shareableObject.Web.CurrentUser;
			SPShareSettings spshareSettings = new SPShareSettings(shareKind)
			{
				CurrentUser = currentUser,
				Group = group,
				RoleDefinition = groupRoleDefinition,
				ExpirationDateTime = expiration
			};
			return this.CreateSPShare(shareableObject, spshareSettings);
		}

		// Token: 0x060138FA RID: 80122 RVA: 0x00790298 File Offset: 0x0078E498
		internal SPShare CreateSPShare(ISPShareableByLinkObject shareableObject, SPShareSettings settings)
		{
			return SPSharingManager.CreateSPShare(shareableObject, settings, this);
		}

		// Token: 0x060138FB RID: 80123 RVA: 0x007902A4 File Offset: 0x0078E4A4
		internal static SPShare CreateSPShare(ISPShareableByLinkObject shareableObject, SPShareSettings settings, SPSharingManager sharingManager)
		{
			SPShare spshare;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateSPShare", TaggingUtilities.ReserveTag(19755019U), TaggingUtilities.ReserveTag(19755020U), TaggingUtilities.ReserveTag(19755021U), SPLogType.Engagement, null))
			{
				if (shareableObject == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755022U), "shareableObject cannot be null", null);
					throw new ArgumentNullException("shareableObject");
				}
				if (settings == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22057105U), "settings cannot be null", null);
					throw new ArgumentNullException("settings");
				}
				SPSharedObjectType objectType = SPSharingManager.GetObjectType(shareableObject);
				if (objectType == SPSharedObjectType.Unknown)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755023U), "sharedObject is not a supported shareable by link type", null);
					throw new ArgumentException("sharedObject is not a supported shareable by link type", "shareableObject");
				}
				ULS.SendTraceTag(19755024U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingManager::CreateSPShare - ObjectId:{0}, ObjectType:{1}, ShareKind:{2}, GroupId:{3}, RoleDefId:{4}, Expiration:{5}", new object[]
				{
					shareableObject.UniqueId.ToString(),
					objectType.ToString(),
					settings.ShareKind.ToString(),
					(settings.Group != null) ? settings.Group.ID : 0,
					(settings.RoleDefinition != null) ? settings.RoleDefinition.Id : 0,
					(settings.ExpirationDateTime != null) ? settings.ExpirationDateTime.ToString() : "N/A"
				});
				string text = string.Empty;
				bool flag = false;
				bool flag2 = (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView) && SPShareByLinkHelper.IsFolder(shareableObject.Item);
				bool flag3 = (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView) && SPShareByLinkHelper.AnonymousFileLinkUseLinkClaim();
				byte[] array = SPGuestSharingHandler.AcquireShareTokenAsBytes();
				text = SPShareTokenConverter.GetAuthKeyStringFromBytes(array);
				if (flag2 || flag3)
				{
					flag = true;
				}
				settings.AuthKey = text;
				settings.HasLinkClaim = flag;
				SPShareOperationPipeline spshareOperationPipeline = new SPShareOperationPipeline
				{
					Workspace = 
					{
						SharingManager = sharingManager,
						SharedObject = shareableObject,
						Settings = settings
					}
				};
				spshareOperationPipeline.Modules.Add(new SPShareObjectCreationModule());
				spshareOperationPipeline.Modules.Add(new SPSharingGroupProvider.SPSharingGroupCreationModule());
				spshareOperationPipeline.Modules.Add(new SPLinkClaimPrincipalProvider.SPLinkClaimPrincipalCreationModule());
				spshareOperationPipeline.Modules.Add(new SPSharePrincipalAclingModule(true));
				spshareOperationPipeline.Modules.Add(new SPShareObjectActivationModule());
				SPShareByLinkHelper.LogPerfTimeToULS("Start-CreateSPShare-Pipeline");
				if (!spshareOperationPipeline.Process())
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755025U), "Failure occured in pipeline while attempting to add the share.", null);
					ULS.SendTraceTag(19523019U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failure occured in pipeline while attempting to add the share.");
					spshare = null;
				}
				else
				{
					SPShareByLinkHelper.LogPerfTimeToULS("End-CreateSPShare-Pipeline");
					spreliabilityMonitor.Success(null);
					spshare = spshareOperationPipeline.Workspace.Share;
				}
			}
			return spshare;
		}

		// Token: 0x060138FC RID: 80124 RVA: 0x007905A4 File Offset: 0x0078E7A4
		internal static bool OldDeleteSPShare(SPShare share, bool retainExistingShareUsersAccess)
		{
			return SPSharingManager.DeleteSPShare(share, retainExistingShareUsersAccess, null);
		}

		// Token: 0x060138FD RID: 80125 RVA: 0x007905AE File Offset: 0x0078E7AE
		internal bool DeleteSPShare(SPShare share, bool retainExistingShareUsersAccess)
		{
			return SPSharingManager.DeleteSPShare(share, retainExistingShareUsersAccess, this);
		}

		// Token: 0x060138FE RID: 80126 RVA: 0x007905B8 File Offset: 0x0078E7B8
		internal static bool DeleteSPShare(SPShare share, bool retainExistingShareUsersAccess, SPSharingManager sharingManager)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DeleteSPShare", TaggingUtilities.ReserveTag(19755032U), TaggingUtilities.ReserveTag(19755033U), TaggingUtilities.ReserveTag(19755034U), SPLogType.Engagement, null))
			{
				if (share == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755035U), "share cannot be null", null);
					throw new ArgumentNullException("share");
				}
				ULS.SendTraceTag(19755036U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingManager::DeleteSPShare - ShareId:{0}, ObjectId:{1}, ShareKind:{2}, GroupId:{3}, RoleDefId:{4}", new object[]
				{
					share.Id.ToString(),
					share.ShareableObjectUniqueId.ToString(),
					share.ShareKind.ToString(),
					share.SharingGroupId,
					share.SharingGroupRoleDefinitionId
				});
				SPShareSettings spshareSettings = new SPShareSettings(share.ShareKind, share.Id)
				{
					AuthKey = share.AuthKey,
					Group = share.SharingGroup,
					RoleDefinition = share.SharingGroupRoleDefinition
				};
				SPShareOperationPipeline spshareOperationPipeline = new SPShareOperationPipeline
				{
					Workspace = 
					{
						SharingManager = sharingManager,
						Share = share,
						SharedObject = share.SharedObject,
						Settings = spshareSettings
					}
				};
				if (!SPKillSwitch.IsActivated(SPSharingManager.PreventRetainingSharingLinkGroupsOnLinkDeletionKillswitchId, "2/6/2018", "Sharing_PreventRetainingSharingLinkGroupsOnLinkDeletion") || !retainExistingShareUsersAccess)
				{
					spshareOperationPipeline.Modules.Add(new SPSharingGroupProvider.SPSharingGroupRemovalModule());
				}
				spshareOperationPipeline.Modules.Add(new SPLinkClaimPrincipalProvider.SPLinkClaimPrincipalRemovalModule());
				spshareOperationPipeline.Modules.Add(new SPShareObjectDeletionModule());
				SPShareByLinkHelper.LogPerfTimeToULS("Start-DeleteSPShare-Pipeline");
				if (!spshareOperationPipeline.Process())
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755037U), "Failure occured in pipeline while attempting to delete the share.", null);
					ULS.SendTraceTag(19523021U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failure occured in pipeline while attempting to delete the share.");
					flag = false;
				}
				else
				{
					share = null;
					SPShareByLinkHelper.LogPerfTimeToULS("End-DeleteSPShare-Pipeline");
					spreliabilityMonitor.Success(null);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060138FF RID: 80127 RVA: 0x007907E0 File Offset: 0x0078E9E0
		internal static bool OldUpdateSPShare(SPShare share, SPShareSettings settings)
		{
			return SPSharingManager.UpdateSPShare(share, settings, null);
		}

		// Token: 0x06013900 RID: 80128 RVA: 0x007907EA File Offset: 0x0078E9EA
		internal bool UpdateSPShare(SPShare share, SPShareSettings settings)
		{
			return SPSharingManager.UpdateSPShare(share, settings, this);
		}

		// Token: 0x06013901 RID: 80129 RVA: 0x007907F4 File Offset: 0x0078E9F4
		internal static bool UpdateSPShare(SPShare share, SPShareSettings settings, SPSharingManager sharingManager)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UpdateSPShare", TaggingUtilities.ReserveTag(19755038U), TaggingUtilities.ReserveTag(19755039U), TaggingUtilities.ReserveTag(19755040U), SPLogType.Engagement, null))
			{
				if (share == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755041U), "share cannot be null", null);
					throw new ArgumentNullException("share");
				}
				if (settings == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22057106U), "settings cannot be null", null);
					throw new ArgumentNullException("settings");
				}
				ULS.SendTraceTag(19755042U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingManager::UpdateSPShare - ShareId:{0}, ObjectId:{1}, ShareKind:{2}, GroupId:{3}, RoleDefId:{4}, Expiration: {5}", new object[]
				{
					share.Id.ToString(),
					share.ShareableObjectUniqueId.ToString(),
					share.ShareKind.ToString(),
					share.SharingGroupId,
					share.SharingGroupRoleDefinitionId,
					(share.ExpirationDateTime != null) ? share.ExpirationDateTime.ToString() : "N/A"
				});
				if (settings.ShareKind == SharingLinkKind.Flexible)
				{
					share.SharingGroupRoleDefinition = settings.RoleDefinition;
					share.AllowAnonymous = settings.AllowAnonymousAccess;
				}
				share.ExpirationDateTime = settings.ExpirationDateTime;
				SPShareOperationPipeline spshareOperationPipeline = new SPShareOperationPipeline
				{
					Workspace = 
					{
						SharingManager = sharingManager,
						Share = share,
						SharedObject = share.SharedObject,
						Settings = settings
					}
				};
				if ((share.ShareKind == SharingLinkKind.Flexible || share.ShareKind == SharingLinkKind.Direct) && !share.IsActive)
				{
					spshareOperationPipeline.Modules.Add(new SPSharingGroupProvider.SPSharingGroupRemovalModule());
					spshareOperationPipeline.Modules.Add(new SPLinkClaimPrincipalProvider.SPLinkClaimPrincipalRemovalModule());
					spshareOperationPipeline.Modules.Add(new SPShareObjectDeletionModule());
				}
				else
				{
					spshareOperationPipeline.Modules.Add(new SPSharingGroupProvider.SPSharingGroupCreationModule());
					spshareOperationPipeline.Modules.Add(new SPLinkClaimPrincipalProvider.SPLinkClaimPrincipalCreationModule());
					spshareOperationPipeline.Modules.Add(new SPSharePrincipalAclingModule(false));
					spshareOperationPipeline.Modules.Add(new SPShareObjectUpdateModule());
				}
				SPShareByLinkHelper.LogPerfTimeToULS("Start-UpdateSPShare-Pipeline");
				if (!spshareOperationPipeline.Process())
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755043U), "Failure occured in pipeline while attempting to update the share.", null);
					ULS.SendTraceTag(19523022U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failure occured in pipeline while attempting to update the share.");
					flag = false;
				}
				else
				{
					SPShareByLinkHelper.LogPerfTimeToULS("End-UpdateSPShare-Pipeline");
					spreliabilityMonitor.Success(null);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06013902 RID: 80130 RVA: 0x00790AA0 File Offset: 0x0078ECA0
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

		// Token: 0x06013903 RID: 80131 RVA: 0x00790AB8 File Offset: 0x0078ECB8
		internal static SharingLinkInfo GetSharingLinkInfoFromSPShare(SPShare share, bool populateUrl = false, bool populateInvitees = false)
		{
			bool flag = SPKillSwitch.IsActivated(SPShare.ReducePrincipalLookupsKillswitchId, "3/7/2018", "Sharing_ReducePrincipalLookups");
			if (share != null)
			{
				SharingLinkInfo sharingLinkInfo = new SharingLinkInfo(share.ShareKind, new Guid?(share.Id))
				{
					ExpirationDateTime = share.ExpirationDateTime,
					ExpirationModifiedDate = share.ExpirationModifiedDateTime,
					Url = "",
					IsActive = share.IsActive,
					AllowsAnonymousAccess = share.AllowAnonymous,
					IsEditLink = share.ProvidesEditAccess,
					IsReviewLink = share.ProvidesReviewAccess,
					IsFormsLink = false,
					RestrictedShareMembership = share.RestrictShareMembership,
					RequiresPassword = share.RequiresPassword,
					HasExternalGuestInvitees = share.HasExternalGuestInvitees,
					CreatedBy = ((share.CreatedBy != null) ? new Principal(share.CreatedBy) : null),
					LastModifiedBy = ((share.LastModifiedBy != null) ? new Principal(share.LastModifiedBy) : null),
					CreatedDate = share.CreatedDate,
					LastModifiedDate = share.LastModifiedDate
				};
				if (flag || share.SharingGroupId <= 0)
				{
					SPGroup sharingGroup = share.SharingGroup;
					sharingLinkInfo.SharingGroupId = ((sharingGroup != null) ? sharingGroup.ID : 0);
				}
				else
				{
					sharingLinkInfo.SharingGroupId = share.SharingGroupId;
				}
				if (share.AllowAnonymous)
				{
					DateTime dateTime;
					SPShareByLinkHelper.ValidateAnonymousLinkExpiration(share.Site.SiteSubscription, share.ExpirationDateTime, share.ExpirationModifiedDateTime, out dateTime);
					sharingLinkInfo.ExpirationDateTime = new DateTime?(dateTime);
				}
				if (populateUrl)
				{
					Uri sharingLinkUri = SPLinkUriBuilder.GetSharingLinkUri(share);
					sharingLinkInfo.Url = sharingLinkUri.AbsoluteUri;
				}
				if (populateInvitees)
				{
					sharingLinkInfo.Invitations = new List<LinkInvitation>();
					foreach (Invitee invitee in share.Invitees)
					{
						SPUser spuser = null;
						Principal principal = null;
						Principal principal2 = null;
						if (flag)
						{
							switch (invitee.Type)
							{
							case InviteeType.UserInvitee:
							{
								UserInvitee userInvitee = invitee as UserInvitee;
								SPUser byIDNoThrow = share.Web.SiteUsers.GetByIDNoThrow(userInvitee.PrincipalId);
								if (byIDNoThrow != null && !byIDNoThrow.IsHiddenInUI)
								{
									principal = ((byIDNoThrow != null) ? new Principal(byIDNoThrow) : null);
								}
								break;
							}
							case InviteeType.GroupInvitee:
							{
								GroupInvitee groupInvitee = invitee as GroupInvitee;
								SPUser byIDNoThrow2 = share.Web.SiteUsers.GetByIDNoThrow(groupInvitee.PrincipalId);
								principal = ((byIDNoThrow2 != null) ? new Principal(byIDNoThrow2) : null);
								break;
							}
							case InviteeType.EmailInvitee:
							{
								EmailInvitee emailInvitee = invitee as EmailInvitee;
								if (SPKillSwitch.IsActivated(SPSharingManager.PreventEmailInviteeFromBecomingUserPrincipalInResponseInviteesKillswitchId, "2/18/2018", "Sharing_PreventEmailInviteeFromBecomingUserPrincipalInResponseInvitees"))
								{
									SPUser spuser2 = null;
									try
									{
										spuser2 = share.Web.SiteUsers.GetByEmailCore(emailInvitee.EmailAddress, true);
									}
									catch (Exception)
									{
										spuser2 = null;
									}
									principal = ((spuser2 != null) ? new Principal(spuser2) : new Principal(emailInvitee));
								}
								else
								{
									principal = new Principal(emailInvitee);
								}
								break;
							}
							}
							spuser = share.Web.SiteUsers.GetByIDNoThrow(invitee.InvitedBy);
						}
						else
						{
							switch (invitee.Type)
							{
							case InviteeType.UserInvitee:
							case InviteeType.GroupInvitee:
							{
								SPUser userFromInvitee = share.GetUserFromInvitee(invitee);
								if (userFromInvitee != null && !userFromInvitee.IsHiddenInUI)
								{
									principal = ((userFromInvitee != null) ? new Principal(userFromInvitee) : null);
								}
								break;
							}
							case InviteeType.EmailInvitee:
							{
								EmailInvitee emailInvitee2 = invitee as EmailInvitee;
								principal = new Principal(emailInvitee2);
								break;
							}
							}
							share.TryGetShareUserWithCache(invitee.InvitedBy, out spuser);
						}
						if (spuser != null && !spuser.IsHiddenInUI)
						{
							principal2 = new Principal(spuser);
						}
						string text = ((invitee.InvitedOn != null) ? invitee.InvitedOn.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture) : string.Empty);
						LinkInvitation linkInvitation = new LinkInvitation
						{
							Invitee = principal,
							InvitedBy = principal2,
							InvitedOn = text
						};
						sharingLinkInfo.Invitations.Add(linkInvitation);
					}
				}
				return sharingLinkInfo;
			}
			return null;
		}

		// Token: 0x06013904 RID: 80132 RVA: 0x00790F02 File Offset: 0x0078F102
		internal static List<SharingLinkInfo> GetSharingLinkInfoFromSPShareCollection(SPShareCollection shareCollection)
		{
			if (shareCollection != null)
			{
				return shareCollection.Select<SPShare, SharingLinkInfo>((SPShare share) => SPSharingManager.GetSharingLinkInfoFromSPShare(share, false, false)).ToList<SharingLinkInfo>();
			}
			return null;
		}

		// Token: 0x0400CC23 RID: 52259
		private SPWeb m_systemWeb;

		// Token: 0x0400CC24 RID: 52260
		private SPSharingStorage m_sharingStorage;

		// Token: 0x0400CC25 RID: 52261
		private Dictionary<int, SPUser> m_userCache;

		// Token: 0x0400CC26 RID: 52262
		internal static readonly Guid PreventRetainingSharingLinkGroupsOnLinkDeletionKillswitchId = new Guid("54D64E0F-E99C-40A3-9F91-186C1097833D");

		// Token: 0x0400CC27 RID: 52263
		private static readonly Guid PreventEmailInviteeFromBecomingUserPrincipalInResponseInviteesKillswitchId = new Guid("07C490BF-7AF4-429F-9A51-7AEC2E5AE126");

		// Token: 0x0400CC28 RID: 52264
		internal static readonly Guid DeepReferenceStorageManagerKillswitchId = new Guid("FB84C133-8FA2-4420-9A12-79C69B6260D8");
	}
}
