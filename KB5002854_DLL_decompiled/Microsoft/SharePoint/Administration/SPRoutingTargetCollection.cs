using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Administration;

internal class SPRoutingTargetCollection : IEnumerable<SPRoutingMachineInfo>, IEnumerable
{
	private Dictionary<string, SPRoutingMachineInfo> m_RoutingTargets = new Dictionary<string, SPRoutingMachineInfo>();

	public int Count => m_RoutingTargets.Count;

	internal SPRoutingMachineInfo this[int i]
	{
		get
		{
			if (i >= 0 && i < m_RoutingTargets.Count)
			{
				return m_RoutingTargets.ElementAt(i).Value;
			}
			return null;
		}
	}

	internal SPRoutingMachineInfo this[string machineAddress]
	{
		get
		{
			string machineAddress2 = SPRoutingMachineInfo.GetMachineAddress(machineAddress);
			if (m_RoutingTargets.ContainsKey(machineAddress2))
			{
				return m_RoutingTargets[machineAddress2];
			}
			return null;
		}
	}

	public SPRoutingTargetCollection()
	{
	}

	public SPRoutingTargetCollection(SPRoutingTargetCollection copy)
	{
		foreach (SPRoutingMachineInfo item in copy)
		{
			Ensure(item);
		}
	}

	public SPRoutingTargetCollection(IEnumerable<SPRoutingMachineInfo> poolCollection)
		: this(poolCollection, null)
	{
	}

	public SPRoutingTargetCollection(IEnumerable<SPRoutingMachineInfo> poolCollection, params SPRoutingMachineAvailability[] availability)
	{
		foreach (SPRoutingMachineInfo item in poolCollection)
		{
			if (availability == null || availability.Contains(item.Availability))
			{
				Ensure(item);
			}
		}
	}

	public IEnumerator<SPRoutingMachineInfo> GetEnumerator()
	{
		return m_RoutingTargets.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal void Ensure(SPRoutingMachineInfo machine)
	{
		m_RoutingTargets[machine.Name] = machine;
	}

	internal bool Contains(SPRoutingMachineInfo machine)
	{
		return Contains(machine.Name);
	}

	internal bool Contains(string machineAddress)
	{
		if (m_RoutingTargets.ContainsKey(SPRoutingMachineInfo.GetMachineAddress(machineAddress)))
		{
			return true;
		}
		return false;
	}

	internal void Remove(SPRoutingMachineInfo machine)
	{
		if (m_RoutingTargets.ContainsKey(machine.Name))
		{
			m_RoutingTargets.Remove(machine.Name);
		}
	}

	internal void Remove(string machineAddress)
	{
		string machineAddress2 = SPRoutingMachineInfo.GetMachineAddress(machineAddress);
		if (m_RoutingTargets.ContainsKey(machineAddress2))
		{
			m_RoutingTargets.Remove(machineAddress2);
		}
	}

	internal void SetTargets(SPRoutingTargetCollection collection)
	{
		m_RoutingTargets.Clear();
		foreach (SPRoutingMachineInfo item in collection)
		{
			Ensure(item);
		}
	}
}
