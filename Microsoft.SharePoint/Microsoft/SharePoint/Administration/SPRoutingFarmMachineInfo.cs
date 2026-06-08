using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B07 RID: 2823
	[Guid("00E47347-96BE-4431-9E91-C5D768A7C4D5")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRoutingFarmMachineInfo : SPRoutingMachineInfo
	{
		// Token: 0x0600798C RID: 31116 RVA: 0x00382626 File Offset: 0x00380826
		public SPRoutingFarmMachineInfo()
		{
		}

		// Token: 0x0600798D RID: 31117 RVA: 0x0038262E File Offset: 0x0038082E
		internal SPRoutingFarmMachineInfo(string machineAddress, SPRequestManagementSettings parent)
			: base(machineAddress, parent, Guid.NewGuid())
		{
		}
	}
}
