using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class AlarmClock : IDisposable
{
	private class CallbackParam
	{
		public Guid GroupId { get; private set; }

		public Guid SiteId { get; private set; }

		public CallbackParam(Guid groupId, Guid siteId)
		{
			GroupId = groupId;
			SiteId = siteId;
		}
	}

	private static WaitHandle _waitHandle = new ManualResetEvent(initialState: false);

	private ConcurrentDictionary<Guid, RegisteredWaitHandle> _registeredWaitHandleDictionary = new ConcurrentDictionary<Guid, RegisteredWaitHandle>();

	private SafeCallbackManager _safeCallbackManager = new SafeCallbackManager();

	private bool _disposed;

	public int Count => _registeredWaitHandleDictionary.Count;

	public AlarmClock()
	{
		SafeCallbackManager safeCallbackManager = _safeCallbackManager;
		Action<object> unregisterCallbackDelegate = delegate
		{
			foreach (KeyValuePair<Guid, RegisteredWaitHandle> item in _registeredWaitHandleDictionary)
			{
				if (item.Value != null)
				{
					item.Value.Unregister(null);
				}
			}
		};
		safeCallbackManager.AddUnregisterCallbackDelegate(unregisterCallbackDelegate, null);
	}

	public void RegisterWait(TimeSpan waitTime, Guid groupId, Guid siteId)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "AlarmClock");
		if (waitTime < TimeSpan.Zero)
		{
			waitTime = TimeSpan.Zero;
		}
		if (waitTime > TimeSpan.FromMilliseconds(2147483647.0))
		{
			waitTime = TimeSpan.FromMilliseconds(2147483647.0);
		}
		CallbackParam state = new CallbackParam(groupId, siteId);
		_registeredWaitHandleDictionary[groupId] = ThreadPool.RegisterWaitForSingleObject(_waitHandle, Callback, state, waitTime, executeOnlyOnce: true);
		ULS.SendTraceTag(905539u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "alarm clock: registered to wake up group {0}, site {1} in time span {2}", groupId, siteId, waitTime);
	}

	private void Callback(object state, bool timedOut)
	{
		CallbackParam callbackParam = (CallbackParam)state;
		Guid groupId = callbackParam.GroupId;
		Guid siteId = callbackParam.SiteId;
		try
		{
			_safeCallbackManager.RunCallbackAction(delegate
			{
				if (_registeredWaitHandleDictionary.TryRemove(groupId, out var value))
				{
					value?.Unregister(null);
				}
				ULS.SendTraceTag(905541u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "alarm clock callback: group {0}, site {1}", groupId, siteId);
				using (IPlatformContext context = CreatePlatformContext(siteId, (SPUrlZone)0))
				{
					int num = WakeGroup(context, groupId);
					ULS.SendTraceTag(905542u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "alarm clock callback: group {0}, site {1}, unlocked group count = {2}", groupId, siteId, num);
					ULS.ShipAssertTag(905543u, ULSCat.msoulscat_PS_ProjectServerQueue, num == 1 || num == 0, "unlocked group count can only be 0 or 1, actual unlocked group count = {0}", num);
					if (num == 1)
					{
						SendJobNotification(context, siteId);
					}
				}
				ULS.SendTraceTag(905544u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "alarm clock callback: group {0}, site {1}, successfully completed", groupId, siteId);
			}, () => IsSiteInactive(siteId));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2753824u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, "exception running alarmclock callback to wake group {0} for site {1}, exception {2}", groupId, siteId, ex);
		}
	}

	protected virtual IPlatformContext CreatePlatformContext(Guid siteId, SPUrlZone spUrlZone)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ContextFactory.CreatePlatformContextAsSystemAccount(siteId, spUrlZone);
	}

	protected virtual int WakeGroup(IPlatformContext context, Guid groupId)
	{
		QueueSystem queueSystem = new QueueSystem(context);
		IQueueAccess queueAccess = queueSystem.GetQueueAccess();
		return queueAccess.AlarmClock(groupId);
	}

	protected virtual void SendJobNotification(IPlatformContext context, Guid siteId)
	{
		QueueUtils.NotifyJobsAvailableToQueueService(context, 1);
	}

	protected virtual bool IsSiteInactive(Guid siteId)
	{
		return QueueUtils.IsSiteInactive(siteId);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				_safeCallbackManager.Dispose();
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
