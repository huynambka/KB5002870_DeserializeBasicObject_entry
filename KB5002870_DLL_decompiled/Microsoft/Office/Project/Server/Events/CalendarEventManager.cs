using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class CalendarEventManager
{
	public enum CalendarPostEventMethods
	{
		FireCreated,
		FireDeleted,
		FireChanged,
		FireCheckedOut,
		FireCheckedIn
	}

	public class StorePostMethodsToFire
	{
		private List<CalendarPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private CalendarEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, CalendarEventManager em)
		{
			_alPostEventMethods = new List<CalendarPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(CalendarPostEventMethods method, PostEventArgs args)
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

		public CalendarPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public CalendarEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public CalendarPreEventArgs FireCreating(IPlatformContext context, CalendarPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CalendarCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CalendarCreating, "CalendarCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CalendarCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCreated(IPlatformContext context, CalendarPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CalendarCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CalendarCreated, "CalendarCreated");
		}
	}

	public CalendarDeletePreEventArgs FireDeleting(IPlatformContext context, CalendarDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CalendarDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CalendarDeleting, "CalendarDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CalendarDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeleted(IPlatformContext context, CalendarDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CalendarDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CalendarDeleted, "CalendarDeleted");
		}
	}

	public CalendarPreEventArgs FireChanging(IPlatformContext context, CalendarPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CalendarChanging");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CalendarChanging, "CalendarChanging");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CalendarChanging");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireChanged(IPlatformContext context, CalendarPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CalendarChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CalendarChanged, "CalendarChanged");
		}
	}

	public CalendarCheckOutPreEventArgs FireCheckingOut(IPlatformContext context, CalendarCheckOutPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CalendarCheckingOut");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CalendarCheckingOut, "CalendarCheckingOut");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CalendarCheckingOut");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCheckedOut(IPlatformContext context, CalendarCheckOutPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CalendarCheckedOut");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CalendarCheckedOut, "CalendarCheckedOut");
		}
	}

	public CalendarCheckInPreEventArgs FireCheckingIn(IPlatformContext context, CalendarCheckInPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CalendarCheckingIn");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CalendarCheckingIn, "CalendarCheckingIn");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CalendarCheckingIn");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCheckedIn(IPlatformContext context, CalendarCheckInPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CalendarCheckedIn");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CalendarCheckedIn, "CalendarCheckedIn");
		}
	}

	public void FirePostMethodByEnum(CalendarPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case CalendarPostEventMethods.FireCreated:
			FireCreated(context, (CalendarPostEventArgs)args);
			break;
		case CalendarPostEventMethods.FireDeleted:
			FireDeleted(context, (CalendarDeletePostEventArgs)args);
			break;
		case CalendarPostEventMethods.FireChanged:
			FireChanged(context, (CalendarPostEventArgs)args);
			break;
		case CalendarPostEventMethods.FireCheckedOut:
			FireCheckedOut(context, (CalendarCheckOutPostEventArgs)args);
			break;
		case CalendarPostEventMethods.FireCheckedIn:
			FireCheckedIn(context, (CalendarCheckInPostEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
