using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class CalendarEventReceiverServiceProxyClient : ClientBase<ICalendarEventReceiverRemote>, ICalendarEventReceiverRemote
{
	public CalendarEventReceiverServiceProxyClient()
	{
	}

	public CalendarEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public CalendarEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public CalendarEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public CalendarEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public CalendarPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPreEventArgs e)
	{
		return base.Channel.OnCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPostEventArgs e)
	{
		base.Channel.OnCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public CalendarDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarDeletePreEventArgs e)
	{
		return base.Channel.OnDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarDeletePostEventArgs e)
	{
		base.Channel.OnDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public CalendarPreEventArgs OnChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPreEventArgs e)
	{
		return base.Channel.OnChangingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPostEventArgs e)
	{
		base.Channel.OnChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public CalendarCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckOutPreEventArgs e)
	{
		return base.Channel.OnCheckingOutRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckOutPostEventArgs e)
	{
		base.Channel.OnCheckedOutRemote(contextInfo, eventHandlerUid, e);
	}

	public CalendarCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckInPreEventArgs e)
	{
		return base.Channel.OnCheckingInRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckInPostEventArgs e)
	{
		base.Channel.OnCheckedInRemote(contextInfo, eventHandlerUid, e);
	}
}
