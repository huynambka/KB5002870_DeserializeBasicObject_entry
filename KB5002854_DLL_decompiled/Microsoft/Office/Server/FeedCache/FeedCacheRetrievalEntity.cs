using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Microfeed;

namespace Microsoft.Office.Server.FeedCache;

internal class FeedCacheRetrievalEntity : IExtensibleDataObject
{
	internal enum LookupColleagues
	{
		DoNotLookupColleagues,
		LookupColleagues
	}

	internal bool DoNotResolveColleagues
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntity Entity
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string EntityId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public ExtensionDataObject ExtensionData
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal MicrofeedLookupUserProfile LookupBy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal FeedCacheRetrievalEntity(Microsoft.Office.Server.FeedCache.FeedCacheEntity targetEntity)
	{
	}

	internal FeedCacheRetrievalEntity(string id, MicrofeedLookupUserProfile lookup, Guid partition)
	{
	}

	internal FeedCacheRetrievalEntity(MicroBlogEntity mbEntity, LookupColleagues lookupColleagues = LookupColleagues.LookupColleagues)
	{
	}
}
