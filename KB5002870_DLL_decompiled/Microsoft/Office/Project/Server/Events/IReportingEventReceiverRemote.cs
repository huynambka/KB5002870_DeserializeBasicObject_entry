using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IReportingEventReceiverRemote
{
	[OperationContract]
	void OnResourceCapacitiesChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCapacitiesChangedEventArgs e);

	[OperationContract]
	void OnCustomFieldCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldCreatedEventArgs e);

	[OperationContract]
	void OnCustomFieldChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldChangedEventArgs e);

	[OperationContract]
	void OnCustomFieldDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldDeletedEventArgs e);

	[OperationContract]
	void OnUserViewChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostUserViewChangedEventArgs e);

	[OperationContract]
	void OnFiscalPeriodChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostFiscalPeriodChangedEventArgs e);

	[OperationContract]
	void OnFiscalPeriodDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostFiscalPeriodDeletedEventArgs e);

	[OperationContract]
	void OnLookupTableCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableCreatedEventArgs e);

	[OperationContract]
	void OnLookupTableChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableChangedEventArgs e);

	[OperationContract]
	void OnLookupTableDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableDeletedEventArgs e);

	[OperationContract]
	void OnProjectCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectCreatedEventArgs e);

	[OperationContract]
	void OnProjectChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectChangedEventArgs e);

	[OperationContract]
	void OnProjectDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectDeletedEventArgs e);

	[OperationContract]
	void OnResourceCapacityTimeRangeChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCapacityTimeRangeChangedEventArgs e);

	[OperationContract]
	void OnResourceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCreatedEventArgs e);

	[OperationContract]
	void OnResourceChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceChangedEventArgs e);

	[OperationContract]
	void OnResourceDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceDeletedEventArgs e);

	[OperationContract]
	void OnTimesheetSavedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetSavedEventArgs e);

	[OperationContract]
	void OnTimesheetAdjustedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetAdjustedEventArgs e);

	[OperationContract]
	void OnTimesheetDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetDeletedEventArgs e);

	[OperationContract]
	void OnTimesheetClassChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetClassChangedEventArgs e);

	[OperationContract]
	void OnTimesheetPeriodCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodCreatedEventArgs e);

	[OperationContract]
	void OnTimesheetPeriodChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodChangedEventArgs e);

	[OperationContract]
	void OnTimesheetPeriodDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodDeletedEventArgs e);

	[OperationContract]
	void OnTimesheetStatusChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetStatusChangedEventArgs e);

	[OperationContract]
	void OnProjectWorkspaceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceCreatedEventArgs e);

	[OperationContract]
	void OnProjectWorkspaceChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceChangedEventArgs e);

	[OperationContract]
	void OnProjectWorkspaceDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceDeletedEventArgs e);

	[OperationContract]
	void OnTimesheetProjectAggregatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetProjectAggregatedEventArgs e);

	[OperationContract]
	void OnWorkflowPhaseUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowPhaseChangedEventArgs e);

	[OperationContract]
	void OnWorkflowPhaseDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowPhaseChangedEventArgs e);

	[OperationContract]
	void OnWorkflowStageUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowStageChangedEventArgs e);

	[OperationContract]
	void OnWorkflowStageDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowStageChangedEventArgs e);

	[OperationContract]
	void OnEnterpriseProjectTypeUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostEnterpriseProjectTypeChangedEventArgs e);

	[OperationContract]
	void OnEnterpriseProjectTypeDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostEnterpriseProjectTypeChangedEventArgs e);

	[OperationContract]
	void OnProjectWorkflowInformationChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkflowInformationChangedEventArgs e);

	[OperationContract]
	void OnProjectSummaryChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectChangedEventArgs e);

	[OperationContract]
	void OnCommittedSolutionDecisionChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCommittedSolutionDecisionChangedEventArgs e);
}
