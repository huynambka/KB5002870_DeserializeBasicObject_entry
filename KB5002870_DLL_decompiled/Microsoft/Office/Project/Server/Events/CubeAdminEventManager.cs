using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class CubeAdminEventManager
{
	public enum CubeAdminPostEventMethods
	{
		FireCubeBuilt,
		FireCubeProcessed
	}

	public class StorePostMethodsToFire
	{
		private List<CubeAdminPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private CubeAdminEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, CubeAdminEventManager em)
		{
			_alPostEventMethods = new List<CubeAdminPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(CubeAdminPostEventMethods method, PostEventArgs args)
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

		public CubeAdminPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public CubeAdminEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public CubeAdminPreCubeBuildEventArgs FireCubeBuilding(IPlatformContext context, CubeAdminPreCubeBuildEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CubeAdminCubeBuilding");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CubeAdminCubeBuilding, "CubeAdminCubeBuilding");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CubeAdminCubeBuilding");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCubeBuilt(IPlatformContext context, CubeAdminPostCubeBuildEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CubeAdminCubeBuilt");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CubeAdminCubeBuilt, "CubeAdminCubeBuilt");
		}
	}

	public void FireCubeProcessed(IPlatformContext context, CubeAdminPostCubeProcessEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CubeAdminCubeProcessed");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CubeAdminCubeProcessed, "CubeAdminCubeProcessed");
		}
	}

	public void FirePostMethodByEnum(CubeAdminPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case CubeAdminPostEventMethods.FireCubeBuilt:
			FireCubeBuilt(context, (CubeAdminPostCubeBuildEventArgs)args);
			break;
		case CubeAdminPostEventMethods.FireCubeProcessed:
			FireCubeProcessed(context, (CubeAdminPostCubeProcessEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
