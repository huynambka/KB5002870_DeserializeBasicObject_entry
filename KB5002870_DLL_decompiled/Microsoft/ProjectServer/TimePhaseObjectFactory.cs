using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "840107AA-3794-491E-A9EB-2F9327CE514B")]
internal class TimePhaseObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		Guid assnId;
		TimePhase timePhaseById = GetTimePhaseById(objectId, out assnId);
		if (!(assnId == Guid.Empty))
		{
			return null;
		}
		return timePhaseById;
	}

	internal static TimePhase GetTimePhaseById(string objectId, out Guid assnId)
	{
		TimePhase result = null;
		assnId = Guid.Empty;
		object[] array = PJClientCallable<UpdateTracker>.SplitIds(objectId);
		if (array != null && array.Length >= 3 && array[0] is Guid && array[1] is DateTime && array[2] is DateTime)
		{
			Guid uid = (Guid)array[0];
			DateTime start = (DateTime)array[1];
			DateTime end = (DateTime)array[2];
			EnterpriseResource byGuid = EnterpriseResourceCollection.Instance.GetByGuid(uid);
			result = byGuid.Assignments.GetTimePhase(start, end);
			if (array.Length == 4 && array[3] is Guid)
			{
				assnId = (Guid)array[3];
			}
		}
		return result;
	}
}
