using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class CustomFieldsEventReceiverServiceProxyClient : ClientBase<ICustomFieldsEventReceiverRemote>, ICustomFieldsEventReceiverRemote
{
	public CustomFieldsEventReceiverServiceProxyClient()
	{
	}

	public CustomFieldsEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public CustomFieldsEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public CustomFieldsEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public CustomFieldsEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public CustomFieldsPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPreEventArgs e)
	{
		return base.Channel.OnCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPostEventArgs e)
	{
		base.Channel.OnCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public CustomFieldsDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsDeletePreEventArgs e)
	{
		return base.Channel.OnDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsDeletePostEventArgs e)
	{
		base.Channel.OnDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public CustomFieldsPreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPreEventArgs e)
	{
		return base.Channel.OnUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPostEventArgs e)
	{
		base.Channel.OnUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public CustomFieldsCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckOutPreEventArgs e)
	{
		return base.Channel.OnCheckingOutRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckOutPostEventArgs e)
	{
		base.Channel.OnCheckedOutRemote(contextInfo, eventHandlerUid, e);
	}

	public CustomFieldsCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckInPreEventArgs e)
	{
		return base.Channel.OnCheckingInRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckInPostEventArgs e)
	{
		base.Channel.OnCheckedInRemote(contextInfo, eventHandlerUid, e);
	}
}
