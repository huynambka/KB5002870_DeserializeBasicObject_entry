using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class TimesheetEventManager
{
	public enum TimesheetPostEventMethods
	{
		FireCreated,
		FireDeleted,
		FireUpdated,
		FireSubmitted,
		FireRecalled,
		FireReviewed,
		FireLineApproved
	}

	public class StorePostMethodsToFire
	{
		private List<TimesheetPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private TimesheetEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, TimesheetEventManager em)
		{
			_alPostEventMethods = new List<TimesheetPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(TimesheetPostEventMethods method, PostEventArgs args)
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

		public TimesheetPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public TimesheetEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public TimesheetPreCreateEventArgs FireCreating(IPlatformContext context, TimesheetPreCreateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: TimesheetCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.TimesheetCreating, "TimesheetCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "TimesheetCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCreated(IPlatformContext context, TimesheetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: TimesheetCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.TimesheetCreated, "TimesheetCreated");
		}
	}

	public TimesheetPreDeleteEventArgs FireDeleting(IPlatformContext context, TimesheetPreDeleteEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: TimesheetDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.TimesheetDeleting, "TimesheetDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "TimesheetDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeleted(IPlatformContext context, TimesheetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: TimesheetDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.TimesheetDeleted, "TimesheetDeleted");
		}
	}

	public TimesheetPreUpdateEventArgs FireUpdating(IPlatformContext context, TimesheetPreUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: TimesheetUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.TimesheetUpdating, "TimesheetUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "TimesheetUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireUpdated(IPlatformContext context, TimesheetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: TimesheetUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.TimesheetUpdated, "TimesheetUpdated");
		}
	}

	public TimesheetPreSubmitEventArgs FireSubmitting(IPlatformContext context, TimesheetPreSubmitEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: TimesheetSubmitting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.TimesheetSubmitting, "TimesheetSubmitting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "TimesheetSubmitting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireSubmitted(IPlatformContext context, TimesheetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: TimesheetSubmitted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.TimesheetSubmitted, "TimesheetSubmitted");
		}
	}

	public TimesheetPreRecallEventArgs FireRecalling(IPlatformContext context, TimesheetPreRecallEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: TimesheetRecalling");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.TimesheetRecalling, "TimesheetRecalling");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "TimesheetRecalling");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireRecalled(IPlatformContext context, TimesheetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: TimesheetRecalled");
			_manager.FireServerSidePostEvent(context, e, PSEventID.TimesheetRecalled, "TimesheetRecalled");
		}
	}

	public TimesheetPreReviewEventArgs FireReviewing(IPlatformContext context, TimesheetPreReviewEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: TimesheetReviewing");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.TimesheetReviewing, "TimesheetReviewing");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "TimesheetReviewing");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireReviewed(IPlatformContext context, TimesheetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: TimesheetReviewed");
			_manager.FireServerSidePostEvent(context, e, PSEventID.TimesheetReviewed, "TimesheetReviewed");
		}
	}

	public TimesheetLinePreApproveEventArgs FireLineApproving(IPlatformContext context, TimesheetLinePreApproveEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: TimesheetLineApproving");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.TimesheetLineApproving, "TimesheetLineApproving");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "TimesheetLineApproving");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireLineApproved(IPlatformContext context, TimesheetLinePostApproveEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: TimesheetLineApproved");
			_manager.FireServerSidePostEvent(context, e, PSEventID.TimesheetLineApproved, "TimesheetLineApproved");
		}
	}

	public void FirePostMethodByEnum(TimesheetPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case TimesheetPostEventMethods.FireCreated:
			FireCreated(context, (TimesheetPostEventArgs)args);
			break;
		case TimesheetPostEventMethods.FireDeleted:
			FireDeleted(context, (TimesheetPostEventArgs)args);
			break;
		case TimesheetPostEventMethods.FireUpdated:
			FireUpdated(context, (TimesheetPostEventArgs)args);
			break;
		case TimesheetPostEventMethods.FireSubmitted:
			FireSubmitted(context, (TimesheetPostEventArgs)args);
			break;
		case TimesheetPostEventMethods.FireRecalled:
			FireRecalled(context, (TimesheetPostEventArgs)args);
			break;
		case TimesheetPostEventMethods.FireReviewed:
			FireReviewed(context, (TimesheetPostEventArgs)args);
			break;
		case TimesheetPostEventMethods.FireLineApproved:
			FireLineApproved(context, (TimesheetLinePostApproveEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
