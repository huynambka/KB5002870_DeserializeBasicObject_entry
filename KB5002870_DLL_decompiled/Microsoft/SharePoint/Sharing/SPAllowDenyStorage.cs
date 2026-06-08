using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal static class SPAllowDenyStorage
{
	internal delegate void ItemCallback(SPAllowDenyItemType listType, SPAllowDenyItem item);

	internal delegate void SPListCallback(ICollection items);

	internal const string AllowDenyListName = "Allow Deny List";

	internal const string AllowDenyListDescription = "AllowDenyList";

	internal const string TypeFieldName = "Type";

	internal const string SiteIdFieldName = "SiteID";

	internal const string DomainNameFieldName = "DomainName";

	private const string ItemEnumerationOrderByField = "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE'><FieldRef Name='{0}'/></OrderBy>";

	internal static void EnumerateItems(ICollection items, out ICollection<SPAllowDenyItem> allowItems, out ICollection<SPAllowDenyItem> denyItems)
	{
		ICollection<SPAllowDenyItem> allowItemsTemp = new Collection<SPAllowDenyItem>();
		ICollection<SPAllowDenyItem> denyItemsTemp = new Collection<SPAllowDenyItem>();
		EnumerateItems(items, delegate(SPAllowDenyItemType itemType, SPAllowDenyItem item)
		{
			if (itemType == SPAllowDenyItemType.Allow)
			{
				allowItemsTemp.Add(item);
			}
			else
			{
				denyItemsTemp.Add(item);
			}
		});
		allowItems = allowItemsTemp;
		denyItems = denyItemsTemp;
	}

	internal static void EnumerateItems(ICollection items, ItemCallback callback)
	{
		foreach (SPListItem item in items)
		{
			if (item == null)
			{
				throw new SPException("Unabled to parse items");
			}
			SPAllowDenyItem sPAllowDenyItem = new SPAllowDenyItem();
			object obj = item["SiteID"];
			Guid siteIdGuid = Guid.Empty;
			if (obj != null)
			{
				siteIdGuid = Guid.Parse(obj.ToString());
			}
			object obj2 = item["DomainName"];
			string domainName = string.Empty;
			if (obj2 != null)
			{
				domainName = obj2.ToString();
			}
			object obj3 = item["Type"];
			string value = string.Empty;
			if (obj3 != null)
			{
				value = obj3.ToString();
			}
			sPAllowDenyItem.SiteIdGuid = siteIdGuid;
			sPAllowDenyItem.DomainName = domainName;
			if (!Enum.TryParse<SPAllowDenyItemType>(value, out var result))
			{
				throw new SPException("Unabled to parse items");
			}
			callback(result, sPAllowDenyItem);
		}
	}

	internal static void EnsureList(Guid siteSubscriptionId, SPListCallback callback)
	{
		SPArgumentHelper.LogAndThrowOnDefault(TaggingUtilities.ReserveTag(20500955u), ULSCat.msoulscat_WSS_Auth, "siteSubscriptionId", siteSubscriptionId);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20500956u), ULSCat.msoulscat_WSS_Auth, "callback", callback);
		ULS.SendTraceTag(16798796u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "SiteSubscriptionId: {0}, try to load the tenant store", siteSubscriptionId.ToString());
		SPTenantStore tenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache: false);
		try
		{
			SPSecurity.RunWithElevatedSiteAndWeb(tenantStore.FundamentalWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				SPSecurity.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
				{
					SPList sPList = tenantStore.TryGetList("Allow Deny List");
					ULS.SendTraceTag(16798797u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Try to get AllowDenyList");
					if (sPList != null)
					{
						SPQuery sPQuery = new SPQuery
						{
							Query = string.Format(CultureInfo.InvariantCulture, "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE'><FieldRef Name='{0}'/></OrderBy>", new object[1] { "DomainName" }),
							RowLimit = 5000u
						};
						do
						{
							SPListItemCollection items = sPList.GetItems(sPQuery);
							sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
							callback(items);
						}
						while (sPQuery.ListItemCollectionPosition != null);
					}
				});
			});
		}
		finally
		{
			if (tenantStore != null)
			{
				((IDisposable)tenantStore).Dispose();
			}
		}
	}

	private static ICollection<SPAllowDenyItem> EnumDiffItems(ICollection<SPAllowDenyItem> first, ICollection<SPAllowDenyItem> second)
	{
		ICollection<SPAllowDenyItem> collection = new Collection<SPAllowDenyItem>();
		foreach (SPAllowDenyItem item in first)
		{
			if (!second.Contains(item))
			{
				collection.Add(item);
			}
		}
		return collection;
	}

	internal static void FlushCache(SPTenantStore tenantStore, List<SPAllowDenyItem> allowList, List<SPAllowDenyItem> denyList)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AllowDenyListStorage.FlushCache", TaggingUtilities.ReserveTag(16798798u), TaggingUtilities.ReserveTag(16798799u), TaggingUtilities.ReserveTag(16798800u));
		if (allowList == null)
		{
			sPReliabilityMonitor?.UnexpectedFailure("AllowDenyListStorage.FlushCache: allowList is null.");
			throw new SPException("Allow list is null.");
		}
		if (denyList == null)
		{
			sPReliabilityMonitor?.UnexpectedFailure("AllowDenyListStorage.FlushCache: denyList is null.");
			throw new SPException("Deny list is null.");
		}
		tenantStore.TryGetList("Allow Deny List")?.Delete();
		if (allowList.Count <= 0 && denyList.Count <= 0)
		{
			return;
		}
		SPList sPList = AddList(tenantStore);
		try
		{
			ULS.SendTraceTag(16798801u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Adding items from the AllowDenyList into the tenant store");
			foreach (SPAllowDenyItem allow in allowList)
			{
				AddItem(sPList, SPAllowDenyItemType.Allow, allow);
			}
			foreach (SPAllowDenyItem deny in denyList)
			{
				AddItem(sPList, SPAllowDenyItemType.Deny, deny);
			}
			sPList.Update();
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor?.UnexpectedFailure("AllowDenyListStorage.FlushCache: Failed to update allow/deny list.");
			ULS.SendTraceTag(17883920u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Failed to update allow/deny list. Exception: {0}", ex.ToString());
			throw;
		}
	}

	private static SPList AddList(SPTenantStore tenantStore)
	{
		SPList sPList = tenantStore.AddGenericList("Allow Deny List", "AllowDenyList");
		ULS.SendTraceTag(16798802u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Creating a new Allow Deny List in funsite");
		if (sPList != null)
		{
			sPList.Fields.Add("Type", SPFieldType.Text, bRequired: true);
			SPField sPField = sPList.Fields["Type"];
			sPField.Indexed = true;
			sPField.Update();
			sPList.Fields.Add("SiteID", SPFieldType.Guid, bRequired: true);
			sPList.Fields.Add("DomainName", SPFieldType.Text, bRequired: true);
			SPField sPField2 = sPList.Fields["DomainName"];
			sPField2.Indexed = true;
			sPField2.Update();
			sPList.Update();
			ULS.SendTraceTag(16798803u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Add fields to AllowDenyList and save the new list.");
			return sPList;
		}
		ULS.SendTraceTag(16798804u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Cannot get Allow Deny List");
		throw new SPException("Cannot get Allow Deny List");
	}

	internal static void AddItem(SPList targetList, SPAllowDenyItemType itemType, SPAllowDenyItem addItem)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AllowDenyListStorage.AddItem", TaggingUtilities.ReserveTag(16798805u), TaggingUtilities.ReserveTag(16798806u), TaggingUtilities.ReserveTag(16798807u));
		if (targetList == null)
		{
			sPReliabilityMonitor?.UnexpectedFailure("AllowDenyListStorage.AddItem: targetList is null.");
			throw new ArgumentNullException("targetList");
		}
		if (addItem == null)
		{
			sPReliabilityMonitor?.UnexpectedFailure("AllowDenyListStorage.AddItem: addItem is null.");
			throw new ArgumentNullException("addItem");
		}
		SPListItem sPListItem = targetList.AddItem();
		sPListItem["Type"] = SPAllowDenyListManager.ItemTypeStrings[(int)itemType];
		sPListItem["SiteID"] = addItem.SiteIdGuid;
		sPListItem["DomainName"] = addItem.DomainName;
		sPListItem.Update();
		ULS.SendTraceTag(16798808u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Add a new item. Type: {0}, SiteID: {1}, DomainName: {2} to {3}", sPListItem["Type"], sPListItem["SiteID"], sPListItem["DomainName"], targetList.Title);
		sPReliabilityMonitor.Success();
	}
}
