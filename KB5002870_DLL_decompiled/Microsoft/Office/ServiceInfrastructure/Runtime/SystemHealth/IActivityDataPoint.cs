using System;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

public interface IActivityDataPoint : IDisposable
{
	string Name { get; set; }

	DateTime StartTime { get; set; }

	DateTime EndTime { get; set; }

	TimeSpan Duration { get; }

	SystemHealthDataSource DataSourceKind { get; set; }

	int? ErrorCode { get; set; }

	bool Success { get; set; }

	string Version { get; }

	string Diagnostics { get; set; }

	Guid SessionId { get; set; }

	string FlightId { get; set; }

	string DataContext { get; set; }
}
