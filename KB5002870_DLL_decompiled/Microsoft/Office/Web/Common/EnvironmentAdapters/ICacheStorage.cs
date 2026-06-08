using System;
using System.IO;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface ICacheStorage
{
	CacheFile FindFileInCache(BaseDocument baseDoc, Guid variation);

	IAsyncResult BeginReadRange(CacheFile file, Stream outputStream, long startOfRange, int bytesToRead, AsyncCallback callback, object state);

	ReadRangeResult EndReadRange(IAsyncResult asyncResult);

	IAsyncResult BeginAddFileToCache(BaseDocument baseDoc, Guid variation, Stream inputStream, AsyncCallback callback, object state);

	IAsyncResult BeginAddFileToCache(CacheFile file, Stream inputStream, AsyncCallback callback, object state);

	AddFileToCacheResult EndAddFileToCache(IAsyncResult asyncResult);

	AddFileToCacheResult AddFileToCache(BaseDocument baseDoc, Guid variation, Stream inputStream);

	AddFileToCacheResult AddFileToCache(CacheFile file, Stream inputStream);
}
