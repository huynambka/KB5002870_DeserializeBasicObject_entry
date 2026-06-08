using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "CB924896-B007-474A-B2A1-885944B2163D")]
internal class EventHandlerObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return EventHandlerCollection.Instance.GetById(objectId);
	}
}
