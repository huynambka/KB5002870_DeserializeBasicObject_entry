using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "EventReceiverDefinitionCreationInformation", ServerTypeId = "{2C15382F-B6E4-41f6-8616-4CBE0080A5DE}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPEventReceiverDefinitionCreationInformation
{
	[ClientCallable(Name = "ReceiverName")]
	public string Name { get; set; }

	[ClientCallable(Name = "EventType")]
	public SPEventReceiverType Type { get; set; }

	[ClientCallable]
	public int SequenceNumber { get; set; }

	[ClientCallable]
	public SPEventReceiverSynchronization Synchronization { get; set; }

	[ClientCallable(Name = "ReceiverUrl")]
	public string Url { get; set; }

	[ClientCallable(Name = "ReceiverAssembly")]
	public string Assembly { get; set; }

	[ClientCallable(Name = "ReceiverClass")]
	public string Class { get; set; }
}
