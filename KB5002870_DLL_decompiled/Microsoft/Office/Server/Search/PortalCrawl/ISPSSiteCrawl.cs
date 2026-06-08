using System.Collections;

namespace Microsoft.Office.Server.Search.PortalCrawl;

internal interface ISPSSiteCrawl
{
	ArrayList SPSEnumerateBuckets();

	ArrayList SPSEnumerateItems(string strBucketId);

	ArrayList SPSGetBucket(string strBucketId);

	ArrayList SPSGetItem(string strItemId);
}
