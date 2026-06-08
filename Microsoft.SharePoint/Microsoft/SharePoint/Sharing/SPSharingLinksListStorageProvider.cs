using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ED4 RID: 7892
	internal sealed class SPSharingLinksListStorageProvider : SPListSharingStorageProvider
	{
		// Token: 0x17005EBB RID: 24251
		// (get) Token: 0x060138B5 RID: 80053 RVA: 0x0078E208 File Offset: 0x0078C408
		private bool UseListStorage
		{
			get
			{
				if (this.useListStorage == null)
				{
					this.useListStorage = new bool?(true);
				}
				return this.useListStorage ?? true;
			}
		}

		// Token: 0x17005EBC RID: 24252
		// (get) Token: 0x060138B6 RID: 80054 RVA: 0x0078E247 File Offset: 0x0078C447
		internal override string Name
		{
			get
			{
				return "SPSharingLinksListStorageProvider";
			}
		}

		// Token: 0x17005EBD RID: 24253
		// (get) Token: 0x060138B7 RID: 80055 RVA: 0x0078E24E File Offset: 0x0078C44E
		internal override bool EnabledForCreateOrUpdate
		{
			get
			{
				return this.UseListStorage;
			}
		}

		// Token: 0x17005EBE RID: 24254
		// (get) Token: 0x060138B8 RID: 80056 RVA: 0x0078E256 File Offset: 0x0078C456
		internal override bool EnabledForDelete
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005EBF RID: 24255
		// (get) Token: 0x060138B9 RID: 80057 RVA: 0x0078E259 File Offset: 0x0078C459
		internal override bool EnabledForRead
		{
			get
			{
				return this.UseListStorage;
			}
		}

		// Token: 0x060138BA RID: 80058 RVA: 0x0078E261 File Offset: 0x0078C461
		internal SPSharingLinksListStorageProvider(SPSharingManager sharingManager)
			: base(sharingManager)
		{
		}

		// Token: 0x060138BB RID: 80059 RVA: 0x0078E2AC File Offset: 0x0078C4AC
		internal override SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			if (sharedObject == null)
			{
				throw new ArgumentNullException("sharedObject");
			}
			SPWeb spweb = ((systemWeb != null) ? systemWeb : sharedObject.Web);
			SPShareCollection shares = new SPShareCollection();
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				shares = this.GetSharesInternal(sharedObject, shareKind, scopeToUserId, querySettings);
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(spweb, false, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(spweb, false, getLinksListCallback);
			}
			return shares;
		}

		// Token: 0x060138BC RID: 80060 RVA: 0x0078E368 File Offset: 0x0078C568
		private SPShareCollection GetSharesInternal(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPShareCollection spshareCollection = new SPShareCollection();
			if (this.sharingLinksList != null)
			{
				try
				{
					List<InternalSharingLinkInfo> list = null;
					SPListItem splistItem;
					if (this.sharingLinksList.TryGetSharingLinksItem(sharedObject.UniqueId, out splistItem))
					{
						list = this.sharingLinksList.GetAvailableSharingLinks(splistItem);
						if (list.Any<InternalSharingLinkInfo>((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded) && this.sharingLinksList.SetSharingLinksItem(splistItem, sharedObject.UniqueId, list))
						{
							foreach (InternalSharingLinkInfo internalSharingLinkInfo in list.Where<InternalSharingLinkInfo>((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded))
							{
								internalSharingLinkInfo.ShareIdIsRecorded = true;
							}
						}
						if (shareKind != null)
						{
							list = this.sharingLinksList.FilterAvailableSharingLinks(list, shareKind.Value);
						}
					}
					if (list != null)
					{
						foreach (InternalSharingLinkInfo internalSharingLinkInfo2 in list)
						{
							SPShare spshareFromInternalSharingLinkInfo = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(sharedObject, internalSharingLinkInfo2, this.SharingManager);
							if (spshareFromInternalSharingLinkInfo != null && ((spshareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.ActiveShares)) || (!spshareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.InactiveShares))) && (scopeToUserId == 0 || internalSharingLinkInfo2.CreatedById == scopeToUserId))
							{
								spshareCollection.Add(spshareFromInternalSharingLinkInfo);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20231575U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetShares : Failed to retrieve shares from sharing list for object ID: {0}, link type: {1}, {2}", new object[]
					{
						sharedObject.UniqueId,
						(shareKind == null) ? "All" : shareKind.ToString(),
						ex
					});
					throw;
				}
			}
			return spshareCollection;
		}

		// Token: 0x060138BD RID: 80061 RVA: 0x0078E5D0 File Offset: 0x0078C7D0
		internal override SPShareCollection GetSharesByObjectId(SPWeb web, Guid sharedObjectId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPShareCollection shares = new SPShareCollection();
			SPWeb spweb = ((systemWeb != null) ? systemWeb : web);
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				shares = this.GetSharesByObjectIdInternal(web, sharedObjectId, shareKind, scopeToUserId, querySettings);
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(spweb, false, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(spweb, false, getLinksListCallback);
			}
			return shares;
		}

		// Token: 0x060138BE RID: 80062 RVA: 0x0078E690 File Offset: 0x0078C890
		private SPShareCollection GetSharesByObjectIdInternal(SPWeb web, Guid sharedObjectId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPShareCollection spshareCollection = new SPShareCollection();
			if (this.sharingLinksList != null)
			{
				try
				{
					List<InternalSharingLinkInfo> list = null;
					SPListItem splistItem;
					if (this.sharingLinksList.TryGetSharingLinksItem(sharedObjectId, out splistItem))
					{
						list = this.sharingLinksList.GetAvailableSharingLinks(splistItem);
						if (list.Any<InternalSharingLinkInfo>((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded) && this.sharingLinksList.SetSharingLinksItem(splistItem, sharedObjectId, list))
						{
							foreach (InternalSharingLinkInfo internalSharingLinkInfo in list.Where<InternalSharingLinkInfo>((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded))
							{
								internalSharingLinkInfo.ShareIdIsRecorded = true;
							}
						}
						if (shareKind != null)
						{
							list = this.sharingLinksList.FilterAvailableSharingLinks(list, shareKind.Value);
						}
					}
					if (list != null)
					{
						foreach (InternalSharingLinkInfo internalSharingLinkInfo2 in list)
						{
							SPShare spshareFromInternalSharingLinkInfo = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(web, sharedObjectId, internalSharingLinkInfo2, this.SharingManager);
							if (spshareFromInternalSharingLinkInfo != null && ((spshareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.ActiveShares)) || (!spshareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.InactiveShares))) && (shareKind == null || internalSharingLinkInfo2.LinkKind == shareKind) && (scopeToUserId == 0 || internalSharingLinkInfo2.CreatedById == scopeToUserId))
							{
								spshareCollection.Add(spshareFromInternalSharingLinkInfo);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20231576U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetSharesByObjectId : Failed to retrieve shares from sharing list for object ID: {0}, link type: {1}, {2}", new object[]
					{
						sharedObjectId,
						(shareKind == null) ? "All" : shareKind.ToString(),
						ex
					});
					throw;
				}
			}
			return spshareCollection;
		}

		// Token: 0x060138BF RID: 80063 RVA: 0x0078E924 File Offset: 0x0078CB24
		internal override SPShareCollection GetSharesByObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (sharedObjectIds == null)
			{
				throw new ArgumentNullException("sharedObjectIds");
			}
			SPShareCollection shares = new SPShareCollection();
			SPWeb spweb = ((systemWeb != null) ? systemWeb : web);
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				shares = this.GetSharesByObjectIdsAndSharingPrincipalIdsInternal(web, sharedObjectIds, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(spweb, false, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(spweb, false, getLinksListCallback);
			}
			return shares;
		}

		// Token: 0x060138C0 RID: 80064 RVA: 0x0078EA00 File Offset: 0x0078CC00
		private SPShareCollection GetSharesByObjectIdsAndSharingPrincipalIdsInternal(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPShareCollection spshareCollection = new SPShareCollection();
			if (this.sharingLinksList != null)
			{
				try
				{
					SPListItemCollection splistItemCollection;
					if (this.sharingLinksList.TryGetSharingLinksItems(sharedObjectIds, out splistItemCollection))
					{
						foreach (object obj in splistItemCollection)
						{
							SPListItem splistItem = (SPListItem)obj;
							Guid sharedDocumentId = this.sharingLinksList.GetSharedDocumentId(splistItem);
							List<InternalSharingLinkInfo> list = this.sharingLinksList.GetAvailableSharingLinks(splistItem);
							if (list.Any<InternalSharingLinkInfo>((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded) && this.sharingLinksList.SetSharingLinksItem(splistItem, sharedDocumentId, list))
							{
								foreach (InternalSharingLinkInfo internalSharingLinkInfo in list.Where<InternalSharingLinkInfo>((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded))
								{
									internalSharingLinkInfo.ShareIdIsRecorded = true;
								}
							}
							if (shareKind != null)
							{
								list = this.sharingLinksList.FilterAvailableSharingLinks(list, shareKind.Value);
							}
							if (list != null)
							{
								foreach (InternalSharingLinkInfo internalSharingLinkInfo2 in list)
								{
									SPShare spshareFromInternalSharingLinkInfo = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(web, sharedDocumentId, internalSharingLinkInfo2, this.SharingManager);
									if (spshareFromInternalSharingLinkInfo != null && ((spshareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.ActiveShares)) || (!spshareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.InactiveShares))) && (shareKind == null || internalSharingLinkInfo2.LinkKind == shareKind) && (scopeToUserId == 0 || internalSharingLinkInfo2.CreatedById == scopeToUserId) && (sharingPrincipalIds == null || (sharingPrincipalIds.Count > 0 && (sharingPrincipalIds.Contains(spshareFromInternalSharingLinkInfo.SharingGroupId) || sharingPrincipalIds.Contains(spshareFromInternalSharingLinkInfo.GuestPrincipalId)))))
									{
										spshareCollection.Add(spshareFromInternalSharingLinkInfo);
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23208132U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetSharesByObjectAndSharingPrincipalIds : Failed to retrieve shares from sharing list for object IDs: {0}, link type: {1}, {2}", new object[]
					{
						sharedObjectIds,
						(shareKind == null) ? "All" : shareKind.ToString(),
						ex
					});
					throw;
				}
			}
			return spshareCollection;
		}

		// Token: 0x060138C1 RID: 80065 RVA: 0x0078ED24 File Offset: 0x0078CF24
		internal override SPShareCollection GetSharesByObjectsAndSharingPrincipalIds(SPWeb systemWeb, List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			if (systemWeb == null)
			{
				throw new ArgumentNullException("systemWeb");
			}
			if (sharedObjects == null)
			{
				throw new ArgumentNullException("sharedObjects");
			}
			SPShareCollection shares = new SPShareCollection();
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				shares = this.GetSharesByObjectsAndSharingPrincipalIdsInternal(sharedObjects, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(systemWeb, false, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(systemWeb, false, getLinksListCallback);
			}
			return shares;
		}

		// Token: 0x060138C2 RID: 80066 RVA: 0x0078EE08 File Offset: 0x0078D008
		private SPShareCollection GetSharesByObjectsAndSharingPrincipalIdsInternal(List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPShareCollection spshareCollection = new SPShareCollection();
			List<Guid> list = sharedObjects.Select<ISPShareableByLinkObject, Guid>((ISPShareableByLinkObject o) => o.UniqueId).ToList<Guid>();
			if (this.sharingLinksList != null)
			{
				try
				{
					SPListItemCollection splistItemCollection;
					if (this.sharingLinksList.TryGetSharingLinksItems(list, out splistItemCollection))
					{
						foreach (object obj in splistItemCollection)
						{
							SPListItem splistItem = (SPListItem)obj;
							Guid sharedObjectId = this.sharingLinksList.GetSharedDocumentId(splistItem);
							ISPShareableByLinkObject ispshareableByLinkObject = sharedObjects.Find((ISPShareableByLinkObject o) => o.UniqueId == sharedObjectId);
							List<InternalSharingLinkInfo> list2 = this.sharingLinksList.GetAvailableSharingLinks(splistItem);
							if (list2.Any<InternalSharingLinkInfo>((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded) && this.sharingLinksList.SetSharingLinksItem(splistItem, sharedObjectId, list2))
							{
								foreach (InternalSharingLinkInfo internalSharingLinkInfo in list2.Where<InternalSharingLinkInfo>((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded))
								{
									internalSharingLinkInfo.ShareIdIsRecorded = true;
								}
							}
							if (shareKind != null)
							{
								list2 = this.sharingLinksList.FilterAvailableSharingLinks(list2, shareKind.Value);
							}
							if (list2 != null)
							{
								foreach (InternalSharingLinkInfo internalSharingLinkInfo2 in list2)
								{
									SPShare spshareFromInternalSharingLinkInfo = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(ispshareableByLinkObject, internalSharingLinkInfo2, this.SharingManager);
									if (spshareFromInternalSharingLinkInfo != null && ((spshareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.ActiveShares)) || (!spshareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.InactiveShares))) && (shareKind == null || internalSharingLinkInfo2.LinkKind == shareKind) && (scopeToUserId == 0 || internalSharingLinkInfo2.CreatedById == scopeToUserId) && (sharingPrincipalIds == null || (sharingPrincipalIds.Count > 0 && (sharingPrincipalIds.Contains(spshareFromInternalSharingLinkInfo.SharingGroupId) || sharingPrincipalIds.Contains(spshareFromInternalSharingLinkInfo.GuestPrincipalId)))))
									{
										spshareCollection.Add(spshareFromInternalSharingLinkInfo);
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23208133U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetSharesByObjectAndSharingPrincipalIds : Failed to retrieve shares from sharing list for object IDs: {0}, link type: {1}, {2}", new object[]
					{
						list,
						(shareKind == null) ? "All" : shareKind.ToString(),
						ex
					});
					throw;
				}
			}
			return spshareCollection;
		}

		// Token: 0x060138C3 RID: 80067 RVA: 0x0078F168 File Offset: 0x0078D368
		internal override SPShare GetShareById(ISPShareableByLinkObject sharedObject, Guid shareId, SPWeb systemWeb = null)
		{
			if (sharedObject == null)
			{
				throw new ArgumentNullException("sharedObject");
			}
			SPWeb spweb = ((systemWeb != null) ? systemWeb : sharedObject.Web);
			SPShare share = null;
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				share = this.GetShareByIdInternal(sharedObject, shareId);
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(spweb, false, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(spweb, false, getLinksListCallback);
			}
			return share;
		}

		// Token: 0x060138C4 RID: 80068 RVA: 0x0078F1F8 File Offset: 0x0078D3F8
		private SPShare GetShareByIdInternal(ISPShareableByLinkObject sharedObject, Guid shareId)
		{
			SPShare spshare = null;
			if (this.sharingLinksList != null)
			{
				try
				{
					List<InternalSharingLinkInfo> list = null;
					SPListItem splistItem;
					if (this.sharingLinksList.TryGetSharingLinksItem(sharedObject.UniqueId, out splistItem))
					{
						list = this.sharingLinksList.GetAvailableSharingLinks(splistItem);
					}
					if (list != null)
					{
						foreach (InternalSharingLinkInfo internalSharingLinkInfo in list)
						{
							if (internalSharingLinkInfo.ShareId == shareId)
							{
								spshare = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(sharedObject, internalSharingLinkInfo, this.SharingManager);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20231577U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetShareById : Failed to retrieve share from sharing list for object ID: {0}, link ID: {1}, {2}", new object[] { sharedObject.UniqueId, shareId, ex });
					throw;
				}
			}
			return spshare;
		}

		// Token: 0x060138C5 RID: 80069 RVA: 0x0078F30C File Offset: 0x0078D50C
		internal override SPShare GetShareByAuthKey(ISPShareableByLinkObject sharedObject, string authKey, SPWeb systemWeb = null)
		{
			if (sharedObject == null)
			{
				throw new ArgumentNullException("sharedObject");
			}
			SPWeb spweb = ((systemWeb != null) ? systemWeb : sharedObject.Web);
			SPShare share = null;
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				share = this.GetShareByAuthKeyInternal(sharedObject, authKey);
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(spweb, false, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(spweb, false, getLinksListCallback);
			}
			return share;
		}

		// Token: 0x060138C6 RID: 80070 RVA: 0x0078F39C File Offset: 0x0078D59C
		private SPShare GetShareByAuthKeyInternal(ISPShareableByLinkObject sharedObject, string authKey)
		{
			SPShare spshare = null;
			if (this.sharingLinksList != null)
			{
				try
				{
					List<InternalSharingLinkInfo> list = null;
					SPListItem splistItem;
					if (this.sharingLinksList.TryGetSharingLinksItem(sharedObject.UniqueId, out splistItem))
					{
						list = this.sharingLinksList.GetAvailableSharingLinks(splistItem);
					}
					if (list != null)
					{
						foreach (InternalSharingLinkInfo internalSharingLinkInfo in list)
						{
							if (internalSharingLinkInfo.AuthKey == authKey)
							{
								spshare = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(sharedObject, internalSharingLinkInfo, this.SharingManager);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20231578U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetShareByAuthKey : Failed to retrieve share from sharing list for object ID: {0}, {1}", new object[] { sharedObject.UniqueId, ex });
					throw;
				}
			}
			return spshare;
		}

		// Token: 0x060138C7 RID: 80071 RVA: 0x0078F4E0 File Offset: 0x0078D6E0
		internal override bool TryAddShare(SPShare share, SPWeb systemWeb = null)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			SPWeb webToUseForListAccess = ((systemWeb != null) ? systemWeb : share.Web);
			bool updateStorageSuccessful = false;
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				if (sharingLinksList != null)
				{
					updateStorageSuccessful = this.TryAddShareInternal(share);
					return;
				}
				ULS.SendTraceTag(20231579U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksListStorageProvider.TryAddShare : Failed to open or provision sharing list for web ID: {0}", new object[] { webToUseForListAccess.ID });
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(webToUseForListAccess, true, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(webToUseForListAccess, true, getLinksListCallback);
			}
			return updateStorageSuccessful;
		}

		// Token: 0x060138C8 RID: 80072 RVA: 0x0078F578 File Offset: 0x0078D778
		private bool TryAddShareInternal(SPShare share)
		{
			bool flag = false;
			ISPShareableByLinkObject sharedObject = share.SharedObject;
			try
			{
				InternalSharingLinkInfo internalSharingLinkInfoFromSPShare = SPListSharingStorageProvider.GetInternalSharingLinkInfoFromSPShare(share);
				if (internalSharingLinkInfoFromSPShare != null)
				{
					if (share.IsActive)
					{
						flag = this.sharingLinksList.EnableSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare);
					}
					else if (share.IsDeleted)
					{
						flag = this.sharingLinksList.DeleteSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare);
					}
					else
					{
						flag = this.sharingLinksList.UpdateSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231580U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.TryAddShare : Failed to save share into sharing list for object ID: {0}, link Id: {1}, {2}", new object[] { sharedObject.UniqueId, share.Id, ex });
			}
			return flag;
		}

		// Token: 0x060138C9 RID: 80073 RVA: 0x0078F66C File Offset: 0x0078D86C
		internal override bool TryDeleteShare(SPShare share, SPWeb systemWeb = null)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			SPWeb spweb = ((systemWeb != null) ? systemWeb : share.Web);
			bool updateStorageSuccessful = false;
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				if (sharingLinksList != null)
				{
					updateStorageSuccessful = this.TryDeleteShareInternal(share);
					return;
				}
				updateStorageSuccessful = true;
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(spweb, true, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(spweb, true, getLinksListCallback);
			}
			return updateStorageSuccessful;
		}

		// Token: 0x060138CA RID: 80074 RVA: 0x0078F6F8 File Offset: 0x0078D8F8
		private bool TryDeleteShareInternal(SPShare share)
		{
			bool flag = false;
			ISPShareableByLinkObject sharedObject = share.SharedObject;
			try
			{
				InternalSharingLinkInfo internalSharingLinkInfoFromSPShare = SPListSharingStorageProvider.GetInternalSharingLinkInfoFromSPShare(share);
				if (internalSharingLinkInfoFromSPShare != null)
				{
					SPListItem splistItem = null;
					if (this.sharingLinksList.TryGetSharingLinksItem(share.ShareableObjectUniqueId, out splistItem) && splistItem != null)
					{
						List<InternalSharingLinkInfo> availableSharingLinks = this.sharingLinksList.GetAvailableSharingLinks(splistItem);
						InternalSharingLinkInfo internalSharingLinkInfo = null;
						if (availableSharingLinks != null)
						{
							foreach (InternalSharingLinkInfo internalSharingLinkInfo2 in availableSharingLinks)
							{
								if (internalSharingLinkInfo2.LinkKind == internalSharingLinkInfoFromSPShare.LinkKind && (internalSharingLinkInfo2.ShareId == internalSharingLinkInfoFromSPShare.ShareId || internalSharingLinkInfo2.ShareId == Guid.Empty))
								{
									internalSharingLinkInfo = internalSharingLinkInfo2;
									break;
								}
							}
						}
						if (internalSharingLinkInfo != null)
						{
							availableSharingLinks.Remove(internalSharingLinkInfo);
							if (share.ShareKind != SharingLinkKind.Flexible && share.ShareKind != SharingLinkKind.Direct && share.ShareKind != SharingLinkKind.Uninitialized)
							{
								availableSharingLinks.Add(internalSharingLinkInfoFromSPShare);
							}
							flag = this.sharingLinksList.SetSharingLinksItem(splistItem, share.ShareableObjectUniqueId, availableSharingLinks);
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231581U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.TryDeleteShare : Failed to save share into sharing list for object ID: {0}, link Id: {1}, {2}", new object[] { sharedObject.UniqueId, share.Id, ex });
			}
			return flag;
		}

		// Token: 0x060138CB RID: 80075 RVA: 0x0078F8D4 File Offset: 0x0078DAD4
		internal override bool TryUpdateShare(SPShare share, SPWeb systemWeb = null)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			SPWeb webToUseForListAccess = ((systemWeb != null) ? systemWeb : share.Web);
			bool updateStorageSuccessful = false;
			SPSharingLinksList.GetLinksListCallback getLinksListCallback = delegate(SPSharingLinksList sharingLinksList)
			{
				if (sharingLinksList != null)
				{
					updateStorageSuccessful = this.TryUpdateShareInternal(share);
					return;
				}
				ULS.SendTraceTag(20231582U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksListStorageProvider.TryUpdateShare : Failed to open or provision sharing list for web ID: {0}", new object[] { webToUseForListAccess.ID });
			};
			if (SPKillSwitch.IsActivated(SPSharingLinksListStorageProvider.ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
			{
				SPSharingLinksList.GetSharingLinksList(webToUseForListAccess, true, getLinksListCallback);
			}
			else
			{
				this.DoActionsWithSharingLinksList(webToUseForListAccess, true, getLinksListCallback);
			}
			return updateStorageSuccessful;
		}

		// Token: 0x060138CC RID: 80076 RVA: 0x0078F96C File Offset: 0x0078DB6C
		private bool TryUpdateShareInternal(SPShare share)
		{
			bool flag = false;
			ISPShareableByLinkObject sharedObject = share.SharedObject;
			try
			{
				InternalSharingLinkInfo internalSharingLinkInfoFromSPShare = SPListSharingStorageProvider.GetInternalSharingLinkInfoFromSPShare(share);
				if (internalSharingLinkInfoFromSPShare != null)
				{
					if (share.IsActive)
					{
						flag = this.sharingLinksList.EnableSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare);
					}
					else if (share.IsDeleted)
					{
						flag = this.sharingLinksList.DeleteSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare);
					}
					else
					{
						flag = this.sharingLinksList.UpdateSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231583U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.TryUpdateShare : Failed to save share into sharing list for object ID: {0}, link Id: {1}, {2}", new object[] { sharedObject.UniqueId, share.Id, ex });
			}
			return flag;
		}

		// Token: 0x060138CD RID: 80077 RVA: 0x0078FAE8 File Offset: 0x0078DCE8
		private void DoActionsWithSharingLinksList(SPWeb web, bool createIfAbsent, SPSharingLinksList.GetLinksListCallback linksListCallback)
		{
			bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
			try
			{
				web.AllowUnsafeUpdates = true;
				if (this.sharingLinksList == null)
				{
					SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite systemSite, SPWeb systemWeb)
					{
						try
						{
							this.sharingLinksList = new SPSharingLinksList(systemWeb, createIfAbsent);
							if (this.sharingLinksList == null)
							{
								ULS.SendTraceTag(36574434U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::GetSharingLinksList - Failed to open the sharing links list. Web URL: {0}", new object[] { systemWeb.Url });
							}
						}
						catch (Exception)
						{
							ULS.SendTraceTag(36574435U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::GetSharingLinksList - List has not yet been created. Web URL: {0}", new object[] { systemWeb.Url });
						}
						linksListCallback(this.sharingLinksList);
					});
				}
				else
				{
					ULS.SendTraceTag(36574464U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Saved a call to populate sharing links list from SQL");
					linksListCallback(this.sharingLinksList);
				}
			}
			finally
			{
				web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}

		// Token: 0x0400CC10 RID: 52240
		private static readonly Guid ChangeSharingLinksListDelegateExecutionKillswitchId = new Guid("BA86ABBD-0BFA-4937-97DF-9998E5765BEA");

		// Token: 0x0400CC11 RID: 52241
		private bool? useListStorage = null;

		// Token: 0x0400CC12 RID: 52242
		private SPSharingLinksList sharingLinksList;
	}
}
