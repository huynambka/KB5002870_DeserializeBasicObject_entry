using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ClientCallableType(Name = "SiteCollectionAppCatalogAllowedCollection", CollectionChildItemType = typeof(SPSiteCollectionAppCatalogAllowedItem), CollectionCreateEntityMethodClientName = "Add", CollectionIndexerMethodClientName = "GetBySiteId", ServerTypeId = "E6A14F02-4A7B-4BD2-B869-23A0A63283DB", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
internal class SPSiteCollectionAppCatalogAllowedCollection : IEnumerable<SPSiteCollectionAppCatalogAllowedItem>, IEnumerable
{
	private const uint MaxItemPerPage = 200u;

	private static Guid RemoveURLIndexingKillSwitch = new Guid("{A3B4FB7C-01FC-45D0-B86C-4B754A29FC44}");

	private Dictionary<string, SPSiteCollectionAppCatalogAllowedItem> allowedItems;

	private Dictionary<Guid, SPSiteCollectionAppCatalogAllowedItem> allowedItemsById;

	private SPList AllowList { get; set; }

	private Dictionary<string, SPSiteCollectionAppCatalogAllowedItem> AllowedSiteCollectionAppCatalogs
	{
		get
		{
			EnsureAllowedItems();
			return allowedItems;
		}
	}

	private Dictionary<Guid, SPSiteCollectionAppCatalogAllowedItem> AllowedSiteCollectionAppCatalogsById
	{
		get
		{
			EnsureAllowedItems();
			return allowedItemsById;
		}
	}

	internal SPSiteCollectionAppCatalogAllowedCollection(SPList allowList)
	{
		AllowList = allowList;
	}

	private void EnsureAllowedItems()
	{
		if (SPKillSwitch.IsActivated(RemoveURLIndexingKillSwitch, "1/31/2018", "No longer index by URL"))
		{
			if (allowedItems != null)
			{
				return;
			}
			allowedItems = new Dictionary<string, SPSiteCollectionAppCatalogAllowedItem>();
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = 200u;
			do
			{
				SPListItemCollection items = AllowList.GetItems(sPQuery);
				foreach (SPListItem item in items)
				{
					string text = item[GuidConstants.SiteCollectionAllowedListSiteUrl] as string;
					if (allowedItems.ContainsKey(text))
					{
						ULS.SendTraceTag(25207512u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Relative url added more than once.  {0}", text);
					}
					else
					{
						SPSiteCollectionAppCatalogAllowedItem value = new SPSiteCollectionAppCatalogAllowedItem(item);
						allowedItems[text] = value;
					}
				}
				sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
			}
			while (sPQuery.ListItemCollectionPosition != null);
		}
		else
		{
			if (allowedItemsById != null)
			{
				return;
			}
			allowedItemsById = new Dictionary<Guid, SPSiteCollectionAppCatalogAllowedItem>();
			SPQuery sPQuery2 = new SPQuery();
			sPQuery2.RowLimit = 200u;
			do
			{
				SPListItemCollection items2 = AllowList.GetItems(sPQuery2);
				foreach (SPListItem item2 in items2)
				{
					SPSiteCollectionAppCatalogAllowedItem sPSiteCollectionAppCatalogAllowedItem = new SPSiteCollectionAppCatalogAllowedItem(item2);
					if (allowedItemsById.ContainsKey(sPSiteCollectionAppCatalogAllowedItem.SiteID))
					{
						ULS.SendTraceTag(35661219u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "SiteId added more than once.  {0}", sPSiteCollectionAppCatalogAllowedItem.SiteID);
					}
					else
					{
						allowedItemsById[sPSiteCollectionAppCatalogAllowedItem.SiteID] = sPSiteCollectionAppCatalogAllowedItem;
					}
				}
				sPQuery2.ListItemCollectionPosition = items2.ListItemCollectionPosition;
			}
			while (sPQuery2.ListItemCollectionPosition != null);
		}
	}

	[ClientCallable]
	internal SPSiteCollectionAppCatalogAllowedItem Add(string absolutePath)
	{
		Guid siteId = Guid.Empty;
		if (EnsureUserIsSCAOrTenantAdmin() && IsSiteCollectionFromSameSubscription(absolutePath, AllowList.ParentWeb.Site, out siteId))
		{
			SPListItem sPListItem = AllowList.Items.Add();
			sPListItem[GuidConstants.SiteCollectionAllowedListSiteUrl] = absolutePath;
			sPListItem[GuidConstants.SiteCollectionAllowedListSiteID] = siteId;
			sPListItem.Update();
			return new SPSiteCollectionAppCatalogAllowedItem(sPListItem);
		}
		ULS.SendTraceTag(25207513u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Must be a tenant administrator or have write permissions on the tenant app catalog in order to add a site collection app catalog");
		throw new UnauthorizedAccessException();
	}

	private bool EnsureUserIsSCAOrTenantAdmin()
	{
		if (SPTenantAdmin.IsCurrentUserTenantAdministrator())
		{
			return true;
		}
		if (AllowList.ParentWeb.Site.UserIsSiteAdminInSystem)
		{
			return true;
		}
		return false;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal SPSiteCollectionAppCatalogAllowedItem GetByAbsoluteUrl(string absolutePath)
	{
		if (!SPKillSwitch.IsActivated(RemoveURLIndexingKillSwitch, "1/31/2018", "No longer index by URL"))
		{
			throw new NotImplementedException();
		}
		if (AllowedSiteCollectionAppCatalogs.TryGetValue(absolutePath, out var value))
		{
			return value;
		}
		throw new FileNotFoundException();
	}

	[ClientCallable]
	internal void RemoveById(Guid siteId)
	{
		if (EnsureUserIsSCAOrTenantAdmin())
		{
			RemoveByIdHelper(siteId);
		}
	}

	[ClientCallable]
	internal void Remove(string absolutePath)
	{
		Guid siteId = Guid.Empty;
		if (EnsureUserIsSCAOrTenantAdmin() && IsSiteCollectionFromSameSubscription(absolutePath, SPContext.Current.Site, out siteId))
		{
			RemoveByIdHelper(siteId);
		}
	}

	private void RemoveByIdHelper(Guid siteId)
	{
		if (SPKillSwitch.IsActivated(RemoveURLIndexingKillSwitch, "1/31/2018", "No longer index by URL"))
		{
			foreach (SPSiteCollectionAppCatalogAllowedItem value2 in AllowedSiteCollectionAppCatalogs.Values)
			{
				if (value2 != null && value2.SiteID == siteId)
				{
					value2.Delete();
					break;
				}
			}
			return;
		}
		if (AllowedSiteCollectionAppCatalogsById.TryGetValue(siteId, out var value))
		{
			value.Delete();
		}
	}

	public IEnumerator<SPSiteCollectionAppCatalogAllowedItem> GetEnumerator()
	{
		if (SPKillSwitch.IsActivated(RemoveURLIndexingKillSwitch, "1/31/2018", "No longer index by URL"))
		{
			foreach (SPSiteCollectionAppCatalogAllowedItem value in AllowedSiteCollectionAppCatalogs.Values)
			{
				yield return value;
			}
			yield break;
		}
		foreach (SPSiteCollectionAppCatalogAllowedItem value2 in AllowedSiteCollectionAppCatalogsById.Values)
		{
			yield return value2;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal static bool IsSiteCollectionFromSameSubscription(SPSite newSite, SPSite currentSite)
	{
		if (newSite.SiteSubscription == null || currentSite.SiteSubscription == null || newSite.SiteSubscription.Id.Id == currentSite.SiteSubscription.Id.Id)
		{
			return true;
		}
		ULS.SendTraceTag(25207514u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Subscription of sites do not match");
		return false;
	}

	internal static bool IsSiteCollectionFromSameSubscription(string absolutePath, SPSite currentSite, out Guid siteId)
	{
		siteId = Guid.Empty;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open))
		{
			SPSite sPSite = new SPSite(absolutePath);
			if (IsSiteCollectionFromSameSubscription(sPSite, currentSite))
			{
				siteId = sPSite.ID;
				return true;
			}
		}
		return false;
	}
}
