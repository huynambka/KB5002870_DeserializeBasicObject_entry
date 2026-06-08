using System;

namespace Microsoft.Ceres.SearchCore.FastServer;

public sealed class PartInfo
{
	private string _003Cbacking_store_003EUpdateGroup;

	private Guid _003Cbacking_store_003EId;

	private long _003Cbacking_store_003EDocCount;

	private long _003Cbacking_store_003EExclusionListCount;

	private long _003Cbacking_store_003ESize;

	private DateTime _003Cbacking_store_003EAge;

	public DateTime Age
	{
		get
		{
			return _003Cbacking_store_003EAge;
		}
		set
		{
			_003Cbacking_store_003EAge = value;
		}
	}

	public long Size
	{
		get
		{
			return _003Cbacking_store_003ESize;
		}
		set
		{
			_003Cbacking_store_003ESize = value;
		}
	}

	public long ExclusionListCount
	{
		get
		{
			return _003Cbacking_store_003EExclusionListCount;
		}
		set
		{
			_003Cbacking_store_003EExclusionListCount = value;
		}
	}

	public long DocCount
	{
		get
		{
			return _003Cbacking_store_003EDocCount;
		}
		set
		{
			_003Cbacking_store_003EDocCount = value;
		}
	}

	public Guid Id
	{
		get
		{
			return _003Cbacking_store_003EId;
		}
		set
		{
			_003Cbacking_store_003EId = value;
		}
	}

	public string UpdateGroup
	{
		get
		{
			return _003Cbacking_store_003EUpdateGroup;
		}
		set
		{
			_003Cbacking_store_003EUpdateGroup = value;
		}
	}

	public PartInfo(string updateGroup, Guid id, long docCount, long exclusionListCount, long size, DateTime age)
	{
		_003Cbacking_store_003EUpdateGroup = updateGroup;
		_003Cbacking_store_003EId = id;
		_003Cbacking_store_003EDocCount = docCount;
		_003Cbacking_store_003EExclusionListCount = exclusionListCount;
		_003Cbacking_store_003ESize = size;
		_003Cbacking_store_003EAge = age;
	}

	public PartInfo()
	{
		_003Cbacking_store_003EUpdateGroup = null;
	}
}
