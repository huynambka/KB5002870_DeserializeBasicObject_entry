using Cobalt.PerformanceTracing;

namespace Cobalt;

public class RequestExecutionDetails
{
	public PropertyBag Metrics { get; set; }

	public PerformanceTrace PerformanceTrace { get; set; }
}
