using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class AdminEventReceiverServiceProxyClient : ClientBase<IAdminEventReceiverRemote>, IAdminEventReceiverRemote
{
	public AdminEventReceiverServiceProxyClient()
	{
	}

	public AdminEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public AdminEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public AdminEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public AdminEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public ReportingPeriodPreUpdateEventArgs OnReportingPeriodUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPeriodPreUpdateEventArgs e)
	{
		return base.Channel.OnReportingPeriodUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnReportingPeriodUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPeriodPostUpdateEventArgs e)
	{
		base.Channel.OnReportingPeriodUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public LineClassPreUpdateEventArgs OnLineClassUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LineClassPreUpdateEventArgs e)
	{
		return base.Channel.OnLineClassUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnLineClassUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LineClassPostUpdateEventArgs e)
	{
		base.Channel.OnLineClassUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusReportPreDeleteEventArgs OnStatusReportsDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportPreDeleteEventArgs e)
	{
		return base.Channel.OnStatusReportsDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnStatusReportsDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportPostDeleteEventArgs e)
	{
		base.Channel.OnStatusReportsDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public AdSyncERPSynchronizingEventArgs OnAdSyncERPSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncERPSynchronizingEventArgs e)
	{
		return base.Channel.OnAdSyncERPSynchronizingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnAdSyncERPSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncERPSynchronizedEventArgs e)
	{
		base.Channel.OnAdSyncERPSynchronizedRemote(contextInfo, eventHandlerUid, e);
	}

	public AdSyncGroupSynchronizingEventArgs OnAdSyncGroupSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupSynchronizingEventArgs e)
	{
		return base.Channel.OnAdSyncGroupSynchronizingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnAdSyncGroupSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupSynchronizedEventArgs e)
	{
		base.Channel.OnAdSyncGroupSynchronizedRemote(contextInfo, eventHandlerUid, e);
	}

	public AdSyncGroupsSynchronizingEventArgs OnAdSyncGroupsSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupsSynchronizingEventArgs e)
	{
		return base.Channel.OnAdSyncGroupsSynchronizingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnAdSyncGroupsSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupsSynchronizedEventArgs e)
	{
		base.Channel.OnAdSyncGroupsSynchronizedRemote(contextInfo, eventHandlerUid, e);
	}
}
