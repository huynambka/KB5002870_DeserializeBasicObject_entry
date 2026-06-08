namespace Microsoft.Office.Web.Common.Telemetry;

public interface IPerfEntityMetric : IEntityMetric
{
	int DurationMs { get; }

	void Start();

	void End();

	MetricScope StartScope();
}
