using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class AdminEventManager
{
	public enum AdminPostEventMethods
	{
		FireReportingPeriodUpdated,
		FireLineClassUpdated,
		FireStatusReportsDeleted,
		FireAdSyncERPSynchronized,
		FireAdSyncGroupSynchronized,
		FireAdSyncGroupsSynchronized
	}

	public class StorePostMethodsToFire
	{
		private List<AdminPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private AdminEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, AdminEventManager em)
		{
			_alPostEventMethods = new List<AdminPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(AdminPostEventMethods method, PostEventArgs args)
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

		public AdminPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public AdminEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public ReportingPeriodPreUpdateEventArgs FireReportingPeriodUpdating(IPlatformContext context, ReportingPeriodPreUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: AdminReportingPeriodUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.AdminReportingPeriodUpdating, "AdminReportingPeriodUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "AdminReportingPeriodUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireReportingPeriodUpdated(IPlatformContext context, ReportingPeriodPostUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: AdminReportingPeriodUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.AdminReportingPeriodUpdated, "AdminReportingPeriodUpdated");
		}
	}

	public LineClassPreUpdateEventArgs FireLineClassUpdating(IPlatformContext context, LineClassPreUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: AdminLineClassUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.AdminLineClassUpdating, "AdminLineClassUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "AdminLineClassUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireLineClassUpdated(IPlatformContext context, LineClassPostUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: AdminLineClassUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.AdminLineClassUpdated, "AdminLineClassUpdated");
		}
	}

	public StatusReportPreDeleteEventArgs FireStatusReportsDeleting(IPlatformContext context, StatusReportPreDeleteEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: AdminStatusReportsDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.AdminStatusReportsDeleting, "AdminStatusReportsDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "AdminStatusReportsDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireStatusReportsDeleted(IPlatformContext context, StatusReportPostDeleteEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: AdminStatusReportsDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.AdminStatusReportsDeleted, "AdminStatusReportsDeleted");
		}
	}

	public AdSyncERPSynchronizingEventArgs FireAdSyncERPSynchronizing(IPlatformContext context, AdSyncERPSynchronizingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: AdminAdSyncERPSynchronizing");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.AdminAdSyncERPSynchronizing, "AdminAdSyncERPSynchronizing");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "AdminAdSyncERPSynchronizing");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireAdSyncERPSynchronized(IPlatformContext context, AdSyncERPSynchronizedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: AdminAdSyncERPSynchronized");
			_manager.FireServerSidePostEvent(context, e, PSEventID.AdminAdSyncERPSynchronized, "AdminAdSyncERPSynchronized");
		}
	}

	public AdSyncGroupSynchronizingEventArgs FireAdSyncGroupSynchronizing(IPlatformContext context, AdSyncGroupSynchronizingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: AdminAdSyncGroupSynchronizing");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.AdminAdSyncGroupSynchronizing, "AdminAdSyncGroupSynchronizing");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "AdminAdSyncGroupSynchronizing");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireAdSyncGroupSynchronized(IPlatformContext context, AdSyncGroupSynchronizedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: AdminAdSyncGroupSynchronized");
			_manager.FireServerSidePostEvent(context, e, PSEventID.AdminAdSyncGroupSynchronized, "AdminAdSyncGroupSynchronized");
		}
	}

	public AdSyncGroupsSynchronizingEventArgs FireAdSyncGroupsSynchronizing(IPlatformContext context, AdSyncGroupsSynchronizingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: AdminAdSyncGroupsSynchronizing");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.AdminAdSyncGroupsSynchronizing, "AdminAdSyncGroupsSynchronizing");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "AdminAdSyncGroupsSynchronizing");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireAdSyncGroupsSynchronized(IPlatformContext context, AdSyncGroupsSynchronizedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: AdminAdSyncGroupsSynchronized");
			_manager.FireServerSidePostEvent(context, e, PSEventID.AdminAdSyncGroupsSynchronized, "AdminAdSyncGroupsSynchronized");
		}
	}

	public void FirePostMethodByEnum(AdminPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case AdminPostEventMethods.FireReportingPeriodUpdated:
			FireReportingPeriodUpdated(context, (ReportingPeriodPostUpdateEventArgs)args);
			break;
		case AdminPostEventMethods.FireLineClassUpdated:
			FireLineClassUpdated(context, (LineClassPostUpdateEventArgs)args);
			break;
		case AdminPostEventMethods.FireStatusReportsDeleted:
			FireStatusReportsDeleted(context, (StatusReportPostDeleteEventArgs)args);
			break;
		case AdminPostEventMethods.FireAdSyncERPSynchronized:
			FireAdSyncERPSynchronized(context, (AdSyncERPSynchronizedEventArgs)args);
			break;
		case AdminPostEventMethods.FireAdSyncGroupSynchronized:
			FireAdSyncGroupSynchronized(context, (AdSyncGroupSynchronizedEventArgs)args);
			break;
		case AdminPostEventMethods.FireAdSyncGroupsSynchronized:
			FireAdSyncGroupsSynchronized(context, (AdSyncGroupsSynchronizedEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
