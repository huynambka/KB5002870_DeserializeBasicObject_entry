using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("C3AED9BD-A29F-4373-8607-8C134133B8A8")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRoutingMachinePool : SPPersistedObject
{
	[Persisted]
	private List<Guid> m_MachineTargets;

	[Persisted]
	private double m_PingAvailabilityThreshold = 1.0 / 3.0;

	public IEnumerable<SPRoutingMachineInfo> MachineTargets
	{
		get
		{
			if (m_MachineTargets == null)
			{
				m_MachineTargets = new List<Guid>();
			}
			foreach (Guid m in m_MachineTargets)
			{
				SPRoutingMachineInfo machineObject = SPFarm.LocalOrThrow.GetObject(m) as SPRoutingMachineInfo;
				if (machineObject != null)
				{
					yield return SPFarm.LocalOrThrow.GetObject(m) as SPRoutingMachineInfo;
				}
			}
		}
		set
		{
			List<Guid> list = new List<Guid>();
			foreach (SPRoutingMachineInfo item in value)
			{
				if (!list.Contains(item.Id))
				{
					list.Add(item.Id);
				}
			}
			m_MachineTargets = list;
		}
	}

	public double PingAvailabilityThreshold
	{
		get
		{
			return m_PingAvailabilityThreshold;
		}
		set
		{
			if (value < 0.0 || value > 1.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_PingAvailabilityThreshold = value;
		}
	}

	public SPRoutingMachinePool()
	{
	}

	public SPRoutingMachinePool(string name, SPRequestManagementSettings parent)
		: base(name, parent)
	{
	}
}
