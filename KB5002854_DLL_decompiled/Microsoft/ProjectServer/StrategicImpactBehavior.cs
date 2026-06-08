using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "59332869-af2a-40fe-9b27-b14c32fb0bb8")]
public enum StrategicImpactBehavior
{
	NotSpecified,
	ReadOnly,
	ReadWrite,
	Required
}
