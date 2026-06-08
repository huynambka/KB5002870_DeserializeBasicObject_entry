using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IStatusReportsEventReceiverRemote
{
	[OperationContract]
	StatusReportsPreRequestCreateEventArgs OnRequestCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreRequestCreateEventArgs e);

	[OperationContract]
	void OnRequestCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostRequestCreateEventArgs e);

	[OperationContract]
	StatusReportsPreRequestUpdateEventArgs OnRequestUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreRequestUpdateEventArgs e);

	[OperationContract]
	void OnRequestUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostRequestUpdateEventArgs e);

	[OperationContract]
	StatusReportsPreResponseCreateEventArgs OnResponseCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreResponseCreateEventArgs e);

	[OperationContract]
	void OnResponseCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostResponseCreateEventArgs e);

	[OperationContract]
	StatusReportsPreResponseUpdateEventArgs OnResponseUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreResponseUpdateEventArgs e);

	[OperationContract]
	void OnResponseUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostResponseUpdateEventArgs e);
}
