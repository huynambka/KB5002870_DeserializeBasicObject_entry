using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class PSCacheLog : SPSimpleUsageEvent
{
	internal string LoggingKey;

	internal string CacheContainer;

	internal bool IsCacheHit;

	internal int DurationMilliseconds;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("LoggingKey", LoggingKey);
			dictionary.Add("CacheContainer", CacheContainer);
			dictionary.Add("IsCacheHit", IsCacheHit);
			dictionary.Add("DurationMilliseconds", DurationMilliseconds);
			return dictionary;
		}
	}

	public PSCacheLog(string pLoggingKey, string pCacheContainer, bool pIsCacheHit, int pDurationMilliseconds)
	{
		LoggingKey = pLoggingKey;
		CacheContainer = pCacheContainer;
		IsCacheHit = pIsCacheHit;
		DurationMilliseconds = pDurationMilliseconds;
	}

	internal PSCacheLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PSCacheLog", PropertyDictionary);
	}

	public static void WriteLog(string pLoggingKey, string pCacheContainer, bool pIsCacheHit, int pDurationMilliseconds)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("LoggingKey", pLoggingKey);
		dictionary.Add("CacheContainer", pCacheContainer);
		dictionary.Add("IsCacheHit", pIsCacheHit);
		dictionary.Add("DurationMilliseconds", pDurationMilliseconds);
		SPSimpleUsageEventLog.WriteLog("PSCacheLog", dictionary);
	}
}
