using System;

namespace Microsoft.Office.Server.SocialData;

internal static class SecTrimAccessCacheManager
{
	internal class Constants
	{
		internal const int AuthoritativeAccessTTLMinutes = 1440;

		internal const bool CacheEnabled = true;

		internal const int DataCacheCreationRetryTimeout = 30000;

		internal const int DataCacheLockTimeout = 100;

		internal const int DataCacheLogDuration = 1000;

		internal const int MaxCacheTTLMinutes = 1440;

		internal const int MaxKeyLength = 128;

		internal const int MaxNumberOfCacheDataItem = 50;

		internal const int MaxRetryCount = 5;

		internal const int MaxUrlLength = 2048;

		internal const int NonAuthoritativeAccessTTLMinutes = 15;

		internal const int NotThrottled = 0;

		internal const string SecTrimAccessCachePrefix = "SecurityTrimSecTrimAccessCache";

		internal const int Throttled = 1;

		internal const int ThrottledTTLMinutes = 5;
	}

	internal class Helpers
	{
		internal static bool ValidURI(Uri uri)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		internal static string ToDcsString(Microsoft.Office.Server.SocialData.SecTrimAccessCacheDataCollection secTrimAccessCacheDataCollection)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		internal static Microsoft.Office.Server.SocialData.SecTrimAccessCacheDataCollection FromDcsString(string inputStr)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}
}
