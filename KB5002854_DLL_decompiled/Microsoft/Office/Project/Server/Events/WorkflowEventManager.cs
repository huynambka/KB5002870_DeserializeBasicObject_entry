using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class WorkflowEventManager
{
	public enum WorkflowPostEventMethods
	{
		FireProjectTypeChanged,
		FireStageEntered,
		FireStarted,
		FireCompleted
	}

	public class StorePostMethodsToFire
	{
		private List<WorkflowPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private WorkflowEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, WorkflowEventManager em)
		{
			_alPostEventMethods = new List<WorkflowPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(WorkflowPostEventMethods method, PostEventArgs args)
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

		public WorkflowPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public WorkflowEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public WorkflowRunningEventArgs FireRunning(IPlatformContext context, WorkflowRunningEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: WorkflowRunning");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.WorkflowRunning, "WorkflowRunning");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "WorkflowRunning");
			}
			e.Cancel = true;
		}
		return e;
	}

	public ProjectTypeChangingEventArgs FireProjectTypeChanging(IPlatformContext context, ProjectTypeChangingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: WorkflowProjectTypeChanging");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.WorkflowProjectTypeChanging, "WorkflowProjectTypeChanging");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "WorkflowProjectTypeChanging");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireProjectTypeChanged(IPlatformContext context, ProjectTypeChangedPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: WorkflowProjectTypeChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.WorkflowProjectTypeChanged, "WorkflowProjectTypeChanged");
		}
	}

	public void FireStageEntered(IPlatformContext context, StageEnteredPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: WorkflowStageEntered");
			_manager.FireServerSidePostEvent(context, e, PSEventID.WorkflowStageEntered, "WorkflowStageEntered");
		}
	}

	public void FireStarted(IPlatformContext context, StartedPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: WorkflowStarted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.WorkflowStarted, "WorkflowStarted");
		}
	}

	public void FireCompleted(IPlatformContext context, CompletedPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: WorkflowCompleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.WorkflowCompleted, "WorkflowCompleted");
		}
	}

	public void FirePostMethodByEnum(WorkflowPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case WorkflowPostEventMethods.FireProjectTypeChanged:
			FireProjectTypeChanged(context, (ProjectTypeChangedPostEventArgs)args);
			break;
		case WorkflowPostEventMethods.FireStageEntered:
			FireStageEntered(context, (StageEnteredPostEventArgs)args);
			break;
		case WorkflowPostEventMethods.FireStarted:
			FireStarted(context, (StartedPostEventArgs)args);
			break;
		case WorkflowPostEventMethods.FireCompleted:
			FireCompleted(context, (CompletedPostEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
