using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.FeedCache;

internal static class FeedCacheUtils
{
	internal static bool IsSupportedRemoteFarm(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ComputeSecureHash(DateTime timeStamp, Guid upaSecret)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool ValidateSecureHash(DateTime timeStamp, string secureHash, Guid upaSecret)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void SendRepopulationRequest(string siteUrl, Microsoft.Office.Server.FeedCache.FeedCacheImplementation feedCache)
	{
	}

	internal static List<Microsoft.Office.Server.FeedCache.LMTEntry> GetLMTEntryList(Dictionary<string, byte[]> lastModifiedTimesDictionary, out List<string> missingLMTEntries)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Dictionary<string, Microsoft.Office.Server.FeedCache.FeedCacheEntity> GetEntityDictionary(List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> entityList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Dictionary<string, Microsoft.Office.Server.FeedCache.FeedCacheEntityDateTimePair> GetEntityAndTimeDictionary(List<Microsoft.Office.Server.FeedCache.FeedCacheEntityDateTimePair> entityTimePairList, out List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> entityList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
