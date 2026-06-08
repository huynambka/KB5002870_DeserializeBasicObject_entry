using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultDimension
{
	public abstract Collection<ResultHierarchy> AttributeHierarchies { get; }

	public abstract string Caption { get; }

	public abstract string Description { get; }

	public abstract Collection<ResultHierarchy> Hierarchies { get; }

	public abstract string Name { get; }

	public abstract string UniqueName { get; }
}
