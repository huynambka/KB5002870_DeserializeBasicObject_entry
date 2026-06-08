using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface ILookupTableEventReceiverRemote
{
	[OperationContract]
	LookupTablePreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePreEventArgs e);

	[OperationContract]
	void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePostEventArgs e);

	[OperationContract]
	LookupTableDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableDeletePreEventArgs e);

	[OperationContract]
	void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableDeletePostEventArgs e);

	[OperationContract]
	LookupTablePreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePreEventArgs e);

	[OperationContract]
	void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePostEventArgs e);

	[OperationContract]
	LookupTableCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckOutPreEventArgs e);

	[OperationContract]
	void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckOutPostEventArgs e);

	[OperationContract]
	LookupTableCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckInPreEventArgs e);

	[OperationContract]
	void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckInPostEventArgs e);
}
