using System;

namespace Microsoft.Ceres.SearchCore.GraphServer;

[Serializable]
public class Property
{
	private string _003Cbacking_store_003EName;

	private int _003Cbacking_store_003EId;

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

	public Property(string name, int id)
	{
		_003Cbacking_store_003EName = name;
		_003Cbacking_store_003EId = id;
	}
}
