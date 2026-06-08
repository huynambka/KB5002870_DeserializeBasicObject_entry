using System.Collections.Generic;
using System.Linq;

namespace System.Web.OData.Query;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true)]
public sealed class OrderByAttribute : Attribute
{
	private bool? _defaultEnableOrderBy;

	private bool _disable;

	private readonly Dictionary<string, bool> _orderByConfigurations = new Dictionary<string, bool>();

	public Dictionary<string, bool> OrderByConfigurations => _orderByConfigurations;

	public bool Disabled
	{
		get
		{
			return _disable;
		}
		set
		{
			_disable = value;
			List<string> list = _orderByConfigurations.Keys.ToList();
			foreach (string item in list)
			{
				_orderByConfigurations[item] = !_disable;
			}
			if (_orderByConfigurations.Count == 0)
			{
				_defaultEnableOrderBy = !_disable;
			}
		}
	}

	internal bool? DefaultEnableOrderBy
	{
		get
		{
			return _defaultEnableOrderBy;
		}
		set
		{
			_defaultEnableOrderBy = value;
		}
	}

	public OrderByAttribute()
	{
		_defaultEnableOrderBy = true;
	}

	public OrderByAttribute(params string[] properties)
	{
		foreach (string key in properties)
		{
			if (!_orderByConfigurations.ContainsKey(key))
			{
				_orderByConfigurations.Add(key, value: true);
			}
		}
	}
}
