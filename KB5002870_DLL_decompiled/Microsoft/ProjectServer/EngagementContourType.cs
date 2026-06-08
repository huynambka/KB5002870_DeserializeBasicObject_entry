using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "f5b60b16-caa9-46e3-977e-40c638ec2443")]
public enum EngagementContourType
{
	Approved,
	Proposed,
	Draft
}
