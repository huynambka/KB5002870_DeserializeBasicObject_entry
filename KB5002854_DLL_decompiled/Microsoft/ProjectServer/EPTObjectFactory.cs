using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "D713FE75-4F7A-450F-8BB1-9A836FF80518")]
internal class EPTObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return EnterpriseProjectTypeCollection.Instance.GetById(objectId);
	}
}
