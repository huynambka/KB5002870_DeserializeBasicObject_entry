using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultAxis
{
	public abstract string Name { get; }

	public abstract bool IsFilterAxis { get; }

	public abstract Collection<ResultTuple> Tuples { get; }

	public abstract Collection<ResultHierarchy> Hierarchies { get; }
}
