using Microsoft.Office.Server.FeedCache;

namespace Microsoft.Office.Server.Microfeed;

internal class ListBackedLMTRepopulationCollection : Microsoft.Office.Server.FeedCache.IFeedCacheLMTRepopulationCollection
{
	internal ListBackedLMTRepopulationCollection(Microsoft.Office.Server.Microfeed.ListBackedLMTRepopulationStatus status)
	{
	}

	Microsoft.Office.Server.FeedCache.IFeedCacheLMTRepopulationEnumerator Microsoft.Office.Server.FeedCache.IFeedCacheLMTRepopulationCollection.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
