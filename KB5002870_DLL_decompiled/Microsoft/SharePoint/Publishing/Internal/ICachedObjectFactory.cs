using System;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedObjectFactory
{
	ICachedArea TryGetRootArea { get; }

	ICachedArea RootArea { get; }

	ICacheManager CacheManager { get; }

	SPSite SuperUserSite { get; }

	SPSite SuperReaderSite { get; }

	SPSite ElevatedSite { get; }

	ICachedArea CreateObject(PublishingWeb area);

	IMobileCache CreateMobileCache(SPSite site);

	ICachedArea CreateWebFromUrl(string url, Guid webIdHint = default(Guid));

	ICachedPageLayout CreateObject(PageLayout pageLayout);

	T TryGetObject<T>(string serverRelativeUrl, SPWeb contextWeb) where T : class, ICachedObject;

	T TryGetObject<T>(string serverRelativeUrl) where T : class, ICachedObject;

	T TryGetObject<T>(Guid id) where T : class, ICachedObject;

	ICachedListItem CreateObject(SPListItem listItem);

	ICachedListItem CreateListItemFromUrl(string url, SPWeb contextWeb, bool enableCheckedOutItem = false);

	ICachedPage GetPageForCurrentItem();

	ICachedArea CreateWebFromWebId(Guid webId);

	ICachedList CreateListFromId(string id);

	ICachedList CreateListFromId(SPList list);

	SPWeb OpenWebFromSuperUserSite(Guid webId);

	SPWeb OpenWebFromSuperUserSite(string webUrl);

	void FlushCache(bool logFlush);

	void FlushItem(string id);

	ICachedObject CreateObjectFromID(string id, NodeTypes type, SPWeb contextWeb);

	ICachedObjectWrapper TryCreateListItemWrapperFromUrl(string url);

	ICachedObjectWrapper CreateObject(ICachedListItem cachedListItem);

	ICachedPage CreatePageFromUrl(string url, SPWeb contextWeb, Guid webIdHint = default(Guid));

	ICachedPage CreateObject(PublishingPage page);

	ICachedWorkflowTask CreatedCachedWorkflowTask(SPWorkflowTask task);
}
