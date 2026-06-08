using System;
using System.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPRoundRobinServiceLoadBalancerEvent
{
	private SPRoundRobinServiceLoadBalancer m_LoadBalancer;

	private SPRoundRobinServiceLoadBalancerEventType m_EventType;

	private SPLoadBalancedUriEndpoint m_Endpoint;

	private SPRoundRobinServiceLoadBalancerEvent(SPRoundRobinServiceLoadBalancer loadBalancer, SPRoundRobinServiceLoadBalancerEventType eventType, SPLoadBalancedUriEndpoint endpoint)
	{
		if (loadBalancer == null)
		{
			throw new ArgumentNullException("loadBalancer");
		}
		m_LoadBalancer = loadBalancer;
		m_EventType = eventType;
		m_Endpoint = endpoint;
	}

	internal static void LogEvent(SPRoundRobinServiceLoadBalancer loadBalancer, SPRoundRobinServiceLoadBalancerEventType eventType)
	{
		LogEvent(loadBalancer, eventType, null);
	}

	internal static void LogEvent(SPRoundRobinServiceLoadBalancer loadBalancer, SPRoundRobinServiceLoadBalancerEventType eventType, SPLoadBalancedUriEndpoint endpoint)
	{
		SPRoundRobinServiceLoadBalancerEvent sPRoundRobinServiceLoadBalancerEvent = new SPRoundRobinServiceLoadBalancerEvent(loadBalancer, eventType, endpoint);
		sPRoundRobinServiceLoadBalancerEvent.Commit();
	}

	private void Commit()
	{
		try
		{
			Uri uri = null;
			SPIisWebServiceApplicationProxy sPIisWebServiceApplicationProxy = m_LoadBalancer.m_ContainingObject as SPIisWebServiceApplicationProxy;
			if (null == sPIisWebServiceApplicationProxy)
			{
				ULS.SendTraceTag(862210u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "A SharePoint Web Services round robin load balancer failure occurred, but the associated service application proxy could not be found.");
				return;
			}
			uri = sPIisWebServiceApplicationProxy.ServiceEndpointUri;
			int num = 0;
			int num2 = 0;
			foreach (SPLoadBalancedUriEndpoint applicationAddress in m_LoadBalancer.ApplicationAddresses)
			{
				if (SPServiceLoadBalancerStatus.Failed == applicationAddress.Status)
				{
					num++;
				}
				else if (applicationAddress.Status == SPServiceLoadBalancerStatus.Succeeded)
				{
					num2++;
				}
			}
			Process currentProcess = Process.GetCurrentProcess();
			AppDomain currentDomain = AppDomain.CurrentDomain;
			switch (m_EventType)
			{
			case SPRoundRobinServiceLoadBalancerEventType.EndpointFailure:
			case SPRoundRobinServiceLoadBalancerEventType.NoAvailableEndpointsFailure:
				if (m_Endpoint != null)
				{
					ULSEvent.eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent.Send(m_EventType.ToString(), currentProcess.ProcessName, currentProcess.Id, currentDomain.FriendlyName, currentDomain.Id, uri.ToString(), num2, num, m_Endpoint.Uri.ToString());
				}
				break;
			}
		}
		catch
		{
		}
	}
}
