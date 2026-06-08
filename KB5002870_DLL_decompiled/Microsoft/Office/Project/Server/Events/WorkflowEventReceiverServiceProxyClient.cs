using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class WorkflowEventReceiverServiceProxyClient : ClientBase<IWorkflowEventReceiverRemote>, IWorkflowEventReceiverRemote
{
	public WorkflowEventReceiverServiceProxyClient()
	{
	}

	public WorkflowEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public WorkflowEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public WorkflowEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public WorkflowEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public WorkflowRunningEventArgs OnRunningRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WorkflowRunningEventArgs e)
	{
		return base.Channel.OnRunningRemote(contextInfo, eventHandlerUid, e);
	}

	public ProjectTypeChangingEventArgs OnProjectTypeChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectTypeChangingEventArgs e)
	{
		return base.Channel.OnProjectTypeChangingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectTypeChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectTypeChangedPostEventArgs e)
	{
		base.Channel.OnProjectTypeChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnStageEnteredRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StageEnteredPostEventArgs e)
	{
		base.Channel.OnStageEnteredRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnStartedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StartedPostEventArgs e)
	{
		base.Channel.OnStartedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCompletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CompletedPostEventArgs e)
	{
		base.Channel.OnCompletedRemote(contextInfo, eventHandlerUid, e);
	}
}
