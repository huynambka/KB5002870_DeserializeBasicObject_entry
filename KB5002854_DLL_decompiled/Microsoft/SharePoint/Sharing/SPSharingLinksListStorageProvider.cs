using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing;

internal sealed class SPSharingLinksListStorageProvider : SPListSharingStorageProvider
{
	private static readonly Guid ChangeSharingLinksListDelegateExecutionKillswitchId = new Guid("BA86ABBD-0BFA-4937-97DF-9998E5765BEA");

	private bool? useListStorage = null;

	private SPSharingLinksList sharingLinksList;

	private bool UseListStorage
	{
		get
		{
			if (!useListStorage.HasValue)
			{
				useListStorage = true;
			}
			return useListStorage ?? true;
		}
	}

	internal override string Name => "SPSharingLinksListStorageProvider";

	internal override bool EnabledForCreateOrUpdate => UseListStorage;

	internal override bool EnabledForDelete => true;

	internal override bool EnabledForRead => UseListStorage;

	internal SPSharingLinksListStorageProvider(SPSharingManager sharingManager)
		: base(sharingManager)
	{
	}

	internal override SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		if (sharedObject == null)
		{
			throw new ArgumentNullException("sharedObject");
		}
		SPWeb web = ((systemWeb != null) ? systemWeb : sharedObject.Web);
		SPShareCollection shares = new SPShareCollection();
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate
		{
			shares = GetSharesInternal(sharedObject, shareKind, scopeToUserId, querySettings);
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(web, createIfAbsent: false, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(web, createIfAbsent: false, linksListCallback);
		}
		return shares;
	}

