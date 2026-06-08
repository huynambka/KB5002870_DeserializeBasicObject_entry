using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Internal;

[ClientCallableType(IsBeta = true, Name = "FlowPermissionLevel", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal enum SPFlowPermissionLevel
{
	None,
	CanInvoke,
	CanEdit
}
