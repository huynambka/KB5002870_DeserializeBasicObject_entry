using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class HierarchyCollection : KeyedCollection<string, Hierarchy>
{
	protected override string GetKeyForItem(Hierarchy hierarchy)
	{
		return hierarchy.UniqueName;
	}

	public HierarchyCollection GetCollectionByOrigin(HierarchyOrigin origin)
	{
		HierarchyCollection hierarchyCollection = new HierarchyCollection();
		using IEnumerator<Hierarchy> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			Hierarchy current = enumerator.Current;
			if (current.HierarchyOrigin == origin)
			{
				hierarchyCollection.Add(current);
			}
		}
		return hierarchyCollection;
	}
}
