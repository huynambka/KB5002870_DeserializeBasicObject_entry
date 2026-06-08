using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters.Telemetry;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IServiceInstanceFinderAdapter2 : IServiceInstanceFinderAdapter
{
	DimensionMetadata DimensionMetadata { get; }
}
