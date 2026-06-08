using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EDE RID: 7902
	internal sealed class SPSharingStorage
	{
		// Token: 0x17005ED6 RID: 24278
		// (get) Token: 0x0601396D RID: 80237 RVA: 0x00796482 File Offset: 0x00794682
		internal SPSharingManager SharingManager
		{
			get
			{
				return this.m_sharingManager;
			}
		}

		// Token: 0x0601396E RID: 80238 RVA: 0x0079648A File Offset: 0x0079468A
		internal SPSharingStorage(SPSharingManager sharingManager)
		{
			this.m_sharingManager = sharingManager;
			this.SPSharingStorageProviders = this.InitSPSharingStorageProviders();
		}

		// Token: 0x0601396F RID: 80239 RVA: 0x007964A8 File Offset: 0x007946A8
		private List<SPSharingStorageProvider> InitSPSharingStorageProviders()
		{
			return new List<SPSharingStorageProvider>
			{
				new SPSharingLinksListStorageProvider(this.SharingManager)
			};
		}

		// Token: 0x06013970 RID: 80240 RVA: 0x007964D0 File Offset: 0x007946D0
		private SPShareCollection BestSharesFromAllStorage(SPShareCollection[] sharesFromProviderStorage)
		{
			SPShareCollection spshareCollection = sharesFromProviderStorage[0];
			for (int i = 1; i < sharesFromProviderStorage.Count<SPShareCollection>(); i++)
			{
				foreach (SPShare spshare in ((IEnumerable<SPShare>)sharesFromProviderStorage[i]))
				{
					SPShare spshare2 = spshareCollection.FindShareById(spshare.Id);
					if (spshare2 == null)
					{
						spshareCollection.Add(spshare);
					}
					else if (spshare2.LastModifiedDate < spshare.LastModifiedDate)
					{
						spshareCollection.Remove(spshare2);
						spshareCollection.Add(spshare);
					}
				}
			}
			return spshareCollection;
		}

		// Token: 0x06013971 RID: 80241 RVA: 0x00796598 File Offset: 0x00794798
		private SPShare BestShareFromAllStorage(SPShare[] shareFromProviderStorage)
		{
			SPShare spshare = null;
			foreach (SPShare spshare2 in shareFromProviderStorage)
			{
				if (spshare2 != null && (spshare == null || spshare.LastModifiedDate < spshare2.LastModifiedDate))
				{
					spshare = spshare2;
				}
			}
			return spshare;
		}

		// Token: 0x06013972 RID: 80242 RVA: 0x00796600 File Offset: 0x00794800
		internal bool AddShare(SPShare share, SPWeb systemWeb = null)
		{
			ISPShareableByLinkObject sharedObject = share.SharedObject;
			SPWeb web = share.Web;
			SPSite site = share.Site;
			bool flag = false;
			bool flag2 = false;
			foreach (SPSharingStorageProvider spsharingStorageProvider in this.SPSharingStorageProviders)
			{
				try
				{
					if (spsharingStorageProvider.EnabledForCreateOrUpdate)
					{
						bool flag3 = spsharingStorageProvider.TryAddShare(share, systemWeb);
						if (!flag3)
						{
							ULS.SendTraceTag(20231584U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Could not add new share data to {0} storage provider ({1}, {2}, {3}, {4})", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id });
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
						ULS.SendTraceTag(20231585U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for add, skipping addition of new share data ({1}, {2}, {3}, {4}).", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20231586U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to add new share data to {0} storage provider ({1}, {2}, {3}, {4}): {5}", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id, ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x06013973 RID: 80243 RVA: 0x00796808 File Offset: 0x00794A08
		internal bool DeleteShare(SPShare share, SPWeb systemWeb = null)
		{
			SPWeb web = share.Web;
			SPSite site = share.Site;
			ISPShareableByLinkObject sharedObject = share.SharedObject;
			bool flag = false;
			bool flag2 = false;
			foreach (SPSharingStorageProvider spsharingStorageProvider in this.SPSharingStorageProviders)
			{
				try
				{
					if (spsharingStorageProvider.EnabledForDelete)
					{
						bool flag3 = spsharingStorageProvider.TryDeleteShare(share, systemWeb);
						if (!flag3)
						{
							ULS.SendTraceTag(20231587U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Could not delete share data from {0} storage provider ({1}, {2}, {3}, {4})", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id });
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
						ULS.SendTraceTag(20231616U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for delete, skipping addition of new share data ({1}, {2}, {3}, {4}).", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20231617U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to delete share data from {0} storage provider ({1}, {2}, {3}, {4}): {5}", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id, ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x06013974 RID: 80244 RVA: 0x00796A10 File Offset: 0x00794C10
		internal SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			return this.GetShares(sharedObject, null, 0, querySettings, systemWeb);
		}

		// Token: 0x06013975 RID: 80245 RVA: 0x00796A30 File Offset: 0x00794C30
		internal SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			return this.GetShares(sharedObject, null, scopeToUserId, querySettings, systemWeb);
		}

		// Token: 0x06013976 RID: 80246 RVA: 0x00796A51 File Offset: 0x00794C51
		internal SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			return this.GetShares(sharedObject, shareKind, 0, querySettings, systemWeb);
		}

		// Token: 0x06013977 RID: 80247 RVA: 0x00796A68 File Offset: 0x00794C68
		internal SPShareCollection GetShares(ISPShareableByLinkObject sharedObject, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			SPShareCollection spshareCollection2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetShares", TaggingUtilities.ReserveTag(19755072U), TaggingUtilities.ReserveTag(19755073U), TaggingUtilities.ReserveTag(19755074U), SPLogType.Engagement, null))
			{
				if (sharedObject == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755075U), "sharedObject cannot be null", null);
					throw new ArgumentNullException("sharedObject");
				}
				ULS.SendTraceTag(19755076U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetShares - ObjectId:{0}, ShareKind:{1}", new object[]
				{
					sharedObject.UniqueId.ToString(),
					shareKind.ToString()
				});
				SPWeb web = sharedObject.Web;
				SPSite site = web.Site;
				SPSharingStorageProvider spsharingStorageProvider = null;
				int num = this.SPSharingStorageProviders.Count<SPSharingStorageProvider>((SPSharingStorageProvider provider) => provider.EnabledForRead);
				if (num == 0)
				{
					num = 1;
					spsharingStorageProvider = this.SPSharingStorageProviders[0];
					ULS.SendTraceTag(20231618U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetShares - No enabled share storage providers, defaulting to first registered provider {0}.", new object[] { spsharingStorageProvider.Name });
				}
				SPShareCollection[] array = new SPShareCollection[num];
				int num2 = 0;
				bool flag = false;
				foreach (SPSharingStorageProvider spsharingStorageProvider2 in this.SPSharingStorageProviders)
				{
					try
					{
						if (spsharingStorageProvider2.EnabledForRead || spsharingStorageProvider2 == spsharingStorageProvider)
						{
							array[num2] = spsharingStorageProvider2.GetShares(sharedObject, shareKind, scopeToUserId, querySettings, systemWeb);
						}
						else
						{
							ULS.SendTraceTag(20231619U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get shares data ({1}, {2}, {3}).", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20231620U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get shares data for object from {0} storage provider ({1}, {2}, {3}): {4}", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId, ex.Message });
						flag = true;
					}
					num2++;
				}
				SPShareCollection spshareCollection = this.BestSharesFromAllStorage(array);
				if (spshareCollection == null || spshareCollection.Count == 0)
				{
					if (flag)
					{
						spreliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetShares - No shares were found and one or more exceptions occurred while querying providers.", null);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22069970U), "SPSharingStorage::GetShares - No shares were found but all providers were queried successfully.", null);
					}
				}
				else
				{
					spreliabilityMonitor.Success(null);
				}
				spshareCollection2 = spshareCollection;
			}
			return spshareCollection2;
		}

		// Token: 0x06013978 RID: 80248 RVA: 0x00796D68 File Offset: 0x00794F68
		internal SPShareCollection GetSharesByObjectId(SPWeb web, Guid sharedObjectId, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb = null)
		{
			SPShareCollection spshareCollection2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetSharesByObjectId", TaggingUtilities.ReserveTag(19755078U), TaggingUtilities.ReserveTag(19755079U), TaggingUtilities.ReserveTag(19755080U), SPLogType.Engagement, null))
			{
				if (web == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755081U), "web cannot be null", null);
					throw new ArgumentNullException("web");
				}
				ULS.SendTraceTag(19755082U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetSharesByObjectId - ObjectId:{0}, ShareKind:{1}", new object[]
				{
					sharedObjectId.ToString(),
					shareKind.ToString()
				});
				SPSite site = web.Site;
				SPSharingStorageProvider spsharingStorageProvider = null;
				int num = this.SPSharingStorageProviders.Count<SPSharingStorageProvider>((SPSharingStorageProvider provider) => provider.EnabledForRead);
				if (num == 0)
				{
					num = 1;
					spsharingStorageProvider = this.SPSharingStorageProviders[0];
					ULS.SendTraceTag(20231621U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetSharesByObjectId - No enabled share storage providers, defaulting to first registered provider {0}.", new object[] { spsharingStorageProvider.Name });
				}
				SPShareCollection[] array = new SPShareCollection[num];
				int num2 = 0;
				bool flag = false;
				foreach (SPSharingStorageProvider spsharingStorageProvider2 in this.SPSharingStorageProviders)
				{
					try
					{
						if (spsharingStorageProvider2.EnabledForRead || spsharingStorageProvider2 == spsharingStorageProvider)
						{
							array[num2] = spsharingStorageProvider2.GetSharesByObjectId(web, sharedObjectId, shareKind, scopeToUserId, querySettings, systemWeb);
						}
						else
						{
							ULS.SendTraceTag(20231622U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get shares data ({1}, {2}, {3}).", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, sharedObjectId });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20231623U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get shares data for object from {0} storage provider ({1}, {2}, {3}): {4}", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, sharedObjectId, ex.Message });
						flag = true;
					}
					num2++;
				}
				SPShareCollection spshareCollection = this.BestSharesFromAllStorage(array);
				if (spshareCollection == null || spshareCollection.Count == 0)
				{
					if (flag)
					{
						spreliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetSharesByObjectId - No shares were found and one or more exceptions occurred while querying providers.", null);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22069971U), "SPSharingStorage::GetSharesByObjectId - No shares were found but all providers were queried successfully.", null);
					}
				}
				else
				{
					spreliabilityMonitor.Success(null);
				}
				spshareCollection2 = spshareCollection;
			}
			return spshareCollection2;
		}

		// Token: 0x06013979 RID: 80249 RVA: 0x0079704C File Offset: 0x0079524C
		internal SPShareCollection GetSharesByObjectIdsAndSharingPrincipalIds(SPWeb web, List<Guid> sharedObjectIds, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings, SPWeb systemWeb)
		{
			SPShareCollection spshareCollection2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetSharesByObjectIdsAndSharingPrincipalIds", TaggingUtilities.ReserveTag(23208135U), TaggingUtilities.ReserveTag(23208136U), TaggingUtilities.ReserveTag(23208137U), SPLogType.Engagement, null))
			{
				if (web == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208138U), "web cannot be null", null);
					throw new ArgumentNullException("web");
				}
				if (sharedObjectIds == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208139U), "sharedObjectIds cannot be null", null);
					throw new ArgumentNullException("sharedObjectIds");
				}
				if (sharedObjectIds.Count == 0)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208140U), "sharedObjectIds cannot be empty", null);
					throw new ArgumentException("The sharedObjectIds collection should not be empty", "sharedObjectIds");
				}
				ULS.SendTraceTag(23208141U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetSharesByObjectIdsAndSharingPrincipalIds - ObjectIds: {0}, PrincipalIds: {1}, ShareKind: {2}", new object[]
				{
					sharedObjectIds.ToString(),
					(sharingPrincipalIds != null) ? sharingPrincipalIds.ToString() : null,
					(shareKind != null) ? shareKind.ToString() : null
				});
				SPSite site = web.Site;
				SPSharingStorageProvider spsharingStorageProvider = null;
				int num = this.SPSharingStorageProviders.Count<SPSharingStorageProvider>((SPSharingStorageProvider provider) => provider.EnabledForRead);
				if (num == 0)
				{
					num = 1;
					spsharingStorageProvider = this.SPSharingStorageProviders[0];
					ULS.SendTraceTag(23208142U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetSharesByObjectIdsAndSharingPrincipalIds - No enabled share storage providers, defaulting to first registered provider {0}.", new object[] { spsharingStorageProvider.Name });
				}
				SPShareCollection[] array = new SPShareCollection[num];
				int num2 = 0;
				bool flag = false;
				foreach (SPSharingStorageProvider spsharingStorageProvider2 in this.SPSharingStorageProviders)
				{
					try
					{
						if (spsharingStorageProvider2.EnabledForRead || spsharingStorageProvider2 == spsharingStorageProvider)
						{
							array[num2] = spsharingStorageProvider2.GetSharesByObjectIdsAndSharingPrincipalIds(web, sharedObjectIds, sharingPrincipalIds, shareKind, scopeToUserId, querySettings, systemWeb);
						}
						else
						{
							ULS.SendTraceTag(23208143U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get shares data ({1}, {2}).", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23208144U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get shares data for object from {0} storage provider ({1}, {2}): {4}", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, ex.Message });
						flag = true;
					}
					num2++;
				}
				SPShareCollection spshareCollection = this.BestSharesFromAllStorage(array);
				if (spshareCollection == null || spshareCollection.Count == 0)
				{
					if (flag)
					{
						spreliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetSharesByObjectIdsAndSharingPrincipalIds - No shares were found and one or more exceptions occurred while querying providers.", null);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208145U), "SPSharingStorage::GetSharesByObjectIdsAndSharingPrincipalIds - No shares were found but all providers were queried successfully.", null);
					}
				}
				else
				{
					spreliabilityMonitor.Success(null);
				}
				spshareCollection2 = spshareCollection;
			}
			return spshareCollection2;
		}

		// Token: 0x0601397A RID: 80250 RVA: 0x00797390 File Offset: 0x00795590
		internal SPShareCollection GetSharesByObjectsAndSharingPrincipalIds(SPWeb systemWeb, List<ISPShareableByLinkObject> sharedObjects, List<int> sharingPrincipalIds, SharingLinkKind? shareKind, int scopeToUserId, SPShareCollectionQuerySettings querySettings)
		{
			SPShareCollection spshareCollection2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetSharesByObjectsAndSharingPrincipalIds", TaggingUtilities.ReserveTag(23208146U), TaggingUtilities.ReserveTag(23208147U), TaggingUtilities.ReserveTag(23208148U), SPLogType.Engagement, null))
			{
				if (systemWeb == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208149U), "systemWeb cannot be null", null);
					throw new ArgumentNullException("systemWeb");
				}
				if (sharedObjects == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208150U), "sharedObjectIds cannot be null", null);
					throw new ArgumentNullException("sharedObjects");
				}
				if (sharedObjects.Count == 0)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208151U), "sharedObjectIds cannot be empty", null);
					throw new ArgumentException("The sharedObjects collection should not be empty", "sharedObjects");
				}
				uint num = 23208152U;
				ULSCatBase msoulscat_WSS_DocumentSharing = ULSCat.msoulscat_WSS_DocumentSharing;
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.Medium;
				string text = "SPSharingStorage::GetSharesByObjectsAndSharingPrincipalIds - ObjectIds: {0}, PrincipalIds: {1}, ShareKind: {2}";
				object[] array = new object[3];
				array[0] = sharedObjects.Select<ISPShareableByLinkObject, Guid>((ISPShareableByLinkObject o) => o.UniqueId).ToList<Guid>().ToString();
				array[1] = ((sharingPrincipalIds != null) ? sharingPrincipalIds.ToString() : null);
				array[2] = ((shareKind != null) ? shareKind.ToString() : null);
				ULS.SendTraceTag(num, msoulscat_WSS_DocumentSharing, ulstraceLevel, text, array);
				SPSite site = systemWeb.Site;
				SPSharingStorageProvider spsharingStorageProvider = null;
				int num2 = this.SPSharingStorageProviders.Count<SPSharingStorageProvider>((SPSharingStorageProvider provider) => provider.EnabledForRead);
				if (num2 == 0)
				{
					num2 = 1;
					spsharingStorageProvider = this.SPSharingStorageProviders[0];
					ULS.SendTraceTag(23208153U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetSharesByObjectsAndSharingPrincipalIds - No enabled share storage providers, defaulting to first registered provider {0}.", new object[] { spsharingStorageProvider.Name });
				}
				SPShareCollection[] array2 = new SPShareCollection[num2];
				int num3 = 0;
				bool flag = false;
				foreach (SPSharingStorageProvider spsharingStorageProvider2 in this.SPSharingStorageProviders)
				{
					try
					{
						if (spsharingStorageProvider2.EnabledForRead || spsharingStorageProvider2 == spsharingStorageProvider)
						{
							array2[num3] = spsharingStorageProvider2.GetSharesByObjectsAndSharingPrincipalIds(systemWeb, sharedObjects, sharingPrincipalIds, shareKind, scopeToUserId, querySettings);
						}
						else
						{
							ULS.SendTraceTag(23208154U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get shares data ({1}, {2}).", new object[] { spsharingStorageProvider2.Name, site.ID, systemWeb.ID });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23208155U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get shares data for object from {0} storage provider ({1}, {2}): {4}", new object[] { spsharingStorageProvider2.Name, site.ID, systemWeb.ID, ex.Message });
						flag = true;
					}
					num3++;
				}
				SPShareCollection spshareCollection = this.BestSharesFromAllStorage(array2);
				if (spshareCollection == null || spshareCollection.Count == 0)
				{
					if (flag)
					{
						spreliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetSharesByObjectsAndSharingPrincipalIds - No shares were found and one or more exceptions occurred while querying providers.", null);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23208156U), "SPSharingStorage::GetSharesByObjectsAndSharingPrincipalIds - No shares were found but all providers were queried successfully.", null);
					}
				}
				else
				{
					spreliabilityMonitor.Success(null);
				}
				spshareCollection2 = spshareCollection;
			}
			return spshareCollection2;
		}

		// Token: 0x0601397B RID: 80251 RVA: 0x007976F0 File Offset: 0x007958F0
		internal SPShare GetShareById(ISPShareableByLinkObject sharedObject, Guid shareId, SPWeb systemWeb = null)
		{
			SPShare spshare2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetShareById", TaggingUtilities.ReserveTag(19755084U), TaggingUtilities.ReserveTag(19755085U), TaggingUtilities.ReserveTag(19755086U), SPLogType.Engagement, null))
			{
				if (sharedObject == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755087U), "sharedObject cannot be null", null);
					throw new ArgumentNullException("sharedObject");
				}
				ULS.SendTraceTag(19755088U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetShareById - ObjectId:{0}, ShareId:{1}", new object[]
				{
					sharedObject.UniqueId.ToString(),
					shareId.ToString()
				});
				SPWeb web = sharedObject.Web;
				SPSite site = web.Site;
				SPSharingStorageProvider spsharingStorageProvider = null;
				int num = this.SPSharingStorageProviders.Count<SPSharingStorageProvider>((SPSharingStorageProvider provider) => provider.EnabledForRead);
				if (num == 0)
				{
					num = 1;
					spsharingStorageProvider = this.SPSharingStorageProviders[0];
					ULS.SendTraceTag(20231624U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetShareById - No enabled share storage providers, defaulting to first registered provider {0}.", new object[] { spsharingStorageProvider.Name });
				}
				SPShare[] array = new SPShare[num];
				int num2 = 0;
				bool flag = false;
				foreach (SPSharingStorageProvider spsharingStorageProvider2 in this.SPSharingStorageProviders)
				{
					try
					{
						if (spsharingStorageProvider2.EnabledForRead || spsharingStorageProvider2 == spsharingStorageProvider)
						{
							array[num2] = spsharingStorageProvider2.GetShareById(sharedObject, shareId, systemWeb);
						}
						else
						{
							ULS.SendTraceTag(20231625U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get share data ({1}, {2}, {3}, {4}).", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId, shareId });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20231626U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get share data from {0} storage provider ({1}, {2}, {3}, {4}): {5}", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId, shareId, ex.Message });
						flag = true;
					}
					num2++;
				}
				SPShare spshare = this.BestShareFromAllStorage(array);
				if (spshare == null)
				{
					if (flag)
					{
						spreliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetShareById - No enabled share was found and one or more exceptions occurred while querying providers.", null);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22069972U), "SPSharingStorage::GetShareById - No enabled share was found but all providers were queried successfully.", null);
					}
				}
				else
				{
					spreliabilityMonitor.Success(null);
				}
				spshare2 = spshare;
			}
			return spshare2;
		}

		// Token: 0x0601397C RID: 80252 RVA: 0x007979F8 File Offset: 0x00795BF8
		internal SPShare GetShareByAuthKey(ISPShareableByLinkObject sharedObject, string authKey, SPWeb systemWeb = null)
		{
			SPShare spshare2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetShareByAuthKey", TaggingUtilities.ReserveTag(19755090U), TaggingUtilities.ReserveTag(19755091U), TaggingUtilities.ReserveTag(19755092U), SPLogType.Engagement, null))
			{
				if (sharedObject == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755093U), "sharedObject cannot be null", null);
					throw new ArgumentNullException("sharedObject");
				}
				ULS.SendTraceTag(19755094U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingStorage::GetShareByAuthKey - ObjectId:{0}", new object[] { sharedObject.UniqueId.ToString() });
				SPWeb web = sharedObject.Web;
				SPSite site = web.Site;
				SPSharingStorageProvider spsharingStorageProvider = null;
				int num = this.SPSharingStorageProviders.Count<SPSharingStorageProvider>((SPSharingStorageProvider provider) => provider.EnabledForRead);
				if (num == 0)
				{
					num = 1;
					spsharingStorageProvider = this.SPSharingStorageProviders[0];
					ULS.SendTraceTag(20231627U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingStorage::GetShareByAuthKey - No enabled share storage providers, defaulting to first registered provider {0}.", new object[] { spsharingStorageProvider.Name });
				}
				SPShare[] array = new SPShare[num];
				int num2 = 0;
				bool flag = false;
				foreach (SPSharingStorageProvider spsharingStorageProvider2 in this.SPSharingStorageProviders)
				{
					try
					{
						if (spsharingStorageProvider2.EnabledForRead || spsharingStorageProvider2 == spsharingStorageProvider)
						{
							array[num2] = spsharingStorageProvider2.GetShareByAuthKey(sharedObject, authKey, systemWeb);
						}
						else
						{
							ULS.SendTraceTag(20231628U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for read, skipping trying to get share data ({1}, {2}, {3}).", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20231629U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to get share data from {0} storage provider ({1}, {2}, {3}): {4}", new object[] { spsharingStorageProvider2.Name, site.ID, web.ID, sharedObject.UniqueId, ex.Message });
						flag = true;
					}
					num2++;
				}
				SPShare spshare = this.BestShareFromAllStorage(array);
				if (spshare == null)
				{
					if (flag)
					{
						spreliabilityMonitor.UnexpectedFailure("SPSharingStorage::GetShareByAuthKey - No enabled share was found and one or more exceptions occurred while querying providers.", null);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22069973U), "SPSharingStorage::GetShareByAuthKey - No enabled share was found but all providers were queried successfully.", null);
					}
				}
				else
				{
					spreliabilityMonitor.Success(null);
				}
				spshare2 = spshare;
			}
			return spshare2;
		}

		// Token: 0x0601397D RID: 80253 RVA: 0x00797CD4 File Offset: 0x00795ED4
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
			foreach (SPSharingStorageProvider spsharingStorageProvider in this.SPSharingStorageProviders)
			{
				try
				{
					if (spsharingStorageProvider.EnabledForCreateOrUpdate)
					{
						bool flag3 = spsharingStorageProvider.TryUpdateShare(share, systemWeb);
						if (!flag3)
						{
							ULS.SendTraceTag(20231630U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Could not update share data in {0} storage provider ({1}, {2}, {3}, {4})", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id });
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
						ULS.SendTraceTag(20231631U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Storage provider {0} not enabled for update, skipping addition of new share data ({1}, {2}, {3}, {4}).", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20231632U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "An exception occured while trying to update share data in {0} storage provider ({1}, {2}, {3}, {4}): {5}", new object[] { spsharingStorageProvider.Name, site.ID, web.ID, sharedObject.UniqueId, share.Id, ex.Message });
				}
			}
			return flag;
		}

		// Token: 0x0400CC53 RID: 52307
		private List<SPSharingStorageProvider> SPSharingStorageProviders;

		// Token: 0x0400CC54 RID: 52308
		private SPSharingManager m_sharingManager;
	}
}
