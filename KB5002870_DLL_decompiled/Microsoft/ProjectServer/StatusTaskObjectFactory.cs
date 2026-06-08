using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "317C3D78-86DF-47EC-A284-C2272A90027C")]
internal class StatusTaskObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		StatusTask result = null;
		StatusAssignment assignmentById = StatusAssignmentObjectFactory.GetAssignmentById(objectId);
		if (assignmentById != null)
		{
			result = assignmentById.Task;
		}
		return result;
	}
}
