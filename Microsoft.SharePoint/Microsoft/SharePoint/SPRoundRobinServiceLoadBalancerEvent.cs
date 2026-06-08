using System;
using System.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B58 RID: 2904
	internal sealed class SPRoundRobinServiceLoadBalancerEvent
	{
		// Token: 0x06007C09 RID: 31753 RVA: 0x0038F0C9 File Offset: 0x0038D2C9
		private SPRoundRobinServiceLoadBalancerEvent(SPRoundRobinServiceLoadBalancer loadBalancer, SPRoundRobinServiceLoadBalancerEventType eventType, SPLoadBalancedUriEndpoint endpoint)
		{
			if (loadBalancer == null)
			{
				throw new ArgumentNullException("loadBalancer");
			}
			this.m_LoadBalancer = loadBalancer;
			this.m_EventType = eventType;
			this.m_Endpoint = endpoint;
		}

		// Token: 0x06007C0A RID: 31754 RVA: 0x0038F0F4 File Offset: 0x0038D2F4
		internal static void LogEvent(SPRoundRobinServiceLoadBalancer loadBalancer, SPRoundRobinServiceLoadBalancerEventType eventType)
		{
			SPRoundRobinServiceLoadBalancerEvent.LogEvent(loadBalancer, eventType, null);
		}

		// Token: 0x06007C0B RID: 31755 RVA: 0x0038F100 File Offset: 0x0038D300
		internal static void LogEvent(SPRoundRobinServiceLoadBalancer loadBalancer, SPRoundRobinServiceLoadBalancerEventType eventType, SPLoadBalancedUriEndpoint endpoint)
		{
			SPRoundRobinServiceLoadBalancerEvent sproundRobinServiceLoadBalancerEvent = new SPRoundRobinServiceLoadBalancerEvent(loadBalancer, eventType, endpoint);
			sproundRobinServiceLoadBalancerEvent.Commit();
		}

		// Token: 0x06007C0C RID: 31756 RVA: 0x0038F11C File Offset: 0x0038D31C
		private void Commit()
		{
			try
			{
				Uri uri = null;
				SPIisWebServiceApplicationProxy spiisWebServiceApplicationProxy = this.m_LoadBalancer.m_ContainingObject as SPIisWebServiceApplicationProxy;
				if (null == spiisWebServiceApplicationProxy)
				{
					ULS.SendTraceTag(862210U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "A SharePoint Web Services round robin load balancer failure occurred, but the associated service application proxy could not be found.");
				}
				else
				{
					uri = spiisWebServiceApplicationProxy.ServiceEndpointUri;
					int num = 0;
					int num2 = 0;
					foreach (SPLoadBalancedUriEndpoint sploadBalancedUriEndpoint in this.m_LoadBalancer.ApplicationAddresses)
					{
						if (SPServiceLoadBalancerStatus.Failed == sploadBalancedUriEndpoint.Status)
						{
							num++;
						}
						else if (sploadBalancedUriEndpoint.Status == SPServiceLoadBalancerStatus.Succeeded)
						{
							num2++;
						}
					}
					Process currentProcess = Process.GetCurrentProcess();
					AppDomain currentDomain = AppDomain.CurrentDomain;
					switch (this.m_EventType)
					{
					case SPRoundRobinServiceLoadBalancerEventType.EndpointFailure:
					case SPRoundRobinServiceLoadBalancerEventType.NoAvailableEndpointsFailure:
						if (this.m_Endpoint != null)
						{
							ULSEvent.eventSharedServices_RoundRobinServiceLoadBalancerFailureEvent.Send(this.m_EventType.ToString(), currentProcess.ProcessName, currentProcess.Id, currentDomain.FriendlyName, currentDomain.Id, uri.ToString(), num2, num, this.m_Endpoint.Uri.ToString());
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x040045E5 RID: 17893
		private SPRoundRobinServiceLoadBalancer m_LoadBalancer;

		// Token: 0x040045E6 RID: 17894
		private SPRoundRobinServiceLoadBalancerEventType m_EventType;

		// Token: 0x040045E7 RID: 17895
		private SPLoadBalancedUriEndpoint m_Endpoint;
	}
}
