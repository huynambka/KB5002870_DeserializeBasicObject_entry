using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "9ADF95C7-EC7A-4EA9-B8EE-E75065690B0B", ValueObject = true, IsBeta = true, Name = "FlowSynchronizationStatus")]
internal enum SPFlowSynchronizationStatus
{
	Success,
	NotFound,
	Forbidden,
	TimeOut,
	UnexpectedError,
	BadRequest
}
