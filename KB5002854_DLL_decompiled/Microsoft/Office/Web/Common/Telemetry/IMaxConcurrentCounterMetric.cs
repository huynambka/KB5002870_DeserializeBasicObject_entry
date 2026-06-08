using System;

namespace Microsoft.Office.Web.Common.Telemetry;

public interface IMaxConcurrentCounterMetric : IEntityMetric
{
	Guid IncrementCounter();

	void DecrementCounter(Guid context);
}
