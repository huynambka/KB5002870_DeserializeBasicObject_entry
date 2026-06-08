using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006BE RID: 1726
	public static class SPQuotaJobHelper
	{
		// Token: 0x060043B0 RID: 17328 RVA: 0x00218118 File Offset: 0x00216318
		internal static SPSiteSubscriptionQuotaUsage GetCachedDiskValues(Guid SubscriptionId)
		{
			SPSiteSubscriptionQuotaUsage spsiteSubscriptionQuotaUsage2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetCachedDiskStorageValues", TaggingUtilities.ReserveTag(6666071U), TaggingUtilities.ReserveTag(6666072U), TaggingUtilities.ReserveTag(6666073U), SPLogType.Engagement, null))
			{
				SPSiteSubscriptionQuotaUsage spsiteSubscriptionQuotaUsage = default(SPSiteSubscriptionQuotaUsage);
				using (SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(SubscriptionId, false))
				{
					if (sptenantStore == null)
					{
						ULS.SendTraceTag(6656287U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fundamental site does not exist for subscription {0}", new object[] { SubscriptionId });
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6666074U), "Fundamental site was not found.", null);
						return default(SPSiteSubscriptionQuotaUsage);
					}
					SPList splist = SPQuotaJobHelper.CreateOrGetQuotaList(sptenantStore);
					Dictionary<Guid, Guid> dictionary = (from db in sptenantStore.SiteSubscription.GetDiskUsedDatabases()
						select db.DatabaseId).ToDictionary<Guid, Guid>((Guid db) => db);
					ULS.SendTraceTag(6666075U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Fetching subscription cached disk values for subscription {0}", new object[] { SubscriptionId });
					spsiteSubscriptionQuotaUsage.QuotaAllocated = 0L;
					spsiteSubscriptionQuotaUsage.DiskUsed = 0L;
					SPListItemCollection items = splist.Items;
					if (items.Count == 0)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6666076U), string.Format("No storage values found in fun site for subscription {0}. Check timer job.", SubscriptionId), null);
						return SPQuotaJobHelper.GetSubscriptionQuota(sptenantStore.SiteSubscription);
					}
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						SPSiteSubscriptionQuotaUsage storageInfo = SPQuotaJobHelper.GetStorageInfo(splistItem);
						if (SPQuotaJobHelper.IsValidDatabaseRecord(splistItem, dictionary))
						{
							spsiteSubscriptionQuotaUsage.QuotaAllocated += storageInfo.QuotaAllocated;
							spsiteSubscriptionQuotaUsage.DiskUsed += storageInfo.DiskUsed;
						}
					}
				}
				spreliabilityMonitor.Success(null);
				spsiteSubscriptionQuotaUsage2 = spsiteSubscriptionQuotaUsage;
			}
			return spsiteSubscriptionQuotaUsage2;
		}

		// Token: 0x060043B1 RID: 17329 RVA: 0x00218380 File Offset: 0x00216580
		internal static void CleanUpDatabaseCache(SPTenantStore tenantStore)
		{
			SPListItemCollection items = SPQuotaJobHelper.CreateOrGetQuotaList(tenantStore).Items;
			List<SPListItem> list = new List<SPListItem>();
			Dictionary<Guid, Guid> dictionary = (from db in tenantStore.SiteSubscription.GetDiskUsedDatabases()
				select db.DatabaseId).ToDictionary<Guid, Guid>((Guid db) => db);
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (!SPQuotaJobHelper.IsValidDatabaseRecord(splistItem, dictionary))
				{
					list.Add(splistItem);
				}
			}
			ULS.SendTraceTag(6666077U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Removing {0} old or mismatched cached items for subscription {1}", new object[] { list.Count, tenantStore.SiteSubscriptionId });
			foreach (SPListItem splistItem2 in list)
			{
				splistItem2.Delete();
			}
		}

		// Token: 0x060043B2 RID: 17330 RVA: 0x002184C4 File Offset: 0x002166C4
		private static bool IsValidDatabaseRecord(SPListItem item, IDictionary<Guid, Guid> validContentDbs)
		{
			Guid databaseId = SPQuotaJobHelper.GetDatabaseId(item);
			DateTime lastUpdateTime = SPQuotaJobHelper.GetLastUpdateTime(item);
			return validContentDbs.ContainsKey(databaseId) && (DateTime.UtcNow - lastUpdateTime).TotalDays <= 3.0;
		}

		// Token: 0x060043B3 RID: 17331 RVA: 0x0021850C File Offset: 0x0021670C
		internal static SPListItem CreateOrGetStorageDatabaseRecord(SPContentDatabase db, SPTenantStore tenantStore)
		{
			SPList splist = SPQuotaJobHelper.CreateOrGetQuotaList(tenantStore);
			SPListItemCollection itemsByTitle = splist.GetItemsByTitle(db.DatabaseId.ToString(), 1U);
			SPListItem splistItem;
			if (itemsByTitle.Count == 0)
			{
				try
				{
					splistItem = splist.AddItem();
					splistItem["Title"] = db.DatabaseId.ToString();
					splistItem["LastUpdate"] = SPQuotaJobHelper.SharePointMinDate;
					splistItem["QuotaAssigned"] = 0;
					splistItem["DiskUsed"] = 0;
					splistItem["AutoStorageEnabled"] = false;
					splistItem.Update();
					return splistItem;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(6850652U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Problem creating new item to add to list. Message: {0}\nStack: {1}", new object[] { ex.Message, ex.StackTrace });
					return null;
				}
			}
			splistItem = itemsByTitle[0];
			return splistItem;
		}

		// Token: 0x060043B4 RID: 17332 RVA: 0x00218618 File Offset: 0x00216818
		internal static Guid GetDatabaseId(SPListItem item)
		{
			return Guid.Parse(item["Title"].ToString());
		}

		// Token: 0x060043B5 RID: 17333 RVA: 0x0021862F File Offset: 0x0021682F
		internal static DateTime GetLastUpdateTime(SPListItem item)
		{
			return (DateTime)item["LastUpdate"];
		}

		// Token: 0x060043B6 RID: 17334 RVA: 0x00218644 File Offset: 0x00216844
		internal static SPSiteSubscriptionQuotaUsage GetStorageInfo(SPListItem item)
		{
			return new SPSiteSubscriptionQuotaUsage
			{
				QuotaAllocated = (long)((double)item["QuotaAssigned"]),
				DiskUsed = (long)((double)item["DiskUsed"])
			};
		}

		// Token: 0x060043B7 RID: 17335 RVA: 0x0021868C File Offset: 0x0021688C
		internal static void SetStorageInfo(SPListItem item, SPSiteSubscriptionQuotaUsage storage)
		{
			item["LastUpdate"] = DateTime.UtcNow;
			item["QuotaAssigned"] = storage.QuotaAllocated;
			item["DiskUsed"] = storage.DiskUsed;
			item.Update();
		}

		// Token: 0x060043B8 RID: 17336 RVA: 0x002186E4 File Offset: 0x002168E4
		internal static bool GetAutoStorageStatus(SPListItem item)
		{
			bool flag;
			try
			{
				flag = (bool)item["AutoStorageEnabled"];
			}
			catch (Exception)
			{
				ULS.SendTraceTag(7952130U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Column fixup required for list {0} when getting the auto storage status.", new object[] { "ContnentDbQuotaAndUsage" });
				if (!item.ParentList.Fields.ContainsField("AutoStorageEnabled"))
				{
					item.ParentList.Fields.Add("AutoStorageEnabled", SPFieldType.Boolean, true);
					item.ParentList.Update();
				}
				item["AutoStorageEnabled"] = false;
				item.Update();
				flag = false;
			}
			return flag;
		}

		// Token: 0x060043B9 RID: 17337 RVA: 0x00218794 File Offset: 0x00216994
		internal static void SetAutoStorageStatus(SPListItem item, bool isAutomaticEnabled)
		{
			item["AutoStorageEnabled"] = isAutomaticEnabled;
			item.Update();
		}

		// Token: 0x060043BA RID: 17338 RVA: 0x002187B0 File Offset: 0x002169B0
		internal static void SetBulkAutoStorageStatus(SPTenantStore store, bool isAutomaticEnabled)
		{
			SPList splist = SPQuotaJobHelper.CreateOrGetQuotaList(store);
			SPListItemCollection items = splist.Items;
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				SPQuotaJobHelper.SetAutoStorageStatus(splistItem, isAutomaticEnabled);
			}
		}

		// Token: 0x060043BB RID: 17339 RVA: 0x00218818 File Offset: 0x00216A18
		private static SPList CreateOrGetQuotaList(SPTenantStore tenantStore)
		{
			SPList splist = null;
			try
			{
				splist = tenantStore.TryGetList("ContnentDbQuotaAndUsage");
			}
			catch (DirectoryNotFoundException)
			{
				ULS.SendTraceTag(7952131U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error occured when looking for list {0} in subscription {1}. Try creating new list.", new object[] { "ContnentDbQuotaAndUsage", tenantStore.SiteSubscriptionId });
			}
			if (splist != null)
			{
				return splist;
			}
			ULS.SendTraceTag(6325596U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "List {0} was not found for subscription {1}. Creating new list.", new object[] { "ContnentDbQuotaAndUsage", tenantStore.SiteSubscriptionId });
			splist = tenantStore.AddGenericList("ContnentDbQuotaAndUsage", "List of tenant content dbs with information relating to storage management");
			splist.Fields.Add("LastUpdate", SPFieldType.DateTime, true);
			splist.Fields.Add("QuotaAssigned", SPFieldType.Number, true);
			splist.Fields.Add("DiskUsed", SPFieldType.Number, true);
			splist.Fields.Add("AutoStorageEnabled", SPFieldType.Boolean, true);
			splist.Update();
			return splist;
		}

		// Token: 0x060043BC RID: 17340 RVA: 0x0021896C File Offset: 0x00216B6C
		internal static SPSiteSubscriptionQuotaUsage GetSubscriptionQuota(SPSiteSubscription subscription)
		{
			SPSiteSubscriptionQuotaUsage spsiteSubscriptionQuotaUsage2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AggregateStorageForSubscription", TaggingUtilities.ReserveTag(6666078U), TaggingUtilities.ReserveTag(6666079U), TaggingUtilities.ReserveTag(6666080U), SPLogType.Engagement, null))
			{
				SPSiteSubscriptionQuotaUsage spsiteSubscriptionQuotaUsage = (from db in subscription.GetDiskUsedDatabases()
					select SPQuotaJobHelper.GetSubscriptionQuota(db, subscription.Id.Id)).Aggregate(default(SPSiteSubscriptionQuotaUsage), delegate(SPSiteSubscriptionQuotaUsage acc, SPSiteSubscriptionQuotaUsage elem)
				{
					acc.DiskUsed += elem.DiskUsed;
					acc.QuotaAllocated += elem.QuotaAllocated;
					return acc;
				});
				spreliabilityMonitor.Success(null);
				spsiteSubscriptionQuotaUsage2 = spsiteSubscriptionQuotaUsage;
			}
			return spsiteSubscriptionQuotaUsage2;
		}

		// Token: 0x060043BD RID: 17341 RVA: 0x00218A2C File Offset: 0x00216C2C
		internal static SPSiteSubscriptionQuotaUsage GetSubscriptionQuota(SPContentDatabase db, Guid subscriptionId)
		{
			SPSiteSubscriptionQuotaUsage spsiteSubscriptionQuotaUsage2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AggregateStorageForDatabase", TaggingUtilities.ReserveTag(6666081U), TaggingUtilities.ReserveTag(6666082U), TaggingUtilities.ReserveTag(6666083U), SPLogType.Engagement, null))
			{
				SPSiteSubscriptionQuotaUsage spsiteSubscriptionQuotaUsage = SPQuotaJobHelper.QueryContentDatabaseForQuotaUsage(db, subscriptionId);
				spreliabilityMonitor.Success(null);
				spsiteSubscriptionQuotaUsage2 = spsiteSubscriptionQuotaUsage;
			}
			return spsiteSubscriptionQuotaUsage2;
		}

		// Token: 0x060043BE RID: 17342 RVA: 0x00218A94 File Offset: 0x00216C94
		private static SPSiteSubscriptionQuotaUsage QueryContentDatabaseForQuotaUsage(SPContentDatabase db, Guid subscriptionId)
		{
			SPSiteSubscriptionQuotaUsage spsiteSubscriptionQuotaUsage;
			spsiteSubscriptionQuotaUsage.DiskUsed = 0L;
			spsiteSubscriptionQuotaUsage.QuotaAllocated = 0L;
			if (db == null)
			{
				ULS.SendTraceTag(6666112U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database Id = {0} cannot be located.", new object[] { db.DatabaseId.ToString() });
				return spsiteSubscriptionQuotaUsage;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetQuotaUsageBySubscription(new Guid?(subscriptionId), new long?(0L), new int?(21)))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0))
						{
							spsiteSubscriptionQuotaUsage.DiskUsed = sqlDataReader.GetInt64(0);
						}
						if (!sqlDataReader.IsDBNull(1))
						{
							spsiteSubscriptionQuotaUsage.QuotaAllocated = sqlDataReader.GetInt64(1);
						}
					}
				}
			}
			int num = 1048576;
			spsiteSubscriptionQuotaUsage.DiskUsed /= (long)num;
			spsiteSubscriptionQuotaUsage.QuotaAllocated /= (long)num;
			return spsiteSubscriptionQuotaUsage;
		}

		// Token: 0x04002B2C RID: 11052
		private const string FunSiteQuotaListName = "ContnentDbQuotaAndUsage";

		// Token: 0x04002B2D RID: 11053
		private const string FunSiteQuotaListDescription = "List of tenant content dbs with information relating to storage management";

		// Token: 0x04002B2E RID: 11054
		private const string ContentDbIdKey = "Title";

		// Token: 0x04002B2F RID: 11055
		private const string LastUpdateKey = "LastUpdate";

		// Token: 0x04002B30 RID: 11056
		private const string QuotaPropertyKey = "QuotaAssigned";

		// Token: 0x04002B31 RID: 11057
		private const string UsagePropertyKey = "DiskUsed";

		// Token: 0x04002B32 RID: 11058
		private const string AutomaticStorageStatus = "AutoStorageEnabled";

		// Token: 0x04002B33 RID: 11059
		private const int CachedItemValidityRangeInDays = 3;

		// Token: 0x04002B34 RID: 11060
		internal static DateTime SharePointMinDate = new DateTime(1900, 1, 1);

		// Token: 0x020006BF RID: 1727
		private enum SQUFields
		{
			// Token: 0x04002B3B RID: 11067
			DiskUsed,
			// Token: 0x04002B3C RID: 11068
			QuotaAllocated
		}
	}
}
