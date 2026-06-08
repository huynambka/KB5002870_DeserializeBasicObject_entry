using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Calendar")]
public interface ICalendar
{
	[PSIWebMethod("Checks out specified calendars", "ManageEnterpriseCalendars")]
	void CheckOutCalendars(Guid[] array);

	[PSIWebMethod("Checks in specified calendars", "CustomPermissions")]
	void CheckInCalendars(Guid[] array, bool force);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows creation of new calendars.", "ManageEnterpriseCalendars")]
	void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn);

	[PSIWebMethod("Allows deleting existing calendars.", "ManageEnterpriseCalendars")]
	void DeleteCalendars(Guid[] calendarGuids);

	[PSIWebMethod("Returns enterprise calendars", "CustomPermissions", IsReadOnlySafeMethod = true)]
	CalendarDataSet ListCalendars();

	[PSIWebMethod("Returns enterprise calendars", "ManageEnterpriseCalendars", IsReadOnlySafeMethod = true)]
	CalendarDataSet ReadCalendars(string filter, bool autoCheckOut);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows adding, modifiying, or deleting calendars.", "ManageEnterpriseCalendars")]
	void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn);
}
