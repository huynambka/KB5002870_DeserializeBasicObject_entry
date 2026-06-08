using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class UserDelegationEventManager
{
	public enum UserDelegationPostEventMethods
	{
		FireCreated,
		FireDeleted,
		FireActivated,
		FireChanged,
		FireDeactivated
	}

	public class StorePostMethodsToFire
	{
		private List<UserDelegationPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private UserDelegationEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, UserDelegationEventManager em)
		{
			_alPostEventMethods = new List<UserDelegationPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(UserDelegationPostEventMethods method, PostEventArgs args)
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

		public UserDelegationPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public UserDelegationEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public UserDelegationCreatePreEventArgs FireCreating(IPlatformContext context, UserDelegationCreatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: UserDelegationCreating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.UserDelegationCreating, "UserDelegationCreating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "UserDelegationCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCreated(IPlatformContext context, UserDelegationCreatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: UserDelegationCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.UserDelegationCreated, "UserDelegationCreated");
		}
	}

	public UserDelegationDeletePreEventArgs FireDeleting(IPlatformContext context, UserDelegationDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: UserDelegationDeleting");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.UserDelegationDeleting, "UserDelegationDeleting");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "UserDelegationDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeleted(IPlatformContext context, UserDelegationDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: UserDelegationDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.UserDelegationDeleted, "UserDelegationDeleted");
		}
	}

	public UserDelegationActivatePreEventArgs FireActivating(IPlatformContext context, UserDelegationActivatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: UserDelegationActivating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.UserDelegationActivating, "UserDelegationActivating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "UserDelegationActivating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireActivated(IPlatformContext context, UserDelegationActivatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: UserDelegationActivated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.UserDelegationActivated, "UserDelegationActivated");
		}
	}

	public UserDelegationUpdatePreEventArgs FireChanging(IPlatformContext context, UserDelegationUpdatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: UserDelegationChanging");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.UserDelegationChanging, "UserDelegationChanging");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "UserDelegationChanging");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireChanged(IPlatformContext context, UserDelegationUpdatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: UserDelegationChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.UserDelegationChanged, "UserDelegationChanged");
		}
	}

	public UserDelegationDeactivatePreEventArgs FireDeactivating(IPlatformContext context, UserDelegationDeactivatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: UserDelegationDeactivating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.UserDelegationDeactivating, "UserDelegationDeactivating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "UserDelegationDeactivating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeactivated(IPlatformContext context, UserDelegationDeactivatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: UserDelegationDeactivated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.UserDelegationDeactivated, "UserDelegationDeactivated");
		}
	}

	public void FirePostMethodByEnum(UserDelegationPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case UserDelegationPostEventMethods.FireCreated:
			FireCreated(context, (UserDelegationCreatePostEventArgs)args);
			break;
		case UserDelegationPostEventMethods.FireDeleted:
			FireDeleted(context, (UserDelegationDeletePostEventArgs)args);
			break;
		case UserDelegationPostEventMethods.FireActivated:
			FireActivated(context, (UserDelegationActivatePostEventArgs)args);
			break;
		case UserDelegationPostEventMethods.FireChanged:
			FireChanged(context, (UserDelegationUpdatePostEventArgs)args);
			break;
		case UserDelegationPostEventMethods.FireDeactivated:
			FireDeactivated(context, (UserDelegationDeactivatePostEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
