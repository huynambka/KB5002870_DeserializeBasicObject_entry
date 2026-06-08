using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class LookupTableEventManager
{
	public enum LookupTablePostEventMethods
	{
		FireCreated,
		FireDeleted,
		FireUpdated,
		FireCheckedOut,
		FireCheckedIn
	}

	public class StorePostMethodsToFire
	{
		private List<LookupTablePostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private LookupTableEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, LookupTableEventManager em)
		{
			_alPostEventMethods = new List<LookupTablePostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(LookupTablePostEventMethods method, PostEventArgs args)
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

		public LookupTablePostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public LookupTableEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public LookupTablePreEventArgs FireCreating(IPlatformContext context, LookupTablePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: LookupTableCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.LookupTableCreating, "LookupTableCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "LookupTableCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCreated(IPlatformContext context, LookupTablePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: LookupTableCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.LookupTableCreated, "LookupTableCreated");
		}
	}

	public LookupTableDeletePreEventArgs FireDeleting(IPlatformContext context, LookupTableDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: LookupTableDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.LookupTableDeleting, "LookupTableDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "LookupTableDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeleted(IPlatformContext context, LookupTableDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: LookupTableDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.LookupTableDeleted, "LookupTableDeleted");
		}
	}

	public LookupTablePreEventArgs FireUpdating(IPlatformContext context, LookupTablePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: LookupTableUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.LookupTableUpdating, "LookupTableUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "LookupTableUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireUpdated(IPlatformContext context, LookupTablePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: LookupTableUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.LookupTableUpdated, "LookupTableUpdated");
		}
	}

	public LookupTableCheckOutPreEventArgs FireCheckingOut(IPlatformContext context, LookupTableCheckOutPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: LookupTableCheckingOut");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.LookupTableCheckingOut, "LookupTableCheckingOut");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "LookupTableCheckingOut");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCheckedOut(IPlatformContext context, LookupTableCheckOutPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: LookupTableCheckedOut");
			_manager.FireServerSidePostEvent(context, e, PSEventID.LookupTableCheckedOut, "LookupTableCheckedOut");
		}
	}

	public LookupTableCheckInPreEventArgs FireCheckingIn(IPlatformContext context, LookupTableCheckInPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: LookupTableCheckingIn");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.LookupTableCheckingIn, "LookupTableCheckingIn");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "LookupTableCheckingIn");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCheckedIn(IPlatformContext context, LookupTableCheckInPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: LookupTableCheckedIn");
			_manager.FireServerSidePostEvent(context, e, PSEventID.LookupTableCheckedIn, "LookupTableCheckedIn");
		}
	}

	public void FirePostMethodByEnum(LookupTablePostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case LookupTablePostEventMethods.FireCreated:
			FireCreated(context, (LookupTablePostEventArgs)args);
			break;
		case LookupTablePostEventMethods.FireDeleted:
			FireDeleted(context, (LookupTableDeletePostEventArgs)args);
			break;
		case LookupTablePostEventMethods.FireUpdated:
			FireUpdated(context, (LookupTablePostEventArgs)args);
			break;
		case LookupTablePostEventMethods.FireCheckedOut:
			FireCheckedOut(context, (LookupTableCheckOutPostEventArgs)args);
			break;
		case LookupTablePostEventMethods.FireCheckedIn:
			FireCheckedIn(context, (LookupTableCheckInPostEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
