using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B0E RID: 2830
	[Guid("C3AED9BD-A29F-4373-8607-8C134133B8A8")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPRoutingMachinePool : SPPersistedObject
	{
		// Token: 0x17002374 RID: 9076
		// (get) Token: 0x060079AF RID: 31151 RVA: 0x003831E0 File Offset: 0x003813E0
		// (set) Token: 0x060079B0 RID: 31152 RVA: 0x00383200 File Offset: 0x00381400
		public IEnumerable<SPRoutingMachineInfo> MachineTargets
		{
			get
			{
				if (this.m_MachineTargets == null)
				{
					this.m_MachineTargets = new List<Guid>();
				}
				foreach (Guid i in this.m_MachineTargets)
				{
					SPRoutingMachineInfo machineObject = SPFarm.LocalOrThrow.GetObject(i) as SPRoutingMachineInfo;
					if (machineObject != null)
					{
						yield return SPFarm.LocalOrThrow.GetObject(i) as SPRoutingMachineInfo;
					}
				}
				yield break;
			}
			set
			{
				List<Guid> list = new List<Guid>();
				foreach (SPRoutingMachineInfo sproutingMachineInfo in value)
				{
					if (!list.Contains(sproutingMachineInfo.Id))
					{
						list.Add(sproutingMachineInfo.Id);
					}
				}
				this.m_MachineTargets = list;
			}
		}

		// Token: 0x17002375 RID: 9077
		// (get) Token: 0x060079B1 RID: 31153 RVA: 0x00383268 File Offset: 0x00381468
		// (set) Token: 0x060079B2 RID: 31154 RVA: 0x00383270 File Offset: 0x00381470
		public double PingAvailabilityThreshold
		{
			get
			{
				return this.m_PingAvailabilityThreshold;
			}
			set
			{
				if (value < 0.0 || value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_PingAvailabilityThreshold = value;
			}
		}

		// Token: 0x060079B3 RID: 31155 RVA: 0x0038329C File Offset: 0x0038149C
		public SPRoutingMachinePool()
		{
		}

		// Token: 0x060079B4 RID: 31156 RVA: 0x003832B3 File Offset: 0x003814B3
		public SPRoutingMachinePool(string name, SPRequestManagementSettings parent)
			: base(name, parent)
		{
		}

		// Token: 0x0400451A RID: 17690
		[Persisted]
		private List<Guid> m_MachineTargets;

		// Token: 0x0400451B RID: 17691
		[Persisted]
		private double m_PingAvailabilityThreshold = 0.3333333333333333;
	}
}
