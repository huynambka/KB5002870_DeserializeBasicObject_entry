using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("ADD5E474-0B7B-460E-B71B-7748B019FBDA")]
[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRoutingRule : SPRequestManagementRule
{
	private Guid m_MachinePool;

	public SPRoutingMachinePool MachinePool
	{
		get
		{
			SPRoutingMachinePool result = null;
			if (m_MachinePool != Guid.Empty)
			{
				result = SPFarm.LocalOrThrow.GetObject(m_MachinePool) as SPRoutingMachinePool;
			}
			return result;
		}
		set
		{
			Guid machinePool = Guid.Empty;
			if (value != null)
			{
				machinePool = value.Id;
			}
			m_MachinePool = machinePool;
		}
	}

	public SPRoutingRule()
	{
	}

	public SPRoutingRule(string displayName)
		: base(displayName)
	{
	}
}
