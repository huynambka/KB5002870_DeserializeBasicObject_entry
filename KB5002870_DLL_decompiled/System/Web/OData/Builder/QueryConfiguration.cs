using System.Collections.Generic;
using System.Web.OData.Query;

namespace System.Web.OData.Builder;

public class QueryConfiguration
{
	private ModelBoundQuerySettings _querySettings;

	public ModelBoundQuerySettings ModelBoundQuerySettings
	{
		get
		{
			return _querySettings;
		}
		set
		{
			_querySettings = value;
		}
	}

	public virtual void SetCount(bool enableCount)
	{
		GetModelBoundQuerySettingsOrDefault().Countable = enableCount;
	}

	public virtual void SetMaxTop(int? maxTop)
	{
		GetModelBoundQuerySettingsOrDefault().MaxTop = maxTop;
	}

	public virtual void SetPageSize(int? pageSize)
	{
		GetModelBoundQuerySettingsOrDefault().PageSize = pageSize;
	}

	public virtual void SetExpand(IEnumerable<string> properties, int? maxDepth, SelectExpandType expandType)
	{
		GetModelBoundQuerySettingsOrDefault();
		if (properties == null)
		{
			ModelBoundQuerySettings.DefaultExpandType = expandType;
			ModelBoundQuerySettings.DefaultMaxDepth = maxDepth ?? 2;
			return;
		}
		foreach (string property in properties)
		{
			ModelBoundQuerySettings.ExpandConfigurations[property] = new ExpandConfiguration
			{
				ExpandType = expandType,
				MaxDepth = (maxDepth ?? 2)
			};
		}
	}

	public virtual void SetSelect(IEnumerable<string> properties, SelectExpandType selectType)
	{
		GetModelBoundQuerySettingsOrDefault();
		if (properties == null)
		{
			ModelBoundQuerySettings.DefaultSelectType = selectType;
			return;
		}
		foreach (string property in properties)
		{
			ModelBoundQuerySettings.SelectConfigurations[property] = selectType;
		}
	}

	public virtual void SetOrderBy(IEnumerable<string> properties, bool enableOrderBy)
	{
		GetModelBoundQuerySettingsOrDefault();
		if (properties == null)
		{
			ModelBoundQuerySettings.DefaultEnableOrderBy = enableOrderBy;
			return;
		}
		foreach (string property in properties)
		{
			ModelBoundQuerySettings.OrderByConfigurations[property] = enableOrderBy;
		}
	}

	public virtual void SetFilter(IEnumerable<string> properties, bool enableFilter)
	{
		GetModelBoundQuerySettingsOrDefault();
		if (properties == null)
		{
			ModelBoundQuerySettings.DefaultEnableFilter = enableFilter;
			return;
		}
		foreach (string property in properties)
		{
			ModelBoundQuerySettings.FilterConfigurations[property] = enableFilter;
		}
	}

	internal ModelBoundQuerySettings GetModelBoundQuerySettingsOrDefault()
	{
		if (_querySettings == null)
		{
			_querySettings = new ModelBoundQuerySettings(ModelBoundQuerySettings.DefaultModelBoundQuerySettings);
		}
		return _querySettings;
	}
}
