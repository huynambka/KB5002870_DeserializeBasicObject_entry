using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "1169E510-7CEA-4F33-B69B-4CD6E0A0CCDB")]
internal class StatusAssignmentHistoryLineFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 3)
		{
			Guid uid = array[0];
			Guid uid2 = array[1];
			Guid uid3 = array[2];
			EnterpriseResource byGuid = EnterpriseResourceCollection.Instance.GetByGuid(uid);
			if (byGuid != null)
			{
				StatusAssignment byGuid2 = byGuid.Assignments.GetByGuid(uid2);
				if (byGuid2 != null)
				{
					return byGuid2.History.GetByGuid(uid3);
				}
			}
		}
		return null;
	}
}
