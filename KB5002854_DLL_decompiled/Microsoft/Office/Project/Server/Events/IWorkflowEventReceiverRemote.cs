using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IWorkflowEventReceiverRemote
{
	[OperationContract]
	WorkflowRunningEventArgs OnRunningRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WorkflowRunningEventArgs e);

	[OperationContract]
	ProjectTypeChangingEventArgs OnProjectTypeChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectTypeChangingEventArgs e);

	[OperationContract]
	void OnProjectTypeChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectTypeChangedPostEventArgs e);

	[OperationContract]
	void OnStageEnteredRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StageEnteredPostEventArgs e);

	[OperationContract]
	void OnStartedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StartedPostEventArgs e);

	[OperationContract]
	void OnCompletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CompletedPostEventArgs e);
}
