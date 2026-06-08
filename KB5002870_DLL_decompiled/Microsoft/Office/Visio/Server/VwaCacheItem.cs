using System;

namespace Microsoft.Office.Visio.Server;

[Serializable]
internal class VwaCacheItem
{
	private string shapeData;

	private TimeSpan cacheAge;

	public string ShapeData
	{
		get
		{
			return shapeData;
		}
		set
		{
			shapeData = value;
		}
	}

	public TimeSpan CacheAge
	{
		get
		{
			return cacheAge;
		}
		set
		{
			cacheAge = value;
		}
	}

	public VwaCacheItem(string shapeData, int timeout)
	{
		this.shapeData = shapeData;
		cacheAge = new TimeSpan(0, timeout, 0);
	}

	public VwaCacheItem()
	{
	}
}
