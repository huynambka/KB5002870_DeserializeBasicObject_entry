using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal abstract class ServerScriptDataManager
{
	protected const int _lockTimeout = 500;

	protected ReaderWriterLock _readWriteLock;

	protected Dictionary<int, ServerScriptDataManagerEntry> _dataCollection;

	protected static T GetFromCache<T>(string cacheEntryId) where T : ServerScriptDataManager, new()
	{
		T val = CacheManager.GetItem(cacheEntryId) as T;
		if (val == null)
		{
			val = new T();
			CacheManager.Add(cacheEntryId, val);
		}
		if (val == null)
		{
			throw new InfoPathException("Failed to get server script data manager");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium))
		{
			T val2 = CacheManager.GetItem(cacheEntryId) as T;
			if (val2 == null)
			{
				ULS.SendTraceTag(1831875696u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "ServerScriptDataManager failed to cache an entry: {0}", cacheEntryId);
			}
		}
		return val;
	}

	internal ServerScriptDataManager()
	{
		_readWriteLock = new ReaderWriterLock();
		_dataCollection = new Dictionary<int, ServerScriptDataManagerEntry>();
	}

	internal ServerScriptDataManagerEntry Item(int index)
	{
		ServerScriptDataManagerEntry value = null;
		_readWriteLock.AcquireReaderLock(500);
		try
		{
			_dataCollection.TryGetValue(index, out value);
		}
		finally
		{
			_readWriteLock.ReleaseReaderLock();
		}
		if (value == null)
		{
			value = EnsureData(index);
		}
		return value;
	}

	internal abstract ServerScriptDataManagerEntry EnsureData(int index);
}
