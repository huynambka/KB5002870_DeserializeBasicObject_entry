using System;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

public interface IAvailabilityDataPoint : IActivityDataPoint, IDisposable
{
	string Client { get; set; }

	string EndPoint { get; set; }
}
