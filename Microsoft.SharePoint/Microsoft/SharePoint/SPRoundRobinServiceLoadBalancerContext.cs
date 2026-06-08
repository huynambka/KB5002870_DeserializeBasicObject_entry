using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B56 RID: 2902
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRoundRobinServiceLoadBalancerContext : SPServiceLoadBalancerContext
	{
		// Token: 0x17002419 RID: 9241
		// (get) Token: 0x06007C03 RID: 31747 RVA: 0x0038F059 File Offset: 0x0038D259
		public override Uri EndpointAddress
		{
			get
			{
				if (this.m_Endpoint != null)
				{
					return this.m_Endpoint.Uri;
				}
				return null;
			}
		}

		// Token: 0x1700241A RID: 9242
		// (get) Token: 0x06007C04 RID: 31748 RVA: 0x0038F070 File Offset: 0x0038D270
		// (set) Token: 0x06007C05 RID: 31749 RVA: 0x0038F078 File Offset: 0x0038D278
		public override SPServiceLoadBalancerStatus Status
		{
			get
			{
				return this.m_Status;
			}
			set
			{
				this.m_Status = value;
			}
		}

		// Token: 0x1700241B RID: 9243
		// (get) Token: 0x06007C06 RID: 31750 RVA: 0x0038F081 File Offset: 0x0038D281
		internal SPLoadBalancedUriEndpoint Endpoint
		{
			get
			{
				return this.m_Endpoint;
			}
		}

		// Token: 0x06007C07 RID: 31751 RVA: 0x0038F089 File Offset: 0x0038D289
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
			this.m_RoundRobinLoadBalancer = loadBalancer;
			this.m_Endpoint = endpoint;
		}

		// Token: 0x06007C08 RID: 31752 RVA: 0x0038F0BB File Offset: 0x0038D2BB
		public override void EndOperation()
		{
			this.m_RoundRobinLoadBalancer.EndOperation(this);
		}

		// Token: 0x040045DF RID: 17887
		private SPRoundRobinServiceLoadBalancer m_RoundRobinLoadBalancer;

		// Token: 0x040045E0 RID: 17888
		private SPLoadBalancedUriEndpoint m_Endpoint;

		// Token: 0x040045E1 RID: 17889
		private SPServiceLoadBalancerStatus m_Status;
	}
}
