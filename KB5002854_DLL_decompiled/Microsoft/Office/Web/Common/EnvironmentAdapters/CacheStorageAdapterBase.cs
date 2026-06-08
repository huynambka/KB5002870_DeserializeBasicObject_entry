using System;
using System.IO;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class CacheStorageAdapterBase : ICacheStorage
{
	public virtual CacheFile FindFileInCache(BaseDocument baseDoc, Guid variation)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginReadRange(CacheFile file, Stream outputStream, long startOfRange, int bytesToRead, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual ReadRangeResult EndReadRange(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginAddFileToCache(BaseDocument baseDoc, Guid variation, Stream inputStream, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual IAsyncResult BeginAddFileToCache(CacheFile file, Stream inputStream, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual AddFileToCacheResult EndAddFileToCache(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual AddFileToCacheResult AddFileToCache(BaseDocument baseDoc, Guid variation, Stream inputStream)
	{
		throw new NotImplementedException();
	}

	public virtual AddFileToCacheResult AddFileToCache(CacheFile file, Stream inputStream)
	{
		throw new NotImplementedException();
	}
}
