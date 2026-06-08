using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Administration;

internal class SPRoutingTargetPoolCollection : IEnumerable<SPRoutingMachinePool>, IEnumerable
{
	private Dictionary<Guid, SPRoutingMachinePool> m_RoutingPools = new Dictionary<Guid, SPRoutingMachinePool>();

	public int Count => m_RoutingPools.Count;

	public IEnumerable<SPRoutingMachineInfo> AllMachines
	{
		get
		{
			using IEnumerator<SPRoutingMachinePool> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPRoutingMachinePool pool = enumerator.Current;
				foreach (SPRoutingMachineInfo machineTarget in pool.MachineTargets)
				{
					yield return machineTarget;
				}
			}
		}
	}

	internal SPRoutingMachinePool this[int i]
	{
		get
		{
			if (i >= 0 && i < m_RoutingPools.Count)
			{
				return m_RoutingPools.ElementAt(i).Value;
			}
			return null;
		}
	}

	internal SPRoutingMachinePool this[Guid poolId]
	{
		get
		{
			if (m_RoutingPools.ContainsKey(poolId))
			{
				return m_RoutingPools[poolId];
			}
			return null;
		}
	}

	public SPRoutingTargetPoolCollection()
	{
	}

	public SPRoutingTargetPoolCollection(SPRoutingTargetPoolCollection copy)
	{
		foreach (SPRoutingMachinePool item in copy)
		{
			Ensure(item);
		}
	}

	public IEnumerator<SPRoutingMachinePool> GetEnumerator()
	{
		return m_RoutingPools.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal void Ensure(SPRoutingMachinePool pool)
	{
		if (pool != null)
		{
			m_RoutingPools[pool.Id] = pool;
		}
	}

	internal bool Contains(SPRoutingMachinePool pool)
	{
		return Contains(pool.Id);
	}

	internal bool Contains(Guid poolId)
	{
		if (m_RoutingPools.ContainsKey(poolId))
		{
			return true;
		}
		return false;
	}

	internal void Remove(SPRoutingMachinePool pool)
	{
		Remove(pool.Id);
	}

	internal void Remove(Guid poolId)
	{
		if (m_RoutingPools.ContainsKey(poolId))
		{
			m_RoutingPools.Remove(poolId);
		}
	}
}
