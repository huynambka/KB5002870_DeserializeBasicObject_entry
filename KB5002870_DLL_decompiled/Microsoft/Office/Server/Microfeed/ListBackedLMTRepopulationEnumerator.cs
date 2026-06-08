using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.FeedCache;

namespace Microsoft.Office.Server.Microfeed;

internal class ListBackedLMTRepopulationEnumerator : Microsoft.Office.Server.FeedCache.IFeedCacheLMTRepopulationEnumerator, IEnumerator<KeyValuePair<Microsoft.Office.Server.FeedCache.FeedCacheEntity, Microsoft.Office.Server.FeedCache.LMTEntry>>, IDisposable, IEnumerator
{
	Microsoft.Office.Server.FeedCache.FeedCacheLMTRepopulationStatus Microsoft.Office.Server.FeedCache.IFeedCacheLMTRepopulationEnumerator.Status
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	KeyValuePair<Microsoft.Office.Server.FeedCache.FeedCacheEntity, Microsoft.Office.Server.FeedCache.LMTEntry> IEnumerator<KeyValuePair<Microsoft.Office.Server.FeedCache.FeedCacheEntity, Microsoft.Office.Server.FeedCache.LMTEntry>>.Current
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	object IEnumerator.Current
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ListBackedLMTRepopulationEnumerator(Microsoft.Office.Server.Microfeed.ListBackedLMTRepopulationStatus status)
	{
	}

	bool IEnumerator.MoveNext()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	void IEnumerator.Reset()
	{
	}

	public void Dispose()
	{
	}
}
