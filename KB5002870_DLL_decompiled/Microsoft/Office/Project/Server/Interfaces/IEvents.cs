using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Events/", Name = "Events")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IEvents
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Events/ReadEventsList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Events/ReadEventsListResponse")]
	EventsDataSet ReadEventsList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Events/CreateEventHandlerAssociations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Events/CreateEventHandlerAssociationsResponse")]
	void CreateEventHandlerAssociations(EventHandlersDataSet eventHandlers);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Events/UpdateEventHandlerAssociations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Events/UpdateEventHandlerAssociationsResponse")]
	void UpdateEventHandlerAssociations(EventHandlersDataSet eventHandlers);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Events/ReadEventHandlerAssociationsForEvent", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Events/ReadEventHandlerAssociationsForEventResponse")]
	EventHandlersDataSet ReadEventHandlerAssociationsForEvent(PSEventID eventId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Events/ReadEventHandlerAssociation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Events/ReadEventHandlerAssociationResponse")]
	EventHandlersDataSet ReadEventHandlerAssociation(Guid eventHandlerUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Events/ReadEventHandlerAssociations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Events/ReadEventHandlerAssociationsResponse")]
	EventHandlersDataSet ReadEventHandlerAssociations();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Events/DeleteEventHandlerAssociations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Events/DeleteEventHandlerAssociationsResponse")]
	void DeleteEventHandlerAssociations(Guid[] eventHandlerUids);
}
