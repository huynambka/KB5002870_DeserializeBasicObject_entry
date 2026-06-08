using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class CustomFieldsEventManager
{
	public enum CustomFieldsPostEventMethods
	{
		FireCreated,
		FireDeleted,
		FireUpdated,
		FireCheckedOut,
		FireCheckedIn
	}

	public class StorePostMethodsToFire
	{
		private List<CustomFieldsPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private CustomFieldsEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, CustomFieldsEventManager em)
		{
			_alPostEventMethods = new List<CustomFieldsPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(CustomFieldsPostEventMethods method, PostEventArgs args)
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

		public CustomFieldsPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public CustomFieldsEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public CustomFieldsPreEventArgs FireCreating(IPlatformContext context, CustomFieldsPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CustomFieldsCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CustomFieldsCreating, "CustomFieldsCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CustomFieldsCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCreated(IPlatformContext context, CustomFieldsPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CustomFieldsCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CustomFieldsCreated, "CustomFieldsCreated");
		}
	}

	public CustomFieldsDeletePreEventArgs FireDeleting(IPlatformContext context, CustomFieldsDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CustomFieldsDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CustomFieldsDeleting, "CustomFieldsDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CustomFieldsDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeleted(IPlatformContext context, CustomFieldsDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CustomFieldsDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CustomFieldsDeleted, "CustomFieldsDeleted");
		}
	}

	public CustomFieldsPreEventArgs FireUpdating(IPlatformContext context, CustomFieldsPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CustomFieldsUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CustomFieldsUpdating, "CustomFieldsUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CustomFieldsUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireUpdated(IPlatformContext context, CustomFieldsPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CustomFieldsUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CustomFieldsUpdated, "CustomFieldsUpdated");
		}
	}

	public CustomFieldsCheckOutPreEventArgs FireCheckingOut(IPlatformContext context, CustomFieldsCheckOutPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CustomFieldsCheckingOut");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CustomFieldsCheckingOut, "CustomFieldsCheckingOut");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CustomFieldsCheckingOut");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCheckedOut(IPlatformContext context, CustomFieldsCheckOutPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CustomFieldsCheckedOut");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CustomFieldsCheckedOut, "CustomFieldsCheckedOut");
		}
	}

	public CustomFieldsCheckInPreEventArgs FireCheckingIn(IPlatformContext context, CustomFieldsCheckInPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: CustomFieldsCheckingIn");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.CustomFieldsCheckingIn, "CustomFieldsCheckingIn");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "CustomFieldsCheckingIn");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCheckedIn(IPlatformContext context, CustomFieldsCheckInPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: CustomFieldsCheckedIn");
			_manager.FireServerSidePostEvent(context, e, PSEventID.CustomFieldsCheckedIn, "CustomFieldsCheckedIn");
		}
	}

	public void FirePostMethodByEnum(CustomFieldsPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case CustomFieldsPostEventMethods.FireCreated:
			FireCreated(context, (CustomFieldsPostEventArgs)args);
			break;
		case CustomFieldsPostEventMethods.FireDeleted:
			FireDeleted(context, (CustomFieldsDeletePostEventArgs)args);
			break;
		case CustomFieldsPostEventMethods.FireUpdated:
			FireUpdated(context, (CustomFieldsPostEventArgs)args);
			break;
		case CustomFieldsPostEventMethods.FireCheckedOut:
			FireCheckedOut(context, (CustomFieldsCheckOutPostEventArgs)args);
			break;
		case CustomFieldsPostEventMethods.FireCheckedIn:
			FireCheckedIn(context, (CustomFieldsCheckInPostEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
