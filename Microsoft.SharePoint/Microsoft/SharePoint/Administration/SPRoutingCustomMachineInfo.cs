using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B05 RID: 2821
	[Guid("D80773FF-03F4-4513-880D-739B383D7C16")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRoutingCustomMachineInfo : SPRoutingMachineInfo
	{
		// Token: 0x06007988 RID: 31112 RVA: 0x003825F8 File Offset: 0x003807F8
		public SPRoutingCustomMachineInfo()
		{
		}

		// Token: 0x06007989 RID: 31113 RVA: 0x00382600 File Offset: 0x00380800
		internal SPRoutingCustomMachineInfo(string machineAddress, SPRequestManagementSettings parent)
			: base(machineAddress, parent, Guid.NewGuid())
		{
		}
	}
}
