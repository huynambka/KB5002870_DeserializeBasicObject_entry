using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint;

internal class SPTenantAppTile : SPAppTile
{
	internal override AppType AppType => AppType.Tenant;

	internal SPTenantAppTile(TenantAppRecord tenantApp, SPAppTileCollection collection)
	{
		base.Title = tenantApp.Title;
		string value = tenantApp.AbsoluteIconUrl;
		if (string.IsNullOrWhiteSpace(value))
		{
			value = SPAppUtils.GetGenericAppThumbnail(collection.Web);
		}
		base.Thumbnail = value;
		base.Target = SPAppUtils.GetClickTarget(tenantApp, collection.Web);
		DateTime dateTime = ((!tenantApp.CreationTime.HasValue) ? DateTime.MinValue : tenantApp.CreationTime.Value);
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
}
