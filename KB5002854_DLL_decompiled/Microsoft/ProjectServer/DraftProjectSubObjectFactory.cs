using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

internal abstract class DraftProjectSubObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		object result = null;
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 2)
		{
			Guid uid = array[0];
			Guid subObjectId = array[1];
			DraftProject draft = ProjectCollection.Instance.GetByGuid(uid).Draft;
			result = GetSubObjectByGuid(draft, subObjectId);
		}
		return result;
	}

	protected abstract object GetSubObjectByGuid(DraftProject project, Guid subObjectId);
}
