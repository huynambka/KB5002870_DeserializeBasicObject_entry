namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public interface IPerfMon
{
	void Increment(PerfMonCounter counter);
}
