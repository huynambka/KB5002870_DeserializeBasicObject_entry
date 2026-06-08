using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B1C RID: 2844
	internal class SPRoutingTargetPoolCollection : IEnumerable<SPRoutingMachinePool>, IEnumerable
	{
		// Token: 0x17002387 RID: 9095
		// (get) Token: 0x06007A0A RID: 31242 RVA: 0x00385440 File Offset: 0x00383640
		public int Count
		{
			get
			{
				return this.m_RoutingPools.Count;
			}
		}

		// Token: 0x17002388 RID: 9096
		// (get) Token: 0x06007A0B RID: 31243 RVA: 0x0038565C File Offset: 0x0038385C
		public IEnumerable<SPRoutingMachineInfo> AllMachines
		{
			get
			{
				foreach (SPRoutingMachinePool pool in this)
				{
					foreach (SPRoutingMachineInfo machine in pool.MachineTargets)
					{
						yield return machine;
					}
				}
				yield break;
			}
		}

		// Token: 0x06007A0C RID: 31244 RVA: 0x00385679 File Offset: 0x00383879
		public SPRoutingTargetPoolCollection()
		{
		}

		// Token: 0x06007A0D RID: 31245 RVA: 0x0038568C File Offset: 0x0038388C
		public SPRoutingTargetPoolCollection(SPRoutingTargetPoolCollection copy)
		{
			foreach (SPRoutingMachinePool sproutingMachinePool in copy)
			{
				this.Ensure(sproutingMachinePool);
			}
		}

		// Token: 0x06007A0E RID: 31246 RVA: 0x003856E8 File Offset: 0x003838E8
		public IEnumerator<SPRoutingMachinePool> GetEnumerator()
		{
			return this.m_RoutingPools.Values.GetEnumerator();
		}

		// Token: 0x06007A0F RID: 31247 RVA: 0x003856FF File Offset: 0x003838FF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06007A10 RID: 31248 RVA: 0x00385707 File Offset: 0x00383907
		internal void Ensure(SPRoutingMachinePool pool)
		{
			if (pool != null)
			{
				this.m_RoutingPools[pool.Id] = pool;
			}
		}

		// Token: 0x06007A11 RID: 31249 RVA: 0x00385724 File Offset: 0x00383924
		internal bool Contains(SPRoutingMachinePool pool)
		{
			return this.Contains(pool.Id);
		}

		// Token: 0x06007A12 RID: 31250 RVA: 0x00385732 File Offset: 0x00383932
		internal bool Contains(Guid poolId)
		{
			return this.m_RoutingPools.ContainsKey(poolId);
		}

		// Token: 0x06007A13 RID: 31251 RVA: 0x00385745 File Offset: 0x00383945
		internal void Remove(SPRoutingMachinePool pool)
		{
			this.Remove(pool.Id);
		}

		// Token: 0x06007A14 RID: 31252 RVA: 0x00385753 File Offset: 0x00383953
		internal void Remove(Guid poolId)
		{
			if (this.m_RoutingPools.ContainsKey(poolId))
			{
				this.m_RoutingPools.Remove(poolId);
			}
		}

		// Token: 0x17002389 RID: 9097
		internal SPRoutingMachinePool this[int i]
		{
			get
			{
				if (i >= 0 && i < this.m_RoutingPools.Count)
				{
					return this.m_RoutingPools.ElementAt<KeyValuePair<Guid, SPRoutingMachinePool>>(i).Value;
				}
				return null;
			}
		}

		// Token: 0x1700238A RID: 9098
		internal SPRoutingMachinePool this[Guid poolId]
		{
			get
			{
				if (this.m_RoutingPools.ContainsKey(poolId))
				{
					return this.m_RoutingPools[poolId];
				}
				return null;
			}
		}

		// Token: 0x04004546 RID: 17734
		private Dictionary<Guid, SPRoutingMachinePool> m_RoutingPools = new Dictionary<Guid, SPRoutingMachinePool>();
	}
}
