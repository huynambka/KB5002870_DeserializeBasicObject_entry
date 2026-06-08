using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class StatusingEventManager
{
	public enum StatusingPostEventMethods
	{
		FireApplied,
		FireHistoryDeleted,
		FireStatusUpdated,
		FireStatusSubmitted,
		FireAssignmentDeleted,
		FireAssignmentDelegated,
		FireTaskCreated,
		FireAssignmentWorkDataSet,
		FireApprovalsUpdated
	}

	public class StorePostMethodsToFire
	{
		private List<StatusingPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private StatusingEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, StatusingEventManager em)
		{
			_alPostEventMethods = new List<StatusingPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(StatusingPostEventMethods method, PostEventArgs args)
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

		public StatusingPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public StatusingEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public StatusingPreApplyEventArgs FireApplying(IPlatformContext context, StatusingPreApplyEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingApplying");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingApplying, "StatusingApplying");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingApplying");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireApplied(IPlatformContext context, StatusingPostApplyEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingApplied");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingApplied, "StatusingApplied");
		}
	}

	public StatusDeleteHistoryPreEventArgs FireHistoryDeleting(IPlatformContext context, StatusDeleteHistoryPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingHistoryDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingHistoryDeleting, "StatusingHistoryDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingHistoryDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireHistoryDeleted(IPlatformContext context, StatusDeleteHistoryPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingHistoryDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingHistoryDeleted, "StatusingHistoryDeleted");
		}
	}

	public StatusUpdatePreEventArgs FireStatusUpdating(IPlatformContext context, StatusUpdatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingStatusUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingStatusUpdating, "StatusingStatusUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingStatusUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireStatusUpdated(IPlatformContext context, StatusUpdatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingStatusUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingStatusUpdated, "StatusingStatusUpdated");
		}
	}

	public StatusSubmitPreEventArgs FireStatusSubmiting(IPlatformContext context, StatusSubmitPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingStatusSubmiting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingStatusSubmiting, "StatusingStatusSubmiting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingStatusSubmiting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireStatusSubmitted(IPlatformContext context, StatusSubmitPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingStatusSubmitted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingStatusSubmitted, "StatusingStatusSubmitted");
		}
	}

	public StatusDeleteTaskPreEventArgs FireAssignmentDeleting(IPlatformContext context, StatusDeleteTaskPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingAssignmentDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingAssignmentDeleting, "StatusingAssignmentDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingAssignmentDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireAssignmentDeleted(IPlatformContext context, StatusDeleteTaskPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingAssignmentDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingAssignmentDeleted, "StatusingAssignmentDeleted");
		}
	}

	public StatusDelegateTaskPreEventArgs FireAssignmentDelegating(IPlatformContext context, StatusDelegateTaskPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingAssignmentDelegating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingAssignmentDelegating, "StatusingAssignmentDelegating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingAssignmentDelegating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireAssignmentDelegated(IPlatformContext context, StatusDelegateTaskPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingAssignmentDelegated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingAssignmentDelegated, "StatusingAssignmentDelegated");
		}
	}

	public StatusCreateTaskPreEventArgs FireTaskCreating(IPlatformContext context, StatusCreateTaskPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingTaskCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingTaskCreating, "StatusingTaskCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingTaskCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireTaskCreated(IPlatformContext context, StatusCreateTaskPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingTaskCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingTaskCreated, "StatusingTaskCreated");
		}
	}

	public AssignmentWorkDataSetPreEventArgs FireAssignmentWorkDataSetting(IPlatformContext context, AssignmentWorkDataSetPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingAssignmentWorkDataSetting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingAssignmentWorkDataSetting, "StatusingAssignmentWorkDataSetting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingAssignmentWorkDataSetting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireAssignmentWorkDataSet(IPlatformContext context, AssignmentWorkDataSetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingAssignmentWorkDataSet");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingAssignmentWorkDataSet, "StatusingAssignmentWorkDataSet");
		}
	}

	public StatusUpdateApprovalsPreEventArgs FireApprovalsUpdating(IPlatformContext context, StatusUpdateApprovalsPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusingApprovalsUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusingApprovalsUpdating, "StatusingApprovalsUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusingApprovalsUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireApprovalsUpdated(IPlatformContext context, StatusUpdateApprovalsPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusingApprovalsUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusingApprovalsUpdated, "StatusingApprovalsUpdated");
		}
	}

	public void FirePostMethodByEnum(StatusingPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case StatusingPostEventMethods.FireApplied:
			FireApplied(context, (StatusingPostApplyEventArgs)args);
			break;
		case StatusingPostEventMethods.FireHistoryDeleted:
			FireHistoryDeleted(context, (StatusDeleteHistoryPostEventArgs)args);
			break;
		case StatusingPostEventMethods.FireStatusUpdated:
			FireStatusUpdated(context, (StatusUpdatePostEventArgs)args);
			break;
		case StatusingPostEventMethods.FireStatusSubmitted:
			FireStatusSubmitted(context, (StatusSubmitPostEventArgs)args);
			break;
		case StatusingPostEventMethods.FireAssignmentDeleted:
			FireAssignmentDeleted(context, (StatusDeleteTaskPostEventArgs)args);
			break;
		case StatusingPostEventMethods.FireAssignmentDelegated:
			FireAssignmentDelegated(context, (StatusDelegateTaskPostEventArgs)args);
			break;
		case StatusingPostEventMethods.FireTaskCreated:
			FireTaskCreated(context, (StatusCreateTaskPostEventArgs)args);
			break;
		case StatusingPostEventMethods.FireAssignmentWorkDataSet:
			FireAssignmentWorkDataSet(context, (AssignmentWorkDataSetPostEventArgs)args);
			break;
		case StatusingPostEventMethods.FireApprovalsUpdated:
			FireApprovalsUpdated(context, (StatusUpdateApprovalsPostEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
