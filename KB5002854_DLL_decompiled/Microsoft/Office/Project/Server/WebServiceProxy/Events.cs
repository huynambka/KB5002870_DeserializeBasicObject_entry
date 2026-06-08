using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Events : WcfWorkflowProxyBase<IEvents>
{
	private IPlatformContext _context;

	private IEvents Impl => new EventsImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public EventsDataSet ReadEventsList()
	{
		return Impl.ReadEventsList();
	}

	public void CreateEventHandlerAssociations(EventHandlersDataSet eventHandlers)
	{
		Impl.CreateEventHandlerAssociations(eventHandlers);
	}

	public void UpdateEventHandlerAssociations(EventHandlersDataSet eventHandlers)
	{
		Impl.UpdateEventHandlerAssociations(eventHandlers);
	}

	public EventHandlersDataSet ReadEventHandlerAssociationsForEvent(PSEventID eventId)
	{
		return Impl.ReadEventHandlerAssociationsForEvent(eventId);
	}

	public EventHandlersDataSet ReadEventHandlerAssociation(Guid eventHandlerUid)
	{
		return Impl.ReadEventHandlerAssociation(eventHandlerUid);
	}

	public EventHandlersDataSet ReadEventHandlerAssociations()
	{
		return Impl.ReadEventHandlerAssociations();
	}

	public void DeleteEventHandlerAssociations(Guid[] eventHandlerUids)
	{
		Impl.DeleteEventHandlerAssociations(eventHandlerUids);
	}

	internal Events(IPlatformContext context)
	{
		_context = context;
	}
}
