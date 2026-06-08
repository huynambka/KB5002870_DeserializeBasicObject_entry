using System.Collections.Generic;
using System.Web.Http;

namespace System.Web.OData.Query;

public class ModelBoundQuerySettings
{
	private int? _pageSize;

	private int? _maxTop = 0;

	private Dictionary<string, ExpandConfiguration> _expandConfigurations = new Dictionary<string, ExpandConfiguration>();

	private Dictionary<string, SelectExpandType> _selectConfigurations = new Dictionary<string, SelectExpandType>();

	private Dictionary<string, bool> _orderByConfigurations = new Dictionary<string, bool>();

	private Dictionary<string, bool> _filterConfigurations = new Dictionary<string, bool>();

	internal static ModelBoundQuerySettings DefaultModelBoundQuerySettings = new ModelBoundQuerySettings
	{
		_maxTop = 0
	};

	public int? MaxTop
	{
		get
		{
			return _maxTop;
		}
		set
		{
			if (value.HasValue && value <= 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 0);
			}
			_maxTop = value;
		}
	}

	public int? PageSize
	{
		get
		{
			return _pageSize;
		}
		set
		{
			if (value.HasValue && value <= 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
			}
			_pageSize = value;
		}
	}

	public bool? Countable { get; set; }

	public Dictionary<string, ExpandConfiguration> ExpandConfigurations => _expandConfigurations;

	public SelectExpandType? DefaultExpandType { get; set; }

	public int DefaultMaxDepth { get; set; }

	public bool? DefaultEnableOrderBy { get; set; }

	public bool? DefaultEnableFilter { get; set; }

	public SelectExpandType? DefaultSelectType { get; set; }

	public Dictionary<string, bool> OrderByConfigurations => _orderByConfigurations;

	public Dictionary<string, bool> FilterConfigurations => _filterConfigurations;

	public Dictionary<string, SelectExpandType> SelectConfigurations => _selectConfigurations;

	public ModelBoundQuerySettings()
	{
	}

	public ModelBoundQuerySettings(ModelBoundQuerySettings querySettings)
	{
		_maxTop = querySettings.MaxTop;
		PageSize = querySettings.PageSize;
		Countable = querySettings.Countable;
		DefaultEnableFilter = querySettings.DefaultEnableFilter;
		DefaultEnableOrderBy = querySettings.DefaultEnableOrderBy;
		DefaultExpandType = querySettings.DefaultExpandType;
		DefaultMaxDepth = querySettings.DefaultMaxDepth;
		DefaultSelectType = querySettings.DefaultSelectType;
		CopyOrderByConfigurations(querySettings.OrderByConfigurations);
		CopyFilterConfigurations(querySettings.FilterConfigurations);
		CopyExpandConfigurations(querySettings.ExpandConfigurations);
		CopySelectConfigurations(querySettings.SelectConfigurations);
	}

	internal void CopyExpandConfigurations(Dictionary<string, ExpandConfiguration> expandConfigurations)
	{
		_expandConfigurations.Clear();
		foreach (KeyValuePair<string, ExpandConfiguration> expandConfiguration in expandConfigurations)
		{
			_expandConfigurations.Add(expandConfiguration.Key, expandConfiguration.Value);
		}
	}

	internal void CopyOrderByConfigurations(Dictionary<string, bool> orderByConfigurations)
	{
		_orderByConfigurations.Clear();
		foreach (KeyValuePair<string, bool> orderByConfiguration in orderByConfigurations)
		{
			_orderByConfigurations.Add(orderByConfiguration.Key, orderByConfiguration.Value);
		}
	}

	internal void CopySelectConfigurations(Dictionary<string, SelectExpandType> selectConfigurations)
	{
		_selectConfigurations.Clear();
		foreach (KeyValuePair<string, SelectExpandType> selectConfiguration in selectConfigurations)
		{
			_selectConfigurations.Add(selectConfiguration.Key, selectConfiguration.Value);
		}
	}

	internal void CopyFilterConfigurations(Dictionary<string, bool> filterConfigurations)
	{
		_filterConfigurations.Clear();
		foreach (KeyValuePair<string, bool> filterConfiguration in filterConfigurations)
		{
			_filterConfigurations.Add(filterConfiguration.Key, filterConfiguration.Value);
		}
	}

	internal bool Expandable(string propertyName)
	{
		if (ExpandConfigurations.TryGetValue(propertyName, out var value))
		{
			return value.ExpandType != SelectExpandType.Disabled;
		}
		if (DefaultExpandType.HasValue)
		{
			return DefaultExpandType != SelectExpandType.Disabled;
		}
		return false;
	}

	internal bool Selectable(string propertyName)
	{
		if (SelectConfigurations.TryGetValue(propertyName, out var value))
		{
			return value != SelectExpandType.Disabled;
		}
		if (DefaultSelectType.HasValue)
		{
			return DefaultSelectType != SelectExpandType.Disabled;
		}
		return false;
	}

	internal bool Sortable(string propertyName)
	{
		if (OrderByConfigurations.TryGetValue(propertyName, out var value))
		{
			return value;
		}
		return DefaultEnableOrderBy == true;
	}

	internal bool Filterable(string propertyName)
	{
		if (FilterConfigurations.TryGetValue(propertyName, out var value))
		{
			return value;
		}
		return DefaultEnableFilter == true;
	}

	internal bool IsAutomaticExpand(string propertyName)
	{
		if (ExpandConfigurations.TryGetValue(propertyName, out var value))
		{
			return value.ExpandType == SelectExpandType.Automatic;
		}
		if (DefaultExpandType.HasValue)
		{
			return DefaultExpandType == SelectExpandType.Automatic;
		}
		return false;
	}

	internal bool IsAutomaticSelect(string propertyName)
	{
		if (SelectConfigurations.TryGetValue(propertyName, out var value))
		{
			return value == SelectExpandType.Automatic;
		}
		if (DefaultSelectType.HasValue)
		{
			return DefaultSelectType == SelectExpandType.Automatic;
		}
		return false;
	}
}
