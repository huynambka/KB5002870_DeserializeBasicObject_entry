using System;
using System.Collections;
using Microsoft.Office.Server.Search.PortalCrawl;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class UserProfileCrawlManager : ISPSSiteCrawl
{
	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public UserProfileCrawlManager(ServerContext serverContext)
	{
	}

	public UserProfileCrawlManager(SPServiceContext serviceContext)
	{
	}

	public ArrayList SPSEnumerateBuckets()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ArrayList SPSEnumerateItems(string strBucketId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ArrayList SPSGetBucket(string strBucketId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ArrayList SPSGetItem(string strItemId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
