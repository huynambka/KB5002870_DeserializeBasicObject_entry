using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200067C RID: 1660
	[Guid("D4BEAC61-D6CC-4BFA-B448-C59B0800CEC2")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPFirstAvailableServiceJobDefinition : SPPausableJobDefinition
	{
		// Token: 0x06004194 RID: 16788 RVA: 0x0020BD74 File Offset: 0x00209F74
		protected SPFirstAvailableServiceJobDefinition()
		{
		}

		// Token: 0x06004195 RID: 16789 RVA: 0x0020BD7C File Offset: 0x00209F7C
		protected SPFirstAvailableServiceJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.Job)
		{
		}
	}
}
