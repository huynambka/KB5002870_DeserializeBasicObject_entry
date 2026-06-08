using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface ICalendarEventReceiverRemote
{
	[OperationContract]
	CalendarPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPreEventArgs e);

	[OperationContract]
	void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPostEventArgs e);

	[OperationContract]
	CalendarDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarDeletePreEventArgs e);

	[OperationContract]
	void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarDeletePostEventArgs e);

	[OperationContract]
	CalendarPreEventArgs OnChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPreEventArgs e);

	[OperationContract]
	void OnChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPostEventArgs e);

	[OperationContract]
	CalendarCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckOutPreEventArgs e);

	[OperationContract]
	void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckOutPostEventArgs e);

	[OperationContract]
	CalendarCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckInPreEventArgs e);

	[OperationContract]
	void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckInPostEventArgs e);
}
