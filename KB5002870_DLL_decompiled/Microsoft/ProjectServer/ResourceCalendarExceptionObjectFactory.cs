using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "CDEAE4CE-0395-414C-8187-B359F87B2A9F")]
internal class ResourceCalendarExceptionObjectFactory : CalendarExceptionObjectFactory
{
	protected override CalendarException GetExceptionById(Guid entityId, int exceptionId)
	{
		return EnterpriseResourceCollection.Instance.GetByGuid(entityId).ResourceCalendarExceptions.GetById(exceptionId);
	}
}
