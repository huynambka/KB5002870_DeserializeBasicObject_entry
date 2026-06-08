using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "6B227FF0-BC9D-4F5F-BEE5-5241AF9B4110")]
public enum EnterpriseResourceType
{
	NotSpecified,
	Work,
	Material,
	Cost
}
