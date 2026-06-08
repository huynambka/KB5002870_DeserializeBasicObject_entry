using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "E7D01AE2-75DB-4CA6-87A3-B8A22CB85FBB", ValueObject = true, IsBeta = true, Name = "VisualizationAppSynchronizationStatus")]
internal enum SPVisualizationAppSynchronizationStatus
{
	Success,
	NotFound,
	Forbidden,
	TimeOut,
	UnexpectedError,
	BadRequest
}
