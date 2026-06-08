using System.Collections.Generic;

namespace Microsoft.Office.Server.FeedCache;

internal sealed class FeedRange
{
	internal Microsoft.Office.Server.FeedCache.FeedCacheEntity Entity
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.FeedCache.LMTEntry LMTntry
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<long> Ticks
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal FeedRange(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, IEnumerable<long> ticks, Microsoft.Office.Server.FeedCache.LMTEntry lmtEntry)
	{
	}

	internal void Trim(long oldestTickToKeep)
	{
	}
}