	private SPShareCollection GetSharesInternal(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPShareCollection sPShareCollection = new SPShareCollection();
		if (sharingLinksList != null)
		{
			try
			{
				List<InternalSharingLinkInfo> list = null;
				if (sharingLinksList.TryGetSharingLinksItem(sharedObject.UniqueId, out var sharingLinkListItem))
				{
					list = sharingLinksList.GetAvailableSharingLinks(sharingLinkListItem);
					if (list.Any((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded) && sharingLinksList.SetSharingLinksItem(sharingLinkListItem, sharedObject.UniqueId, list))
					{
						foreach (InternalSharingLinkInfo item in list.Where((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded))
						{
							item.ShareIdIsRecorded = true;
						}
					}
					if (shareKind.HasValue)
					{
						list = sharingLinksList.FilterAvailableSharingLinks(list, shareKind.Value);
					}
				}
				if (list != null)
				{
					foreach (InternalSharingLinkInfo item2 in list)
					{
						SPShare sPShareFromInternalSharingLinkInfo = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(sharedObject, item2, SharingManager);
						if (sPShareFromInternalSharingLinkInfo != null && ((sPShareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.ActiveShares)) || (!sPShareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.InactiveShares))) && (scopeToUserId == 0 || item2.CreatedById == scopeToUserId))
						{
							sPShareCollection.Add(sPShareFromInternalSharingLinkInfo);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231575u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetShares : Failed to retrieve shares from sharing list for object ID: {0}, link type: {1}, {2}", sharedObject.UniqueId, (!shareKind.HasValue) ? "All" : shareKind.ToString(), ex);
				throw;
			}
		}
		return sPShareCollection;
	}

	internal override SPShareCollection GetSharesByObjectId(SPWeb web, Guid sharedObjectId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPShareCollection shares = new SPShareCollection();
		SPWeb web2 = ((systemWeb != null) ? systemWeb : web);
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate
		{
			shares = GetSharesByObjectIdInternal(web, sharedObjectId, shareKind, scopeToUserId, querySettings);
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(web2, createIfAbsent: false, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(web2, createIfAbsent: false, linksListCallback);
		}
		return shares;
	}

	private SPShareCollection GetSharesByObjectIdInternal(SPWeb web, Guid sharedObjectId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPShareCollection sPShareCollection = new SPShareCollection();
		if (sharingLinksList != null)
		{
			try
			{
				List<InternalSharingLinkInfo> list = null;
				if (sharingLinksList.TryGetSharingLinksItem(sharedObjectId, out var sharingLinkListItem))
				{
					list = sharingLinksList.GetAvailableSharingLinks(sharingLinkListItem);
					if (list.Any((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded) && sharingLinksList.SetSharingLinksItem(sharingLinkListItem, sharedObjectId, list))
					{
						foreach (InternalSharingLinkInfo item in list.Where((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded))
						{
							item.ShareIdIsRecorded = true;
						}
					}
					if (shareKind.HasValue)
					{
						list = sharingLinksList.FilterAvailableSharingLinks(list, shareKind.Value);
					}
				}
				if (list != null)
				{
					foreach (InternalSharingLinkInfo item2 in list)
					{
						SPShare sPShareFromInternalSharingLinkInfo = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(web, sharedObjectId, item2, SharingManager);
						if (sPShareFromInternalSharingLinkInfo != null && ((sPShareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.ActiveShares)) || (!sPShareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.InactiveShares))) && (!shareKind.HasValue || item2.LinkKind == shareKind) && (scopeToUserId == 0 || item2.CreatedById == scopeToUserId))
						{
							sPShareCollection.Add(sPShareFromInternalSharingLinkInfo);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231576u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetSharesByObjectId : Failed to retrieve shares from sharing list for object ID: {0}, link type: {1}, {2}", sharedObjectId, (!shareKind.HasValue) ? "All" : shareKind.ToString(), ex);
				throw;
			}
		}
		return sPShareCollection;
	}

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
		SPWeb web2 = ((systemWeb != null) ? systemWeb : web);
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate
		{
			shares = GetSharesByObjectIdsAndSharingPrincipalIdsInternal(web, sharedObjectIds, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(web2, createIfAbsent: false, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(web2, createIfAbsent: false, linksListCallback);
		}
		return shares;
	}

	private SPShareCollection GetSharesByObjectIdsAndSharingPrincipalIdsInternal(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPShareCollection sPShareCollection = new SPShareCollection();
		if (sharingLinksList != null)
		{
			try
			{
				if (sharingLinksList.TryGetSharingLinksItems(sharedObjectIds, out var sharingLinkListItems))
				{
					foreach (SPListItem item in sharingLinkListItems)
					{
						Guid sharedDocumentId = sharingLinksList.GetSharedDocumentId(item);
						List<InternalSharingLinkInfo> list = sharingLinksList.GetAvailableSharingLinks(item);
						if (list.Any((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded) && sharingLinksList.SetSharingLinksItem(item, sharedDocumentId, list))
						{
							foreach (InternalSharingLinkInfo item2 in list.Where((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded))
							{
								item2.ShareIdIsRecorded = true;
							}
						}
						if (shareKind.HasValue)
						{
							list = sharingLinksList.FilterAvailableSharingLinks(list, shareKind.Value);
						}
						if (list == null)
						{
							continue;
						}
						foreach (InternalSharingLinkInfo item3 in list)
						{
							SPShare sPShareFromInternalSharingLinkInfo = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(web, sharedDocumentId, item3, SharingManager);
							if (sPShareFromInternalSharingLinkInfo != null && ((sPShareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.ActiveShares)) || (!sPShareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.InactiveShares))) && (!shareKind.HasValue || item3.LinkKind == shareKind) && (scopeToUserId == 0 || item3.CreatedById == scopeToUserId) && (sharingPrincipalIds == null || (sharingPrincipalIds.Count > 0 && (sharingPrincipalIds.Contains(sPShareFromInternalSharingLinkInfo.SharingGroupId) || sharingPrincipalIds.Contains(sPShareFromInternalSharingLinkInfo.GuestPrincipalId)))))
							{
								sPShareCollection.Add(sPShareFromInternalSharingLinkInfo);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23208132u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetSharesByObjectAndSharingPrincipalIds : Failed to retrieve shares from sharing list for object IDs: {0}, link type: {1}, {2}", sharedObjectIds, (!shareKind.HasValue) ? "All" : shareKind.ToString(), ex);
				throw;
			}
		}
		return sPShareCollection;
	}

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
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate
		{
			shares = GetSharesByObjectsAndSharingPrincipalIdsInternal(sharedObjects, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(systemWeb, createIfAbsent: false, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(systemWeb, createIfAbsent: false, linksListCallback);
		}
		return shares;
	}

	private SPShareCollection GetSharesByObjectsAndSharingPrincipalIdsInternal(List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		SPShareCollection sPShareCollection = new SPShareCollection();
		List<Guid> list = sharedObjects.Select((ISPShareableByLinkObject o) => o.UniqueId).ToList();
		if (sharingLinksList != null)
		{
			try
			{
				if (sharingLinksList.TryGetSharingLinksItems(list, out var sharingLinkListItems))
				{
					foreach (SPListItem item in sharingLinkListItems)
					{
						Guid sharedObjectId = sharingLinksList.GetSharedDocumentId(item);
						ISPShareableByLinkObject sharedObject = sharedObjects.Find((ISPShareableByLinkObject o) => o.UniqueId == sharedObjectId);
						List<InternalSharingLinkInfo> list2 = sharingLinksList.GetAvailableSharingLinks(item);
						if (list2.Any((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded) && sharingLinksList.SetSharingLinksItem(item, sharedObjectId, list2))
						{
							foreach (InternalSharingLinkInfo item2 in list2.Where((InternalSharingLinkInfo link) => !link.ShareIdIsRecorded))
							{
								item2.ShareIdIsRecorded = true;
							}
						}
						if (shareKind.HasValue)
						{
							list2 = sharingLinksList.FilterAvailableSharingLinks(list2, shareKind.Value);
						}
						if (list2 == null)
						{
							continue;
						}
						foreach (InternalSharingLinkInfo item3 in list2)
						{
							SPShare sPShareFromInternalSharingLinkInfo = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(sharedObject, item3, SharingManager);
							if (sPShareFromInternalSharingLinkInfo != null && ((sPShareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.ActiveShares)) || (!sPShareFromInternalSharingLinkInfo.IsActive && querySettings.HasFlag(SPShareCollectionQuerySettings.InactiveShares))) && (!shareKind.HasValue || item3.LinkKind == shareKind) && (scopeToUserId == 0 || item3.CreatedById == scopeToUserId) && (sharingPrincipalIds == null || (sharingPrincipalIds.Count > 0 && (sharingPrincipalIds.Contains(sPShareFromInternalSharingLinkInfo.SharingGroupId) || sharingPrincipalIds.Contains(sPShareFromInternalSharingLinkInfo.GuestPrincipalId)))))
							{
								sPShareCollection.Add(sPShareFromInternalSharingLinkInfo);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23208133u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetSharesByObjectAndSharingPrincipalIds : Failed to retrieve shares from sharing list for object IDs: {0}, link type: {1}, {2}", list, (!shareKind.HasValue) ? "All" : shareKind.ToString(), ex);
				throw;
			}
		}
		return sPShareCollection;
	}

	internal override SPShare GetShareById(ISPShareableByLinkObject sharedObject, Guid shareId, SPWeb systemWeb = null)
	{
		if (sharedObject == null)
		{
			throw new ArgumentNullException("sharedObject");
		}
		SPWeb web = ((systemWeb != null) ? systemWeb : sharedObject.Web);
		SPShare share = null;
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate
		{
			share = GetShareByIdInternal(sharedObject, shareId);
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(web, createIfAbsent: false, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(web, createIfAbsent: false, linksListCallback);
		}
		return share;
	}

	private SPShare GetShareByIdInternal(ISPShareableByLinkObject sharedObject, Guid shareId)
	{
		SPShare result = null;
		if (sharingLinksList != null)
		{
			try
			{
				List<InternalSharingLinkInfo> list = null;
				if (sharingLinksList.TryGetSharingLinksItem(sharedObject.UniqueId, out var sharingLinkListItem))
				{
					list = sharingLinksList.GetAvailableSharingLinks(sharingLinkListItem);
				}
				if (list != null)
				{
					foreach (InternalSharingLinkInfo item in list)
					{
						if (item.ShareId == shareId)
						{
							result = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(sharedObject, item, SharingManager);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231577u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetShareById : Failed to retrieve share from sharing list for object ID: {0}, link ID: {1}, {2}", sharedObject.UniqueId, shareId, ex);
				throw;
			}
		}
		return result;
	}

	internal override SPShare GetShareByAuthKey(ISPShareableByLinkObject sharedObject, string authKey, SPWeb systemWeb = null)
	{
		if (sharedObject == null)
		{
			throw new ArgumentNullException("sharedObject");
		}
		SPWeb web = ((systemWeb != null) ? systemWeb : sharedObject.Web);
		SPShare share = null;
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate
		{
			share = GetShareByAuthKeyInternal(sharedObject, authKey);
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(web, createIfAbsent: false, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(web, createIfAbsent: false, linksListCallback);
		}
		return share;
	}

	private SPShare GetShareByAuthKeyInternal(ISPShareableByLinkObject sharedObject, string authKey)
	{
		SPShare result = null;
		if (sharingLinksList != null)
		{
			try
			{
				List<InternalSharingLinkInfo> list = null;
				if (sharingLinksList.TryGetSharingLinksItem(sharedObject.UniqueId, out var sharingLinkListItem))
				{
					list = sharingLinksList.GetAvailableSharingLinks(sharingLinkListItem);
				}
				if (list != null)
				{
					foreach (InternalSharingLinkInfo item in list)
					{
						if (item.AuthKey == authKey)
						{
							result = SPListSharingStorageProvider.GetSPShareFromInternalSharingLinkInfo(sharedObject, item, SharingManager);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231578u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.GetShareByAuthKey : Failed to retrieve share from sharing list for object ID: {0}, {1}", sharedObject.UniqueId, ex);
				throw;
			}
		}
		return result;
	}

	internal override bool TryAddShare(SPShare share, SPWeb systemWeb = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPWeb webToUseForListAccess = ((systemWeb != null) ? systemWeb : share.Web);
		bool updateStorageSuccessful = false;
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate(SPSharingLinksList sharingLinksList)
		{
			if (sharingLinksList != null)
			{
				updateStorageSuccessful = TryAddShareInternal(share);
			}
			else
			{
				ULS.SendTraceTag(20231579u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksListStorageProvider.TryAddShare : Failed to open or provision sharing list for web ID: {0}", webToUseForListAccess.ID);
			}
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(webToUseForListAccess, createIfAbsent: true, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(webToUseForListAccess, createIfAbsent: true, linksListCallback);
		}
		return updateStorageSuccessful;
	}

	private bool TryAddShareInternal(SPShare share)
	{
		bool result = false;
		ISPShareableByLinkObject sharedObject = share.SharedObject;
		try
		{
			InternalSharingLinkInfo internalSharingLinkInfoFromSPShare = SPListSharingStorageProvider.GetInternalSharingLinkInfoFromSPShare(share);
			if (internalSharingLinkInfoFromSPShare != null)
			{
				result = (share.IsActive ? sharingLinksList.EnableSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare) : ((!share.IsDeleted) ? sharingLinksList.UpdateSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare) : sharingLinksList.DeleteSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare)));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20231580u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.TryAddShare : Failed to save share into sharing list for object ID: {0}, link Id: {1}, {2}", sharedObject.UniqueId, share.Id, ex);
		}
		return result;
	}

	internal override bool TryDeleteShare(SPShare share, SPWeb systemWeb = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPWeb web = ((systemWeb != null) ? systemWeb : share.Web);
		bool updateStorageSuccessful = false;
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate(SPSharingLinksList sharingLinksList)
		{
			if (sharingLinksList != null)
			{
				updateStorageSuccessful = TryDeleteShareInternal(share);
			}
			else
			{
				updateStorageSuccessful = true;
			}
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(web, createIfAbsent: true, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(web, createIfAbsent: true, linksListCallback);
		}
		return updateStorageSuccessful;
	}

	private bool TryDeleteShareInternal(SPShare share)
	{
		bool result = false;
		ISPShareableByLinkObject sharedObject = share.SharedObject;
		try
		{
			InternalSharingLinkInfo internalSharingLinkInfoFromSPShare = SPListSharingStorageProvider.GetInternalSharingLinkInfoFromSPShare(share);
			if (internalSharingLinkInfoFromSPShare != null)
			{
				SPListItem sharingLinkListItem = null;
				if (sharingLinksList.TryGetSharingLinksItem(share.ShareableObjectUniqueId, out sharingLinkListItem) && sharingLinkListItem != null)
				{
					List<InternalSharingLinkInfo> availableSharingLinks = sharingLinksList.GetAvailableSharingLinks(sharingLinkListItem);
					InternalSharingLinkInfo internalSharingLinkInfo = null;
					if (availableSharingLinks != null)
					{
						foreach (InternalSharingLinkInfo item in availableSharingLinks)
						{
							if (item.LinkKind == internalSharingLinkInfoFromSPShare.LinkKind && (item.ShareId == internalSharingLinkInfoFromSPShare.ShareId || item.ShareId == Guid.Empty))
							{
								internalSharingLinkInfo = item;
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
						result = sharingLinksList.SetSharingLinksItem(sharingLinkListItem, share.ShareableObjectUniqueId, availableSharingLinks);
					}
					else
					{
						result = true;
					}
				}
				else
				{
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20231581u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.TryDeleteShare : Failed to save share into sharing list for object ID: {0}, link Id: {1}, {2}", sharedObject.UniqueId, share.Id, ex);
		}
		return result;
	}

	internal override bool TryUpdateShare(SPShare share, SPWeb systemWeb = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPWeb webToUseForListAccess = ((systemWeb != null) ? systemWeb : share.Web);
		bool updateStorageSuccessful = false;
		SPSharingLinksList.GetLinksListCallback linksListCallback = delegate(SPSharingLinksList sharingLinksList)
		{
			if (sharingLinksList != null)
			{
				updateStorageSuccessful = TryUpdateShareInternal(share);
			}
			else
			{
				ULS.SendTraceTag(20231582u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksListStorageProvider.TryUpdateShare : Failed to open or provision sharing list for web ID: {0}", webToUseForListAccess.ID);
			}
		};
		if (SPKillSwitch.IsActivated(ChangeSharingLinksListDelegateExecutionKillswitchId, "3/21/2018", "Sharing_ChangeSharingLinksListDelegateExecution"))
		{
			SPSharingLinksList.GetSharingLinksList(webToUseForListAccess, createIfAbsent: true, linksListCallback);
		}
		else
		{
			DoActionsWithSharingLinksList(webToUseForListAccess, createIfAbsent: true, linksListCallback);
		}
		return updateStorageSuccessful;
	}

	private bool TryUpdateShareInternal(SPShare share)
	{
		bool result = false;
		ISPShareableByLinkObject sharedObject = share.SharedObject;
		try
		{
			InternalSharingLinkInfo internalSharingLinkInfoFromSPShare = SPListSharingStorageProvider.GetInternalSharingLinkInfoFromSPShare(share);
			if (internalSharingLinkInfoFromSPShare != null)
			{
				result = (share.IsActive ? sharingLinksList.EnableSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare) : ((!share.IsDeleted) ? sharingLinksList.UpdateSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare) : sharingLinksList.DeleteSharingLink(sharedObject.UniqueId, internalSharingLinkInfoFromSPShare)));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20231583u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksListStorageProvider.TryUpdateShare : Failed to save share into sharing list for object ID: {0}, link Id: {1}, {2}", sharedObject.UniqueId, share.Id, ex);
		}
		return result;
	}

	private void DoActionsWithSharingLinksList(SPWeb web, bool createIfAbsent, SPSharingLinksList.GetLinksListCallback linksListCallback)
	{
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllowUnsafeUpdates = true;
			if (sharingLinksList == null)
			{
				SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite systemSite, SPWeb systemWeb)
				{
					try
					{
						sharingLinksList = new SPSharingLinksList(systemWeb, createIfAbsent);
						if (sharingLinksList == null)
						{
							ULS.SendTraceTag(36574434u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinksList::GetSharingLinksList - Failed to open the sharing links list. Web URL: {0}", systemWeb.Url);
						}
					}
					catch (Exception)
					{
						ULS.SendTraceTag(36574435u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinksList::GetSharingLinksList - List has not yet been created. Web URL: {0}", systemWeb.Url);
					}
					linksListCallback(sharingLinksList);
				});
			}
			else
			{
				ULS.SendTraceTag(36574464u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Saved a call to populate sharing links list from SQL");
				linksListCallback(sharingLinksList);
			}
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}
}
