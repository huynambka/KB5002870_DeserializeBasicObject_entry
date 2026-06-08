using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "7031C454-B7D3-4E63-87CA-34ECB3998E3E")]
internal class CalendarObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return CalendarCollection.Instance.GetById(objectId);
	}
}
