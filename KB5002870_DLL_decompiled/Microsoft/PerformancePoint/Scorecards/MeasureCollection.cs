using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MeasureCollection : KeyedCollection<string, Measure>, ICloneable
{
	protected override string GetKeyForItem(Measure measure)
	{
		return measure.UniqueName;
	}

	public virtual object Clone()
	{
		MeasureCollection measureCollection = new MeasureCollection();
		using IEnumerator<Measure> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			Measure current = enumerator.Current;
			measureCollection.Add((Measure)current.Clone());
		}
		return measureCollection;
	}
}
