using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRoundRobinServiceLoadBalancerContext : SPServiceLoadBalancerContext
{
	private SPRoundRobinServiceLoadBalancer m_RoundRobinLoadBalancer;

	private SPLoadBalancedUriEndpoint m_Endpoint;

	private SPServiceLoadBalancerStatus m_Status;

	public override Uri EndpointAddress
	{
		get
		{
			if (m_Endpoint != null)
			{
				return m_Endpoint.Uri;
			}
			return null;
		}
	}

	public override SPServiceLoadBalancerStatus Status
	{
		get
		{
			return m_Status;
		}
		set
		{
			m_Status = value;
		}
	}

	internal SPLoadBalancedUriEndpoint Endpoint => m_Endpoint;

	internal SPRoundRobinServiceLoadBalancerContext(SPRoundRobinServiceLoadBalancer loadBalancer, SPLoadBalancedUriEndpoint endpoint)
	{
		if (loadBalancer == null)
		{
			throw new ArgumentNullException("loadBalancer");
		}
		if (endpoint == null)
		{
			throw new ArgumentNullException("endpoint");
		}
		m_RoundRobinLoadBalancer = loadBalancer;
		m_Endpoint = endpoint;
	}

	public override void EndOperation()
	{
		m_RoundRobinLoadBalancer.EndOperation(this);
	}
}
