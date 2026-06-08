using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class LookupTableEventReceiverServiceProxyClient : ClientBase<ILookupTableEventReceiverRemote>, ILookupTableEventReceiverRemote
{
	public LookupTableEventReceiverServiceProxyClient()
	{
	}

	public LookupTableEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public LookupTableEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public LookupTableEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public LookupTableEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public LookupTablePreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePreEventArgs e)
	{
		return base.Channel.OnCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePostEventArgs e)
	{
		base.Channel.OnCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public LookupTableDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableDeletePreEventArgs e)
	{
		return base.Channel.OnDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableDeletePostEventArgs e)
	{
		base.Channel.OnDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public LookupTablePreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePreEventArgs e)
	{
		return base.Channel.OnUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePostEventArgs e)
	{
		base.Channel.OnUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public LookupTableCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckOutPreEventArgs e)
	{
		return base.Channel.OnCheckingOutRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckOutPostEventArgs e)
	{
		base.Channel.OnCheckedOutRemote(contextInfo, eventHandlerUid, e);
	}

	public LookupTableCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckInPreEventArgs e)
	{
		return base.Channel.OnCheckingInRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckInPostEventArgs e)
	{
		base.Channel.OnCheckedInRemote(contextInfo, eventHandlerUid, e);
	}
}
