using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceFormulaCollection : Collection<TimeIntelligenceFormula>
{
	public void AddRange(IEnumerable<TimeIntelligenceFormula> collection)
	{
		foreach (TimeIntelligenceFormula item in collection)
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
