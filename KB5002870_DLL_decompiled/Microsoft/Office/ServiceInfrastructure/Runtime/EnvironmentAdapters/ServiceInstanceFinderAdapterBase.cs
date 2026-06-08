using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.ServiceModel;
using System.Web;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class ServiceInstanceFinderAdapterBase : IServiceInstanceFinderAdapter
{
	public virtual string MachineFunction
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual string MachineId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual string MachineCluster
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual string SliceName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual List<ServiceInstance> FindAllServiceInstances()
	{
		throw new NotImplementedException();
	}

	public virtual void SetSoftAffinity(HttpContext context)
	{
		throw new NotImplementedException();
	}

	public virtual ServiceLoadBalancer GetLoadBalancerForService(OfficeServiceType serviceType)
	{
		throw new NotImplementedException();
	}

	public virtual ServiceLoadBalancer GetLoadBalancerForServiceExcludingCurrentScaleUnit(OfficeServiceType serviceType)
	{
		throw new NotImplementedException();
	}

	public virtual void ConfigureServiceHost(ServiceHostBase serviceHost)
	{
		throw new NotImplementedException();
	}

	public virtual ServiceInstance FindMachine(string machineId, OfficeServiceType serviceType)
	{
		throw new NotImplementedException();
	}

	public virtual string FindLocalAgentDirectory(OfficeServiceType serviceType)
	{
		throw new NotImplementedException();
	}

	public virtual bool IsClusterLocal(string clusterId)
	{
		throw new NotImplementedException();
	}

	public virtual string GetClusterFqdn()
	{
		throw new NotImplementedException();
	}

	protected string GetLocalMachinesFqdn()
	{
		string domainName = IPGlobalProperties.GetIPGlobalProperties().DomainName;
		string hostName = Dns.GetHostName();
		if (hostName.Contains(domainName))
		{
			return hostName;
		}
		return hostName + "." + domainName;
	}
}
