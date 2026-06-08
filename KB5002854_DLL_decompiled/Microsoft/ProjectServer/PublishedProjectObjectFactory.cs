using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "77CD66FA-6FCA-4A2D-A944-250BB9FADA72")]
internal class PublishedProjectObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		return GetProjectById(objectId);
	}

	internal static PublishedProject GetProjectById(string objectId)
	{
		PublishedProject publishedProject = null;
		object[] array = PJClientCallable<UpdateTracker>.SplitIds(objectId);
		if (array != null && array.Length == 5)
		{
			Guid uid = (Guid)array[0];
			Guid sessionId = (Guid)array[1];
			Guid webId = (Guid)array[2];
			Guid listId = (Guid)array[3];
			bool flag = (bool)array[4];
			publishedProject = ProjectCollection.Instance.GetByGuid(uid) ?? ProjectCollection.Instance.GetDeletedPlaceholder(uid);
			if (flag)
			{
				publishedProject = publishedProject.IncludeCustomFields;
			}
			publishedProject.SessionId = sessionId;
			if (publishedProject.IsDeletedPlaceholder)
			{
				publishedProject.WebId = webId;
				publishedProject.ListId = listId;
			}
		}
		return publishedProject;
	}
}
