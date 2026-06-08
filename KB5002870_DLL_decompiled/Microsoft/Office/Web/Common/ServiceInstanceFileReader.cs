using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Web.Common.XsdTypes;

namespace Microsoft.Office.Web.Common;

public class ServiceInstanceFileReader
{
	private readonly string _serviceInstanceFile;

	public ServiceInstanceFileReader(string serviceInstanceFile)
	{
		_serviceInstanceFile = serviceInstanceFile;
	}

	public bool ReadServiceInstances(out List<ServiceInstance> serviceInstances)
	{
		List<ServiceInstance> serviceInstancesAllClusters;
		return ReadServiceInstances(out serviceInstances, out serviceInstancesAllClusters);
	}

	public bool ReadServiceInstances(out List<ServiceInstance> serviceInstances, out List<ServiceInstance> serviceInstancesAllClusters)
	{
		serviceInstances = new List<ServiceInstance>();
		serviceInstancesAllClusters = new List<ServiceInstance>();
		ServiceInfo serviceInfo = ServiceInfoReader.ReadServiceInfo(_serviceInstanceFile);
		if (serviceInfo == null)
		{
			return false;
		}
		Machine machine = null;
		IEnumerable<Machine> enumerable = serviceInfo.Machine.Where((Machine machine4) => string.Compare(machine4.Name, Environment.MachineName, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(machine4.Name, "localhost", StringComparison.OrdinalIgnoreCase) == 0);
		if (enumerable != null && enumerable.Count() > 0)
		{
			machine = enumerable.First();
		}
		Machine[] machine2 = serviceInfo.Machine;
		foreach (Machine machine3 in machine2)
		{
			MachineService[] services = machine3.Services;
			foreach (MachineService machineService in services)
			{
				try
				{
					ServiceInstance item = new ServiceInstance
					{
						MachineName = ((string.Compare(machine3.Name, "localhost", StringComparison.OrdinalIgnoreCase) == 0) ? Environment.MachineName : machine3.Name),
						MachineId = machine3.Id,
						SqmMid = new Guid(machine3.SqmMid),
						SqmUid = new Guid(machine3.SqmUid),
						MachineFunction = machine3.Role,
						ServiceType = OfficeServiceType.GetServiceTypeByName(machineService.Name),
						ServiceUri = null,
						Cluster = machine3.Datacenter,
						ScaleUnit = (string.IsNullOrEmpty(machine3.ScaleUnit) ? 1u : Convert.ToUInt32(machine3.ScaleUnit, CultureInfo.InvariantCulture))
					};
					serviceInstancesAllClusters.Add(item);
					if (machine == null || machine.Datacenter == machine3.Datacenter)
					{
						serviceInstances.Add(item);
					}
				}
				catch (KeyNotFoundException ex)
				{
					Log.TraceTag(4850586u, (LogCategory)390, Log.Level.Info, "Ignoring service '{0}' on machine '{1}' due to {2}", machineService.Name, machine3.Name, ex);
				}
			}
		}
		return true;
	}
}
