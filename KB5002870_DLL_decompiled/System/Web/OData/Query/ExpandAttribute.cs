using System.Collections.Generic;

namespace System.Web.OData.Query;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true)]
public sealed class ExpandAttribute : Attribute
{
	private readonly Dictionary<string, ExpandConfiguration> _expandConfigurations = new Dictionary<string, ExpandConfiguration>();

	private SelectExpandType _expandType;

	private SelectExpandType? _defaultExpandType;

	private int? _defaultMaxDepth;

	private int _maxDepth;

	public Dictionary<string, ExpandConfiguration> ExpandConfigurations => _expandConfigurations;

	public SelectExpandType ExpandType
	{
		get
		{
			return _expandType;
		}
		set
		{
			_expandType = value;
			foreach (string key in _expandConfigurations.Keys)
			{
				_expandConfigurations[key].ExpandType = _expandType;
			}
			if (_expandConfigurations.Count == 0)
			{
				_defaultExpandType = _expandType;
			}
		}
	}

	public int MaxDepth
	{
		get
		{
			return _maxDepth;
		}
		set
		{
			_maxDepth = value;
			foreach (string key in _expandConfigurations.Keys)
			{
				_expandConfigurations[key].MaxDepth = _maxDepth;
			}
			if (_expandConfigurations.Count == 0)
			{
				_defaultMaxDepth = _maxDepth;
			}
		}
	}

	internal SelectExpandType? DefaultExpandType
	{
		get
		{
			return _defaultExpandType;
		}
		set
		{
			_defaultExpandType = value;
		}
	}

	internal int? DefaultMaxDepth
	{
		get
		{
			return _defaultMaxDepth;
		}
		set
		{
			_defaultMaxDepth = value;
		}
	}

	public ExpandAttribute()
	{
		_defaultExpandType = SelectExpandType.Allowed;
		_defaultMaxDepth = 2;
	}

	public ExpandAttribute(params string[] properties)
	{
		foreach (string key in properties)
		{
			if (!_expandConfigurations.ContainsKey(key))
			{
				_expandConfigurations.Add(key, new ExpandConfiguration
				{
					ExpandType = SelectExpandType.Allowed,
					MaxDepth = 2
				});
			}
		}
	}
}
