using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MeasureGroupCollection : KeyedCollection<string, NameInfo>, ICloneable
{
	protected override string GetKeyForItem(NameInfo measureGroup)
	{
		return measureGroup.UniqueName;
	}

	public virtual object Clone()
	{
		MeasureGroupCollection measureGroupCollection = new MeasureGroupCollection();
		using IEnumerator<NameInfo> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			NameInfo current = enumerator.Current;
			measureGroupCollection.Add((NameInfo)current.Clone());
		}
		return measureGroupCollection;
	}
}
