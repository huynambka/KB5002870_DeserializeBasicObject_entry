using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class WssInteropEventManager
{
	public enum WssInteropPostEventMethods
	{
		FireWssWorkspaceCreated
	}

	public class StorePostMethodsToFire
	{
		private List<WssInteropPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private WssInteropEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, WssInteropEventManager em)
		{
			_alPostEventMethods = new List<WssInteropPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(WssInteropPostEventMethods method, PostEventArgs args)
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

		public WssInteropPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public WssInteropEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public WssWorkspaceCreatingEventArgs FireWssWorkspaceCreating(IPlatformContext context, WssWorkspaceCreatingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: WssInteropWssWorkspaceCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.WssInteropWssWorkspaceCreating, "WssInteropWssWorkspaceCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "WssInteropWssWorkspaceCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireWssWorkspaceCreated(IPlatformContext context, WssWorkspaceCreatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: WssInteropWssWorkspaceCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.WssInteropWssWorkspaceCreated, "WssInteropWssWorkspaceCreated");
		}
	}

	public void FirePostMethodByEnum(WssInteropPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		if (method == WssInteropPostEventMethods.FireWssWorkspaceCreated)
		{
			FireWssWorkspaceCreated(context, (WssWorkspaceCreatedEventArgs)args);
			return;
		}
		throw new Exception("Invalid Post Event Method ");
	}
}
