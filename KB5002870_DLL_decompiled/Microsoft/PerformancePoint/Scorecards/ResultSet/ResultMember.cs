using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultMember
{
	public abstract string Caption { get; }

	public abstract long ChildCount { get; }

	public abstract string Description { get; }

	public abstract bool DrilledDown { get; }

	public abstract int LevelDepth { get; }

	public abstract string LevelName { get; }

	public abstract Collection<ResultMemberProperty> MemberProperties { get; }

	public abstract string Name { get; }

	public abstract ResultMember Parent { get; }

	public abstract string UniqueName { get; }
}
