using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultTuple
{
	public abstract int Ordinal { get; }

	public abstract Collection<ResultMember> Members { get; }
}
