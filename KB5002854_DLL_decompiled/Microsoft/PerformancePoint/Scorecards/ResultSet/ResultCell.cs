namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultCell
{
	public abstract object Value { get; }

	public abstract string FormattedValue { get; }
}
