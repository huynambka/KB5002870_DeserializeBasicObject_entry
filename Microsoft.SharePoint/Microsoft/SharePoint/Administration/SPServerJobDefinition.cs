using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000861 RID: 2145
	[Guid("59E41309-1934-4258-85D7-D7D6F3B1788B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPServerJobDefinition : SPPausableJobDefinition
	{
		// Token: 0x060057EE RID: 22510 RVA: 0x002A4B95 File Offset: 0x002A2D95
		protected SPServerJobDefinition()
		{
		}

		// Token: 0x060057EF RID: 22511 RVA: 0x002A4B9D File Offset: 0x002A2D9D
		protected SPServerJobDefinition(string name, SPServer server)
			: base(name, server.Farm.TimerService, server, SPJobLockType.None)
		{
		}
	}
}
