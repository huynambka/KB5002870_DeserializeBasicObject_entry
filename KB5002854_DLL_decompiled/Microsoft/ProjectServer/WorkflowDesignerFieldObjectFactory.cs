using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "C1E1D2DD-6F35-4187-8D5B-EDB8ABAD787F")]
internal class WorkflowDesignerFieldObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return WorkflowDesigner.Instance.Fields.GetById(objectId);
	}
}
