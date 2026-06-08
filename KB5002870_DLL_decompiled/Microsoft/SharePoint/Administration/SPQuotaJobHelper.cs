using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

public static class SPQuotaJobHelper
{
	private enum SQUFields
	{
		DiskUsed,
		QuotaAllocated
	}

	private const string FunSiteQuotaListName = "ContnentDbQuotaAndUsage";

	private const string FunSiteQuotaListDescription = "List of tenant content dbs with information relating to storage management";

	private const string ContentDbIdKey = "Title";

	private const string LastUpdateKey = "LastUpdate";

	private const string QuotaPropertyKey = "QuotaAssigned";

	private const string UsagePropertyKey = "DiskUsed";

	private const string AutomaticStorageStatus = "AutoStorageEnabled";

	private const int CachedItemValidityRangeInDays = 3;

	internal static DateTime SharePointMinDate = new DateTime(1900, 1, 1);

	internal static SPSiteSubscriptionQuotaUsage GetCachedDiskValues(Guid SubscriptionId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetCachedDiskStorageValues", TaggingUtilities.ReserveTag(6666071u), TaggingUtilities.ReserveTag(6666072u), TaggingUtilities.ReserveTag(6666073u));
		SPSiteSubscriptionQuotaUsage result = default(SPSiteSubscriptionQuotaUsage);
		using (SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(SubscriptionId, useTenantStoreCache: false))
		{
			if (sPTenantStore == null)
			{
				ULS.SendTraceTag(6656287u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fundamental site does not exist for subscription {0}", SubscriptionId);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6666074u), "Fundamental site was not found.");
				return default(SPSiteSubscriptionQuotaUsage);
			}
			SPList sPList = CreateOrGetQuotaList(sPTenantStore);
			Dictionary<Guid, Guid> validContentDbs = (from db in sPTenantStore.SiteSubscription.GetDiskUsedDatabases()
				select db.DatabaseId).ToDictionary((Guid db) => db);
			ULS.SendTraceTag(6666075u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Fetching subscription cached disk values for subscription {0}", SubscriptionId);
			result.QuotaAllocated = 0L;
			result.DiskUsed = 0L;
			SPListItemCollection items = sPList.Items;
			if (items.Count == 0)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6666076u), $"No storage values found in fun site for subscription {SubscriptionId}. Check timer job.");
				return GetSubscriptionQuota(sPTenantStore.SiteSubscription);
			}
			foreach (SPListItem item in items)
			{
				SPSiteSubscriptionQuotaUsage storageInfo = GetStorageInfo(item);
				if (IsValidDatabaseRecord(item, validContentDbs))
				{
					result.QuotaAllocated += storageInfo.QuotaAllocated;
					result.DiskUsed += storageInfo.DiskUsed;
				}
			}
		}
		sPReliabilityMonitor.Success();
		return result;
	}

	internal static void CleanUpDatabaseCache(SPTenantStore tenantStore)
	{
		SPListItemCollection items = CreateOrGetQuotaList(tenantStore).Items;
		List<SPListItem> list = new List<SPListItem>();
		Dictionary<Guid, Guid> validContentDbs = (from db in tenantStore.SiteSubscription.GetDiskUsedDatabases()
			select db.DatabaseId).ToDictionary((Guid db) => db);
		foreach (SPListItem item in items)
		{
			if (!IsValidDatabaseRecord(item, validContentDbs))
			{
				list.Add(item);
			}
		}
		ULS.SendTraceTag(6666077u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Removing {0} old or mismatched cached items for subscription {1}", list.Count, tenantStore.SiteSubscriptionId);
		foreach (SPListItem item2 in list)
		{
			item2.Delete();
		}
	}

	private static bool IsValidDatabaseRecord(SPListItem item, IDictionary<Guid, Guid> validContentDbs)
	{
		Guid databaseId = GetDatabaseId(item);
		DateTime lastUpdateTime = GetLastUpdateTime(item);
		if (validContentDbs.ContainsKey(databaseId))
		{
			return (DateTime.UtcNow - lastUpdateTime).TotalDays <= 3.0;
		}
		return false;
	}

	internal static SPListItem CreateOrGetStorageDatabaseRecord(SPContentDatabase db, SPTenantStore tenantStore)
	{
		SPList sPList = CreateOrGetQuotaList(tenantStore);
		SPListItemCollection itemsByTitle = sPList.GetItemsByTitle(db.DatabaseId.ToString(), 1u);
		SPListItem sPListItem;
		if (itemsByTitle.Count == 0)
		{
			try
			{
				sPListItem = sPList.AddItem();
				sPListItem["Title"] = db.DatabaseId.ToString();
				sPListItem["LastUpdate"] = SharePointMinDate;
				sPListItem["QuotaAssigned"] = 0;
				sPListItem["DiskUsed"] = 0;
				sPListItem["AutoStorageEnabled"] = false;
				sPListItem.Update();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(6850652u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Problem creating new item to add to list. Message: {0}\nStack: {1}", ex.Message, ex.StackTrace);
				return null;
			}
		}
		else
		{
			sPListItem = itemsByTitle[0];
		}
		return sPListItem;
	}

	internal static Guid GetDatabaseId(SPListItem item)
	{
		return Guid.Parse(item["Title"].ToString());
	}

	internal static DateTime GetLastUpdateTime(SPListItem item)
	{
		return (DateTime)item["LastUpdate"];
	}

	internal static SPSiteSubscriptionQuotaUsage GetStorageInfo(SPListItem item)
	{
		return new SPSiteSubscriptionQuotaUsage
		{
			QuotaAllocated = (long)(double)item["QuotaAssigned"],
			DiskUsed = (long)(double)item["DiskUsed"]
		};
	}

	internal static void SetStorageInfo(SPListItem item, SPSiteSubscriptionQuotaUsage storage)
	{
		item["LastUpdate"] = DateTime.UtcNow;
		item["QuotaAssigned"] = storage.QuotaAllocated;
		item["DiskUsed"] = storage.DiskUsed;
		item.Update();
	}

	internal static bool GetAutoStorageStatus(SPListItem item)
	{
		try
		{
			return (bool)item["AutoStorageEnabled"];
		}
		catch (Exception)
		{
			ULS.SendTraceTag(7952130u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Column fixup required for list {0} when getting the auto storage status.", "ContnentDbQuotaAndUsage");
			if (!item.ParentList.Fields.ContainsField("AutoStorageEnabled"))
			{
				item.ParentList.Fields.Add("AutoStorageEnabled", SPFieldType.Boolean, bRequired: true);
				item.ParentList.Update();
			}
			item["AutoStorageEnabled"] = false;
			item.Update();
			return false;
		}
	}

	internal static void SetAutoStorageStatus(SPListItem item, bool isAutomaticEnabled)
	{
		item["AutoStorageEnabled"] = isAutomaticEnabled;
		item.Update();
	}

	internal static void SetBulkAutoStorageStatus(SPTenantStore store, bool isAutomaticEnabled)
	{
		SPList sPList = CreateOrGetQuotaList(store);
		SPListItemCollection items = sPList.Items;
		foreach (SPListItem item in items)
		{
			SetAutoStorageStatus(item, isAutomaticEnabled);
		}
	}

	private static SPList CreateOrGetQuotaList(SPTenantStore tenantStore)
	{
		SPList sPList = null;
		try
		{
			sPList = tenantStore.TryGetList("ContnentDbQuotaAndUsage");
		}
		catch (DirectoryNotFoundException)
		{
			ULS.SendTraceTag(7952131u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error occured when looking for list {0} in subscription {1}. Try creating new list.", "ContnentDbQuotaAndUsage", tenantStore.SiteSubscriptionId);
		}
		if (sPList != null)
		{
			return sPList;
		}
		ULS.SendTraceTag(6325596u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "List {0} was not found for subscription {1}. Creating new list.", "ContnentDbQuotaAndUsage", tenantStore.SiteSubscriptionId);
		sPList = tenantStore.AddGenericList("ContnentDbQuotaAndUsage", "List of tenant content dbs with information relating to storage management");
		sPList.Fields.Add("LastUpdate", SPFieldType.DateTime, bRequired: true);
		sPList.Fields.Add("QuotaAssigned", SPFieldType.Number, bRequired: true);
		sPList.Fields.Add("DiskUsed", SPFieldType.Number, bRequired: true);
		sPList.Fields.Add("AutoStorageEnabled", SPFieldType.Boolean, bRequired: true);
		sPList.Update();
		return sPList;
	}

	internal static SPSiteSubscriptionQuotaUsage GetSubscriptionQuota(SPSiteSubscription subscription)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AggregateStorageForSubscription", TaggingUtilities.ReserveTag(6666078u), TaggingUtilities.ReserveTag(6666079u), TaggingUtilities.ReserveTag(6666080u));
		SPSiteSubscriptionQuotaUsage result = (from db in subscription.GetDiskUsedDatabases()
			select GetSubscriptionQuota(db, subscription.Id.Id)).Aggregate(default(SPSiteSubscriptionQuotaUsage), delegate(SPSiteSubscriptionQuotaUsage acc, SPSiteSubscriptionQuotaUsage elem)
		{
			acc.DiskUsed += elem.DiskUsed;
			acc.QuotaAllocated += elem.QuotaAllocated;
			return acc;
		});
		sPReliabilityMonitor.Success();
		return result;
	}

	internal static SPSiteSubscriptionQuotaUsage GetSubscriptionQuota(SPContentDatabase db, Guid subscriptionId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AggregateStorageForDatabase", TaggingUtilities.ReserveTag(6666081u), TaggingUtilities.ReserveTag(6666082u), TaggingUtilities.ReserveTag(6666083u));
		SPSiteSubscriptionQuotaUsage result = QueryContentDatabaseForQuotaUsage(db, subscriptionId);
		sPReliabilityMonitor.Success();
		return result;
	}

	private static SPSiteSubscriptionQuotaUsage QueryContentDatabaseForQuotaUsage(SPContentDatabase db, Guid subscriptionId)
	{
		SPSiteSubscriptionQuotaUsage result = default(SPSiteSubscriptionQuotaUsage);
		result.DiskUsed = 0L;
		result.QuotaAllocated = 0L;
		if (db == null)
		{
			ULS.SendTraceTag(6666112u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database Id = {0} cannot be located.", db.DatabaseId.ToString());
			return result;
		}
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetQuotaUsageBySubscription(subscriptionId, 0L, 21))
		{
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					result.DiskUsed = sqlDataReader.GetInt64(0);
				}
				if (!sqlDataReader.IsDBNull(1))
				{
					result.QuotaAllocated = sqlDataReader.GetInt64(1);
				}
			}
		}
		int num = 1048576;
		result.DiskUsed /= num;
		result.QuotaAllocated /= num;
		return result;
	}
}
