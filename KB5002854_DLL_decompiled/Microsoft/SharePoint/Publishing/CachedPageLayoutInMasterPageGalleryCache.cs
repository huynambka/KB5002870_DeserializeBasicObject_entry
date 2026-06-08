using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class CachedPageLayoutInMasterPageGalleryCache
{
	private const string PageLayoutCacheKey = "PageLayoutCacheKey";

	private string url = string.Empty;

	private string title = string.Empty;

	private string previewImageUrl = string.Empty;

	private string associatedContentTypeName = string.Empty;

	public string Url => url;

	public string Title => title;

	public string PreviewImageUrl => previewImageUrl;

	public string AssociatedContentTypeName => associatedContentTypeName;

	internal CachedPageLayoutInMasterPageGalleryCache(PageLayout pageLayout)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		url = CachedListItemUtils.GetItemUrl(pageLayout.ListItem);
		title = CachedPageLayoutUtils.DetermineTitle(pageLayout);
		previewImageUrl = pageLayout.PreviewImageUrl;
		try
		{
			if (pageLayout.AssociatedContentType != null)
			{
				associatedContentTypeName = pageLayout.AssociatedContentType.Name;
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(6369441u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "AssociatedContentType for page layout '{0}' is broken. Page layout will be cached using the default associated content type. To change the associated content type, go to the master page gallery and edit this page layout's properties.", pageLayout.ServerRelativeUrl);
			if (pageLayout.ListItem != null && pageLayout.ListItem.Web != null && pageLayout.ListItem.Web.ContentTypes != null)
			{
				SPContentType val = pageLayout.ListItem.Web.ContentTypes[PageLayout.DefaultAssociatedContentTypeId];
				if (val != null && val.Name != null)
				{
					associatedContentTypeName = val.Name;
				}
			}
		}
	}

	public static CachedPageLayoutInMasterPageGalleryCache GetPageLayout(string layoutUrl)
	{
		CachedPageLayoutInMasterPageGalleryCache value = null;
		Dictionary<string, CachedPageLayoutInMasterPageGalleryCache> dictionary = null;
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ThreadSafeCache<string, object> masterPageGalleryCache = managerForContextSite.MasterPageGalleryCache;
		object value2 = null;
		if (masterPageGalleryCache.TryGetValue("PageLayoutCacheKey", out value2))
		{
			dictionary = value2 as Dictionary<string, CachedPageLayoutInMasterPageGalleryCache>;
		}
		else
		{
			dictionary = new Dictionary<string, CachedPageLayoutInMasterPageGalleryCache>();
			SPWeb val = null;
			try
			{
				SPWeb val2 = null;
				if (CacheManagerFactory.ObjectCachePerRequestEnabled())
				{
					val2 = managerForContextSite.ObjectFactory.OpenWebFromSuperUserSite(SPContext.Current.Web.ID);
				}
				else if (managerForContextSite.ObjectFactory is CachedObjectFactory cachedObjectFactory)
				{
					val2 = cachedObjectFactory.OpenWebFromSuperReaderSite(SPContext.Current.Web.ID);
				}
				if (val2 != null)
				{
					val = val2.Site.RootWeb;
				}
				if (val != null)
				{
					PublishingSite publishingSite = new PublishingSite(val.Site);
					if (publishingSite.PageLayouts.Count == 0)
					{
						ULS.SendTraceTag(6369442u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Page layout cache construction: Empty page layouts list.");
					}
					foreach (PageLayout pageLayout in publishingSite.PageLayouts)
					{
						dictionary[pageLayout.ServerRelativeUrl] = new CachedPageLayoutInMasterPageGalleryCache(pageLayout);
					}
				}
				else
				{
					ULS.SendTraceTag(6369443u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Reader Root Web could not be obtained for: {0}", SPContext.Current.Web.ServerRelativeUrl);
				}
			}
			finally
			{
				if (val != null)
				{
					SPSite site = val.Site;
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(site);
				}
			}
			masterPageGalleryCache["PageLayoutCacheKey"] = dictionary;
		}
		if (!dictionary.TryGetValue(layoutUrl, out value))
		{
			value = null;
			ULS.SendTraceTag(6369472u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Page Layout could not be found in cache: {0}", layoutUrl);
		}
		return value;
	}
}
