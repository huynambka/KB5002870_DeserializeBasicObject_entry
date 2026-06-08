using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFarmJoinEventArgs : EventArgs
{
	public SPFarm Farm { get; private set; }

	public SPServer Server { get; private set; }

	internal SPFarmJoinEventArgs(SPFarm farm, SPServer server)
	{
		Farm = farm;
		Server = server;
	}
}
