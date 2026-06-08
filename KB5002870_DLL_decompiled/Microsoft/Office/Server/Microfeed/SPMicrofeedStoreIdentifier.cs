using System;
using Microsoft.Office.Server.FeedCache;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Microfeed;

internal class SPMicrofeedStoreIdentifier
{
	public Uri AuthorityUri;

	public int PostId;

	public const string Prefix = "SPMFSI:";

	public Guid SiteId;

	public Guid UniqueId;

	public Guid WebId;

	public Uri WebUri;

	public SPServiceContext ServiceContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMicrofeedStoreIdentifier(Uri authorityUri, Uri webUri, Guid siteId, Guid webId, Guid uniqueId, int postId)
	{
	}

	public SPMicrofeedStoreIdentifier(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier postIdentifier)
	{
	}

	public SPMicrofeedStoreIdentifier(Uri authorityUri, Uri webUri, Guid siteId, Guid webId)
	{
	}

	public SPMicrofeedStoreIdentifier(MicroBlogEntity entity)
	{
	}

	public SPMicrofeedStoreIdentifier(MicroBlogEntity entity, Guid uniqueId, int postId)
	{
	}

	public SPMicrofeedStoreIdentifier(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
	}

	public static Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier FromStoreIdentifier(string storeIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override string ToString()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
