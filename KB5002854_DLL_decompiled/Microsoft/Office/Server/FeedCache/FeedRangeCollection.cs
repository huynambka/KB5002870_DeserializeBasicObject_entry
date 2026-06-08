using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.FeedCache;

internal sealed class FeedRangeCollection : IEnumerable<Microsoft.Office.Server.FeedCache.FeedRange>, IEnumerable
{
	internal DateTime BackwardVisibilityLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime NewestTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal DateTime OldestTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal FeedRangeCollection()
	{
	}

	internal void NewFeedRange(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, List<long> ticks, Microsoft.Office.Server.FeedCache.LMTEntry lmtEntry)
	{
	}

	internal void Optimize(DateTime newestTime, DateTime oldestTime)
	{
	}

	public IEnumerator<Microsoft.Office.Server.FeedCache.FeedRange> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
