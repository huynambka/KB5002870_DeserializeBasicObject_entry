using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class ResourceEventManager
{
	public enum ResourcePostEventMethods
	{
		FireCreated,
		FireDeleted,
		FireDeactivated,
		FireChanged,
		FireActivated,
		FireCheckedOut,
		FireCheckedIn,
		FireSetAuthorization
	}

	public class StorePostMethodsToFire
	{
		private List<ResourcePostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private ResourceEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, ResourceEventManager em)
		{
			_alPostEventMethods = new List<ResourcePostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(ResourcePostEventMethods method, PostEventArgs args)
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

		public ResourcePostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public ResourceEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public ResourceCreatePreEventArgs FireCreating(IPlatformContext context, ResourceCreatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourceCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourceCreating, "ResourceCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourceCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCreated(IPlatformContext context, ResourceCreatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourceCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourceCreated, "ResourceCreated");
		}
	}

	public ResourceDeletePreEventArgs FireDeleting(IPlatformContext context, ResourceDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourceDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourceDeleting, "ResourceDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourceDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeleted(IPlatformContext context, ResourceDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourceDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourceDeleted, "ResourceDeleted");
		}
	}

	public ResourceDeactivatePreEventArgs FireDeactivating(IPlatformContext context, ResourceDeactivatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourceDeactivating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourceDeactivating, "ResourceDeactivating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourceDeactivating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeactivated(IPlatformContext context, ResourceDeactivatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourceDeactivated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourceDeactivated, "ResourceDeactivated");
		}
	}

	public ResourceUpdatePreEventArgs FireChanging(IPlatformContext context, ResourceUpdatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourceChanging");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourceChanging, "ResourceChanging");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourceChanging");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireChanged(IPlatformContext context, ResourceUpdatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourceChanged");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourceChanged, "ResourceChanged");
		}
	}

	public ResourceActivatePreEventArgs FireActivating(IPlatformContext context, ResourceActivatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourceActivating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourceActivating, "ResourceActivating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourceActivating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireActivated(IPlatformContext context, ResourceActivatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourceActivated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourceActivated, "ResourceActivated");
		}
	}

	public ResourceCheckOutPreEventArgs FireCheckingOut(IPlatformContext context, ResourceCheckOutPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourceCheckingOut");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourceCheckingOut, "ResourceCheckingOut");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourceCheckingOut");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCheckedOut(IPlatformContext context, ResourceCheckOutPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourceCheckedOut");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourceCheckedOut, "ResourceCheckedOut");
		}
	}

	public ResourceCheckInPreEventArgs FireCheckingIn(IPlatformContext context, ResourceCheckInPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourceCheckingIn");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourceCheckingIn, "ResourceCheckingIn");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourceCheckingIn");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCheckedIn(IPlatformContext context, ResourceCheckInPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourceCheckedIn");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourceCheckedIn, "ResourceCheckedIn");
		}
	}

	public ResourceAuthorizationPreEventArgs FireSettingAuthorization(IPlatformContext context, ResourceAuthorizationPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourceSettingAuthorization");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourceSettingAuthorization, "ResourceSettingAuthorization");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourceSettingAuthorization");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireSetAuthorization(IPlatformContext context, ResourceAuthorizationPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourceSetAuthorization");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourceSetAuthorization, "ResourceSetAuthorization");
		}
	}

	public void FirePostMethodByEnum(ResourcePostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case ResourcePostEventMethods.FireCreated:
			FireCreated(context, (ResourceCreatePostEventArgs)args);
			break;
		case ResourcePostEventMethods.FireDeleted:
			FireDeleted(context, (ResourceDeletePostEventArgs)args);
			break;
		case ResourcePostEventMethods.FireDeactivated:
			FireDeactivated(context, (ResourceDeactivatePostEventArgs)args);
			break;
		case ResourcePostEventMethods.FireChanged:
			FireChanged(context, (ResourceUpdatePostEventArgs)args);
			break;
		case ResourcePostEventMethods.FireActivated:
			FireActivated(context, (ResourceActivatePostEventArgs)args);
			break;
		case ResourcePostEventMethods.FireCheckedOut:
			FireCheckedOut(context, (ResourceCheckOutPostEventArgs)args);
			break;
		case ResourcePostEventMethods.FireCheckedIn:
			FireCheckedIn(context, (ResourceCheckInPostEventArgs)args);
			break;
		case ResourcePostEventMethods.FireSetAuthorization:
			FireSetAuthorization(context, (ResourceAuthorizationPostEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
