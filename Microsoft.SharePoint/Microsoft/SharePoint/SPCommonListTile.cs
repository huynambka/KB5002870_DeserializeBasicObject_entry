using System;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint
{
	// Token: 0x02001286 RID: 4742
	internal class SPCommonListTile : SPAppTile
	{
		// Token: 0x0600BC1E RID: 48158 RVA: 0x004C3BFC File Offset: 0x004C1DFC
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

		// Token: 0x17003835 RID: 14389
		// (get) Token: 0x0600BC1F RID: 48159 RVA: 0x004C3CD2 File Offset: 0x004C1ED2
		internal override AppType AppType
		{
			get
			{
				return AppType.CommonList;
			}
		}
	}
}
