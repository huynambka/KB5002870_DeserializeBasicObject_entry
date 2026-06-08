using System;

namespace Microsoft.SharePoint;

internal class SPLoadBalancedUriEndpoint
{
	private Uri m_Uri;

	private SPRoundRobinServiceLoadBalancer m_LoadBalancer;

	private long m_FailureExpirationDateTimeInTicks;

	internal Uri Uri
	{
		get
		{
			return m_Uri;
		}
		set
		{
			m_Uri = value;
		}
	}

	internal SPServiceLoadBalancerStatus Status
	{
		get
		{
			SPServiceLoadBalancerStatus result = SPServiceLoadBalancerStatus.Failed;
			if (0 == m_FailureExpirationDateTimeInTicks || DateTime.UtcNow.Ticks > m_FailureExpirationDateTimeInTicks)
			{
				result = SPServiceLoadBalancerStatus.Succeeded;
			}
			return result;
		}
	}

	internal SPLoadBalancedUriEndpoint(Uri uri, SPRoundRobinServiceLoadBalancer loadBalancer)
	{
		if (null == uri)
		{
			throw new ArgumentNullException("uri");
		}
		if (loadBalancer == null)
		{
			throw new ArgumentNullException("loadBalancer");
		}
		m_Uri = uri;
		m_LoadBalancer = loadBalancer;
	}

	internal void Update(SPServiceLoadBalancerStatus status)
	{
		if (status == SPServiceLoadBalancerStatus.Succeeded)
		{
			if (0 != m_FailureExpirationDateTimeInTicks)
			{
				m_FailureExpirationDateTimeInTicks = 0L;
			}
			return;
		}
		if (SPServiceLoadBalancerStatus.Failed == status)
		{
			m_FailureExpirationDateTimeInTicks = DateTime.UtcNow.Ticks + SPRoundRobinServiceLoadBalancer.ExpireFailedAddressInterval.Ticks;
			SPRoundRobinServiceLoadBalancerEvent.LogEvent(m_LoadBalancer, SPRoundRobinServiceLoadBalancerEventType.EndpointFailure, this);
			return;
		}
		throw new SPException(SPResource.GetString("InvalidLoadBalancerStatusValue"));
	}
}
