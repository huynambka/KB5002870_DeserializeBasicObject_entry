using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Web;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class IniServiceInstanceFinderAdapter : IServiceInstanceFinderAdapter
{
	protected ServiceInstanceFileReader _reader;

	protected List<ServiceInstance> _serviceInstances;

	protected List<ServiceInstance> _serviceInstancesAllClusters;

	public string MachineFunction { get; protected set; }

	public string MachineId { get; protected set; }

	public string MachineCluster { get; protected set; }

	public string SliceName { get; protected set; }

	protected void ReadServicesIntoServiceList(ServiceInstanceFileReader reader)
	{
		try
		{
			reader.ReadServiceInstances(out var serviceInstances, out var serviceInstancesAllClusters);
			_serviceInstances = serviceInstances;
			_serviceInstancesAllClusters = serviceInstancesAllClusters;
		}
		catch (OfficeServiceException ex)
		{
			Log.TraceTag(4470410u, (LogCategory)390, Log.Level.Error, "Exception while reading from the service instance file: message: {0}", ex.Message);
		}
	}

	public ServiceLoadBalancer GetLoadBalancerForService(OfficeServiceType serviceType)
	{
		return ProcessLevelLoadBalancerManager.GetBalancer(serviceType);
	}

	public ServiceLoadBalancer GetLoadBalancerForServiceExcludingCurrentScaleUnit(OfficeServiceType serviceType)
	{
		return ProcessLevelLoadBalancerManager.GetBalancerExcludingCurrentScaleUnit(serviceType);
	}

	public virtual List<ServiceInstance> FindAllServiceInstances()
	{
		return new List<ServiceInstance>(_serviceInstances);
	}

	public abstract void SetSoftAffinity(HttpContext context);

	public ServiceInstance FindMachine(string machineId, OfficeServiceType serviceType)
	{
		foreach (ServiceInstance serviceInstancesAllCluster in _serviceInstancesAllClusters)
		{
			if (serviceInstancesAllCluster.ServiceType == serviceType && machineId.Equals(serviceInstancesAllCluster.MachineId, StringComparison.OrdinalIgnoreCase))
			{
				return serviceInstancesAllCluster;
			}
		}
		return null;
	}

	public virtual string FindLocalAgentDirectory(OfficeServiceType serviceType)
	{
		return null;
	}

	public bool IsClusterLocal(string clusterId)
	{
		return MachineCluster.Equals(clusterId, StringComparison.OrdinalIgnoreCase);
	}

	public void ConfigureServiceHost(ServiceHostBase serviceHost)
	{
	}

	public string GetClusterFqdn()
	{
		return null;
	}
}
