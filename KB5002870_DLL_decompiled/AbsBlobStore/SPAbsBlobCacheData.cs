using System;

namespace AbsBlobStore;

[Serializable]
public class SPAbsBlobCacheData
{
	public long DataSize { get; set; }

	public SPAbsBlobCacheData(long dataSize)
	{
		DataSize = dataSize;
	}

	public SPAbsBlobCacheData()
		: this(0L)
	{
	}
}
