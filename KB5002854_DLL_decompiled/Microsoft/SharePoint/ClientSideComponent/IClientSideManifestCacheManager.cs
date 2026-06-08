namespace Microsoft.SharePoint.ClientSideComponent;

internal interface IClientSideManifestCacheManager
{
	void ExpireManifestCache(SPSiteSubscription subscription);
}
