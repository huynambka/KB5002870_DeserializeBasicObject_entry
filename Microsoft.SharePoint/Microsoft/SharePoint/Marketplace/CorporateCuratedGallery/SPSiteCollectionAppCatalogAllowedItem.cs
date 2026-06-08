using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB8 RID: 7352
	[ClientCallableType(Name = "SiteCollectionAppCatalogAllowedItem", ServerTypeId = "9FF9BEE6-14BF-490A-ADB3-6897E9BD592E", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
	internal class SPSiteCollectionAppCatalogAllowedItem
	{
		// Token: 0x06012371 RID: 74609 RVA: 0x00700A15 File Offset: 0x006FEC15
		internal SPSiteCollectionAppCatalogAllowedItem(SPListItem allowItem)
		{
			this.AllowItem = allowItem;
		}

		// Token: 0x17005886 RID: 22662
		// (get) Token: 0x06012372 RID: 74610 RVA: 0x00700A24 File Offset: 0x006FEC24
		// (set) Token: 0x06012373 RID: 74611 RVA: 0x00700A2C File Offset: 0x006FEC2C
		private SPListItem AllowItem { get; set; }

		// Token: 0x17005887 RID: 22663
		// (get) Token: 0x06012374 RID: 74612 RVA: 0x00700A35 File Offset: 0x006FEC35
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		internal string AbsoluteUrl
		{
			get
			{
				return this.AllowItem[GuidConstants.SiteCollectionAllowedListSiteUrl] as string;
			}
		}

		// Token: 0x17005888 RID: 22664
		// (get) Token: 0x06012375 RID: 74613 RVA: 0x00700A4C File Offset: 0x006FEC4C
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		internal Guid SiteID
		{
			get
			{
				Guid empty;
				if (!Guid.TryParse(this.AllowItem[GuidConstants.SiteCollectionAllowedListSiteID] as string, out empty))
				{
					empty = Guid.Empty;
				}
				return empty;
			}
		}

		// Token: 0x06012376 RID: 74614 RVA: 0x00700A7E File Offset: 0x006FEC7E
		internal void Delete()
		{
			this.AllowItem.Delete();
		}
	}
}
