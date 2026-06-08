using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "ED60D25D-1EFD-4337-8C98-5123B227F97E")]
internal class StatusAssignmentObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return GetAssignmentById(objectId);
	}

	internal static StatusAssignment GetAssignmentById(string objectId)
	{
		StatusAssignment result = null;
		Guid assnId;
		TimePhase timePhaseById = TimePhaseObjectFactory.GetTimePhaseById(objectId, out assnId);
		if (timePhaseById != null)
		{
			result = timePhaseById.Assignments.GetByGuid(assnId);
		}
		else
		{
			Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
			if (array != null && array.Length == 2)
			{
				Guid uid = array[0];
				assnId = array[1];
				EnterpriseResource byGuid = EnterpriseResourceCollection.Instance.GetByGuid(uid);
				result = byGuid.Assignments.GetByGuid(assnId);
			}
		}
		return result;
	}
}
