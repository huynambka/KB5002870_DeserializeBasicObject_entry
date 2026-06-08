using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFarmCreationEventArgs : EventArgs
{
	public SPFarm Farm { get; private set; }

	internal SPFarmCreationEventArgs(SPFarm farm)
	{
		Farm = farm;
	}
}
