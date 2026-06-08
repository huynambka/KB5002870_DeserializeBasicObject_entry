using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICacheManager
{
	IMobileCache MobileCache { get; }

	ICachedObjectFactory ObjectFactory { get; }

	Guid SiteId { get; }

	ThreadSafeCache<string, object> RootWebItemCache { get; }

	ThreadSafeCache<string, object> MasterPageGalleryCache { get; }

	IAclCache AclCache { get; }

	DateTime RootWebTime { get; }

	string SiteUrl { get; }

	Guid SubscriptionId { get; }

	ThreadSafeCache<string, object> CacheProfilesListCache { get; }

	void FlushCache(bool logFlush);

	void CheckForChanges(SPSite site, bool forceGetChanges);
}
