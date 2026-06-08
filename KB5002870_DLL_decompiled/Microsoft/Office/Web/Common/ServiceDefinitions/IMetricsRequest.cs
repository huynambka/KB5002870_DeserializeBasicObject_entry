using System;

namespace Microsoft.Office.Web.Common.ServiceDefinitions;

public interface IMetricsRequest
{
	string ProcessName { get; }

	int ProcessId { get; }

	DateTime Time { get; }

	int Attempts { get; set; }

	RemoteCorrelationData Correlation { get; set; }
}
