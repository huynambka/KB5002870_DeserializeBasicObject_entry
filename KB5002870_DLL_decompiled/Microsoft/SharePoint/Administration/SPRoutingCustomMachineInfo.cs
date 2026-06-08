using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("D80773FF-03F4-4513-880D-739B383D7C16")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRoutingCustomMachineInfo : SPRoutingMachineInfo
{
	public SPRoutingCustomMachineInfo()
	{
	}

	internal SPRoutingCustomMachineInfo(string machineAddress, SPRequestManagementSettings parent)
		: base(machineAddress, parent, Guid.NewGuid())
	{
	}
}
