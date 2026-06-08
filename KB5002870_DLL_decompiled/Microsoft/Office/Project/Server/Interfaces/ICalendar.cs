using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/", Name = "Calendar")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface ICalendar
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/CheckOutCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/CheckOutCalendarsResponse")]
	void CheckOutCalendars(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/CheckInCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/CheckInCalendarsResponse")]
	void CheckInCalendars(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/CreateCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/CreateCalendarsResponse")]
	void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/DeleteCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/DeleteCalendarsResponse")]
	void DeleteCalendars(Guid[] calendarGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/ListCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/ListCalendarsResponse")]
	CalendarDataSet ListCalendars();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/ReadCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/ReadCalendarsResponse")]
	CalendarDataSet ReadCalendars(string filter, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/UpdateCalendars", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Calendar/UpdateCalendarsResponse")]
	void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn);
}
