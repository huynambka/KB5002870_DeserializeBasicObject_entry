using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class ReportingEventManager
{
	public enum ReportingPostEventMethods
	{
		FireResourceCapacitiesChanged,
		FireCustomFieldCreated,
		FireCustomFieldChanged,
		FireCustomFieldDeleted,
		FireUserViewChanged,
		FireFiscalPeriodChanged,
		FireFiscalPeriodDeleted,
		FireLookupTableCreated,
		FireLookupTableChanged,
		FireLookupTableDeleted,
		FireProjectCreated,
		FireProjectChanged,
		FireProjectDeleted,
		FireResourceCapacityTimeRangeChanged,
		FireResourceCreated,
		FireResourceChanged,
		FireResourceDeleted,
		FireTimesheetSaved,
		FireTimesheetAdjusted,
		FireTimesheetDeleted,
		FireTimesheetClassChanged,
		FireTimesheetPeriodCreated,
		FireTimesheetPeriodChanged,
		FireTimesheetPeriodDeleted,
		FireTimesheetStatusChanged,
		FireProjectWorkspaceCreated,
		FireProjectWorkspaceChanged,
		FireProjectWorkspaceDeleted,
		FireTimesheetProjectAggregated,
		FireWorkflowPhaseUpdated,
		FireWorkflowPhaseDeleted,
		FireWorkflowStageUpdated,
		FireWorkflowStageDeleted,
		FireEnterpriseProjectTypeUpdated,
		FireEnterpriseProjectTypeDeleted,
		FireProjectWorkflowInformationChanged,
		FireProjectSummaryChanged,
		FireCommittedSolutionDecisionChanged
	}

	public class StorePostMethodsToFire
	{
		private List<ReportingPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private ReportingEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, ReportingEventManager em)
		{
			_alPostEventMethods = new List<ReportingPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(ReportingPostEventMethods method, PostEventArgs args)
		{
			_alPostEventMethods.Add(method);
			_alArgs.Add(args);
		}

		public void FireAllStoredPostMethods()
		{
			for (int i = 0; i < _alPostEventMethods.Count; i++)
			{
				_em.FirePostMethodByEnum(_alPostEventMethods[i], _context, _alArgs[i]);
			}
		}

		public ReportingPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public ReportingEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public void FireResourceCapacitiesChanged(IPlatformContext context, ReportingPostResourceCapacitiesChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingResourceCapacitiesChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingResourceCapacitiesChanged, "ReportingResourceCapacitiesChanged");
		}
	}

	public void FireCustomFieldCreated(IPlatformContext context, ReportingPostCustomFieldCreatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingCustomFieldCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingCustomFieldCreated, "ReportingCustomFieldCreated");
		}
	}

	public void FireCustomFieldChanged(IPlatformContext context, ReportingPostCustomFieldChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingCustomFieldChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingCustomFieldChanged, "ReportingCustomFieldChanged");
		}
	}

	public void FireCustomFieldDeleted(IPlatformContext context, ReportingPostCustomFieldDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingCustomFieldDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingCustomFieldDeleted, "ReportingCustomFieldDeleted");
		}
	}

	public void FireUserViewChanged(IPlatformContext context, ReportingPostUserViewChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingUserViewChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingUserViewChanged, "ReportingUserViewChanged");
		}
	}

	public void FireFiscalPeriodChanged(IPlatformContext context, ReportingPostFiscalPeriodChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingFiscalPeriodChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingFiscalPeriodChanged, "ReportingFiscalPeriodChanged");
		}
	}

	public void FireFiscalPeriodDeleted(IPlatformContext context, ReportingPostFiscalPeriodDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingFiscalPeriodDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingFiscalPeriodDeleted, "ReportingFiscalPeriodDeleted");
		}
	}

	public void FireLookupTableCreated(IPlatformContext context, ReportingPostLookupTableCreatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingLookupTableCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingLookupTableCreated, "ReportingLookupTableCreated");
		}
	}

	public void FireLookupTableChanged(IPlatformContext context, ReportingPostLookupTableChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingLookupTableChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingLookupTableChanged, "ReportingLookupTableChanged");
		}
	}

	public void FireLookupTableDeleted(IPlatformContext context, ReportingPostLookupTableDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingLookupTableDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingLookupTableDeleted, "ReportingLookupTableDeleted");
		}
	}

	public void FireProjectCreated(IPlatformContext context, ReportingPostProjectCreatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingProjectCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingProjectCreated, "ReportingProjectCreated");
		}
	}

	public void FireProjectChanged(IPlatformContext context, ReportingPostProjectChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingProjectChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingProjectChanged, "ReportingProjectChanged");
		}
	}

	public void FireProjectDeleted(IPlatformContext context, ReportingPostProjectDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingProjectDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingProjectDeleted, "ReportingProjectDeleted");
		}
	}

	public void FireResourceCapacityTimeRangeChanged(IPlatformContext context, ReportingPostResourceCapacityTimeRangeChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingResourceCapacityTimeRangeChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingResourceCapacityTimeRangeChanged, "ReportingResourceCapacityTimeRangeChanged");
		}
	}

	public void FireResourceCreated(IPlatformContext context, ReportingPostResourceCreatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingResourceCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingResourceCreated, "ReportingResourceCreated");
		}
	}

	public void FireResourceChanged(IPlatformContext context, ReportingPostResourceChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingResourceChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingResourceChanged, "ReportingResourceChanged");
		}
	}

	public void FireResourceDeleted(IPlatformContext context, ReportingPostResourceDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingResourceDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingResourceDeleted, "ReportingResourceDeleted");
		}
	}

	public void FireTimesheetSaved(IPlatformContext context, ReportingPostTimesheetSavedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetSaved");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetSaved, "ReportingTimesheetSaved");
		}
	}

	public void FireTimesheetAdjusted(IPlatformContext context, ReportingPostTimesheetAdjustedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetAdjusted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetAdjusted, "ReportingTimesheetAdjusted");
		}
	}

	public void FireTimesheetDeleted(IPlatformContext context, ReportingPostTimesheetDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetDeleted, "ReportingTimesheetDeleted");
		}
	}

	public void FireTimesheetClassChanged(IPlatformContext context, ReportingPostTimesheetClassChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetClassChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetClassChanged, "ReportingTimesheetClassChanged");
		}
	}

	public void FireTimesheetPeriodCreated(IPlatformContext context, ReportingPostTimesheetPeriodCreatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetPeriodCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetPeriodCreated, "ReportingTimesheetPeriodCreated");
		}
	}

	public void FireTimesheetPeriodChanged(IPlatformContext context, ReportingPostTimesheetPeriodChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetPeriodChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetPeriodChanged, "ReportingTimesheetPeriodChanged");
		}
	}

	public void FireTimesheetPeriodDeleted(IPlatformContext context, ReportingPostTimesheetPeriodDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetPeriodDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetPeriodDeleted, "ReportingTimesheetPeriodDeleted");
		}
	}

	public void FireTimesheetStatusChanged(IPlatformContext context, ReportingPostTimesheetStatusChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetStatusChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetStatusChanged, "ReportingTimesheetStatusChanged");
		}
	}

	public void FireProjectWorkspaceCreated(IPlatformContext context, ReportingPostProjectWorkspaceCreatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingProjectWorkspaceCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingProjectWorkspaceCreated, "ReportingProjectWorkspaceCreated");
		}
	}

	public void FireProjectWorkspaceChanged(IPlatformContext context, ReportingPostProjectWorkspaceChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingProjectWorkspaceChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingProjectWorkspaceChanged, "ReportingProjectWorkspaceChanged");
		}
	}

	public void FireProjectWorkspaceDeleted(IPlatformContext context, ReportingPostProjectWorkspaceDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingProjectWorkspaceDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingProjectWorkspaceDeleted, "ReportingProjectWorkspaceDeleted");
		}
	}

	public void FireTimesheetProjectAggregated(IPlatformContext context, ReportingPostTimesheetProjectAggregatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingTimesheetProjectAggregated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingTimesheetProjectAggregated, "ReportingTimesheetProjectAggregated");
		}
	}

	public void FireWorkflowPhaseUpdated(IPlatformContext context, ReportingPostWorkflowPhaseChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingWorkflowPhaseUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingWorkflowPhaseUpdated, "ReportingWorkflowPhaseUpdated");
		}
	}

	public void FireWorkflowPhaseDeleted(IPlatformContext context, ReportingPostWorkflowPhaseChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingWorkflowPhaseDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingWorkflowPhaseDeleted, "ReportingWorkflowPhaseDeleted");
		}
	}

	public void FireWorkflowStageUpdated(IPlatformContext context, ReportingPostWorkflowStageChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingWorkflowStageUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingWorkflowStageUpdated, "ReportingWorkflowStageUpdated");
		}
	}

	public void FireWorkflowStageDeleted(IPlatformContext context, ReportingPostWorkflowStageChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingWorkflowStageDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingWorkflowStageDeleted, "ReportingWorkflowStageDeleted");
		}
	}

	public void FireEnterpriseProjectTypeUpdated(IPlatformContext context, ReportingPostEnterpriseProjectTypeChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingEnterpriseProjectTypeUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingEnterpriseProjectTypeUpdated, "ReportingEnterpriseProjectTypeUpdated");
		}
	}

	public void FireEnterpriseProjectTypeDeleted(IPlatformContext context, ReportingPostEnterpriseProjectTypeChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingEnterpriseProjectTypeDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingEnterpriseProjectTypeDeleted, "ReportingEnterpriseProjectTypeDeleted");
		}
	}

	public void FireProjectWorkflowInformationChanged(IPlatformContext context, ReportingPostProjectWorkflowInformationChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingProjectWorkflowInformationChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingProjectWorkflowInformationChanged, "ReportingProjectWorkflowInformationChanged");
		}
	}

	public void FireProjectSummaryChanged(IPlatformContext context, ReportingPostProjectChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingProjectSummaryChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingProjectSummaryChanged, "ReportingProjectSummaryChanged");
		}
	}

	public void FireCommittedSolutionDecisionChanged(IPlatformContext context, ReportingPostCommittedSolutionDecisionChangedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ReportingCommittedSolutionDecisionChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ReportingCommittedSolutionDecisionChanged, "ReportingCommittedSolutionDecisionChanged");
		}
	}

	public void FirePostMethodByEnum(ReportingPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case ReportingPostEventMethods.FireResourceCapacitiesChanged:
			FireResourceCapacitiesChanged(context, (ReportingPostResourceCapacitiesChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireCustomFieldCreated:
			FireCustomFieldCreated(context, (ReportingPostCustomFieldCreatedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireCustomFieldChanged:
			FireCustomFieldChanged(context, (ReportingPostCustomFieldChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireCustomFieldDeleted:
			FireCustomFieldDeleted(context, (ReportingPostCustomFieldDeletedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireUserViewChanged:
			FireUserViewChanged(context, (ReportingPostUserViewChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireFiscalPeriodChanged:
			FireFiscalPeriodChanged(context, (ReportingPostFiscalPeriodChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireFiscalPeriodDeleted:
			FireFiscalPeriodDeleted(context, (ReportingPostFiscalPeriodDeletedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireLookupTableCreated:
			FireLookupTableCreated(context, (ReportingPostLookupTableCreatedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireLookupTableChanged:
			FireLookupTableChanged(context, (ReportingPostLookupTableChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireLookupTableDeleted:
			FireLookupTableDeleted(context, (ReportingPostLookupTableDeletedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireProjectCreated:
			FireProjectCreated(context, (ReportingPostProjectCreatedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireProjectChanged:
			FireProjectChanged(context, (ReportingPostProjectChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireProjectDeleted:
			FireProjectDeleted(context, (ReportingPostProjectDeletedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireResourceCapacityTimeRangeChanged:
			FireResourceCapacityTimeRangeChanged(context, (ReportingPostResourceCapacityTimeRangeChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireResourceCreated:
			FireResourceCreated(context, (ReportingPostResourceCreatedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireResourceChanged:
			FireResourceChanged(context, (ReportingPostResourceChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireResourceDeleted:
			FireResourceDeleted(context, (ReportingPostResourceDeletedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetSaved:
			FireTimesheetSaved(context, (ReportingPostTimesheetSavedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetAdjusted:
			FireTimesheetAdjusted(context, (ReportingPostTimesheetAdjustedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetDeleted:
			FireTimesheetDeleted(context, (ReportingPostTimesheetDeletedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetClassChanged:
			FireTimesheetClassChanged(context, (ReportingPostTimesheetClassChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetPeriodCreated:
			FireTimesheetPeriodCreated(context, (ReportingPostTimesheetPeriodCreatedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetPeriodChanged:
			FireTimesheetPeriodChanged(context, (ReportingPostTimesheetPeriodChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetPeriodDeleted:
			FireTimesheetPeriodDeleted(context, (ReportingPostTimesheetPeriodDeletedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetStatusChanged:
			FireTimesheetStatusChanged(context, (ReportingPostTimesheetStatusChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireProjectWorkspaceCreated:
			FireProjectWorkspaceCreated(context, (ReportingPostProjectWorkspaceCreatedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireProjectWorkspaceChanged:
			FireProjectWorkspaceChanged(context, (ReportingPostProjectWorkspaceChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireProjectWorkspaceDeleted:
			FireProjectWorkspaceDeleted(context, (ReportingPostProjectWorkspaceDeletedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireTimesheetProjectAggregated:
			FireTimesheetProjectAggregated(context, (ReportingPostTimesheetProjectAggregatedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireWorkflowPhaseUpdated:
			FireWorkflowPhaseUpdated(context, (ReportingPostWorkflowPhaseChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireWorkflowPhaseDeleted:
			FireWorkflowPhaseDeleted(context, (ReportingPostWorkflowPhaseChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireWorkflowStageUpdated:
			FireWorkflowStageUpdated(context, (ReportingPostWorkflowStageChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireWorkflowStageDeleted:
			FireWorkflowStageDeleted(context, (ReportingPostWorkflowStageChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireEnterpriseProjectTypeUpdated:
			FireEnterpriseProjectTypeUpdated(context, (ReportingPostEnterpriseProjectTypeChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireEnterpriseProjectTypeDeleted:
			FireEnterpriseProjectTypeDeleted(context, (ReportingPostEnterpriseProjectTypeChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireProjectWorkflowInformationChanged:
			FireProjectWorkflowInformationChanged(context, (ReportingPostProjectWorkflowInformationChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireProjectSummaryChanged:
			FireProjectSummaryChanged(context, (ReportingPostProjectChangedEventArgs)args);
			break;
		case ReportingPostEventMethods.FireCommittedSolutionDecisionChanged:
			FireCommittedSolutionDecisionChanged(context, (ReportingPostCommittedSolutionDecisionChangedEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
