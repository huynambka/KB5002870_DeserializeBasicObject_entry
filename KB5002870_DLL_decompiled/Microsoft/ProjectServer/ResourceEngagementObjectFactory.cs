using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "48ceba18-0a7f-43c8-84c2-dfa148926a05")]
internal class ResourceEngagementObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 2)
		{
			Guid resId = array[0];
			Guid egmtId = array[1];
			if (TryFindEngagement(egmtId, resId, out var result))
			{
				return result;
			}
		}
		return null;
	}

	internal static bool TryFindEngagement(Guid egmtId, Guid resId, out ResourceEngagement result)
	{
		result = null;
		EnterpriseResource byGuid = EnterpriseResourceCollection.Instance.GetByGuid(resId);
		if (byGuid != null)
		{
			result = byGuid.Engagements.GetByGuid(egmtId);
		}
		return result != null;
	}
}
