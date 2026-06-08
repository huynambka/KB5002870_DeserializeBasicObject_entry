using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.SearchCore.FastServer.Operations;

[Serializable]
public class Init
{
	private IList<Property> _003Cbacking_store_003EPropertyList;

	private IList<RankingModel> _003Cbacking_store_003ERankModelList;

	private Dictionary<string, string> _003Cbacking_store_003EConfigList;

	public Dictionary<string, string> ConfigList
	{
		get
		{
			return _003Cbacking_store_003EConfigList;
		}
		set
		{
			_003Cbacking_store_003EConfigList = value;
		}
	}

	public IList<RankingModel> RankModelList
	{
		get
		{
			return _003Cbacking_store_003ERankModelList;
		}
		set
		{
			_003Cbacking_store_003ERankModelList = value;
		}
	}

	public IList<Property> PropertyList
	{
		get
		{
			return _003Cbacking_store_003EPropertyList;
		}
		set
		{
			_003Cbacking_store_003EPropertyList = value;
		}
	}

	public Init(IList<Property> p, IList<RankingModel> r, Dictionary<string, string> c)
	{
		_003Cbacking_store_003EPropertyList = p;
		_003Cbacking_store_003ERankModelList = r;
		_003Cbacking_store_003EConfigList = c;
	}
}
