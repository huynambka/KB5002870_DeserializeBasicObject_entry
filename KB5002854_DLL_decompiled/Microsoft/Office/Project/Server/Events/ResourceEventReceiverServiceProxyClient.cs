using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class ResourceEventReceiverServiceProxyClient : ClientBase<IResourceEventReceiverRemote>, IResourceEventReceiverRemote
{
	public ResourceEventReceiverServiceProxyClient()
	{
	}

	public ResourceEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ResourceEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ResourceEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ResourceEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public ResourceCreatePreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCreatePreEventArgs e)
	{
		return base.Channel.OnCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCreatePostEventArgs e)
	{
		base.Channel.OnCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public ResourceDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeletePreEventArgs e)
	{
		return base.Channel.OnDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeletePostEventArgs e)
	{
		base.Channel.OnDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public ResourceDeactivatePreEventArgs OnDeactivatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeactivatePreEventArgs e)
	{
		return base.Channel.OnDeactivatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnDeactivatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeactivatePostEventArgs e)
	{
		base.Channel.OnDeactivatedRemote(contextInfo, eventHandlerUid, e);
	}

	public ResourceUpdatePreEventArgs OnChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceUpdatePreEventArgs e)
	{
		return base.Channel.OnChangingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceUpdatePostEventArgs e)
	{
		base.Channel.OnChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public ResourceActivatePreEventArgs OnActivatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceActivatePreEventArgs e)
	{
		return base.Channel.OnActivatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnActivatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceActivatePostEventArgs e)
	{
		base.Channel.OnActivatedRemote(contextInfo, eventHandlerUid, e);
	}

	public ResourceCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckOutPreEventArgs e)
	{
		return base.Channel.OnCheckingOutRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckOutPostEventArgs e)
	{
		base.Channel.OnCheckedOutRemote(contextInfo, eventHandlerUid, e);
	}

	public ResourceCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckInPreEventArgs e)
	{
		return base.Channel.OnCheckingInRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckInPostEventArgs e)
	{
		base.Channel.OnCheckedInRemote(contextInfo, eventHandlerUid, e);
	}
}
