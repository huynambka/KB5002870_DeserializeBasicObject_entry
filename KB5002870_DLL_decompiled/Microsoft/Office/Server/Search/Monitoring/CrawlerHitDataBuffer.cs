namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlerHitDataBuffer : DataBuffer
{
	public int VirtualServerHitCount;

	public int ContentDBHitCount;

	public int SiteCollectionHitCount;

	public int SiteHitCount;

	public int ListHitCount;

	public int FolderHitCount;

	public int ListItemHitCount;

	public int ListItemAttachmentsHitCount;

	public int VirtualServerSearchTime;

	public int VirtualServerIISLatency;

	public int VirtualServerSPRequestDuration;

	public int ContentDBSearchTime;

	public int ContentDBIISLatency;

	public int ContentDBSPRequestDuration;

	public int SiteCollectionSearchTime;

	public int SiteCollectionIISLatency;

	public int SiteCollectionSPRequestDuration;

	public int SiteSearchTime;

	public int SiteIISLatency;

	public int SiteSPRequestDuration;

	public int ListSearchTime;

	public int ListIISLatency;

	public int ListSPRequestDuration;

	public int FolderSearchTime;

	public int FolderIISLatency;

	public int FolderSPRequestDuration;

	public int ListItemSearchTime;

	public int ListItemIISLatency;

	public int ListItemSPRequestDuration;

	public int ListItemAttachmentSearchTime;

	public int ListItemAttachmentIISLatency;

	public int ListItemAttachmentSPRequestDuration;

	public int VirtualServerLocalCacheHitCount;

	public int VirtualServerLocalCacheMissCount;

	public int SiteCollectionLocalCacheHitCount;

	public int SiteCollectionLocalCacheMissCount;

	public int SiteCollectionGlobalCacheHitCount;

	public int SiteCollectionGlobalCacheMissCount;

	public int SiteLocalCacheHitCount;

	public int SiteLocalCacheMissCount;

	public int SiteGlobalCacheHitCount;

	public int SiteGlobalCacheMissCount;

	public int ListLocalCacheHitCount;

	public int ListLocalCacheMissCount;

	public int ListGlobalCacheHitCount;

	public int ListGlobalCacheMissCount;

	public int GetRequestHitCount;

	public int GetRequestsSearchTime;

	public int GetRequestIISLatency;

	public int GetRequestSPRequestDuration;

	public bool ShouldFlush;

	public void Reset()
	{
		VirtualServerHitCount = 0;
		ContentDBHitCount = 0;
		SiteCollectionHitCount = 0;
		SiteHitCount = 0;
		ListHitCount = 0;
		FolderHitCount = 0;
		ListItemHitCount = 0;
		ListItemAttachmentsHitCount = 0;
		VirtualServerSearchTime = 0;
		VirtualServerIISLatency = 0;
		VirtualServerSPRequestDuration = 0;
		ContentDBSearchTime = 0;
		ContentDBIISLatency = 0;
		ContentDBSPRequestDuration = 0;
		SiteCollectionSearchTime = 0;
		SiteCollectionIISLatency = 0;
		SiteCollectionSPRequestDuration = 0;
		SiteSearchTime = 0;
		SiteIISLatency = 0;
		SiteSPRequestDuration = 0;
		ListSearchTime = 0;
		ListIISLatency = 0;
		ListSPRequestDuration = 0;
		FolderSearchTime = 0;
		FolderIISLatency = 0;
		FolderSPRequestDuration = 0;
		ListItemSearchTime = 0;
		ListItemIISLatency = 0;
		ListItemSPRequestDuration = 0;
		ListItemAttachmentSearchTime = 0;
		ListItemAttachmentIISLatency = 0;
		ListItemAttachmentSPRequestDuration = 0;
		VirtualServerLocalCacheHitCount = 0;
		VirtualServerLocalCacheMissCount = 0;
		SiteCollectionLocalCacheHitCount = 0;
		SiteCollectionLocalCacheMissCount = 0;
		SiteCollectionGlobalCacheHitCount = 0;
		SiteCollectionGlobalCacheMissCount = 0;
		SiteLocalCacheHitCount = 0;
		SiteLocalCacheMissCount = 0;
		SiteGlobalCacheHitCount = 0;
		SiteGlobalCacheMissCount = 0;
		ListLocalCacheHitCount = 0;
		ListLocalCacheMissCount = 0;
		ListGlobalCacheHitCount = 0;
		ListGlobalCacheMissCount = 0;
		GetRequestHitCount = 0;
		GetRequestsSearchTime = 0;
		GetRequestIISLatency = 0;
		GetRequestSPRequestDuration = 0;
		ShouldFlush = false;
	}
}
