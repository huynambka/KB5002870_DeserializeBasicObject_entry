using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPObjectBeforeDeserializeEventArgs : EventArgs
{
	public readonly Guid currentObjectId;

	public SPObjectBeforeDeserializeEventArgs(Guid currentSPObjectId)
	{
		currentObjectId = currentSPObjectId;
	}
}
