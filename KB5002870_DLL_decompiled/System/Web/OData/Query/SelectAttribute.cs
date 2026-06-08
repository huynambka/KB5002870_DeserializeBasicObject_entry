using System.Collections.Generic;
using System.Linq;

namespace System.Web.OData.Query;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true)]
public sealed class SelectAttribute : Attribute
{
	private readonly Dictionary<string, SelectExpandType> _selectConfigurations = new Dictionary<string, SelectExpandType>();

	private SelectExpandType _selectType;

	private SelectExpandType? _defaultSelectType;

	public Dictionary<string, SelectExpandType> SelectConfigurations => _selectConfigurations;

	public SelectExpandType SelectType
	{
		get
		{
			return _selectType;
		}
		set
		{
			_selectType = value;
			List<string> list = _selectConfigurations.Keys.ToList();
			foreach (string item in list)
			{
				_selectConfigurations[item] = _selectType;
			}
			if (_selectConfigurations.Count == 0)
			{
				_defaultSelectType = _selectType;
			}
		}
	}

	internal SelectExpandType? DefaultSelectType
	{
		get
		{
			return _defaultSelectType;
		}
		set
		{
			_defaultSelectType = value;
		}
	}

	public SelectAttribute()
	{
		_defaultSelectType = SelectExpandType.Allowed;
	}

	public SelectAttribute(params string[] properties)
	{
		foreach (string key in properties)
		{
			if (!_selectConfigurations.ContainsKey(key))
			{
				_selectConfigurations.Add(key, SelectExpandType.Allowed);
			}
		}
	}
}
