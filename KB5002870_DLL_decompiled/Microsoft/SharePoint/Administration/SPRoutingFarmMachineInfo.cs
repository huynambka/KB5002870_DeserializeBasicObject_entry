using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("00E47347-96BE-4431-9E91-C5D768A7C4D5")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRoutingFarmMachineInfo : SPRoutingMachineInfo
{
	public SPRoutingFarmMachineInfo()
	{
	}

	internal SPRoutingFarmMachineInfo(string machineAddress, SPRequestManagementSettings parent)
		: base(machineAddress, parent, Guid.NewGuid())
	{
	}
}
