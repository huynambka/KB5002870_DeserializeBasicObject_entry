using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB6 RID: 7350
	[ClientCallableType(Name = "SiteCollectionAppCatalogAllowedCollection", CollectionChildItemType = typeof(SPSiteCollectionAppCatalogAllowedItem), CollectionCreateEntityMethodClientName = "Add", CollectionIndexerMethodClientName = "GetBySiteId", ServerTypeId = "E6A14F02-4A7B-4BD2-B869-23A0A63283DB", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
	internal class SPSiteCollectionAppCatalogAllowedCollection : IEnumerable<SPSiteCollectionAppCatalogAllowedItem>, IEnumerable
	{
		// Token: 0x06012359 RID: 74585 RVA: 0x006FFF32 File Offset: 0x006FE132
		internal SPSiteCollectionAppCatalogAllowedCollection(SPList allowList)
		{
			this.AllowList = allowList;
		}

		// Token: 0x17005883 RID: 22659
		// (get) Token: 0x0601235A RID: 74586 RVA: 0x006FFF41 File Offset: 0x006FE141
		// (set) Token: 0x0601235B RID: 74587 RVA: 0x006FFF49 File Offset: 0x006FE149
		private SPList AllowList { get; set; }

		// Token: 0x0601235C RID: 74588 RVA: 0x006FFF54 File Offset: 0x006FE154
		private void EnsureAllowedItems()
		{
			if (SPKillSwitch.IsActivated(SPSiteCollectionAppCatalogAllowedCollection.RemoveURLIndexingKillSwitch, "1/31/2018", "No longer index by URL"))
			{
				if (this.allowedItems == null)
				{
					this.allowedItems = new Dictionary<string, SPSiteCollectionAppCatalogAllowedItem>();
					SPQuery spquery = new SPQuery();
					spquery.RowLimit = 200U;
					do
					{
						SPListItemCollection items = this.AllowList.GetItems(spquery);
						foreach (object obj in items)
						{
							SPListItem splistItem = (SPListItem)obj;
							string text = splistItem[GuidConstants.SiteCollectionAllowedListSiteUrl] as string;
							if (this.allowedItems.ContainsKey(text))
							{
								ULS.SendTraceTag(25207512U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Relative url added more than once.  {0}", new object[] { text });
							}
							else
							{
								SPSiteCollectionAppCatalogAllowedItem spsiteCollectionAppCatalogAllowedItem = new SPSiteCollectionAppCatalogAllowedItem(splistItem);
								this.allowedItems[text] = spsiteCollectionAppCatalogAllowedItem;
							}
						}
						spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
					}
					while (spquery.ListItemCollectionPosition != null);
					return;
				}
			}
			else if (this.allowedItemsById == null)
			{
				this.allowedItemsById = new Dictionary<Guid, SPSiteCollectionAppCatalogAllowedItem>();
				SPQuery spquery2 = new SPQuery();
				spquery2.RowLimit = 200U;
				do
				{
					SPListItemCollection items2 = this.AllowList.GetItems(spquery2);
					foreach (object obj2 in items2)
					{
						SPListItem splistItem2 = (SPListItem)obj2;
						SPSiteCollectionAppCatalogAllowedItem spsiteCollectionAppCatalogAllowedItem2 = new SPSiteCollectionAppCatalogAllowedItem(splistItem2);
						if (this.allowedItemsById.ContainsKey(spsiteCollectionAppCatalogAllowedItem2.SiteID))
						{
							ULS.SendTraceTag(35661219U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "SiteId added more than once.  {0}", new object[] { spsiteCollectionAppCatalogAllowedItem2.SiteID });
						}
						else
						{
							this.allowedItemsById[spsiteCollectionAppCatalogAllowedItem2.SiteID] = spsiteCollectionAppCatalogAllowedItem2;
						}
					}
					spquery2.ListItemCollectionPosition = items2.ListItemCollectionPosition;
				}
				while (spquery2.ListItemCollectionPosition != null);
			}
		}

		// Token: 0x17005884 RID: 22660
		// (get) Token: 0x0601235D RID: 74589 RVA: 0x00700164 File Offset: 0x006FE364
		private Dictionary<string, SPSiteCollectionAppCatalogAllowedItem> AllowedSiteCollectionAppCatalogs
		{
			get
			{
				this.EnsureAllowedItems();
				return this.allowedItems;
			}
		}

		// Token: 0x17005885 RID: 22661
		// (get) Token: 0x0601235E RID: 74590 RVA: 0x00700172 File Offset: 0x006FE372
		private Dictionary<Guid, SPSiteCollectionAppCatalogAllowedItem> AllowedSiteCollectionAppCatalogsById
		{
			get
			{
				this.EnsureAllowedItems();
				return this.allowedItemsById;
			}
		}

		// Token: 0x0601235F RID: 74591 RVA: 0x00700180 File Offset: 0x006FE380
		[ClientCallable]
		internal SPSiteCollectionAppCatalogAllowedItem Add(string absolutePath)
		{
			Guid empty = Guid.Empty;
			if (this.EnsureUserIsSCAOrTenantAdmin() && SPSiteCollectionAppCatalogAllowedCollection.IsSiteCollectionFromSameSubscription(absolutePath, this.AllowList.ParentWeb.Site, out empty))
			{
				SPListItem splistItem = this.AllowList.Items.Add();
				splistItem[GuidConstants.SiteCollectionAllowedListSiteUrl] = absolutePath;
				splistItem[GuidConstants.SiteCollectionAllowedListSiteID] = empty;
				splistItem.Update();
				return new SPSiteCollectionAppCatalogAllowedItem(splistItem);
			}
			ULS.SendTraceTag(25207513U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Must be a tenant administrator or have write permissions on the tenant app catalog in order to add a site collection app catalog");
			throw new UnauthorizedAccessException();
		}

		// Token: 0x06012360 RID: 74592 RVA: 0x0070020D File Offset: 0x006FE40D
		private bool EnsureUserIsSCAOrTenantAdmin()
		{
			return SPTenantAdmin.IsCurrentUserTenantAdministrator() || this.AllowList.ParentWeb.Site.UserIsSiteAdminInSystem;
		}

		// Token: 0x06012361 RID: 74593 RVA: 0x00700234 File Offset: 0x006FE434
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal SPSiteCollectionAppCatalogAllowedItem GetByAbsoluteUrl(string absolutePath)
		{
			if (!SPKillSwitch.IsActivated(SPSiteCollectionAppCatalogAllowedCollection.RemoveURLIndexingKillSwitch, "1/31/2018", "No longer index by URL"))
			{
				throw new NotImplementedException();
			}
			SPSiteCollectionAppCatalogAllowedItem spsiteCollectionAppCatalogAllowedItem;
			if (this.AllowedSiteCollectionAppCatalogs.TryGetValue(absolutePath, out spsiteCollectionAppCatalogAllowedItem))
			{
				return spsiteCollectionAppCatalogAllowedItem;
			}
			throw new FileNotFoundException();
		}

		// Token: 0x06012362 RID: 74594 RVA: 0x00700274 File Offset: 0x006FE474
		[ClientCallable]
		internal void RemoveById(Guid siteId)
		{
			if (this.EnsureUserIsSCAOrTenantAdmin())
			{
				this.RemoveByIdHelper(siteId);
			}
		}

		// Token: 0x06012363 RID: 74595 RVA: 0x00700288 File Offset: 0x006FE488
		[ClientCallable]
		internal void Remove(string absolutePath)
		{
			Guid empty = Guid.Empty;
			if (this.EnsureUserIsSCAOrTenantAdmin() && SPSiteCollectionAppCatalogAllowedCollection.IsSiteCollectionFromSameSubscription(absolutePath, SPContext.Current.Site, out empty))
			{
				this.RemoveByIdHelper(empty);
			}
		}

		// Token: 0x06012364 RID: 74596 RVA: 0x007002C0 File Offset: 0x006FE4C0
		private void RemoveByIdHelper(Guid siteId)
		{
			if (SPKillSwitch.IsActivated(SPSiteCollectionAppCatalogAllowedCollection.RemoveURLIndexingKillSwitch, "1/31/2018", "No longer index by URL"))
			{
				using (Dictionary<string, SPSiteCollectionAppCatalogAllowedItem>.ValueCollection.Enumerator enumerator = this.AllowedSiteCollectionAppCatalogs.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPSiteCollectionAppCatalogAllowedItem spsiteCollectionAppCatalogAllowedItem = enumerator.Current;
						if (spsiteCollectionAppCatalogAllowedItem != null && spsiteCollectionAppCatalogAllowedItem.SiteID == siteId)
						{
							spsiteCollectionAppCatalogAllowedItem.Delete();
							break;
						}
					}
					return;
				}
			}
			SPSiteCollectionAppCatalogAllowedItem spsiteCollectionAppCatalogAllowedItem2;
			if (this.AllowedSiteCollectionAppCatalogsById.TryGetValue(siteId, out spsiteCollectionAppCatalogAllowedItem2))
			{
				spsiteCollectionAppCatalogAllowedItem2.Delete();
			}
		}

		// Token: 0x06012365 RID: 74597 RVA: 0x0070056C File Offset: 0x006FE76C
		public IEnumerator<SPSiteCollectionAppCatalogAllowedItem> GetEnumerator()
		{
			if (SPKillSwitch.IsActivated(SPSiteCollectionAppCatalogAllowedCollection.RemoveURLIndexingKillSwitch, "1/31/2018", "No longer index by URL"))
			{
				foreach (SPSiteCollectionAppCatalogAllowedItem item in this.AllowedSiteCollectionAppCatalogs.Values)
				{
					yield return item;
				}
			}
			else
			{
				foreach (SPSiteCollectionAppCatalogAllowedItem item2 in this.AllowedSiteCollectionAppCatalogsById.Values)
				{
					yield return item2;
				}
			}
			yield break;
		}

		// Token: 0x06012366 RID: 74598 RVA: 0x00700588 File Offset: 0x006FE788
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06012367 RID: 74599 RVA: 0x00700590 File Offset: 0x006FE790
		internal static bool IsSiteCollectionFromSameSubscription(SPSite newSite, SPSite currentSite)
		{
			if (newSite.SiteSubscription == null || currentSite.SiteSubscription == null || newSite.SiteSubscription.Id.Id == currentSite.SiteSubscription.Id.Id)
			{
				return true;
			}
			ULS.SendTraceTag(25207514U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Subscription of sites do not match");
			return false;
		}

		// Token: 0x06012368 RID: 74600 RVA: 0x007005F0 File Offset: 0x006FE7F0
		internal static bool IsSiteCollectionFromSameSubscription(string absolutePath, SPSite currentSite, out Guid siteId)
		{
			siteId = Guid.Empty;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open))
			{
				SPSite spsite = new SPSite(absolutePath);
				if (SPSiteCollectionAppCatalogAllowedCollection.IsSiteCollectionFromSameSubscription(spsite, currentSite))
				{
					siteId = spsite.ID;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400BD6C RID: 48492
		private const uint MaxItemPerPage = 200U;

		// Token: 0x0400BD6D RID: 48493
		private static Guid RemoveURLIndexingKillSwitch = new Guid("{A3B4FB7C-01FC-45D0-B86C-4B754A29FC44}");

		// Token: 0x0400BD6E RID: 48494
		private Dictionary<string, SPSiteCollectionAppCatalogAllowedItem> allowedItems;

		// Token: 0x0400BD6F RID: 48495
		private Dictionary<Guid, SPSiteCollectionAppCatalogAllowedItem> allowedItemsById;
	}
}
