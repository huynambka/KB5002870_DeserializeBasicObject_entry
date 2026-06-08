using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "444FBF26-0E09-496D-B256-D16EF0117384")]
internal class DraftProjectObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return PublishedProjectObjectFactory.GetProjectById(objectId)?.Draft;
	}
}
