namespace Microsoft.PerformancePoint.Scorecards;

public interface IDiffable
{
	DiffCollection Diff(object oldValue);
}
