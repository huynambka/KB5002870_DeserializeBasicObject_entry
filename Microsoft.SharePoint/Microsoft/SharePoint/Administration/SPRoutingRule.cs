using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B12 RID: 2834
	[Guid("ADD5E474-0B7B-460E-B71B-7748B019FBDA")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPRoutingRule : SPRequestManagementRule
	{
		// Token: 0x17002382 RID: 9090
		// (get) Token: 0x060079E5 RID: 31205 RVA: 0x00384E98 File Offset: 0x00383098
		// (set) Token: 0x060079E6 RID: 31206 RVA: 0x00384ED0 File Offset: 0x003830D0
		public SPRoutingMachinePool MachinePool
		{
			get
			{
				SPRoutingMachinePool sproutingMachinePool = null;
				if (this.m_MachinePool != Guid.Empty)
				{
					sproutingMachinePool = SPFarm.LocalOrThrow.GetObject(this.m_MachinePool) as SPRoutingMachinePool;
				}
				return sproutingMachinePool;
			}
			set
			{
				Guid guid = Guid.Empty;
				if (value != null)
				{
					guid = value.Id;
				}
				this.m_MachinePool = guid;
			}
		}

		// Token: 0x060079E7 RID: 31207 RVA: 0x00384EFA File Offset: 0x003830FA
		public SPRoutingRule()
		{
		}

		// Token: 0x060079E8 RID: 31208 RVA: 0x00384F02 File Offset: 0x00383102
		public SPRoutingRule(string displayName)
			: base(displayName)
		{
		}

		// Token: 0x0400453E RID: 17726
		private Guid m_MachinePool;
	}
}
