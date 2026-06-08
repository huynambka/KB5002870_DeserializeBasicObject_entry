using System.Collections.Generic;

namespace Microsoft.Office.Server.FeedCache;

internal static class FeedCacheRepopulation
{
	internal static Dictionary<Microsoft.Office.Server.FeedCache.FeedCacheEntityType, Microsoft.Office.Server.FeedCache.GetRecentEntries> s_getRecentEntityDelegateMap;

	internal static Microsoft.Office.Server.FeedCache.GetLastModifiedTimes s_lmtRepopulationDelegates;

	internal static Microsoft.Office.Server.FeedCache.GetRecentEntries GetEntityRepopulationCallback(Microsoft.Office.Server.FeedCache.FeedCacheEntityType entityType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool DoesEntityRepopulationCallbackExist(Microsoft.Office.Server.FeedCache.FeedCacheEntityType entityType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
