using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C2F RID: 3119
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPUsageReceiver
	{
		// Token: 0x060085F3 RID: 34291 RVA: 0x003BA5B6 File Offset: 0x003B87B6
		public virtual void UsageImported(SPUsageReceiverProperties usageProperties)
		{
		}
	}
}
