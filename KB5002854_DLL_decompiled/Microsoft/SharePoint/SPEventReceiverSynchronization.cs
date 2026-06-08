using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "EventReceiverSynchronization")]
[SubsetCallableType]
public enum SPEventReceiverSynchronization
{
	[ClientCallable(Name = "DefaultSynchronization")]
	Default,
	Synchronous,
	Asynchronous
}
