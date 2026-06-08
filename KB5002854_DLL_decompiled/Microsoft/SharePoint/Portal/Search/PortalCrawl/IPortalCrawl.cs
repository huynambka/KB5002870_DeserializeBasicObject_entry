using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Search.PortalCrawl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IPortalCrawl
{
	uint EnumerateMySiteHostBuckets(out _PortalItem[] vItems);

	uint EnumerateMySiteHosts(string buckedId, out _PortalItem[] vItems);

	uint EnumerateMySiteHostsEx(string bucketId, out _PortalSite[] vSites);

	uint CheckMySiteHostExists(string partitionId, string mySiteHostUrl, out bool exists);

	uint GetSite(ref _PortalSite sSite);

	uint EnumerateFolder(string strFolder, string strCatalog, string strScope, out _PortalItem[] vItems);

	uint EnumerateBucket(string strFolder, string strBucketId, string strCatalog, string strScope, out _PortalItem[] vItems);

	uint GetBucket(string strFolder, string strBucketId, out _PortalPropValue[] vPropValues);

	uint GetItem(string strFolder, string strItemId, out _PortalPropValue[] vPropValues);
}
