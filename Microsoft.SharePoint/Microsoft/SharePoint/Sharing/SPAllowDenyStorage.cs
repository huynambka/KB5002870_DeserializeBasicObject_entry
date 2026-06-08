using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E78 RID: 7800
	internal static class SPAllowDenyStorage
	{
		// Token: 0x060133FF RID: 78847 RVA: 0x00764B1C File Offset: 0x00762D1C
		internal static void EnumerateItems(ICollection items, out ICollection<SPAllowDenyItem> allowItems, out ICollection<SPAllowDenyItem> denyItems)
		{
			ICollection<SPAllowDenyItem> allowItemsTemp = new Collection<SPAllowDenyItem>();
			ICollection<SPAllowDenyItem> denyItemsTemp = new Collection<SPAllowDenyItem>();
			SPAllowDenyStorage.EnumerateItems(items, delegate(SPAllowDenyItemType itemType, SPAllowDenyItem item)
			{
				if (itemType == SPAllowDenyItemType.Allow)
				{
					allowItemsTemp.Add(item);
					return;
				}
				denyItemsTemp.Add(item);
			});
			allowItems = allowItemsTemp;
			denyItems = denyItemsTemp;
		}

		// Token: 0x06013400 RID: 78848 RVA: 0x00764B68 File Offset: 0x00762D68
		internal static void EnumerateItems(ICollection items, SPAllowDenyStorage.ItemCallback callback)
		{
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (splistItem == null)
				{
					throw new SPException("Unabled to parse items");
				}
				SPAllowDenyItem spallowDenyItem = new SPAllowDenyItem();
				object obj2 = splistItem["SiteID"];
				Guid guid = Guid.Empty;
				if (obj2 != null)
				{
					guid = Guid.Parse(obj2.ToString());
				}
				object obj3 = splistItem["DomainName"];
				string text = string.Empty;
				if (obj3 != null)
				{
					text = obj3.ToString();
				}
				object obj4 = splistItem["Type"];
				string text2 = string.Empty;
				if (obj4 != null)
				{
					text2 = obj4.ToString();
				}
				spallowDenyItem.SiteIdGuid = guid;
				spallowDenyItem.DomainName = text;
				SPAllowDenyItemType spallowDenyItemType;
				if (!Enum.TryParse<SPAllowDenyItemType>(text2, out spallowDenyItemType))
				{
					throw new SPException("Unabled to parse items");
				}
				callback(spallowDenyItemType, spallowDenyItem);
			}
		}

		// Token: 0x06013401 RID: 78849 RVA: 0x00764D28 File Offset: 0x00762F28
		internal static void EnsureList(Guid siteSubscriptionId, SPAllowDenyStorage.SPListCallback callback)
		{
			SPAllowDenyStorage.<>c__DisplayClass5 CS$<>8__locals1 = new SPAllowDenyStorage.<>c__DisplayClass5();
			CS$<>8__locals1.callback = callback;
			SPArgumentHelper.LogAndThrowOnDefault<Guid>(TaggingUtilities.ReserveTag(20500955U), ULSCat.msoulscat_WSS_Auth, "siteSubscriptionId", siteSubscriptionId);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20500956U), ULSCat.msoulscat_WSS_Auth, "callback", CS$<>8__locals1.callback);
			ULS.SendTraceTag(16798796U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "SiteSubscriptionId: {0}, try to load the tenant store", new object[] { siteSubscriptionId.ToString() });
			using (SPTenantStore tenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, false))
			{
				SPSecurity.RunWithElevatedSiteAndWeb(tenantStore.FundamentalWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					SPSecurity.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
					{
						SPList splist = tenantStore.TryGetList("Allow Deny List");
						ULS.SendTraceTag(16798797U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Try to get AllowDenyList");
						if (splist != null)
						{
							SPQuery spquery = new SPQuery();
							spquery.Query = string.Format(CultureInfo.InvariantCulture, "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE'><FieldRef Name='{0}'/></OrderBy>", new object[] { "DomainName" });
							spquery.RowLimit = 5000U;
							do
							{
								SPListItemCollection items = splist.GetItems(spquery);
								spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
								CS$<>8__locals1.callback(items);
							}
							while (spquery.ListItemCollectionPosition != null);
						}
					});
				});
			}
		}

		// Token: 0x06013402 RID: 78850 RVA: 0x00764E0C File Offset: 0x0076300C
		private static ICollection<SPAllowDenyItem> EnumDiffItems(ICollection<SPAllowDenyItem> first, ICollection<SPAllowDenyItem> second)
		{
			ICollection<SPAllowDenyItem> collection = new Collection<SPAllowDenyItem>();
			foreach (SPAllowDenyItem spallowDenyItem in first)
			{
				if (!second.Contains(spallowDenyItem))
				{
					collection.Add(spallowDenyItem);
				}
			}
			return collection;
		}

		// Token: 0x06013403 RID: 78851 RVA: 0x00764E64 File Offset: 0x00763064
		internal static void FlushCache(SPTenantStore tenantStore, List<SPAllowDenyItem> allowList, List<SPAllowDenyItem> denyList)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AllowDenyListStorage.FlushCache", TaggingUtilities.ReserveTag(16798798U), TaggingUtilities.ReserveTag(16798799U), TaggingUtilities.ReserveTag(16798800U), SPLogType.Engagement, null))
			{
				if (allowList == null)
				{
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.UnexpectedFailure("AllowDenyListStorage.FlushCache: allowList is null.", null);
					}
					throw new SPException("Allow list is null.");
				}
				if (denyList == null)
				{
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.UnexpectedFailure("AllowDenyListStorage.FlushCache: denyList is null.", null);
					}
					throw new SPException("Deny list is null.");
				}
				SPList splist = tenantStore.TryGetList("Allow Deny List");
				if (splist != null)
				{
					splist.Delete();
				}
				if (allowList.Count > 0 || denyList.Count > 0)
				{
					splist = SPAllowDenyStorage.AddList(tenantStore);
					try
					{
						ULS.SendTraceTag(16798801U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Adding items from the AllowDenyList into the tenant store");
						foreach (SPAllowDenyItem spallowDenyItem in allowList)
						{
							SPAllowDenyStorage.AddItem(splist, SPAllowDenyItemType.Allow, spallowDenyItem);
						}
						foreach (SPAllowDenyItem spallowDenyItem2 in denyList)
						{
							SPAllowDenyStorage.AddItem(splist, SPAllowDenyItemType.Deny, spallowDenyItem2);
						}
						splist.Update();
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						if (spreliabilityMonitor != null)
						{
							spreliabilityMonitor.UnexpectedFailure("AllowDenyListStorage.FlushCache: Failed to update allow/deny list.", null);
						}
						ULS.SendTraceTag(17883920U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Failed to update allow/deny list. Exception: {0}", new object[] { ex.ToString() });
						throw;
					}
				}
			}
		}

		// Token: 0x06013404 RID: 78852 RVA: 0x00765040 File Offset: 0x00763240
		private static SPList AddList(SPTenantStore tenantStore)
		{
			SPList splist = tenantStore.AddGenericList("Allow Deny List", "AllowDenyList");
			ULS.SendTraceTag(16798802U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Creating a new Allow Deny List in funsite");
			if (splist != null)
			{
				splist.Fields.Add("Type", SPFieldType.Text, true);
				SPField spfield = splist.Fields["Type"];
				spfield.Indexed = true;
				spfield.Update();
				splist.Fields.Add("SiteID", SPFieldType.Guid, true);
				splist.Fields.Add("DomainName", SPFieldType.Text, true);
				SPField spfield2 = splist.Fields["DomainName"];
				spfield2.Indexed = true;
				spfield2.Update();
				splist.Update();
				ULS.SendTraceTag(16798803U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Add fields to AllowDenyList and save the new list.");
				return splist;
			}
			ULS.SendTraceTag(16798804U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Cannot get Allow Deny List");
			throw new SPException("Cannot get Allow Deny List");
		}

		// Token: 0x06013405 RID: 78853 RVA: 0x00765130 File Offset: 0x00763330
		internal static void AddItem(SPList targetList, SPAllowDenyItemType itemType, SPAllowDenyItem addItem)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AllowDenyListStorage.AddItem", TaggingUtilities.ReserveTag(16798805U), TaggingUtilities.ReserveTag(16798806U), TaggingUtilities.ReserveTag(16798807U), SPLogType.Engagement, null))
			{
				if (targetList == null)
				{
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.UnexpectedFailure("AllowDenyListStorage.AddItem: targetList is null.", null);
					}
					throw new ArgumentNullException("targetList");
				}
				if (addItem == null)
				{
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.UnexpectedFailure("AllowDenyListStorage.AddItem: addItem is null.", null);
					}
					throw new ArgumentNullException("addItem");
				}
				SPListItem splistItem = targetList.AddItem();
				splistItem["Type"] = SPAllowDenyListManager.ItemTypeStrings[(int)itemType];
				splistItem["SiteID"] = addItem.SiteIdGuid;
				splistItem["DomainName"] = addItem.DomainName;
				splistItem.Update();
				ULS.SendTraceTag(16798808U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Add a new item. Type: {0}, SiteID: {1}, DomainName: {2} to {3}", new object[]
				{
					splistItem["Type"],
					splistItem["SiteID"],
					splistItem["DomainName"],
					targetList.Title
				});
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0400C920 RID: 51488
		internal const string AllowDenyListName = "Allow Deny List";

		// Token: 0x0400C921 RID: 51489
		internal const string AllowDenyListDescription = "AllowDenyList";

		// Token: 0x0400C922 RID: 51490
		internal const string TypeFieldName = "Type";

		// Token: 0x0400C923 RID: 51491
		internal const string SiteIdFieldName = "SiteID";

		// Token: 0x0400C924 RID: 51492
		internal const string DomainNameFieldName = "DomainName";

		// Token: 0x0400C925 RID: 51493
		private const string ItemEnumerationOrderByField = "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE'><FieldRef Name='{0}'/></OrderBy>";

		// Token: 0x02001E79 RID: 7801
		// (Invoke) Token: 0x06013407 RID: 78855
		internal delegate void ItemCallback(SPAllowDenyItemType listType, SPAllowDenyItem item);

		// Token: 0x02001E7A RID: 7802
		// (Invoke) Token: 0x0601340B RID: 78859
		internal delegate void SPListCallback(ICollection items);
	}
}
