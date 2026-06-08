using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "0f6e5d29-4695-42ae-bdcd-fe4924010a1a")]
internal class ProjectWorkflowInstanceObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return GetInstanceById(objectId);
	}

	internal static ProjectWorkflowInstance GetInstanceById(string objectId)
	{
		return ProjectWorkflowInstanceCollection.Instance.GetById(objectId);
	}
}
