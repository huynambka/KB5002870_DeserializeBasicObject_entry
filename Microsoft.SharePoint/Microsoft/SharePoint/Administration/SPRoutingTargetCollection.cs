using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B1B RID: 2843
	internal class SPRoutingTargetCollection : IEnumerable<SPRoutingMachineInfo>, IEnumerable
	{
		// Token: 0x17002384 RID: 9092
		// (get) Token: 0x060079FB RID: 31227 RVA: 0x003851DE File Offset: 0x003833DE
		public int Count
		{
			get
			{
				return this.m_RoutingTargets.Count;
			}
		}

		// Token: 0x060079FC RID: 31228 RVA: 0x003851EB File Offset: 0x003833EB
		public SPRoutingTargetCollection()
		{
		}

		// Token: 0x060079FD RID: 31229 RVA: 0x00385200 File Offset: 0x00383400
		public SPRoutingTargetCollection(SPRoutingTargetCollection copy)
		{
			foreach (SPRoutingMachineInfo sproutingMachineInfo in copy)
			{
				this.Ensure(sproutingMachineInfo);
			}
		}

		// Token: 0x060079FE RID: 31230 RVA: 0x0038525C File Offset: 0x0038345C
		public SPRoutingTargetCollection(IEnumerable<SPRoutingMachineInfo> poolCollection)
			: this(poolCollection, null)
		{
		}

		// Token: 0x060079FF RID: 31231 RVA: 0x00385268 File Offset: 0x00383468
		public SPRoutingTargetCollection(IEnumerable<SPRoutingMachineInfo> poolCollection, params SPRoutingMachineAvailability[] availability)
		{
			foreach (SPRoutingMachineInfo sproutingMachineInfo in poolCollection)
			{
				if (availability == null || availability.Contains(sproutingMachineInfo.Availability))
				{
					this.Ensure(sproutingMachineInfo);
				}
			}
		}

		// Token: 0x06007A00 RID: 31232 RVA: 0x003852D4 File Offset: 0x003834D4
		public IEnumerator<SPRoutingMachineInfo> GetEnumerator()
		{
			return this.m_RoutingTargets.Values.GetEnumerator();
		}

		// Token: 0x06007A01 RID: 31233 RVA: 0x003852EB File Offset: 0x003834EB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06007A02 RID: 31234 RVA: 0x003852F3 File Offset: 0x003834F3
		internal void Ensure(SPRoutingMachineInfo machine)
		{
			this.m_RoutingTargets[machine.Name] = machine;
		}

		// Token: 0x06007A03 RID: 31235 RVA: 0x00385307 File Offset: 0x00383507
		internal bool Contains(SPRoutingMachineInfo machine)
		{
			return this.Contains(machine.Name);
		}

		// Token: 0x06007A04 RID: 31236 RVA: 0x00385315 File Offset: 0x00383515
		internal bool Contains(string machineAddress)
		{
			return this.m_RoutingTargets.ContainsKey(SPRoutingMachineInfo.GetMachineAddress(machineAddress));
		}

		// Token: 0x06007A05 RID: 31237 RVA: 0x0038532D File Offset: 0x0038352D
		internal void Remove(SPRoutingMachineInfo machine)
		{
			if (this.m_RoutingTargets.ContainsKey(machine.Name))
			{
				this.m_RoutingTargets.Remove(machine.Name);
			}
		}

		// Token: 0x06007A06 RID: 31238 RVA: 0x00385354 File Offset: 0x00383554
		internal void Remove(string machineAddress)
		{
			string machineAddress2 = SPRoutingMachineInfo.GetMachineAddress(machineAddress);
			if (this.m_RoutingTargets.ContainsKey(machineAddress2))
			{
				this.m_RoutingTargets.Remove(machineAddress2);
			}
		}

		// Token: 0x06007A07 RID: 31239 RVA: 0x00385384 File Offset: 0x00383584
		internal void SetTargets(SPRoutingTargetCollection collection)
		{
			this.m_RoutingTargets.Clear();
			foreach (SPRoutingMachineInfo sproutingMachineInfo in collection)
			{
				this.Ensure(sproutingMachineInfo);
			}
		}

		// Token: 0x17002385 RID: 9093
		internal SPRoutingMachineInfo this[int i]
		{
			get
			{
				if (i >= 0 && i < this.m_RoutingTargets.Count)
				{
					return this.m_RoutingTargets.ElementAt<KeyValuePair<string, SPRoutingMachineInfo>>(i).Value;
				}
				return null;
			}
		}

		// Token: 0x17002386 RID: 9094
		internal SPRoutingMachineInfo this[string machineAddress]
		{
			get
			{
				string machineAddress2 = SPRoutingMachineInfo.GetMachineAddress(machineAddress);
				if (this.m_RoutingTargets.ContainsKey(machineAddress2))
				{
					return this.m_RoutingTargets[machineAddress2];
				}
				return null;
			}
		}

		// Token: 0x04004545 RID: 17733
		private Dictionary<string, SPRoutingMachineInfo> m_RoutingTargets = new Dictionary<string, SPRoutingMachineInfo>();
	}
}
