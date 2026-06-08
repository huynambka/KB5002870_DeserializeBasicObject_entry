using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IRulesEventReceiverRemote
{
	[OperationContract]
	RulesPreCreateEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreCreateEventArgs e);

	[OperationContract]
	void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostCreateEventArgs e);

	[OperationContract]
	RulesPreDeleteEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreDeleteEventArgs e);

	[OperationContract]
	void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostDeleteEventArgs e);

	[OperationContract]
	RulesPreCopyEventArgs OnCopyingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreCopyEventArgs e);

	[OperationContract]
	void OnCopiedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostCopyEventArgs e);

	[OperationContract]
	RulesPreProcessEventArgs OnProcessingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreProcessEventArgs e);

	[OperationContract]
	void OnProcessedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostProcessEventArgs e);
}
