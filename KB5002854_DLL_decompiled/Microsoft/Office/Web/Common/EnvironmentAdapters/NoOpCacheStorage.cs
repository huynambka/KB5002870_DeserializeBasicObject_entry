using System;
using System.IO;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

internal class NoOpCacheStorage : ICacheStorage
{
	public CacheFile FindFileInCache(BaseDocument baseDoc, Guid variation)
	{
		return null;
	}

	public IAsyncResult BeginReadRange(CacheFile file, Stream outputStream, long startOfRange, int bytesToRead, AsyncCallback callback, object state)
	{
		return null;
	}

	public ReadRangeResult EndReadRange(IAsyncResult asyncResult)
	{
		return null;
	}

	public IAsyncResult BeginAddFileToCache(BaseDocument baseDoc, Guid variation, Stream inputStream, AsyncCallback callback, object state)
	{
		return null;
	}

	public IAsyncResult BeginAddFileToCache(CacheFile file, Stream inputStream, AsyncCallback callback, object state)
	{
		return null;
	}

	public AddFileToCacheResult EndAddFileToCache(IAsyncResult asyncResult)
	{
		return null;
	}

	public AddFileToCacheResult AddFileToCache(BaseDocument baseDoc, Guid variation, Stream inputStream)
	{
		return null;
	}

	public AddFileToCacheResult AddFileToCache(CacheFile file, Stream inputStream)
	{
		return null;
	}
}
