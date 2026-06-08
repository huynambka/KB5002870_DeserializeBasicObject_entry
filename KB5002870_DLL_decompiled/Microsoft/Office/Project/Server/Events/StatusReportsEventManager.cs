using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class StatusReportsEventManager
{
	public enum StatusReportsPostEventMethods
	{
		FireRequestCreated,
		FireRequestUpdated,
		FireResponseCreated,
		FireResponseUpdated
	}

	public class StorePostMethodsToFire
	{
		private List<StatusReportsPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private StatusReportsEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, StatusReportsEventManager em)
		{
			_alPostEventMethods = new List<StatusReportsPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(StatusReportsPostEventMethods method, PostEventArgs args)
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

		public StatusReportsPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public StatusReportsEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public StatusReportsPreRequestCreateEventArgs FireRequestCreating(IPlatformContext context, StatusReportsPreRequestCreateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusReportsRequestCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusReportsRequestCreating, "StatusReportsRequestCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusReportsRequestCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireRequestCreated(IPlatformContext context, StatusReportsPostRequestCreateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusReportsRequestCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusReportsRequestCreated, "StatusReportsRequestCreated");
		}
	}

	public StatusReportsPreRequestUpdateEventArgs FireRequestUpdating(IPlatformContext context, StatusReportsPreRequestUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusReportsRequestUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusReportsRequestUpdating, "StatusReportsRequestUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusReportsRequestUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireRequestUpdated(IPlatformContext context, StatusReportsPostRequestUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusReportsRequestUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusReportsRequestUpdated, "StatusReportsRequestUpdated");
		}
	}

	public StatusReportsPreResponseCreateEventArgs FireResponseCreating(IPlatformContext context, StatusReportsPreResponseCreateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusReportsResponseCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusReportsResponseCreating, "StatusReportsResponseCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusReportsResponseCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireResponseCreated(IPlatformContext context, StatusReportsPostResponseCreateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusReportsResponseCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusReportsResponseCreated, "StatusReportsResponseCreated");
		}
	}

	public StatusReportsPreResponseUpdateEventArgs FireResponseUpdating(IPlatformContext context, StatusReportsPreResponseUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: StatusReportsResponseUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.StatusReportsResponseUpdating, "StatusReportsResponseUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "StatusReportsResponseUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireResponseUpdated(IPlatformContext context, StatusReportsPostResponseUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: StatusReportsResponseUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.StatusReportsResponseUpdated, "StatusReportsResponseUpdated");
		}
	}

	public void FirePostMethodByEnum(StatusReportsPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case StatusReportsPostEventMethods.FireRequestCreated:
			FireRequestCreated(context, (StatusReportsPostRequestCreateEventArgs)args);
			break;
		case StatusReportsPostEventMethods.FireRequestUpdated:
			FireRequestUpdated(context, (StatusReportsPostRequestUpdateEventArgs)args);
			break;
		case StatusReportsPostEventMethods.FireResponseCreated:
			FireResponseCreated(context, (StatusReportsPostResponseCreateEventArgs)args);
			break;
		case StatusReportsPostEventMethods.FireResponseUpdated:
			FireResponseUpdated(context, (StatusReportsPostResponseUpdateEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
