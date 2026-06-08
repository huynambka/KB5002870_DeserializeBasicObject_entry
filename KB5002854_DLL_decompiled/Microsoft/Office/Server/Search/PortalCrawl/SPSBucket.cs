using System;

namespace Microsoft.Office.Server.Search.PortalCrawl;

internal struct SPSBucket
{
	public string BucketID;

	public int DeletedCount;

	public DateTime LastModified;

	public SPSBucket(string strBucketID, int iDeletedCount, DateTime dtLastModified)
	{
		BucketID = strBucketID;
		DeletedCount = iDeletedCount;
		LastModified = dtLastModified;
	}
}
