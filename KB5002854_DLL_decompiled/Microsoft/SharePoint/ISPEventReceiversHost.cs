using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPEventReceiversHost
{
	Guid GetReceiverHostId { get; }

	void FetchEventReceivers(out int count, out object variantEventReceivers);

	void AddEventReceiverCallback(SPEventReceiverDefinition eventReceiverDefinition, SPList contextList);

	void DirtyEventReceivers();
}
