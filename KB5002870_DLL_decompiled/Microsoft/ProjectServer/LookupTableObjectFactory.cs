using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "FF46BEF0-8C2D-41AD-93AC-05719BDC8A2C")]
internal class LookupTableObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return LookupTableCollection.Instance.GetById(objectId);
	}
}
