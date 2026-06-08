using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Calendar : WcfWorkflowProxyBase<ICalendar>
{
	private IPlatformContext _context;

	private ICalendar Impl => new CalendarImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void CheckOutCalendars(Guid[] array)
	{
		Impl.CheckOutCalendars(array);
	}

	public void CheckInCalendars(Guid[] array, bool force)
	{
		Impl.CheckInCalendars(array, force);
	}

	public void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		Impl.CreateCalendars(calendarDataSet, validateOnly, autoCheckIn);
	}

	public void DeleteCalendars(Guid[] calendarGuids)
	{
		Impl.DeleteCalendars(calendarGuids);
	}

	public CalendarDataSet ListCalendars()
	{
		return Impl.ListCalendars();
	}

	public CalendarDataSet ReadCalendars(string filter, bool autoCheckOut)
	{
		return Impl.ReadCalendars(filter, autoCheckOut);
	}

	public void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		Impl.UpdateCalendars(calendarDataSet, validateOnly, autoCheckIn);
	}

	internal Calendar(IPlatformContext context)
	{
		_context = context;
	}
}
