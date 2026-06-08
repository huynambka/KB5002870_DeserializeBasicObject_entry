using System;
using System.Collections.ObjectModel;
using Microsoft.Office.Server.DistributedCaching;

namespace Microsoft.Office.Server.UserProfiles;

internal class TTagsDistributedCache : SPDistributedCache
{
	internal class ObjectStateForAsync
	{
		public string Key;

		public long Ticks;

		public ObjectStateForAsync(string key, long ticks)
		{
		}
	}

	internal delegate void PutDelegate(string key, object value);

	internal override Type ClassType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Microsoft.Office.Server.UserProfiles.TTagsDistributedCache GetTTagsDistributedCache()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Collection<HashTag> Get(string key)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override SPDataCacheItemVersion Put(string key, object value)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IAsyncResult PutAsynchronous(string key, object value)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
