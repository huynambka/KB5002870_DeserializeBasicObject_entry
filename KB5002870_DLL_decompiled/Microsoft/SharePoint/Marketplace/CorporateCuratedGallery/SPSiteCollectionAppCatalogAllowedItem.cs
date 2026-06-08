using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ClientCallableType(Name = "SiteCollectionAppCatalogAllowedItem", ServerTypeId = "9FF9BEE6-14BF-490A-ADB3-6897E9BD592E", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
internal class SPSiteCollectionAppCatalogAllowedItem
{
	private SPListItem AllowItem { get; set; }

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	internal string AbsoluteUrl => AllowItem[GuidConstants.SiteCollectionAllowedListSiteUrl] as string;

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	internal Guid SiteID
	{
		get
		{
			if (!Guid.TryParse(AllowItem[GuidConstants.SiteCollectionAllowedListSiteID] as string, out var result))
			{
				return Guid.Empty;
			}
			return result;
		}
	}

	internal SPSiteCollectionAppCatalogAllowedItem(SPListItem allowItem)
	{
		AllowItem = allowItem;
	}

	internal void Delete()
	{
		AllowItem.Delete();
	}
}
