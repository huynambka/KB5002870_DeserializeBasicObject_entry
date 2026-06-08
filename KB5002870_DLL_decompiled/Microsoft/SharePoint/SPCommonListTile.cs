using System;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint;

internal class SPCommonListTile : SPAppTile
{
	internal override AppType AppType => AppType.CommonList;

	internal SPCommonListTile(SPList list, SPAppTileCollection collection)
	{
		base.Title = list.Title;
		base.Thumbnail = SPAppUtils.GetListThumbnailAddress(list, collection.Web, collection.AppCatalog);
		base.LastModified = SPAppUtils.GetFriendlyDateTime(list.LastItemUserModifiedDate, collection.Web);
		base.LastModifiedDate = list.LastItemUserModifiedDate;
		base.Target = SPAppUtils.GetTarget(list);
		base.ChildCount = list.ItemCount;
		base.AppId = list.ID;
		base.ProductId = list.TemplateFeatureId;
		base.AssetId = SPOutOfBoxAppId.GetOOBAppId(list.TemplateFeatureId, list.BaseTemplate);
		base.Description = list.Description;
		base.Version = Convert.ToString(list.Version);
		base.BaseTemplate = list.BaseTemplate;
		base.IsCorporateCatalogSite = collection.IsCorpSite;
	}
}
