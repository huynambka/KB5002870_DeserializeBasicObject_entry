using Microsoft.Office.ServiceInfrastructure.PoolStatus;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IMachineStatusAdapter
{
	MachineStatusRecord LoadRecord(string machineCluster, string machineIdentifier, string machineName);
}
