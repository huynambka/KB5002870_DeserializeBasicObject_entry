using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint
{
	// Token: 0x02001289 RID: 4745
	internal class SPTenantAppTile : SPAppTile
	{
		// Token: 0x0600BC24 RID: 48164 RVA: 0x004C3CF0 File Offset: 0x004C1EF0
		internal SPTenantAppTile(TenantAppRecord tenantApp, SPAppTileCollection collection)
		{
			base.Title = tenantApp.Title;
			string text = tenantApp.AbsoluteIconUrl;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = SPAppUtils.GetGenericAppThumbnail(collection.Web);
			}
			base.Thumbnail = text;
			base.Target = SPAppUtils.GetClickTarget(tenantApp, collection.Web);
			DateTime dateTime = ((tenantApp.CreationTime == null) ? DateTime.MinValue : tenantApp.CreationTime.Value);
			base.LastModified = SPAppUtils.GetFriendlyDateTime(dateTime, collection.Web);
			base.LastModifiedDate = dateTime;
			base.ChildCount = SPAppTile.InvalidChildCount;
			base.AppId = tenantApp.Id;
			base.ProductId = tenantApp.ProductId;
			base.AssetId = tenantApp.AssetId;
			base.AppSource = (SPAppSource)tenantApp.Source;
			base.AppPrincipalId = tenantApp.OAuthId;
			base.IsCorporateCatalogSite = collection.IsCorpSite;
		}

		// Token: 0x17003838 RID: 14392
		// (get) Token: 0x0600BC25 RID: 48165 RVA: 0x004C3DCF File Offset: 0x004C1FCF
		internal override AppType AppType
		{
			get
			{
				return AppType.Tenant;
			}
		}
	}
}
