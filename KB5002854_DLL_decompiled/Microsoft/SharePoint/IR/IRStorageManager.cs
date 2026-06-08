using System;
using System.Collections.ObjectModel;
using System.Reflection;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class IRStorageManager : IIRStorageManager
{
	private IIRStorage<IRCollection> iRCollectionStorage;

	private IIRStorage<IRReference> iRReferenceStorage;

	private IIRStorage<IRReferenceCollection> iRReferenceCollectionStorage;

	internal IRStorageManager(IIRFactory iirfactory)
	{
		iRCollectionStorage = iirfactory.CreateCollection();
		iRReferenceStorage = iirfactory.CreateReference();
		iRReferenceCollectionStorage = iirfactory.CreateReferenceCollection();
	}

	internal static IRStorageManager GetSPIRStorageManager()
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_GetSPIRStorageManager);
			try
			{
				string storageSiteUrl = ItemReferenceUtil.GetStorageSiteUrl();
				IRStorageManager sPIRStorageManager = GetSPIRStorageManager(storageSiteUrl);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return sPIRStorageManager;
			}
			catch (Exception ex)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "GetSPIRStorageManager", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 56);
			}
		}
		string storageSiteUrl2 = ItemReferenceUtil.GetStorageSiteUrl();
		return GetSPIRStorageManager(storageSiteUrl2);
	}

	internal static IRStorageManager GetSPIRStorageManager(string storageSiteUrl)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_GetSPIRStorageManagerUrl);
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetSPIRStorageManager", TaggingUtilities.ReserveTag(19527651u), TaggingUtilities.ReserveTag(19527680u), TaggingUtilities.ReserveTag(19527681u));
			try
			{
				IRStorageManager itemRefMgr = null;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using SPSite sPSite = new SPSite(storageSiteUrl);
					using SPWeb web = sPSite.OpenWeb();
					itemRefMgr = GetSPIRStorageManagerInternal(web);
				});
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return itemRefMgr;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "GetSPIRStorageManager", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 106);
			}
		}
		using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("GetSPIRStorageManager", TaggingUtilities.ReserveTag(34997344u), TaggingUtilities.ReserveTag(34997345u), TaggingUtilities.ReserveTag(34997346u));
		try
		{
			IRStorageManager itemRefMgr2 = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(storageSiteUrl);
				using SPWeb web = sPSite.OpenWeb();
				itemRefMgr2 = GetSPIRStorageManagerInternal(web);
			});
			return itemRefMgr2;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor2.UnexpectedFailure(ex2.ToString());
			throw;
		}
	}

	internal static IRStorageManager GetSPIRStorageManager(SPWeb odbWeb)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_GetSPIRStorageManagerWeb);
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetSPIRStorageManagerByODB", TaggingUtilities.ReserveTag(20490318u), TaggingUtilities.ReserveTag(20490319u), TaggingUtilities.ReserveTag(20490320u));
			try
			{
				if (!ItemReferenceUtil.IsItemReferenceStorageEnabledForODB(odbWeb.Site))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21104462u), "Flight is not turned on.");
					((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)1, "Flight is not turned on.", 0, (string)null);
					throw new SPExperimentalFeatureException();
				}
				IRStorageManager sPIRStorageManagerInternal = GetSPIRStorageManagerInternal(odbWeb);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return sPIRStorageManagerInternal;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "GetSPIRStorageManager", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 179);
			}
		}
		using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("GetSPIRStorageManagerByODB", TaggingUtilities.ReserveTag(34997347u), TaggingUtilities.ReserveTag(34997376u), TaggingUtilities.ReserveTag(34997377u));
		try
		{
			if (!ItemReferenceUtil.IsItemReferenceStorageEnabledForODB(odbWeb.Site))
			{
				sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(34997378u), "Flight is not turned on.");
				throw new SPExperimentalFeatureException();
			}
			return GetSPIRStorageManagerInternal(odbWeb);
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor2.UnexpectedFailure(ex2.ToString());
			throw;
		}
	}

	private static IRStorageManager GetSPIRStorageManagerInternal(SPWeb web)
	{
		SPIRFactory iirfactory = new SPIRFactory(web);
		return new IRStorageManager(iirfactory);
	}

	public bool CollectionExists(string compositeKey)
	{
		return iRCollectionStorage.Exists(compositeKey);
	}

	public IRCollection CollectionCreate(IRCollection iRCollection)
	{
		return iRCollectionStorage.CreateItem(iRCollection);
	}

	public IRCollection CollectionRead(Guid collectionId)
	{
		return iRCollectionStorage.ReadItem(collectionId);
	}

	public Collection<IRCollection> CollectionReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort)
	{
		return iRCollectionStorage.ReadItems(skip, limit, sortFieldName, isAscendingSort, isHidden: false, allowExternal: true, allowInaccessible: false);
	}

	public IRCollection CollectionUpdate(IRCollection iRCollection)
	{
		return iRCollectionStorage.UpdateItem(iRCollection);
	}

	public IRCollection CollectionUpsert(IRCollection iRCollection)
	{
		return iRCollectionStorage.Upsert(iRCollection);
	}

	public void CollectionDelete(Guid collectionId)
	{
		iRCollectionStorage.DeleteItem(collectionId);
	}

	public bool ReferenceExists(string compositeKey)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceExists);
			try
			{
				bool result = iRReferenceStorage.Exists(compositeKey);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return result;
			}
			catch (Exception ex)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceExists", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 277);
			}
		}
		return iRReferenceStorage.Exists(compositeKey);
	}

	public IRReference ReferenceCreate(IRReference iRReference)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceCreate);
			try
			{
				IRReference result = iRReferenceStorage.CreateItem(iRReference);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return result;
			}
			catch (Exception ex)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceCreate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 310);
			}
		}
		return iRReferenceStorage.CreateItem(iRReference);
	}

	public IRReference ReferenceRead(Guid referenceId)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceRead);
			try
			{
				IRReference result = iRReferenceStorage.ReadItem(referenceId);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return result;
			}
			catch (Exception ex)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceRead", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 343);
			}
		}
		return iRReferenceStorage.ReadItem(referenceId);
	}

	public Collection<IRReference> ReferenceReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceReadAllItems);
			try
			{
				Collection<IRReference> result = iRReferenceStorage.ReadItems(skip, limit, sortFieldName, isAscendingSort, isHidden, allowExternal, allowInaccessible);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return result;
			}
			catch (Exception ex)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceReadAllItems", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 376);
			}
		}
		return iRReferenceStorage.ReadItems(skip, limit, sortFieldName, isAscendingSort, isHidden, allowExternal, allowInaccessible);
	}

	public IRReference ReferenceUpdate(IRReference iRReference)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceUpdate);
			try
			{
				IRReference result = iRReferenceStorage.UpdateItem(iRReference);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return result;
			}
			catch (Exception ex)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceUpdate", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 409);
			}
		}
		return iRReferenceStorage.UpdateItem(iRReference);
	}

	public IRReference ReferenceUpsert(IRReference iRReference)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceUpsert);
			try
			{
				IRReference result = iRReferenceStorage.Upsert(iRReference);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return result;
			}
			catch (Exception ex)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceUpsert", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 442);
			}
		}
		return iRReferenceStorage.Upsert(iRReference);
	}

	public void ReferenceDelete(Guid referenceId)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceStorageKillSwitch, "1/16/2018", "CILItemReferenceStorageKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_Storage, SPOperationId.ItemReference_Storage_ReferenceDelete);
			try
			{
				iRReferenceStorage.DeleteItem(referenceId);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return;
			}
			catch (Exception ex)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ReferenceDelete", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\IRStorageManager.cs", 474);
			}
		}
		iRReferenceStorage.DeleteItem(referenceId);
	}

	public bool ReferenceCollectionExists(string compositeKey)
	{
		return iRReferenceCollectionStorage.Exists(compositeKey);
	}

	public IRReferenceCollection ReferenceCollectionCreate(IRReferenceCollection iRReferenceCollection)
	{
		return iRReferenceCollectionStorage.CreateItem(iRReferenceCollection);
	}

	public IRReferenceCollection ReferenceCollectionRead(Guid referenceCollectionId)
	{
		return iRReferenceCollectionStorage.ReadItem(referenceCollectionId);
	}

	public Collection<IRReferenceCollection> ReferenceCollectionReadAllItems(int skip, int limit, string sortFieldName, bool isAscendingSort)
	{
		return iRReferenceCollectionStorage.ReadItems(skip, limit, sortFieldName, isAscendingSort, isHidden: false, allowExternal: false, allowInaccessible: false);
	}

	public IRReferenceCollection ReferenceCollectionUpdate(IRReferenceCollection iRReferenceCollection)
	{
		return iRReferenceCollectionStorage.UpdateItem(iRReferenceCollection);
	}

	public IRReferenceCollection ReferenceCollectionUpsert(IRReferenceCollection iRReferenceCollection)
	{
		return iRReferenceCollectionStorage.Upsert(iRReferenceCollection);
	}

	public void ReferenceCollectionDelete(Guid referenceCollectionId)
	{
		iRReferenceCollectionStorage.DeleteItem(referenceCollectionId);
	}
}
