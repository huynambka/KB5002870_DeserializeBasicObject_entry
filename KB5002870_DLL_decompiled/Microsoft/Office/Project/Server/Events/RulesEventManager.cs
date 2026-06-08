using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class RulesEventManager
{
	public enum RulesPostEventMethods
	{
		FireCreated,
		FireDeleted,
		FireCopied,
		FireProcessed
	}

	public class StorePostMethodsToFire
	{
		private List<RulesPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private RulesEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, RulesEventManager em)
		{
			_alPostEventMethods = new List<RulesPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(RulesPostEventMethods method, PostEventArgs args)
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

		public RulesPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public RulesEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public RulesPreCreateEventArgs FireCreating(IPlatformContext context, RulesPreCreateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: RulesCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.RulesCreating, "RulesCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "RulesCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCreated(IPlatformContext context, RulesPostCreateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: RulesCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.RulesCreated, "RulesCreated");
		}
	}

	public RulesPreDeleteEventArgs FireDeleting(IPlatformContext context, RulesPreDeleteEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: RulesDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.RulesDeleting, "RulesDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "RulesDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeleted(IPlatformContext context, RulesPostDeleteEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: RulesDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.RulesDeleted, "RulesDeleted");
		}
	}

	public RulesPreCopyEventArgs FireCopying(IPlatformContext context, RulesPreCopyEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: RulesCopying");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.RulesCopying, "RulesCopying");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "RulesCopying");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCopied(IPlatformContext context, RulesPostCopyEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: RulesCopied");
			_manager.FireServerSidePostEvent(context, e, PSEventID.RulesCopied, "RulesCopied");
		}
	}

	public RulesPreProcessEventArgs FireProcessing(IPlatformContext context, RulesPreProcessEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: RulesProcessing");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.RulesProcessing, "RulesProcessing");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "RulesProcessing");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireProcessed(IPlatformContext context, RulesPostProcessEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: RulesProcessed");
			_manager.FireServerSidePostEvent(context, e, PSEventID.RulesProcessed, "RulesProcessed");
		}
	}

	public void FirePostMethodByEnum(RulesPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case RulesPostEventMethods.FireCreated:
			FireCreated(context, (RulesPostCreateEventArgs)args);
			break;
		case RulesPostEventMethods.FireDeleted:
			FireDeleted(context, (RulesPostDeleteEventArgs)args);
			break;
		case RulesPostEventMethods.FireCopied:
			FireCopied(context, (RulesPostCopyEventArgs)args);
			break;
		case RulesPostEventMethods.FireProcessed:
			FireProcessed(context, (RulesPostProcessEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
