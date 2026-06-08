using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.FeedCache;

internal class LMTEntry : IComparable
{
	internal class SortDescending : IComparer<Microsoft.Office.Server.FeedCache.LMTEntry>
	{
		int IComparer<Microsoft.Office.Server.FeedCache.LMTEntry>.Compare(Microsoft.Office.Server.FeedCache.LMTEntry entryA, Microsoft.Office.Server.FeedCache.LMTEntry entryB)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ulong ActivityBitmask
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string AssociatedFeedCacheEntityIdentifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal ushort EntryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime LastModifiedUtcTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime? RemoteQueryUtcTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal LMTEntry(DateTime modifiedUtcTime)
	{
	}

	internal LMTEntry(DateTime modifiedUtcTime, DateTime? remoteQueryUtcTime)
	{
	}

	internal byte[] Serialze()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.LMTEntry Deserialize(byte[] serializedData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.LMTEntry TryDeserialize(object serializedObject)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	int IComparable.CompareTo(object obj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
