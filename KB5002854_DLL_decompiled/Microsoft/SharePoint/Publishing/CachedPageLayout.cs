using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class CachedPageLayout : CachedListItem, ICachedPageLayout, ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	private int authenticatedProfileId = -1;

	private int anonymousProfileId = -1;

	private string previewImageUrl = string.Empty;

	private string associatedContentTypeName = string.Empty;

	public int AuthenticatedProfileId => authenticatedProfileId;

	public int AnonymousProfileId => anonymousProfileId;

	public string PreviewImageUrl => previewImageUrl;

	public string AssociatedContentTypeName => associatedContentTypeName;

	public static CachedPageLayout CreateCachedPageLayout(PageLayout pageLayout, SPListItem altItem, ICachedObjectFactory factory)
	{
		List<FieldMetaData> fieldInfo = null;
		return new CachedPageLayout(pageLayout, altItem, factory, ref fieldInfo);
	}

	public static CachedPageLayout CreateCachedPageLayout(PageLayout pageLayout, ICachedObjectFactory factory)
	{
		List<FieldMetaData> fieldInfo = null;
		return new CachedPageLayout(pageLayout, null, factory, ref fieldInfo);
	}

	private CachedPageLayout(PageLayout pageLayout, SPListItem altItem, ICachedObjectFactory factory, ref List<FieldMetaData> fieldInfo)
		: base(pageLayout.ListItem, altItem, NodeTypes.PageLayout, CachedPageLayoutUtils.GetPageLayoutId(pageLayout), CachedAreaUtils.GetAreaId(pageLayout.ListItem.ListItems.List.Lists.Web), new CachedUserResource(null, CultureInfo.InvariantCulture, CachedPageLayoutUtils.DetermineTitle(pageLayout)), CachedListItemUtils.GetItemPath(pageLayout.ListItem), new CachedUserResource(null, CultureInfo.InvariantCulture, pageLayout.Description), factory, ref fieldInfo)
	{
		if (base.ObjectFactory.CacheManager.AclCache is AclCache aclCache)
		{
			aclCache.AddAclIfNecessary(scopeId, (SPSecurableObject)(object)pageLayout.ListItem);
		}
		authenticatedProfileId = pageLayout.AuthenticatedCacheProfileId;
		AdjustEstimatedSize(authenticatedProfileId);
		anonymousProfileId = pageLayout.AnonymousCacheProfileId;
		AdjustEstimatedSize(anonymousProfileId);
		previewImageUrl = pageLayout.PreviewImageUrl;
		AdjustEstimatedSize(previewImageUrl);
		if (pageLayout.AssociatedContentType != null)
		{
			associatedContentTypeName = pageLayout.AssociatedContentType.Name;
		}
		AdjustEstimatedSize(associatedContentTypeName);
	}
}
