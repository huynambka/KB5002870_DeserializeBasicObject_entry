using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B08 RID: 2824
	[Guid("5CE8E9C1-B87B-4355-BFFD-525575E29F88")]
	internal class SPRoutingFarmMachineInfoCollection : SPPersistedChildCollection<SPRoutingFarmMachineInfo>
	{
		// Token: 0x0600798E RID: 31118 RVA: 0x0038263D File Offset: 0x0038083D
		public SPRoutingFarmMachineInfoCollection(SPRequestManagementSettings parent)
			: base(parent)
		{
		}

		// Token: 0x1700236E RID: 9070
		public override SPRoutingFarmMachineInfo this[string name]
		{
			get
			{
				return base[SPRoutingMachineInfo.GetMachineAddress(name)];
			}
		}
	}
}
