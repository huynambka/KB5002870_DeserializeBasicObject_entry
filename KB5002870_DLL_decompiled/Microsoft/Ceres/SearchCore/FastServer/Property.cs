using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.SearchCore.FastServer;

[Serializable]
public class Property
{
	public static uint OptNoPrefix = 1u;

	public static uint OptNoPositions = 2u;

	private string _003Cbacking_store_003EName;

	private int _003Cbacking_store_003EId;

	private PropertyType _003Cbacking_store_003EType;

	private int _003Cbacking_store_003EPrecision;

	private string[] _003Cbacking_store_003ECatalogNames;

	private long[] _003Cbacking_store_003ECatalogLevels;

	private bool _003Cbacking_store_003EQueryable;

	private bool _003Cbacking_store_003ESortable;

	private bool _003Cbacking_store_003ERefinable;

	private string _003Cbacking_store_003EUpdateGroup;

	private bool _003Cbacking_store_003ERetrievable;

	private uint _003Cbacking_store_003EIndexOptions;

	private bool _003Cbacking_store_003ELatentRefinable;

	private bool _003Cbacking_store_003EMultiValueRefinable;

	public bool MultiValueRefinable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003EMultiValueRefinable;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003EMultiValueRefinable = value;
		}
	}

	public bool LatentRefinable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003ELatentRefinable;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003ELatentRefinable = value;
		}
	}

	public uint IndexOptions
	{
		get
		{
			return _003Cbacking_store_003EIndexOptions;
		}
		set
		{
			_003Cbacking_store_003EIndexOptions = value;
		}
	}

	public bool Retrievable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003ERetrievable;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003ERetrievable = value;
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

	public bool Refinable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003ERefinable;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003ERefinable = value;
		}
	}

	public bool Sortable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003ESortable;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003ESortable = value;
		}
	}

	public bool Queryable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003EQueryable;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003EQueryable = value;
		}
	}

	public long[] CatalogLevels
	{
		get
		{
			return _003Cbacking_store_003ECatalogLevels;
		}
		set
		{
			_003Cbacking_store_003ECatalogLevels = value;
		}
	}

	public string[] CatalogNames
	{
		get
		{
			return _003Cbacking_store_003ECatalogNames;
		}
		set
		{
			_003Cbacking_store_003ECatalogNames = value;
		}
	}

	public int Precision
	{
		get
		{
			return _003Cbacking_store_003EPrecision;
		}
		set
		{
			_003Cbacking_store_003EPrecision = value;
		}
	}

	public PropertyType Type
	{
		get
		{
			return _003Cbacking_store_003EType;
		}
		set
		{
			_003Cbacking_store_003EType = value;
		}
	}

	public int Id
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

	public string Name
	{
		get
		{
			return _003Cbacking_store_003EName;
		}
		set
		{
			_003Cbacking_store_003EName = value;
		}
	}

	public Property(string name, int id, PropertyType type, int precision, string[] catalogNames, long[] catalogLevels, [MarshalAs(UnmanagedType.U1)] bool queryable, [MarshalAs(UnmanagedType.U1)] bool sortable, [MarshalAs(UnmanagedType.U1)] bool refinable, string updateGroup, [MarshalAs(UnmanagedType.U1)] bool retrievable, uint indexOptions, [MarshalAs(UnmanagedType.U1)] bool latentRefinable, [MarshalAs(UnmanagedType.U1)] bool multiValueRefinable)
	{
		_003Cbacking_store_003EName = name;
		_003Cbacking_store_003EId = id;
		_003Cbacking_store_003EType = type;
		_003Cbacking_store_003EPrecision = precision;
		_003Cbacking_store_003ECatalogNames = catalogNames;
		_003Cbacking_store_003ECatalogLevels = catalogLevels;
		_003Cbacking_store_003EQueryable = queryable;
		_003Cbacking_store_003ESortable = sortable;
		_003Cbacking_store_003ERefinable = refinable;
		_003Cbacking_store_003EUpdateGroup = updateGroup;
		_003Cbacking_store_003ERetrievable = retrievable;
		_003Cbacking_store_003EIndexOptions = indexOptions;
		_003Cbacking_store_003ELatentRefinable = latentRefinable;
		_003Cbacking_store_003EMultiValueRefinable = multiValueRefinable;
	}
}
