namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultLevel
{
	public abstract string Caption { get; }

	public abstract string Description { get; }

	public abstract int LevelNumber { get; }

	public abstract long MemberCount { get; }

	public abstract string Name { get; }

	public abstract ResultHierarchy ParentHierarchy { get; }

	public abstract string UniqueName { get; }
}
