using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class SetOperationsList : Collection<SetOperation>
{
	public SetOperationsList()
		: base((IList<SetOperation>)new List<SetOperation>())
	{
	}
}
