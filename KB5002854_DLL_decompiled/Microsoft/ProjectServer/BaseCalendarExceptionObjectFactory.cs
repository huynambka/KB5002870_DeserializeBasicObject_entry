using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "28C95B00-1B74-4418-A71C-9109337F3E6C")]
internal class BaseCalendarExceptionObjectFactory : CalendarExceptionObjectFactory
{
	protected override CalendarException GetExceptionById(Guid entityId, int exceptionId)
	{
		return CalendarCollection.Instance.GetByGuid(entityId).BaseCalendarExceptions.GetById(exceptionId);
	}
}
