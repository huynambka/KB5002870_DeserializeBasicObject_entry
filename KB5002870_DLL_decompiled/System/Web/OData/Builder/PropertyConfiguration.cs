using System.Reflection;
using System.Web.Http;
using System.Web.OData.Query;

namespace System.Web.OData.Builder;

public abstract class PropertyConfiguration
{
	private string _name;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_name = value;
		}
	}

	public StructuralTypeConfiguration DeclaringType { get; private set; }

	public PropertyInfo PropertyInfo { get; private set; }

	public abstract Type RelatedClrType { get; }

	public abstract PropertyKind Kind { get; }

	public bool AddedExplicitly { get; set; }

	public bool IsRestricted
	{
		get
		{
			if (!NotFilterable && !NotSortable && !NotNavigable && !NotExpandable && !NotCountable)
			{
				return AutoExpand;
			}
			return true;
		}
	}

	public bool NotFilterable { get; set; }

	public bool AutoExpand { get; set; }

	public bool DisableAutoExpandWhenSelectIsPresent { get; set; }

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

	public QueryConfiguration QueryConfiguration { get; set; }

	protected PropertyConfiguration(PropertyInfo property, StructuralTypeConfiguration declaringType)
	{
		if (property == null)
		{
			throw Error.ArgumentNull("property");
		}
		if (declaringType == null)
		{
			throw Error.ArgumentNull("declaringType");
		}
		PropertyInfo = property;
		DeclaringType = declaringType;
		AddedExplicitly = true;
		_name = property.Name;
		QueryConfiguration = new QueryConfiguration();
	}

	public PropertyConfiguration IsNotFilterable()
	{
		NotFilterable = true;
		return this;
	}

	public PropertyConfiguration IsNonFilterable()
	{
		return IsNotFilterable();
	}

	public PropertyConfiguration IsFilterable()
	{
		NotFilterable = false;
		return this;
	}

	public PropertyConfiguration IsNotSortable()
	{
		NotSortable = true;
		return this;
	}

	public PropertyConfiguration IsUnsortable()
	{
		return IsNotSortable();
	}

	public PropertyConfiguration IsSortable()
	{
		NotSortable = false;
		return this;
	}

	public PropertyConfiguration IsNotNavigable()
	{
		IsNotSortable();
		IsNotFilterable();
		NotNavigable = true;
		return this;
	}

	public PropertyConfiguration IsNavigable()
	{
		NotNavigable = false;
		return this;
	}

	public PropertyConfiguration IsNotExpandable()
	{
		NotExpandable = true;
		return this;
	}

	public PropertyConfiguration IsExpandable()
	{
		NotExpandable = false;
		return this;
	}

	public PropertyConfiguration IsNotCountable()
	{
		NotCountable = true;
		return this;
	}

	public PropertyConfiguration IsCountable()
	{
		NotCountable = false;
		return this;
	}

	public PropertyConfiguration Count()
	{
		QueryConfiguration.SetCount(enableCount: true);
		return this;
	}

	public PropertyConfiguration Count(QueryOptionSetting queryOptionSetting)
	{
		QueryConfiguration.SetCount(queryOptionSetting == QueryOptionSetting.Allowed);
		return this;
	}

	public PropertyConfiguration OrderBy(QueryOptionSetting setting, params string[] properties)
	{
		QueryConfiguration.SetOrderBy(properties, setting == QueryOptionSetting.Allowed);
		return this;
	}

	public PropertyConfiguration OrderBy(params string[] properties)
	{
		QueryConfiguration.SetOrderBy(properties, enableOrderBy: true);
		return this;
	}

	public PropertyConfiguration OrderBy(QueryOptionSetting setting)
	{
		QueryConfiguration.SetOrderBy(null, setting == QueryOptionSetting.Allowed);
		return this;
	}

	public PropertyConfiguration OrderBy()
	{
		QueryConfiguration.SetOrderBy(null, enableOrderBy: true);
		return this;
	}

	public PropertyConfiguration Filter(QueryOptionSetting setting, params string[] properties)
	{
		QueryConfiguration.SetFilter(properties, setting == QueryOptionSetting.Allowed);
		return this;
	}

	public PropertyConfiguration Filter(params string[] properties)
	{
		QueryConfiguration.SetFilter(properties, enableFilter: true);
		return this;
	}

	public PropertyConfiguration Filter(QueryOptionSetting setting)
	{
		QueryConfiguration.SetFilter(null, setting == QueryOptionSetting.Allowed);
		return this;
	}

	public PropertyConfiguration Filter()
	{
		QueryConfiguration.SetFilter(null, enableFilter: true);
		return this;
	}

	public PropertyConfiguration Select(SelectExpandType selectType, params string[] properties)
	{
		QueryConfiguration.SetSelect(properties, selectType);
		return this;
	}

	public PropertyConfiguration Select(params string[] properties)
	{
		QueryConfiguration.SetSelect(properties, SelectExpandType.Allowed);
		return this;
	}

	public PropertyConfiguration Select(SelectExpandType selectType)
	{
		QueryConfiguration.SetSelect(null, selectType);
		return this;
	}

	public PropertyConfiguration Select()
	{
		QueryConfiguration.SetSelect(null, SelectExpandType.Allowed);
		return this;
	}

	public PropertyConfiguration Page(int? maxTopValue, int? pageSizeValue)
	{
		QueryConfiguration.SetMaxTop(maxTopValue);
		QueryConfiguration.SetPageSize(pageSizeValue);
		return this;
	}

	public PropertyConfiguration Page()
	{
		QueryConfiguration.SetMaxTop(null);
		QueryConfiguration.SetPageSize(null);
		return this;
	}

	public PropertyConfiguration Expand(int maxDepth, SelectExpandType expandType, params string[] properties)
	{
		QueryConfiguration.SetExpand(properties, maxDepth, expandType);
		return this;
	}

	public PropertyConfiguration Expand(params string[] properties)
	{
		QueryConfiguration.SetExpand(properties, null, SelectExpandType.Allowed);
		return this;
	}

	public PropertyConfiguration Expand(int maxDepth, params string[] properties)
	{
		QueryConfiguration.SetExpand(properties, maxDepth, SelectExpandType.Allowed);
		return this;
	}

	public PropertyConfiguration Expand(SelectExpandType expandType, params string[] properties)
	{
		QueryConfiguration.SetExpand(properties, null, expandType);
		return this;
	}

	public PropertyConfiguration Expand(SelectExpandType expandType, int maxDepth)
	{
		QueryConfiguration.SetExpand(null, maxDepth, expandType);
		return this;
	}

	public PropertyConfiguration Expand(int maxDepth)
	{
		QueryConfiguration.SetExpand(null, maxDepth, SelectExpandType.Allowed);
		return this;
	}

	public PropertyConfiguration Expand(SelectExpandType expandType)
	{
		QueryConfiguration.SetExpand(null, null, expandType);
		return this;
	}

	public PropertyConfiguration Expand()
	{
		QueryConfiguration.SetExpand(null, null, SelectExpandType.Allowed);
		return this;
	}
}
