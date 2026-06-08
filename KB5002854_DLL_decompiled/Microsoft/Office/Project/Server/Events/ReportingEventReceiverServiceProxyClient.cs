using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class ReportingEventReceiverServiceProxyClient : ClientBase<IReportingEventReceiverRemote>, IReportingEventReceiverRemote
{
	public ReportingEventReceiverServiceProxyClient()
	{
	}

	public ReportingEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ReportingEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ReportingEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ReportingEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public void OnResourceCapacitiesChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCapacitiesChangedEventArgs e)
	{
		base.Channel.OnResourceCapacitiesChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCustomFieldCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldCreatedEventArgs e)
	{
		base.Channel.OnCustomFieldCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCustomFieldChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldChangedEventArgs e)
	{
		base.Channel.OnCustomFieldChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCustomFieldDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCustomFieldDeletedEventArgs e)
	{
		base.Channel.OnCustomFieldDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnUserViewChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostUserViewChangedEventArgs e)
	{
		base.Channel.OnUserViewChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnFiscalPeriodChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostFiscalPeriodChangedEventArgs e)
	{
		base.Channel.OnFiscalPeriodChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnFiscalPeriodDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostFiscalPeriodDeletedEventArgs e)
	{
		base.Channel.OnFiscalPeriodDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnLookupTableCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableCreatedEventArgs e)
	{
		base.Channel.OnLookupTableCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnLookupTableChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableChangedEventArgs e)
	{
		base.Channel.OnLookupTableChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnLookupTableDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostLookupTableDeletedEventArgs e)
	{
		base.Channel.OnLookupTableDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectCreatedEventArgs e)
	{
		base.Channel.OnProjectCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectChangedEventArgs e)
	{
		base.Channel.OnProjectChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectDeletedEventArgs e)
	{
		base.Channel.OnProjectDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnResourceCapacityTimeRangeChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCapacityTimeRangeChangedEventArgs e)
	{
		base.Channel.OnResourceCapacityTimeRangeChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnResourceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceCreatedEventArgs e)
	{
		base.Channel.OnResourceCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnResourceChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceChangedEventArgs e)
	{
		base.Channel.OnResourceChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnResourceDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostResourceDeletedEventArgs e)
	{
		base.Channel.OnResourceDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetSavedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetSavedEventArgs e)
	{
		base.Channel.OnTimesheetSavedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetAdjustedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetAdjustedEventArgs e)
	{
		base.Channel.OnTimesheetAdjustedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetDeletedEventArgs e)
	{
		base.Channel.OnTimesheetDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetClassChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetClassChangedEventArgs e)
	{
		base.Channel.OnTimesheetClassChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetPeriodCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodCreatedEventArgs e)
	{
		base.Channel.OnTimesheetPeriodCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetPeriodChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodChangedEventArgs e)
	{
		base.Channel.OnTimesheetPeriodChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetPeriodDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetPeriodDeletedEventArgs e)
	{
		base.Channel.OnTimesheetPeriodDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetStatusChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetStatusChangedEventArgs e)
	{
		base.Channel.OnTimesheetStatusChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectWorkspaceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceCreatedEventArgs e)
	{
		base.Channel.OnProjectWorkspaceCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectWorkspaceChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceChangedEventArgs e)
	{
		base.Channel.OnProjectWorkspaceChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectWorkspaceDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkspaceDeletedEventArgs e)
	{
		base.Channel.OnProjectWorkspaceDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTimesheetProjectAggregatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostTimesheetProjectAggregatedEventArgs e)
	{
		base.Channel.OnTimesheetProjectAggregatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnWorkflowPhaseUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowPhaseChangedEventArgs e)
	{
		base.Channel.OnWorkflowPhaseUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnWorkflowPhaseDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowPhaseChangedEventArgs e)
	{
		base.Channel.OnWorkflowPhaseDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnWorkflowStageUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowStageChangedEventArgs e)
	{
		base.Channel.OnWorkflowStageUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnWorkflowStageDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostWorkflowStageChangedEventArgs e)
	{
		base.Channel.OnWorkflowStageDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnEnterpriseProjectTypeUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostEnterpriseProjectTypeChangedEventArgs e)
	{
		base.Channel.OnEnterpriseProjectTypeUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnEnterpriseProjectTypeDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostEnterpriseProjectTypeChangedEventArgs e)
	{
		base.Channel.OnEnterpriseProjectTypeDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectWorkflowInformationChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectWorkflowInformationChangedEventArgs e)
	{
		base.Channel.OnProjectWorkflowInformationChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnProjectSummaryChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostProjectChangedEventArgs e)
	{
		base.Channel.OnProjectSummaryChangedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCommittedSolutionDecisionChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ReportingPostCommittedSolutionDecisionChangedEventArgs e)
	{
		base.Channel.OnCommittedSolutionDecisionChangedRemote(contextInfo, eventHandlerUid, e);
	}
}
