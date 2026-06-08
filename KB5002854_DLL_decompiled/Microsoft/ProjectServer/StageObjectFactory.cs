using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "DD9AC53E-D7DE-4DA5-9E3E-ED951376F600")]
internal class StageObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return StageCollection.Instance.GetById(objectId);
	}
}
