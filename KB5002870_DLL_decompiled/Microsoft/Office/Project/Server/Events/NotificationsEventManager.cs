using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class NotificationsEventManager
{
	public enum NotificationsPostEventMethods
	{
		FireSent
	}

	public class StorePostMethodsToFire
	{
		private List<NotificationsPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private NotificationsEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, NotificationsEventManager em)
		{
			_alPostEventMethods = new List<NotificationsPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(NotificationsPostEventMethods method, PostEventArgs args)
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

		public NotificationsPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public NotificationsEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public NotificationsPreSendEventArgs FireSending(IPlatformContext context, NotificationsPreSendEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: NotificationsSending");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.NotificationsSending, "NotificationsSending");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "NotificationsSending");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireSent(IPlatformContext context, NotificationsPostSendEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: NotificationsSent");
			_manager.FireServerSidePostEvent(context, e, PSEventID.NotificationsSent, "NotificationsSent");
		}
	}

	public void FirePostMethodByEnum(NotificationsPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		if (method == NotificationsPostEventMethods.FireSent)
		{
			FireSent(context, (NotificationsPostSendEventArgs)args);
			return;
		}
		throw new Exception("Invalid Post Event Method ");
	}
}
