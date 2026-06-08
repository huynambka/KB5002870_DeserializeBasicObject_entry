using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class ReportingEventReceiver : IReportingEventReceiverRemote
{
	public virtual void OnResourceCapacitiesChanged(PSContextInfo contextInfo, ReportingPostResourceCapacitiesChangedEventArgs e)
	{
	}

	public virtual void OnResourceCapacitiesChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCapacitiesChangedEventArgs e)
	{
	}

	public virtual void OnCustomFieldCreated(PSContextInfo contextInfo, ReportingPostCustomFieldCreatedEventArgs e)
	{
	}

	public virtual void OnCustomFieldCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldCreatedEventArgs e)
	{
	}

	public virtual void OnCustomFieldChanged(PSContextInfo contextInfo, ReportingPostCustomFieldChangedEventArgs e)
	{
	}

	public virtual void OnCustomFieldChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldChangedEventArgs e)
	{
	}

	public virtual void OnCustomFieldDeleted(PSContextInfo contextInfo, ReportingPostCustomFieldDeletedEventArgs e)
	{
	}

	public virtual void OnCustomFieldDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldDeletedEventArgs e)
	{
	}

	public virtual void OnUserViewChanged(PSContextInfo contextInfo, ReportingPostUserViewChangedEventArgs e)
	{
	}

	public virtual void OnUserViewChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostUserViewChangedEventArgs e)
	{
	}

	public virtual void OnFiscalPeriodChanged(PSContextInfo contextInfo, ReportingPostFiscalPeriodChangedEventArgs e)
	{
	}

	public virtual void OnFiscalPeriodChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostFiscalPeriodChangedEventArgs e)
	{
	}

	public virtual void OnFiscalPeriodDeleted(PSContextInfo contextInfo, ReportingPostFiscalPeriodDeletedEventArgs e)
	{
	}

	public virtual void OnFiscalPeriodDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostFiscalPeriodDeletedEventArgs e)
	{
	}

	public virtual void OnLookupTableCreated(PSContextInfo contextInfo, ReportingPostLookupTableCreatedEventArgs e)
	{
	}

	public virtual void OnLookupTableCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableCreatedEventArgs e)
	{
	}

	public virtual void OnLookupTableChanged(PSContextInfo contextInfo, ReportingPostLookupTableChangedEventArgs e)
	{
	}

	public virtual void OnLookupTableChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableChangedEventArgs e)
	{
	}

	public virtual void OnLookupTableDeleted(PSContextInfo contextInfo, ReportingPostLookupTableDeletedEventArgs e)
	{
	}

	public virtual void OnLookupTableDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableDeletedEventArgs e)
	{
	}

	public virtual void OnProjectCreated(PSContextInfo contextInfo, ReportingPostProjectCreatedEventArgs e)
	{
	}

	public virtual void OnProjectCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectCreatedEventArgs e)
	{
	}

	public virtual void OnProjectChanged(PSContextInfo contextInfo, ReportingPostProjectChangedEventArgs e)
	{
	}

	public virtual void OnProjectChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectChangedEventArgs e)
	{
	}

	public virtual void OnProjectDeleted(PSContextInfo contextInfo, ReportingPostProjectDeletedEventArgs e)
	{
	}

	public virtual void OnProjectDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectDeletedEventArgs e)
	{
	}

	public virtual void OnResourceCapacityTimeRangeChanged(PSContextInfo contextInfo, ReportingPostResourceCapacityTimeRangeChangedEventArgs e)
	{
	}

	public virtual void OnResourceCapacityTimeRangeChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCapacityTimeRangeChangedEventArgs e)
	{
	}

	public virtual void OnResourceCreated(PSContextInfo contextInfo, ReportingPostResourceCreatedEventArgs e)
	{
	}

	public virtual void OnResourceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCreatedEventArgs e)
	{
	}

	public virtual void OnResourceChanged(PSContextInfo contextInfo, ReportingPostResourceChangedEventArgs e)
	{
	}

	public virtual void OnResourceChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceChangedEventArgs e)
	{
	}

	public virtual void OnResourceDeleted(PSContextInfo contextInfo, ReportingPostResourceDeletedEventArgs e)
	{
	}

	public virtual void OnResourceDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceDeletedEventArgs e)
	{
	}

	public virtual void OnTimesheetSaved(PSContextInfo contextInfo, ReportingPostTimesheetSavedEventArgs e)
	{
	}

	public virtual void OnTimesheetSavedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetSavedEventArgs e)
	{
	}

	public virtual void OnTimesheetAdjusted(PSContextInfo contextInfo, ReportingPostTimesheetAdjustedEventArgs e)
	{
	}

	public virtual void OnTimesheetAdjustedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetAdjustedEventArgs e)
	{
	}

	public virtual void OnTimesheetDeleted(PSContextInfo contextInfo, ReportingPostTimesheetDeletedEventArgs e)
	{
	}

	public virtual void OnTimesheetDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetDeletedEventArgs e)
	{
	}

	public virtual void OnTimesheetClassChanged(PSContextInfo contextInfo, ReportingPostTimesheetClassChangedEventArgs e)
	{
	}

	public virtual void OnTimesheetClassChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetClassChangedEventArgs e)
	{
	}

	public virtual void OnTimesheetPeriodCreated(PSContextInfo contextInfo, ReportingPostTimesheetPeriodCreatedEventArgs e)
	{
	}

	public virtual void OnTimesheetPeriodCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodCreatedEventArgs e)
	{
	}

	public virtual void OnTimesheetPeriodChanged(PSContextInfo contextInfo, ReportingPostTimesheetPeriodChangedEventArgs e)
	{
	}

	public virtual void OnTimesheetPeriodChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodChangedEventArgs e)
	{
	}

	public virtual void OnTimesheetPeriodDeleted(PSContextInfo contextInfo, ReportingPostTimesheetPeriodDeletedEventArgs e)
	{
	}

	public virtual void OnTimesheetPeriodDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodDeletedEventArgs e)
	{
	}

	public virtual void OnTimesheetStatusChanged(PSContextInfo contextInfo, ReportingPostTimesheetStatusChangedEventArgs e)
	{
	}

	public virtual void OnTimesheetStatusChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetStatusChangedEventArgs e)
	{
	}

	public virtual void OnProjectWorkspaceCreated(PSContextInfo contextInfo, ReportingPostProjectWorkspaceCreatedEventArgs e)
	{
	}

	public virtual void OnProjectWorkspaceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceCreatedEventArgs e)
	{
	}

	public virtual void OnProjectWorkspaceChanged(PSContextInfo contextInfo, ReportingPostProjectWorkspaceChangedEventArgs e)
	{
	}

	public virtual void OnProjectWorkspaceChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceChangedEventArgs e)
	{
	}

	public virtual void OnProjectWorkspaceDeleted(PSContextInfo contextInfo, ReportingPostProjectWorkspaceDeletedEventArgs e)
	{
	}

	public virtual void OnProjectWorkspaceDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceDeletedEventArgs e)
	{
	}

	public virtual void OnTimesheetProjectAggregated(PSContextInfo contextInfo, ReportingPostTimesheetProjectAggregatedEventArgs e)
	{
	}

	public virtual void OnTimesheetProjectAggregatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetProjectAggregatedEventArgs e)
	{
	}

	public virtual void OnWorkflowPhaseUpdated(PSContextInfo contextInfo, ReportingPostWorkflowPhaseChangedEventArgs e)
	{
	}

	public virtual void OnWorkflowPhaseUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowPhaseChangedEventArgs e)
	{
	}

	public virtual void OnWorkflowPhaseDeleted(PSContextInfo contextInfo, ReportingPostWorkflowPhaseChangedEventArgs e)
	{
	}

	public virtual void OnWorkflowPhaseDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowPhaseChangedEventArgs e)
	{
	}

	public virtual void OnWorkflowStageUpdated(PSContextInfo contextInfo, ReportingPostWorkflowStageChangedEventArgs e)
	{
	}

	public virtual void OnWorkflowStageUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowStageChangedEventArgs e)
	{
	}

	public virtual void OnWorkflowStageDeleted(PSContextInfo contextInfo, ReportingPostWorkflowStageChangedEventArgs e)
	{
	}

	public virtual void OnWorkflowStageDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowStageChangedEventArgs e)
	{
	}

	public virtual void OnEnterpriseProjectTypeUpdated(PSContextInfo contextInfo, ReportingPostEnterpriseProjectTypeChangedEventArgs e)
	{
	}

	public virtual void OnEnterpriseProjectTypeUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostEnterpriseProjectTypeChangedEventArgs e)
	{
	}

	public virtual void OnEnterpriseProjectTypeDeleted(PSContextInfo contextInfo, ReportingPostEnterpriseProjectTypeChangedEventArgs e)
	{
	}

	public virtual void OnEnterpriseProjectTypeDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostEnterpriseProjectTypeChangedEventArgs e)
	{
	}

	public virtual void OnProjectWorkflowInformationChanged(PSContextInfo contextInfo, ReportingPostProjectWorkflowInformationChangedEventArgs e)
	{
	}

	public virtual void OnProjectWorkflowInformationChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkflowInformationChangedEventArgs e)
	{
	}

	public virtual void OnProjectSummaryChanged(PSContextInfo contextInfo, ReportingPostProjectChangedEventArgs e)
	{
	}

	public virtual void OnProjectSummaryChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectChangedEventArgs e)
	{
	}

	public virtual void OnCommittedSolutionDecisionChanged(PSContextInfo contextInfo, ReportingPostCommittedSolutionDecisionChangedEventArgs e)
	{
	}

	public virtual void OnCommittedSolutionDecisionChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCommittedSolutionDecisionChangedEventArgs e)
	{
	}
}
