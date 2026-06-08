using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

internal abstract class PublishedProjectSubObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		object result = null;
		Guid[] array = PJClientCallable<UpdateTracker>.SplitIds<Guid>(objectId);
		if (array != null && array.Length == 2)
		{
			Guid uid = array[0];
			Guid subObjectId = array[1];
			PublishedProject project = ProjectCollection.Instance.GetByGuid(uid) ?? ProjectCollection.Instance.GetDeletedPlaceholder(uid);
			result = GetSubObjectByGuid(project, subObjectId);
		}
		return result;
	}

	protected abstract object GetSubObjectByGuid(PublishedProject project, Guid subObjectId);
}
