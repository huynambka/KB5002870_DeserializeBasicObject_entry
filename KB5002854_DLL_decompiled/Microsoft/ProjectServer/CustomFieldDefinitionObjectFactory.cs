using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "91C02122-5355-4F3E-A9CE-06F6DAB08510")]
internal class CustomFieldDefinitionObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return CustomFieldCollection.Instance.GetById(objectId);
	}
}
