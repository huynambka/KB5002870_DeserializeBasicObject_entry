using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class OptimizerEventManager
{
	public enum OptimizerPostEventMethods
	{
		FireOptimizerSolutionCommitted,
		FirePlannerSolutionCommitted
	}

	public class StorePostMethodsToFire
	{
		private List<OptimizerPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private OptimizerEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, OptimizerEventManager em)
		{
			_alPostEventMethods = new List<OptimizerPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(OptimizerPostEventMethods method, PostEventArgs args)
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

		public OptimizerPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public OptimizerEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public void FireOptimizerSolutionCommitted(IPlatformContext context, OptimizerSolutionCommittedArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: OptimizerOptimizerSolutionCommitted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.OptimizerOptimizerSolutionCommitted, "OptimizerOptimizerSolutionCommitted");
		}
	}

	public void FirePlannerSolutionCommitted(IPlatformContext context, OptimizerSolutionCommittedArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: OptimizerPlannerSolutionCommitted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.OptimizerPlannerSolutionCommitted, "OptimizerPlannerSolutionCommitted");
		}
	}

	public void FirePostMethodByEnum(OptimizerPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case OptimizerPostEventMethods.FireOptimizerSolutionCommitted:
			FireOptimizerSolutionCommitted(context, (OptimizerSolutionCommittedArgs)args);
			break;
		case OptimizerPostEventMethods.FirePlannerSolutionCommitted:
			FirePlannerSolutionCommitted(context, (OptimizerSolutionCommittedArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
