using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "DE0D3E74-7BC9-4B73-847E-097DD036188B")]
internal class ProjectDetailPageObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return ProjectDetailPageCollection.Instance.GetById(objectId);
	}
}
