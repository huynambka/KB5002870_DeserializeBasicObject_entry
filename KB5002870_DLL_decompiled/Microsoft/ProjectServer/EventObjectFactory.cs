using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "D278B817-842A-4AC7-9E1C-815D831A7025")]
internal class EventObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return EventCollection.Instance.GetById(objectId);
	}
}
