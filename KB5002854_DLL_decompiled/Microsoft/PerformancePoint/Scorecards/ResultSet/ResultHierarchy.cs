using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultHierarchy
{
	public abstract string Caption { get; }

	public abstract string DefaultMember { get; }

	public abstract string Description { get; }

	public abstract string DisplayFolder { get; }

	public abstract Collection<ResultLevel> Levels { get; }

	public abstract string Name { get; }

	public abstract ResultDimension ParentDimension { get; }

	public abstract string UniqueName { get; }
}
