using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IResourceEventReceiverRemote
{
	[OperationContract]
	ResourceCreatePreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCreatePreEventArgs e);

	[OperationContract]
	void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCreatePostEventArgs e);

	[OperationContract]
	ResourceDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeletePreEventArgs e);

	[OperationContract]
	void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeletePostEventArgs e);

	[OperationContract]
	ResourceDeactivatePreEventArgs OnDeactivatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeactivatePreEventArgs e);

	[OperationContract]
	void OnDeactivatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeactivatePostEventArgs e);

	[OperationContract]
	ResourceUpdatePreEventArgs OnChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceUpdatePreEventArgs e);

	[OperationContract]
	void OnChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceUpdatePostEventArgs e);

	[OperationContract]
	ResourceActivatePreEventArgs OnActivatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceActivatePreEventArgs e);

	[OperationContract]
	void OnActivatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceActivatePostEventArgs e);

	[OperationContract]
	ResourceCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckOutPreEventArgs e);

	[OperationContract]
	void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckOutPostEventArgs e);

	[OperationContract]
	ResourceCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckInPreEventArgs e);

	[OperationContract]
	void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckInPostEventArgs e);
}
