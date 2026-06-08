using System.Web.OData.Builder;

namespace System.Web.OData;

public class QueryableRestrictions
{
	private bool _autoExpand;

	public bool NotFilterable { get; set; }

	public bool NonFilterable
	{
		get
		{
			return NotFilterable;
		}
		set
		{
			NotFilterable = value;
		}
	}

	public bool NotSortable { get; set; }

	public bool Unsortable
	{
		get
		{
			return NotSortable;
		}
		set
		{
			NotSortable = value;
		}
	}

	public bool NotNavigable { get; set; }

	public bool NotExpandable { get; set; }

	public bool NotCountable { get; set; }

	public bool AutoExpand
	{
		get
		{
			if (!NotExpandable)
			{
				return _autoExpand;
			}
			return false;
		}
		set
		{
			_autoExpand = value;
		}
	}

	public bool DisableAutoExpandWhenSelectIsPresent { get; set; }

	public QueryableRestrictions()
	{
	}

	public QueryableRestrictions(PropertyConfiguration propertyConfiguration)
	{
		NotFilterable = propertyConfiguration.NotFilterable;
		NotSortable = propertyConfiguration.NotSortable;
		NotNavigable = propertyConfiguration.NotNavigable;
		NotExpandable = propertyConfiguration.NotExpandable;
		NotCountable = propertyConfiguration.NotCountable;
		DisableAutoExpandWhenSelectIsPresent = propertyConfiguration.DisableAutoExpandWhenSelectIsPresent;
		_autoExpand = propertyConfiguration.AutoExpand;
	}
}
