using System;

namespace Microsoft.Office.Server.SocialData;

internal sealed class SecTrimAccessCacheEntity
{
	internal enum SourceType
	{
		Cache = 1,
		External = 3,
		SecTrimProvider = 2,
		UnInitialized = 0
	}

	internal SecTrimAccessCacheData.AccessStateType AccessState
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SecTrimAccessCacheData.AccessTTLType AccessTTL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SecTrimAccessCacheData CacheData
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SourceType Source
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool Updated
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool UserReferenced
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SecTrimAccessCacheEntity(SecTrimAccessCacheData secTrimSecTrimAccessCacheData)
	{
	}

	internal SecTrimAccessCacheEntity(Microsoft.Office.Server.SocialData.SecTrimConfigMgr secTrimConfigMgr, SecTrimAccessCacheData secTrimSecTrimAccessCacheData, SourceType source)
	{
	}

	internal SecTrimAccessCacheData GetCacheData()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Uri GetURI()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool HasAccessExpired()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool DoUpdateExpiredEntity()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
