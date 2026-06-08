using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class AdminEventReceiver : IAdminEventReceiverRemote
{
	public virtual void OnReportingPeriodUpdating(PSContextInfo contextInfo, ReportingPeriodPreUpdateEventArgs e)
	{
	}

	public virtual ReportingPeriodPreUpdateEventArgs OnReportingPeriodUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPeriodPreUpdateEventArgs e)
	{
		return e;
	}

	public virtual void OnReportingPeriodUpdated(PSContextInfo contextInfo, ReportingPeriodPostUpdateEventArgs e)
	{
	}

	public virtual void OnReportingPeriodUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPeriodPostUpdateEventArgs e)
	{
	}

	public virtual void OnLineClassUpdating(PSContextInfo contextInfo, LineClassPreUpdateEventArgs e)
	{
	}

	public virtual LineClassPreUpdateEventArgs OnLineClassUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LineClassPreUpdateEventArgs e)
	{
		return e;
	}

	public virtual void OnLineClassUpdated(PSContextInfo contextInfo, LineClassPostUpdateEventArgs e)
	{
	}

	public virtual void OnLineClassUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LineClassPostUpdateEventArgs e)
	{
	}

	public virtual void OnStatusReportsDeleting(PSContextInfo contextInfo, StatusReportPreDeleteEventArgs e)
	{
	}

	public virtual StatusReportPreDeleteEventArgs OnStatusReportsDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportPreDeleteEventArgs e)
	{
		return e;
	}

	public virtual void OnStatusReportsDeleted(PSContextInfo contextInfo, StatusReportPostDeleteEventArgs e)
	{
	}

	public virtual void OnStatusReportsDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportPostDeleteEventArgs e)
	{
	}

	public virtual void OnAdSyncERPSynchronizing(PSContextInfo contextInfo, AdSyncERPSynchronizingEventArgs e)
	{
	}

	public virtual AdSyncERPSynchronizingEventArgs OnAdSyncERPSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncERPSynchronizingEventArgs e)
	{
		return e;
	}

	public virtual void OnAdSyncERPSynchronized(PSContextInfo contextInfo, AdSyncERPSynchronizedEventArgs e)
	{
	}

	public virtual void OnAdSyncERPSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncERPSynchronizedEventArgs e)
	{
	}

	public virtual void OnAdSyncGroupSynchronizing(PSContextInfo contextInfo, AdSyncGroupSynchronizingEventArgs e)
	{
	}

	public virtual AdSyncGroupSynchronizingEventArgs OnAdSyncGroupSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupSynchronizingEventArgs e)
	{
		return e;
	}

	public virtual void OnAdSyncGroupSynchronized(PSContextInfo contextInfo, AdSyncGroupSynchronizedEventArgs e)
	{
	}

	public virtual void OnAdSyncGroupSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupSynchronizedEventArgs e)
	{
	}

	public virtual void OnAdSyncGroupsSynchronizing(PSContextInfo contextInfo, AdSyncGroupsSynchronizingEventArgs e)
	{
	}

	public virtual AdSyncGroupsSynchronizingEventArgs OnAdSyncGroupsSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupsSynchronizingEventArgs e)
	{
		return e;
	}

	public virtual void OnAdSyncGroupsSynchronized(PSContextInfo contextInfo, AdSyncGroupsSynchronizedEventArgs e)
	{
	}

	public virtual void OnAdSyncGroupsSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupsSynchronizedEventArgs e)
	{
	}
}
