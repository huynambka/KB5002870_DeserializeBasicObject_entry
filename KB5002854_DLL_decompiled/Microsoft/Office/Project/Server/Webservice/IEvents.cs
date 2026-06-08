using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Events")]
public interface IEvents
{
	[BusinessObjectName("Admin")]
	[PSIWebMethod("This call is used to create event handlers association records.", false, new string[] { "ManageServerEvents" }, IsReadOnlySafeMethod = true)]
	EventsDataSet ReadEventsList();

	[BusinessObjectName("Admin")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Returns a list of the currently registered events.", false, new string[] { "ManageServerEvents" })]
	void CreateEventHandlerAssociations(EventHandlersDataSet eventHandlers);

	[BusinessObjectName("Admin")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("This call is used to update Event Handler association records.", false, new string[] { "ManageServerEvents" })]
	void UpdateEventHandlerAssociations(EventHandlersDataSet eventHandlers);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("This call returns all the event handler association records for a given event.", false, new string[] { "ManageServerEvents" }, IsReadOnlySafeMethod = true)]
	EventHandlersDataSet ReadEventHandlerAssociationsForEvent(PSEventID eventId);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("This call returns a specific event handler association", false, new string[] { "ManageServerEvents" }, IsReadOnlySafeMethod = true)]
	EventHandlersDataSet ReadEventHandlerAssociation(Guid eventHandlerUid);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("This call returns all the event handler association records for a given event.", false, new string[] { "ManageServerEvents" }, IsReadOnlySafeMethod = true)]
	EventHandlersDataSet ReadEventHandlerAssociations();

	[BusinessObjectName("Admin")]
	[PSIWebMethod("This call is used to delete the event handler association records.", false, new string[] { "ManageServerEvents" })]
	void DeleteEventHandlerAssociations(Guid[] eventHandlerUids);
}
