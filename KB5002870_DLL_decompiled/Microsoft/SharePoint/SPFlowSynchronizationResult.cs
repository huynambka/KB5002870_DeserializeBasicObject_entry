using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "D9F77691-3136-41E7-8AAC-0BFC7736D842", IsBeta = true, Name = "FlowSynchronizationResult")]
internal class SPFlowSynchronizationResult
{
	[ClientCallableProperty(SetProperty = false)]
	public SPFlowSynchronizationStatus SynchronizationStatus { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string SynchronizationData { get; set; }
}
