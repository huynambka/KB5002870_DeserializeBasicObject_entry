namespace Microsoft.Office.Server.PeopleSearch;

public interface IPortalCrawl2
{
	uint GetMySiteHostFromTenant(string strSiteUrl, string strPartitionId, ref CPortalItem sItem);

	uint GetSite(string strSiteUrl, ref CPortalSite sSite);

	uint EnumerateFolder(string strSiteUrl, string strFolder, string strCatalog, string strScope, out CPortalItem[] vItems);

	uint EnumerateBucket(string strSiteUrl, string strFolder, string strBucketId, string strCatalog, string strScope, out CPortalItem[] vItems);

	uint GetBucket(string strSiteUrl, string strFolder, string strBucketId, out CPortalPropValue[] vPropValues);

	uint GetItem(string strSiteUrl, string strFolder, string strItemId, out CPortalPropValue[] vPropValues);
}
