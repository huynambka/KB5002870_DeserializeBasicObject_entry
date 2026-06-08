using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public interface IOsiActivityDefinition
{
	string ActivityName { get; }

	ActivityType ActivityType { get; }

	string MetricNamespace { get; }

	string RawMetricNamespace { get; }

	int EtwEventId { get; }

	IEnumerable<string> Dimensions { get; }
}
