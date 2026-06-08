using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B31 RID: 2865
	internal class SPLoadBalancedUriEndpoint
	{
		// Token: 0x06007A8B RID: 31371 RVA: 0x00387AD5 File Offset: 0x00385CD5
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
			this.m_Uri = uri;
			this.m_LoadBalancer = loadBalancer;
		}

		// Token: 0x170023A7 RID: 9127
		// (get) Token: 0x06007A8C RID: 31372 RVA: 0x00387B0D File Offset: 0x00385D0D
		// (set) Token: 0x06007A8D RID: 31373 RVA: 0x00387B15 File Offset: 0x00385D15
		internal Uri Uri
		{
			get
			{
				return this.m_Uri;
			}
			set
			{
				this.m_Uri = value;
			}
		}

		// Token: 0x170023A8 RID: 9128
		// (get) Token: 0x06007A8E RID: 31374 RVA: 0x00387B20 File Offset: 0x00385D20
		internal SPServiceLoadBalancerStatus Status
		{
			get
			{
				SPServiceLoadBalancerStatus spserviceLoadBalancerStatus = SPServiceLoadBalancerStatus.Failed;
				if (0L == this.m_FailureExpirationDateTimeInTicks || DateTime.UtcNow.Ticks > this.m_FailureExpirationDateTimeInTicks)
				{
					spserviceLoadBalancerStatus = SPServiceLoadBalancerStatus.Succeeded;
				}
				return spserviceLoadBalancerStatus;
			}
		}

		// Token: 0x06007A8F RID: 31375 RVA: 0x00387B54 File Offset: 0x00385D54
		internal void Update(SPServiceLoadBalancerStatus status)
		{
			if (status == SPServiceLoadBalancerStatus.Succeeded)
			{
				if (0L != this.m_FailureExpirationDateTimeInTicks)
				{
					this.m_FailureExpirationDateTimeInTicks = 0L;
					return;
				}
				return;
			}
			else
			{
				if (SPServiceLoadBalancerStatus.Failed == status)
				{
					this.m_FailureExpirationDateTimeInTicks = DateTime.UtcNow.Ticks + SPRoundRobinServiceLoadBalancer.ExpireFailedAddressInterval.Ticks;
					SPRoundRobinServiceLoadBalancerEvent.LogEvent(this.m_LoadBalancer, SPRoundRobinServiceLoadBalancerEventType.EndpointFailure, this);
					return;
				}
				throw new SPException(SPResource.GetString("InvalidLoadBalancerStatusValue", new object[0]));
			}
		}

		// Token: 0x04004564 RID: 17764
		private Uri m_Uri;

		// Token: 0x04004565 RID: 17765
		private SPRoundRobinServiceLoadBalancer m_LoadBalancer;

		// Token: 0x04004566 RID: 17766
		private long m_FailureExpirationDateTimeInTicks;
	}
}
