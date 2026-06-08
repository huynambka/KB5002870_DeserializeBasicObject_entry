using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "44595418-8528-44db-9ac7-0af7ab33cd12")]
internal class EnterpriseResourceObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return EnterpriseResourceCollection.Instance.GetById(objectId);
	}
}
