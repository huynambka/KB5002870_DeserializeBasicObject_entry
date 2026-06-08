using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

internal abstract class CalendarExceptionObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		object[] array = PJClientCallable<UpdateTracker>.SplitIds(objectId);
		if (array != null && array.Length == 2 && array[0] is Guid && array[1] is int)
		{
			Guid entityId = (Guid)array[0];
			int exceptionId = (int)array[1];
			return GetExceptionById(entityId, exceptionId);
		}
		return null;
	}

	protected abstract CalendarException GetExceptionById(Guid entityId, int exceptionId);
}
