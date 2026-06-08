using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class WorkflowEventReceiver : IWorkflowEventReceiverRemote
{
	public virtual void OnRunning(PSContextInfo contextInfo, WorkflowRunningEventArgs e)
	{
	}

	public virtual WorkflowRunningEventArgs OnRunningRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WorkflowRunningEventArgs e)
	{
		return e;
	}

	public virtual void OnProjectTypeChanging(PSContextInfo contextInfo, ProjectTypeChangingEventArgs e)
	{
	}

	public virtual ProjectTypeChangingEventArgs OnProjectTypeChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectTypeChangingEventArgs e)
	{
		return e;
	}

	public virtual void OnProjectTypeChanged(PSContextInfo contextInfo, ProjectTypeChangedPostEventArgs e)
	{
	}

	public virtual void OnProjectTypeChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectTypeChangedPostEventArgs e)
	{
	}

	public virtual void OnStageEntered(PSContextInfo contextInfo, StageEnteredPostEventArgs e)
	{
	}

	public virtual void OnStageEnteredRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StageEnteredPostEventArgs e)
	{
	}

	public virtual void OnStarted(PSContextInfo contextInfo, StartedPostEventArgs e)
	{
	}

	public virtual void OnStartedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StartedPostEventArgs e)
	{
	}

	public virtual void OnCompleted(PSContextInfo contextInfo, CompletedPostEventArgs e)
	{
	}

	public virtual void OnCompletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CompletedPostEventArgs e)
	{
	}
}
