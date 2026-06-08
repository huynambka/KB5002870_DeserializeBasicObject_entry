using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.FeedCache;

internal sealed class FeedCacheEntryCollection : IEnumerable<Microsoft.Office.Server.FeedCache.FeedCacheEntry>, IEnumerable
{
	internal int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<Microsoft.Office.Server.FeedCache.FeedCacheEntityDateTimePair> LastDeleted
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int MaxItemsPerEntity
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal DateTime? NewerThan
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal DateTime? OlderThan
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool ResultIncomplete
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool ResultTimedOut
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool ReturnDeleteMarker
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal FeedCacheEntryCollection()
	{
	}

	internal FeedCacheEntryCollection(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Dictionary<string, Microsoft.Office.Server.FeedCache.FeedCacheEntry> entries)
	{
	}

	internal FeedCacheEntryCollection(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Dictionary<string, Microsoft.Office.Server.FeedCache.FeedCacheEntry> entries, int maxItemsPerEntity, DateTime? newerThan, DateTime? olderThan, bool ResultTimedOut)
	{
	}

	internal void Add(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry)
	{
	}

	internal bool AddRange(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Dictionary<string, Microsoft.Office.Server.FeedCache.FeedCacheEntry> entriesKVP)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool AddRange(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntry> entries, bool repop = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void AddRange(Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection otherCollection)
	{
	}

	internal void SetResultTimedOut()
	{
	}

	internal void SetResultIncomplete()
	{
	}

	internal void SetReturnDeleteMarker()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<Microsoft.Office.Server.FeedCache.FeedCacheEntry> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntry FindReferringEntry(string refEntryIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntry FindReferencedEntry(string entryIdentifer)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void MarkReferringEntryForDedupe(string refEntryIdentifier)
	{
	}

	internal void MarkReferringEntryAsRefLookupPending(string refEntryIdentifier)
	{
	}

	internal int RemoveInvalidatedEntries()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Microsoft.Office.Server.FeedCache.FeedCacheEntry> GetAllReferencePosts()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
