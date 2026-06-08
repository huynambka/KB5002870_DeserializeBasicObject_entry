using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IAdminEventReceiverRemote
{
	[OperationContract]
	ReportingPeriodPreUpdateEventArgs OnReportingPeriodUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPeriodPreUpdateEventArgs e);

	[OperationContract]
	void OnReportingPeriodUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPeriodPostUpdateEventArgs e);

	[OperationContract]
	LineClassPreUpdateEventArgs OnLineClassUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LineClassPreUpdateEventArgs e);

	[OperationContract]
	void OnLineClassUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LineClassPostUpdateEventArgs e);

	[OperationContract]
	StatusReportPreDeleteEventArgs OnStatusReportsDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportPreDeleteEventArgs e);

	[OperationContract]
	void OnStatusReportsDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportPostDeleteEventArgs e);

	[OperationContract]
	AdSyncERPSynchronizingEventArgs OnAdSyncERPSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncERPSynchronizingEventArgs e);

	[OperationContract]
	void OnAdSyncERPSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncERPSynchronizedEventArgs e);

	[OperationContract]
	AdSyncGroupSynchronizingEventArgs OnAdSyncGroupSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupSynchronizingEventArgs e);

	[OperationContract]
	void OnAdSyncGroupSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupSynchronizedEventArgs e);

	[OperationContract]
	AdSyncGroupsSynchronizingEventArgs OnAdSyncGroupsSynchronizingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupsSynchronizingEventArgs e);

	[OperationContract]
	void OnAdSyncGroupsSynchronizedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AdSyncGroupsSynchronizedEventArgs e);
}
