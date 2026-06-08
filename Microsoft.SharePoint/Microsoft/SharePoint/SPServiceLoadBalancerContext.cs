using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B50 RID: 2896
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPServiceLoadBalancerContext
	{
		// Token: 0x17002404 RID: 9220
		// (get) Token: 0x06007BD5 RID: 31701
		public abstract Uri EndpointAddress { get; }

		// Token: 0x17002405 RID: 9221
		// (get) Token: 0x06007BD6 RID: 31702
		// (set) Token: 0x06007BD7 RID: 31703
		public abstract SPServiceLoadBalancerStatus Status { get; set; }

		// Token: 0x06007BD8 RID: 31704 RVA: 0x0038E1FC File Offset: 0x0038C3FC
		public virtual void EndOperation()
		{
		}
	}
}
