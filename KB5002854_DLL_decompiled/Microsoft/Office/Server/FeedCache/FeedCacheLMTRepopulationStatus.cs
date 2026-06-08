using System;

namespace Microsoft.Office.Server.FeedCache;

internal class FeedCacheLMTRepopulationStatus
{
	internal int CurrentDelegateIndex
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime Earliest
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsFullRepopulation
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime LastSuccessfullRunTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal FeedCacheLMTRepopulationStatus(TimeSpan cacheLMTTTL, bool fullRepopulation, DateTime lastSuccessfullRunTime)
	{
	}

	internal FeedCacheLMTRepopulationStatus(Microsoft.Office.Server.FeedCache.FeedCacheLMTRepopulationStatus oldStatus)
	{
	}
}
