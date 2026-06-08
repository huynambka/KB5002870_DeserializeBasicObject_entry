using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "8b2a3274-bf02-4006-8760-47455744d18f")]
internal class StagePDPObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 2)
		{
			Guid uid = array[0];
			Guid uid2 = array[1];
			return StageCollection.Instance.GetByGuid(uid).ProjectDetailPages.GetByGuid(uid2);
		}
		return null;
	}
}
