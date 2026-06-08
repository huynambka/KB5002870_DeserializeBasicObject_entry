using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceDataSourceCollection : KeyedCollection<string, TimeIntelligenceDataSource>
{
	public void Add(string displayName, RepositoryLocation dataSourceLocation)
	{
		Add(new TimeIntelligenceDataSource(displayName, dataSourceLocation));
	}

	protected override string GetKeyForItem(TimeIntelligenceDataSource item)
	{
		return item.DisplayName;
	}

	public void AddRange(IEnumerable<TimeIntelligenceDataSource> collection)
	{
		foreach (TimeIntelligenceDataSource item in collection)
		{
			Add(item);
		}
	}

	public virtual void Validate()
	{
		for (int i = 0; i < base.Count; i++)
		{
			base[i].Validate();
		}
	}
}
