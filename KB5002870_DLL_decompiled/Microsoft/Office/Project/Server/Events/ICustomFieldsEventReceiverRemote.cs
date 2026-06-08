using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface ICustomFieldsEventReceiverRemote
{
	[OperationContract]
	CustomFieldsPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPreEventArgs e);

	[OperationContract]
	void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPostEventArgs e);

	[OperationContract]
	CustomFieldsDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsDeletePreEventArgs e);

	[OperationContract]
	void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsDeletePostEventArgs e);

	[OperationContract]
	CustomFieldsPreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPreEventArgs e);

	[OperationContract]
	void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPostEventArgs e);

	[OperationContract]
	CustomFieldsCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckOutPreEventArgs e);

	[OperationContract]
	void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckOutPostEventArgs e);

	[OperationContract]
	CustomFieldsCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckInPreEventArgs e);

	[OperationContract]
	void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckInPostEventArgs e);
}
