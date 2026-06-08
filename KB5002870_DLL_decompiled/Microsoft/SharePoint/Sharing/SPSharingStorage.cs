using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal sealed class SPSharingStorage
{
	private List<SPSharingStorageProvider> SPSharingStorageProviders;

	private SPSharingManager m_sharingManager;

	internal SPSharingManager SharingManager => m_sharingManager;

	internal SPSharingStorage(SPSharingManager sharingManager)
	{
		m_sharingManager = sharingManager;
		SPSharingStorageProviders = InitSPSharingStorageProviders();
	}

	private List<SPSharingStorageProvider> InitSPSharingStorageProviders()
	{
		List<SPSharingStorageProvider> list = new List<SPSharingStorageProvider>();
		list.Add(new SPSharingLinksListStorageProvider(SharingManager));
		return list;
	}

	private SPShareCollection BestSharesFromAllStorage(SPShareCollection[] sharesFromProviderStorage)
	{
		SPShareCollection sPShareCollection = sharesFromProviderStorage[0];
		for (int i = 1; i < sharesFromProviderStorage.Count(); i++)
		{
			foreach (SPShare item in (IEnumerable<SPShare>)sharesFromProviderStorage[i])
			{
				SPShare sPShare = sPShareCollection.FindShareById(item.Id);
				if (sPShare == null)
				{
					sPShareCollection.Add(item);
				}
				else if (sPShare.LastModifiedDate < item.LastModifiedDate)
				{
					sPShareCollection.Remove(sPShare);
					sPShareCollection.Add(item);
				}
			}
		}
		return sPShareCollection;
	}

	private SPShare BestShareFromAllStorage(SPShare[] shareFromProviderStorage)
	{
		SPShare sPShare = null;
		foreach (SPShare sPShare2 in shareFromProviderStorage)
		{
			if (sPShare2 != null && (sPShare == null || sPShare.LastModifiedDate < sPShare2.LastModifiedDate))
			{
				sPShare = sPShare2;
			}
		}
		return sPShare;
	}

	internal bool AddShare(SPShare share, SPWeb systemWeb = null)
	{
		ISPShareableByLinkObject sharedObject = share.SharedObject;
		SPWeb web = share.Web;
		SPSite site = share.Site;
		bool flag = false;
		bool flag2 = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider.EnabledForCreateOrUpdate)
				{
					bool flag3 = sPSharingStorageProvider.TryAddShare(share, systemWeb);
					if (!flag3)
					{
						ULS.SendTraceTag(20231584u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Could not add new share data to {0} storage provider ({1}, {2}, {3}, {4})", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id);
					}
					if (!flag2)
					{
						flag = flag3;
						flag2 = true;
					}
					else
					{
						flag = flag && flag3;
					}
				}
				else
				{
					ULS.SendTraceTag(20231585u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for add, skipping addition of new share data ({1}, {2}, {3}, {4}).", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231586u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to add new share data to {0} storage provider ({1}, {2}, {3}, {4}): {5}", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id, ex.Message);
			}
		}
		return flag;
	}

	internal bool DeleteShare(SPShare share, SPWeb systemWeb = null)
	{
		SPWeb web = share.Web;
		SPSite site = share.Site;
		ISPShareableByLinkObject sharedObject = share.SharedObject;
		bool flag = false;
		bool flag2 = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider.EnabledForDelete)
				{
					bool flag3 = sPSharingStorageProvider.TryDeleteShare(share, systemWeb);
					if (!flag3)
					{
						ULS.SendTraceTag(20231587u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Could not delete share data from {0} storage provider ({1}, {2}, {3}, {4})", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id);
					}
					if (!flag2)
					{
						flag = flag3;
						flag2 = true;
					}
					else
					{
						flag = flag && flag3;
					}
				}
				else
				{
					ULS.SendTraceTag(20231616u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for delete, skipping addition of new share data ({1}, {2}, {3}, {4}).", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231617u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to delete share data from {0} storage provider ({1}, {2}, {3}, {4}): {5}", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id, ex.Message);
			}
		}
		return flag;
	}

	internal SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		return GetShares(sharedObject, null, 0, querySettings, systemWeb);
	}

	internal SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		return GetShares(sharedObject, null, scopeToUserId, querySettings, systemWeb);
	}

	internal SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		return GetShares(sharedObject, shareKind, 0, querySettings, systemWeb);
	}

	internal SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetShares", TaggingUtilities.ReserveTag(19755072u), TaggingUtilities.ReserveTag(19755073u), TaggingUtilities.ReserveTag(19755074u));
		if (sharedObject == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755075u), "sharedObject cannot be null");
			throw new ArgumentNullException("sharedObject");
		}
		ULS.SendTraceTag(19755076u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetShares - ObjectId:{0}, ShareKind:{1}", sharedObject.UniqueId.ToString(), shareKind.ToString());
		SPWeb web = sharedObject.Web;
		SPSite site = web.Site;
		SPSharingStorageProvider sPSharingStorageProvider = null;
		int num = SPSharingStorageProviders.Count((SPSharingStorageProvider provider) => provider.EnabledForRead);
		if (num == 0)
		{
			num = 1;
			sPSharingStorageProvider = SPSharingStorageProviders[0];
			ULS.SendTraceTag(20231618u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetShares - No enabled share storage providers, defaulting to first registered provider {0}.", sPSharingStorageProvider.Name);
		}
		SPShareCollection[] array = new SPShareCollection[num];
		int num2 = 0;
		bool flag = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider2 in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider2.EnabledForRead || sPSharingStorageProvider2 == sPSharingStorageProvider)
				{
					array[num2] = sPSharingStorageProvider2.GetShares(sharedObject, shareKind, scopeToUserId, querySettings, systemWeb);
				}
				else
				{
					ULS.SendTraceTag(20231619u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get shares data ({1}, {2}, {3}).", sPSharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231620u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get shares data for object from {0} storage provider ({1}, {2}, {3}): {4}", sPSharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId, ex.Message);
				flag = true;
			}
			num2++;
		}
		SPShareCollection sPShareCollection = BestSharesFromAllStorage(array);
		if (sPShareCollection == null || sPShareCollection.Count == 0)
		{
			if (flag)
			{
				sPReliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetShares - No shares were found and one or more exceptions occurred while querying providers.");
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22069970u), "SPSharingStorage::GetShares - No shares were found but all providers were queried successfully.");
			}
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return sPShareCollection;
	}

	internal SPShareCollection GetSharesByObjectId(SPWeb web, Guid sharedObjectId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetSharesByObjectId", TaggingUtilities.ReserveTag(19755078u), TaggingUtilities.ReserveTag(19755079u), TaggingUtilities.ReserveTag(19755080u));
		if (web == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755081u), "web cannot be null");
			throw new ArgumentNullException("web");
		}
		ULS.SendTraceTag(19755082u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetSharesByObjectId - ObjectId:{0}, ShareKind:{1}", sharedObjectId.ToString(), shareKind.ToString());
		SPSite site = web.Site;
		SPSharingStorageProvider sPSharingStorageProvider = null;
		int num = SPSharingStorageProviders.Count((SPSharingStorageProvider provider) => provider.EnabledForRead);
		if (num == 0)
		{
			num = 1;
			sPSharingStorageProvider = SPSharingStorageProviders[0];
			ULS.SendTraceTag(20231621u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetSharesByObjectId - No enabled share storage providers, defaulting to first registered provider {0}.", sPSharingStorageProvider.Name);
		}
		SPShareCollection[] array = new SPShareCollection[num];
		int num2 = 0;
		bool flag = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider2 in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider2.EnabledForRead || sPSharingStorageProvider2 == sPSharingStorageProvider)
				{
					array[num2] = sPSharingStorageProvider2.GetSharesByObjectId(web, sharedObjectId, shareKind, scopeToUserId, querySettings, systemWeb);
				}
				else
				{
					ULS.SendTraceTag(20231622u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get shares data ({1}, {2}, {3}).", sPSharingStorageProvider2.Name, site.ID, web.ID, sharedObjectId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231623u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get shares data for object from {0} storage provider ({1}, {2}, {3}): {4}", sPSharingStorageProvider2.Name, site.ID, web.ID, sharedObjectId, ex.Message);
				flag = true;
			}
			num2++;
		}
		SPShareCollection sPShareCollection = BestSharesFromAllStorage(array);
		if (sPShareCollection == null || sPShareCollection.Count == 0)
		{
			if (flag)
			{
				sPReliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetSharesByObjectId - No shares were found and one or more exceptions occurred while querying providers.");
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22069971u), "SPSharingStorage::GetSharesByObjectId - No shares were found but all providers were queried successfully.");
			}
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return sPShareCollection;
	}

	internal SPShareCollection GetSharesByObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetSharesByObjectIdsAndSharingPrincipalIds", TaggingUtilities.ReserveTag(23208135u), TaggingUtilities.ReserveTag(23208136u), TaggingUtilities.ReserveTag(23208137u));
		if (web == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208138u), "web cannot be null");
			throw new ArgumentNullException("web");
		}
		if (sharedObjectIds == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208139u), "sharedObjectIds cannot be null");
			throw new ArgumentNullException("sharedObjectIds");
		}
		if (sharedObjectIds.Count == 0)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208140u), "sharedObjectIds cannot be empty");
			throw new ArgumentException("The sharedObjectIds collection should not be empty", "sharedObjectIds");
		}
		ULS.SendTraceTag(23208141u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetSharesByObjectIdsAndSharingPrincipalIds - ObjectIds: {0}, PrincipalIds: {1}, ShareKind: {2}", sharedObjectIds.ToString(), sharingPrincipalIds?.ToString(), shareKind.HasValue ? shareKind.ToString() : null);
		SPSite site = web.Site;
		SPSharingStorageProvider sPSharingStorageProvider = null;
		int num = SPSharingStorageProviders.Count((SPSharingStorageProvider provider) => provider.EnabledForRead);
		if (num == 0)
		{
			num = 1;
			sPSharingStorageProvider = SPSharingStorageProviders[0];
			ULS.SendTraceTag(23208142u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetSharesByObjectIdsAndSharingPrincipalIds - No enabled share storage providers, defaulting to first registered provider {0}.", sPSharingStorageProvider.Name);
		}
		SPShareCollection[] array = new SPShareCollection[num];
		int num2 = 0;
		bool flag = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider2 in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider2.EnabledForRead || sPSharingStorageProvider2 == sPSharingStorageProvider)
				{
					array[num2] = sPSharingStorageProvider2.GetSharesByObjectIdsAndSharingPrincipalIds(web, sharedObjectIds, sharingPrincipalIds, shareKind, scopeToUserId, querySettings, systemWeb);
				}
				else
				{
					ULS.SendTraceTag(23208143u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get shares data ({1}, {2}).", sPSharingStorageProvider2.Name, site.ID, web.ID);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23208144u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get shares data for object from {0} storage provider ({1}, {2}): {4}", sPSharingStorageProvider2.Name, site.ID, web.ID, ex.Message);
				flag = true;
			}
			num2++;
		}
		SPShareCollection sPShareCollection = BestSharesFromAllStorage(array);
		if (sPShareCollection == null || sPShareCollection.Count == 0)
		{
			if (flag)
			{
				sPReliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetSharesByObjectIdsAndSharingPrincipalIds - No shares were found and one or more exceptions occurred while querying providers.");
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208145u), "SPSharingStorage::GetSharesByObjectIdsAndSharingPrincipalIds - No shares were found but all providers were queried successfully.");
			}
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return sPShareCollection;
	}

	internal SPShareCollection GetSharesByObjectsAndSharingPrincipalIds(SPWeb systemWeb, List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetSharesByObjectsAndSharingPrincipalIds", TaggingUtilities.ReserveTag(23208146u), TaggingUtilities.ReserveTag(23208147u), TaggingUtilities.ReserveTag(23208148u));
		if (systemWeb == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208149u), "systemWeb cannot be null");
			throw new ArgumentNullException("systemWeb");
		}
		if (sharedObjects == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208150u), "sharedObjectIds cannot be null");
			throw new ArgumentNullException("sharedObjects");
		}
		if (sharedObjects.Count == 0)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208151u), "sharedObjectIds cannot be empty");
			throw new ArgumentException("The sharedObjects collection should not be empty", "sharedObjects");
		}
		ULS.SendTraceTag(23208152u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetSharesByObjectsAndSharingPrincipalIds - ObjectIds: {0}, PrincipalIds: {1}, ShareKind: {2}", sharedObjects.Select((ISPShareableByLinkObject o) => o.UniqueId).ToList().ToString(), sharingPrincipalIds?.ToString(), shareKind.HasValue ? shareKind.ToString() : null);
		SPSite site = systemWeb.Site;
		SPSharingStorageProvider sPSharingStorageProvider = null;
		int num = SPSharingStorageProviders.Count((SPSharingStorageProvider provider) => provider.EnabledForRead);
		if (num == 0)
		{
			num = 1;
			sPSharingStorageProvider = SPSharingStorageProviders[0];
			ULS.SendTraceTag(23208153u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetSharesByObjectsAndSharingPrincipalIds - No enabled share storage providers, defaulting to first registered provider {0}.", sPSharingStorageProvider.Name);
		}
		SPShareCollection[] array = new SPShareCollection[num];
		int num2 = 0;
		bool flag = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider2 in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider2.EnabledForRead || sPSharingStorageProvider2 == sPSharingStorageProvider)
				{
					array[num2] = sPSharingStorageProvider2.GetSharesByObjectsAndSharingPrincipalIds(systemWeb, sharedObjects, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
				}
				else
				{
					ULS.SendTraceTag(23208154u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get shares data ({1}, {2}).", sPSharingStorageProvider2.Name, site.ID, systemWeb.ID);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23208155u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get shares data for object from {0} storage provider ({1}, {2}): {4}", sPSharingStorageProvider2.Name, site.ID, systemWeb.ID, ex.Message);
				flag = true;
			}
			num2++;
		}
		SPShareCollection sPShareCollection = BestSharesFromAllStorage(array);
		if (sPShareCollection == null || sPShareCollection.Count == 0)
		{
			if (flag)
			{
				sPReliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetSharesByObjectsAndSharingPrincipalIds - No shares were found and one or more exceptions occurred while querying providers.");
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208156u), "SPSharingStorage::GetSharesByObjectsAndSharingPrincipalIds - No shares were found but all providers were queried successfully.");
			}
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return sPShareCollection;
	}

	internal SPShare GetShareById(ISPShareableByLinkObject sharedObject, Guid shareId, SPWeb systemWeb = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetShareById", TaggingUtilities.ReserveTag(19755084u), TaggingUtilities.ReserveTag(19755085u), TaggingUtilities.ReserveTag(19755086u));
		if (sharedObject == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755087u), "sharedObject cannot be null");
			throw new ArgumentNullException("sharedObject");
		}
		ULS.SendTraceTag(19755088u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetShareById - ObjectId:{0}, ShareId:{1}", sharedObject.UniqueId.ToString(), shareId.ToString());
		SPWeb web = sharedObject.Web;
		SPSite site = web.Site;
		SPSharingStorageProvider sPSharingStorageProvider = null;
		int num = SPSharingStorageProviders.Count((SPSharingStorageProvider provider) => provider.EnabledForRead);
		if (num == 0)
		{
			num = 1;
			sPSharingStorageProvider = SPSharingStorageProviders[0];
			ULS.SendTraceTag(20231624u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetShareById - No enabled share storage providers, defaulting to first registered provider {0}.", sPSharingStorageProvider.Name);
		}
		SPShare[] array = new SPShare[num];
		int num2 = 0;
		bool flag = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider2 in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider2.EnabledForRead || sPSharingStorageProvider2 == sPSharingStorageProvider)
				{
					array[num2] = sPSharingStorageProvider2.GetShareById(sharedObject, shareId, systemWeb);
				}
				else
				{
					ULS.SendTraceTag(20231625u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get share data ({1}, {2}, {3}, {4}).", sPSharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId, shareId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231626u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get share data from {0} storage provider ({1}, {2}, {3}, {4}): {5}", sPSharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId, shareId, ex.Message);
				flag = true;
			}
			num2++;
		}
		SPShare sPShare = BestShareFromAllStorage(array);
		if (sPShare == null)
		{
			if (flag)
			{
				sPReliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetShareById - No enabled share was found and one or more exceptions occurred while querying providers.");
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22069972u), "SPSharingStorage::GetShareById - No enabled share was found but all providers were queried successfully.");
			}
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return sPShare;
	}

	internal SPShare GetShareByAuthKey(ISPShareableByLinkObject sharedObject, string authKey, SPWeb systemWeb = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetShareByAuthKey", TaggingUtilities.ReserveTag(19755090u), TaggingUtilities.ReserveTag(19755091u), TaggingUtilities.ReserveTag(19755092u));
		if (sharedObject == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755093u), "sharedObject cannot be null");
			throw new ArgumentNullException("sharedObject");
		}
		ULS.SendTraceTag(19755094u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetShareByAuthKey - ObjectId:{0}", sharedObject.UniqueId.ToString());
		SPWeb web = sharedObject.Web;
		SPSite site = web.Site;
		SPSharingStorageProvider sPSharingStorageProvider = null;
		int num = SPSharingStorageProviders.Count((SPSharingStorageProvider provider) => provider.EnabledForRead);
		if (num == 0)
		{
			num = 1;
			sPSharingStorageProvider = SPSharingStorageProviders[0];
			ULS.SendTraceTag(20231627u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetShareByAuthKey - No enabled share storage providers, defaulting to first registered provider {0}.", sPSharingStorageProvider.Name);
		}
		SPShare[] array = new SPShare[num];
		int num2 = 0;
		bool flag = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider2 in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider2.EnabledForRead || sPSharingStorageProvider2 == sPSharingStorageProvider)
				{
					array[num2] = sPSharingStorageProvider2.GetShareByAuthKey(sharedObject, authKey, systemWeb);
				}
				else
				{
					ULS.SendTraceTag(20231628u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get share data ({1}, {2}, {3}).", sPSharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231629u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get share data from {0} storage provider ({1}, {2}, {3}): {4}", sPSharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId, ex.Message);
				flag = true;
			}
			num2++;
		}
		SPShare sPShare = BestShareFromAllStorage(array);
		if (sPShare == null)
		{
			if (flag)
			{
				sPReliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetShareByAuthKey - No enabled share was found and one or more exceptions occurred while querying providers.");
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22069973u), "SPSharingStorage::GetShareByAuthKey - No enabled share was found but all providers were queried successfully.");
			}
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return sPShare;
	}

	internal bool UpdateShare(SPShare share, SPWeb systemWeb = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPWeb web = share.Web;
		SPSite site = share.Site;
		ISPShareableByLinkObject sharedObject = share.SharedObject;
		bool flag = false;
		bool flag2 = false;
		foreach (SPSharingStorageProvider sPSharingStorageProvider in SPSharingStorageProviders)
		{
			try
			{
				if (sPSharingStorageProvider.EnabledForCreateOrUpdate)
				{
					bool flag3 = sPSharingStorageProvider.TryUpdateShare(share, systemWeb);
					if (!flag3)
					{
						ULS.SendTraceTag(20231630u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Could not update share data in {0} storage provider ({1}, {2}, {3}, {4})", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id);
					}
					if (!flag2)
					{
						flag = flag3;
						flag2 = true;
					}
					else
					{
						flag = flag && flag3;
					}
				}
				else
				{
					ULS.SendTraceTag(20231631u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for update, skipping addition of new share data ({1}, {2}, {3}, {4}).", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20231632u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to update share data in {0} storage provider ({1}, {2}, {3}, {4}): {5}", sPSharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id, ex.Message);
			}
		}
		return flag;
	}
}
