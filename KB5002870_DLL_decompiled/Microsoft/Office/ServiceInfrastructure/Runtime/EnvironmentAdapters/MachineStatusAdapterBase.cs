using System;
using Microsoft.Office.ServiceInfrastructure.PoolStatus;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class MachineStatusAdapterBase : IMachineStatusAdapter
{
	public virtual MachineStatusRecord LoadRecord(string machineCluster, string machineIdentifier, string machineName)
	{
		throw new NotImplementedException();
	}
}
