using System.Collections.Generic;
using System.Linq;

namespace System.Web.OData.Query;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true)]
public sealed class FilterAttribute : Attribute
{
	private bool? _defaultEnableFilter;

	private bool _disable;

	private readonly Dictionary<string, bool> _filterConfigurations = new Dictionary<string, bool>();

	public Dictionary<string, bool> FilterConfigurations => _filterConfigurations;

	public bool Disabled
	{
		get
		{
			return _disable;
		}
		set
		{
			_disable = value;
			List<string> list = _filterConfigurations.Keys.ToList();
			foreach (string item in list)
			{
				_filterConfigurations[item] = !_disable;
			}
			if (_filterConfigurations.Count == 0)
			{
				_defaultEnableFilter = !_disable;
			}
		}
	}

	internal bool? DefaultEnableFilter
	{
		get
		{
			return _defaultEnableFilter;
		}
		set
		{
			_defaultEnableFilter = value;
		}
	}

	public FilterAttribute()
	{
		_defaultEnableFilter = true;
	}

	public FilterAttribute(params string[] properties)
	{
		foreach (string key in properties)
		{
			_filterConfigurations.Add(key, value: true);
		}
	}
}
