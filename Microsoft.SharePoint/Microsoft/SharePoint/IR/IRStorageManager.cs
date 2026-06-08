using System;
using System.Collections.ObjectModel;
using System.Reflection;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BE3 RID: 7139
	internal class IRStorageManager : IIRStorageManager
	{
		// Token: 0x06011B70 RID: 72560 RVA: 0x006D92AA File Offset: 0x006D74AA
		internal IRStorageManager(IIRFactory iirfactory)
		{
			this.iRCollectionStorage = iirfactory.CreateCollection();
			this.iRReferenceStorage = iirfactory.CreateReference();
			this.iRReferenceCollectionStorage = iirfactory.CreateReferenceCollection();
		}

		// Token: 0x06011B71 RID: 72561 RVA: 0x006D92D8 File Offset: 0x006D74D8
		internal static IRStorageManager GetSPIRStorageManager()
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_GetSPIRStorageManager);
				try
				{
					string storageSiteUrl = ItemReferenceUtil.GetStorageSiteUrl();
					IRStorageManager spirstorageManager = IRStorageManager.GetSPIRStorageManager(storageSiteUrl);
					itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					return spirstorageManager;
				}
				catch (Exception ex)
				{
					itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					throw;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "GetSPIRStorageManager", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 56);
				}
			}
			string storageSiteUrl2 = ItemReferenceUtil.GetStorageSiteUrl();
			return IRStorageManager.GetSPIRStorageManager(storageSiteUrl2);
		}

		// Token: 0x06011B72 RID: 72562 RVA: 0x006D9478 File Offset: 0x006D7678
		internal static IRStorageManager GetSPIRStorageManager(string storageSiteUrl)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_GetSPIRStorageManagerUrl);
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetSPIRStorageManager", TaggingUtilities.ReserveTag(19527651U), TaggingUtilities.ReserveTag(19527680U), TaggingUtilities.ReserveTag(19527681U), SPLogType.Engagement, null))
				{
					try
					{
						IRStorageManager itemRefMgr3 = null;
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(storageSiteUrl))
							{
								using (SPWeb spweb = spsite.OpenWeb())
								{
									itemRefMgr3 = IRStorageManager.GetSPIRStorageManagerInternal(spweb);
								}
							}
						});
						itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
						return itemRefMgr3;
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
						itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
						throw;
					}
					finally
					{
						SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "GetSPIRStorageManager", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 106);
					}
				}
			}
			IRStorageManager itemRefMgr2;
			using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor("GetSPIRStorageManager", TaggingUtilities.ReserveTag(34997344U), TaggingUtilities.ReserveTag(34997345U), TaggingUtilities.ReserveTag(34997346U), SPLogType.Engagement, null))
			{
				try
				{
					IRStorageManager itemRefMgr = null;
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using (SPSite spsite2 = new SPSite(storageSiteUrl))
						{
							using (SPWeb spweb2 = spsite2.OpenWeb())
							{
								itemRefMgr = IRStorageManager.GetSPIRStorageManagerInternal(spweb2);
							}
						}
					});
					itemRefMgr2 = itemRefMgr;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor2.UnexpectedFailure(ex2.ToString(), null);
					throw;
				}
			}
			return itemRefMgr2;
		}

		// Token: 0x06011B73 RID: 72563 RVA: 0x006D963C File Offset: 0x006D783C
		internal static IRStorageManager GetSPIRStorageManager(SPWeb odbWeb)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_GetSPIRStorageManagerWeb);
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetSPIRStorageManagerByODB", TaggingUtilities.ReserveTag(20490318U), TaggingUtilities.ReserveTag(20490319U), TaggingUtilities.ReserveTag(20490320U), SPLogType.Engagement, null))
				{
					try
					{
						if (!ItemReferenceUtil.IsItemReferenceStorageEnabledForODB(odbWeb.Site))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21104462U), "Flight is not turned on.", null);
							itemReferenceQosEvent.SetResult(QosErrorType.ExpectedFailure, "Flight is not turned on.", 0, null);
							throw new SPExperimentalFeatureException();
						}
						IRStorageManager spirstorageManagerInternal = IRStorageManager.GetSPIRStorageManagerInternal(odbWeb);
						itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
						return spirstorageManagerInternal;
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
						itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
						throw;
					}
					finally
					{
						SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "GetSPIRStorageManager", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 179);
					}
				}
			}
			IRStorageManager spirstorageManagerInternal2;
			using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor("GetSPIRStorageManagerByODB", TaggingUtilities.ReserveTag(34997347U), TaggingUtilities.ReserveTag(34997376U), TaggingUtilities.ReserveTag(34997377U), SPLogType.Engagement, null))
			{
				try
				{
					if (!ItemReferenceUtil.IsItemReferenceStorageEnabledForODB(odbWeb.Site))
					{
						spreliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(34997378U), "Flight is not turned on.", null);
						throw new SPExperimentalFeatureException();
					}
					spirstorageManagerInternal2 = IRStorageManager.GetSPIRStorageManagerInternal(odbWeb);
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor2.UnexpectedFailure(ex2.ToString(), null);
					throw;
				}
			}
			return spirstorageManagerInternal2;
		}

		// Token: 0x06011B74 RID: 72564 RVA: 0x006D9804 File Offset: 0x006D7A04
		private static IRStorageManager GetSPIRStorageManagerInternal(SPWeb web)
		{
			SPIRFactory spirfactory = new SPIRFactory(web);
			return new IRStorageManager(spirfactory);
		}

		// Token: 0x06011B75 RID: 72565 RVA: 0x006D981E File Offset: 0x006D7A1E
		public bool CollectionExists(string compositeKey)
		{
			return this.iRCollectionStorage.Exists(compositeKey);
		}

		// Token: 0x06011B76 RID: 72566 RVA: 0x006D982C File Offset: 0x006D7A2C
		public IRCollection CollectionCreate(IRCollection iRCollection)
		{
			return this.iRCollectionStorage.CreateItem(iRCollection);
		}

		// Token: 0x06011B77 RID: 72567 RVA: 0x006D983A File Offset: 0x006D7A3A
		public IRCollection CollectionRead(Guid collectionId)
		{
			return this.iRCollectionStorage.ReadItem(collectionId);
		}

		// Token: 0x06011B78 RID: 72568 RVA: 0x006D9848 File Offset: 0x006D7A48
		public Collection<IRCollection> CollectionReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort)
		{
			return this.iRCollectionStorage.ReadItems(skip, limit, sortFieldName, isAscendingSort, false, true, false);
		}

		// Token: 0x06011B79 RID: 72569 RVA: 0x006D985D File Offset: 0x006D7A5D
		public IRCollection CollectionUpdate(IRCollection iRCollection)
		{
			return this.iRCollectionStorage.UpdateItem(iRCollection);
		}

		// Token: 0x06011B7A RID: 72570 RVA: 0x006D986B File Offset: 0x006D7A6B
		public IRCollection CollectionUpsert(IRCollection iRCollection)
		{
			return this.iRCollectionStorage.Upsert(iRCollection);
		}

		// Token: 0x06011B7B RID: 72571 RVA: 0x006D9879 File Offset: 0x006D7A79
		public void CollectionDelete(Guid collectionId)
		{
			this.iRCollectionStorage.DeleteItem(collectionId);
		}

		// Token: 0x06011B7C RID: 72572 RVA: 0x006D9888 File Offset: 0x006D7A88
		public bool ReferenceExists(string compositeKey)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceExists);
				try
				{
					bool flag = this.iRReferenceStorage.Exists(compositeKey);
					itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					return flag;
				}
				catch (Exception ex)
				{
					itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					throw;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceExists", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 277);
				}
			}
			return this.iRReferenceStorage.Exists(compositeKey);
		}

		// Token: 0x06011B7D RID: 72573 RVA: 0x006D9940 File Offset: 0x006D7B40
		public IRReference ReferenceCreate(IRReference iRReference)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceCreate);
				try
				{
					IRReference irreference = this.iRReferenceStorage.CreateItem(iRReference);
					itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					return irreference;
				}
				catch (Exception ex)
				{
					itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					throw;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceCreate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 310);
				}
			}
			return this.iRReferenceStorage.CreateItem(iRReference);
		}

		// Token: 0x06011B7E RID: 72574 RVA: 0x006D99F8 File Offset: 0x006D7BF8
		public IRReference ReferenceRead(Guid referenceId)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceRead);
				try
				{
					IRReference irreference = this.iRReferenceStorage.ReadItem(referenceId);
					itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					return irreference;
				}
				catch (Exception ex)
				{
					itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					throw;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceRead", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 343);
				}
			}
			return this.iRReferenceStorage.ReadItem(referenceId);
		}

		// Token: 0x06011B7F RID: 72575 RVA: 0x006D9AB0 File Offset: 0x006D7CB0
		public Collection<IRReference> ReferenceReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceReadAllItems);
				try
				{
					Collection<IRReference> collection = this.iRReferenceStorage.ReadItems(skip, limit, sortFieldName, isAscendingSort, isHidden, allowExternal, allowInaccessible);
					itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					return collection;
				}
				catch (Exception ex)
				{
					itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					throw;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceReadAllItems", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 376);
				}
			}
			return this.iRReferenceStorage.ReadItems(skip, limit, sortFieldName, isAscendingSort, isHidden, allowExternal, allowInaccessible);
		}

		// Token: 0x06011B80 RID: 72576 RVA: 0x006D9B7C File Offset: 0x006D7D7C
		public IRReference ReferenceUpdate(IRReference iRReference)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceUpdate);
				try
				{
					IRReference irreference = this.iRReferenceStorage.UpdateItem(iRReference);
					itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					return irreference;
				}
				catch (Exception ex)
				{
					itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					throw;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceUpdate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 409);
				}
			}
			return this.iRReferenceStorage.UpdateItem(iRReference);
		}

		// Token: 0x06011B81 RID: 72577 RVA: 0x006D9C34 File Offset: 0x006D7E34
		public IRReference ReferenceUpsert(IRReference iRReference)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceUpsert);
				try
				{
					IRReference irreference = this.iRReferenceStorage.Upsert(iRReference);
					itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					return irreference;
				}
				catch (Exception ex)
				{
					itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					throw;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceUpsert", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 442);
				}
			}
			return this.iRReferenceStorage.Upsert(iRReference);
		}

		// Token: 0x06011B82 RID: 72578 RVA: 0x006D9CEC File Offset: 0x006D7EEC
		public void ReferenceDelete(Guid referenceId)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceDelete);
				try
				{
					try
					{
						this.iRReferenceStorage.DeleteItem(referenceId);
						itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					}
					catch (Exception ex)
					{
						itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
						throw;
					}
					return;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceDelete", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 474);
				}
			}
			this.iRReferenceStorage.DeleteItem(referenceId);
		}

		// Token: 0x06011B83 RID: 72579 RVA: 0x006D9DA0 File Offset: 0x006D7FA0
		public bool ReferenceCollectionExists(string compositeKey)
		{
			return this.iRReferenceCollectionStorage.Exists(compositeKey);
		}

		// Token: 0x06011B84 RID: 72580 RVA: 0x006D9DAE File Offset: 0x006D7FAE
		public IRReferenceCollection ReferenceCollectionCreate(IRReferenceCollection iRReferenceCollection)
		{
			return this.iRReferenceCollectionStorage.CreateItem(iRReferenceCollection);
		}

		// Token: 0x06011B85 RID: 72581 RVA: 0x006D9DBC File Offset: 0x006D7FBC
		public IRReferenceCollection ReferenceCollectionRead(Guid referenceCollectionId)
		{
			return this.iRReferenceCollectionStorage.ReadItem(referenceCollectionId);
		}

		// Token: 0x06011B86 RID: 72582 RVA: 0x006D9DCA File Offset: 0x006D7FCA
		public Collection<IRReferenceCollection> ReferenceCollectionReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort)
		{
			return this.iRReferenceCollectionStorage.ReadItems(skip, limit, sortFieldName, isAscendingSort, false, false, false);
		}

		// Token: 0x06011B87 RID: 72583 RVA: 0x006D9DDF File Offset: 0x006D7FDF
		public IRReferenceCollection ReferenceCollectionUpdate(IRReferenceCollection iRReferenceCollection)
		{
			return this.iRReferenceCollectionStorage.UpdateItem(iRReferenceCollection);
		}

		// Token: 0x06011B88 RID: 72584 RVA: 0x006D9DED File Offset: 0x006D7FED
		public IRReferenceCollection ReferenceCollectionUpsert(IRReferenceCollection iRReferenceCollection)
		{
			return this.iRReferenceCollectionStorage.Upsert(iRReferenceCollection);
		}

		// Token: 0x06011B89 RID: 72585 RVA: 0x006D9DFB File Offset: 0x006D7FFB
		public void ReferenceCollectionDelete(Guid referenceCollectionId)
		{
			this.iRReferenceCollectionStorage.DeleteItem(referenceCollectionId);
		}

		// Token: 0x0400B9EB RID: 47595
		private IIRStorage<IRCollection> iRCollectionStorage;

		// Token: 0x0400B9EC RID: 47596
		private IIRStorage<IRReference> iRReferenceStorage;

		// Token: 0x0400B9ED RID: 47597
		private IIRStorage<IRReferenceCollection> iRReferenceCollectionStorage;
	}
}
