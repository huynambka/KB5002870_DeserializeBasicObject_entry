namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultMemberProperty
{
	public abstract string Name { get; }

	public abstract string UniqueName { get; }

	public abstract object Value { get; }
}
