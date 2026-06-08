using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "9bc6a08c-a7ab-404e-84d3-0ad8dcbe4f34")]
internal class StageCustomFieldObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 2)
		{
			Guid uid = array[0];
			Guid uid2 = array[1];
			return StageCollection.Instance.GetByGuid(uid).CustomFields.GetByGuid(uid2);
		}
		return null;
	}
}
