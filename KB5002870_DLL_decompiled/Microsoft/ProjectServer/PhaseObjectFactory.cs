using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "F9C973FC-A524-4DF7-9504-68C4A6AC6ECF")]
internal class PhaseObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return PhaseCollection.Instance.GetById(objectId);
	}
}
