using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class RulesEventReceiverServiceProxyClient : ClientBase<IRulesEventReceiverRemote>, IRulesEventReceiverRemote
{
	public RulesEventReceiverServiceProxyClient()
	{
	}

	public RulesEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public RulesEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public RulesEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public RulesEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public RulesPreCreateEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreCreateEventArgs e)
	{
		return base.Channel.OnCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostCreateEventArgs e)
	{
		base.Channel.OnCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public RulesPreDeleteEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreDeleteEventArgs e)
	{
		return base.Channel.OnDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostDeleteEventArgs e)
	{
		base.Channel.OnDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public RulesPreCopyEventArgs OnCopyingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreCopyEventArgs e)
	{
		return base.Channel.OnCopyingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCopiedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostCopyEventArgs e)
	{
		base.Channel.OnCopiedRemote(contextInfo, eventHandlerUid, e);
	}

	public RulesPreProcessEventArgs OnProcessingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreProcessEventArgs e)
	{
		return base.Channel.OnProcessingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProcessedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostProcessEventArgs e)
	{
		base.Channel.OnProcessedRemote(contextInfo, eventHandlerUid, e);
	}
}
