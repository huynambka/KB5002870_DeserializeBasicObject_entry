using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B06 RID: 2822
	[Guid("954BC945-7DA0-403D-96BF-BA2671909D71")]
	internal class SPRoutingCustomMachineInfoCollection : SPPersistedChildCollection<SPRoutingCustomMachineInfo>
	{
		// Token: 0x0600798A RID: 31114 RVA: 0x0038260F File Offset: 0x0038080F
		public SPRoutingCustomMachineInfoCollection(SPRequestManagementSettings parent)
			: base(parent)
		{
		}

		// Token: 0x1700236D RID: 9069
		public override SPRoutingCustomMachineInfo this[string name]
		{
			get
			{
				return base[SPRoutingMachineInfo.GetMachineAddress(name)];
			}
		}
	}
}
