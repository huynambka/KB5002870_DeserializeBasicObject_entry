using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Server.Diagnostics;

internal sealed class ThrottledEventLogger
{
	internal class EventInfo
	{
		internal int durationBetweenSends = 30;

		internal long lastSentTimestamp;
	}

	private const int threadLockTimeout = 10000;

	private static ThrottledEventLogger instance = new ThrottledEventLogger();

	private ReaderWriterLock rwLock = new ReaderWriterLock();

	private IDictionary<object, IDictionary<ULSEvent, EventInfo>> eventInfoByContext = new Dictionary<object, IDictionary<ULSEvent, EventInfo>>(100);

	public static ThrottledEventLogger Instance => instance;

	private ThrottledEventLogger()
	{
	}

	public void ResetContextualEventSendInterval(ULSEvent eventId, object context, int sendIntervalInSeconds)
	{
		if (context == null)
		{
			context = this;
		}
		EventInfo eventInfoByContextAndEventId = GetEventInfoByContextAndEventId(context, eventId);
		lock (eventInfoByContextAndEventId)
		{
			eventInfoByContextAndEventId.durationBetweenSends = sendIntervalInSeconds;
			eventInfoByContextAndEventId.lastSentTimestamp = 0L;
		}
	}

	public void DeleteContext(object context)
	{
		if (context == null)
		{
			context = this;
		}
		rwLock.AcquireReaderLock(10000);
		try
		{
			if (eventInfoByContext.ContainsKey(context))
			{
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(10000);
				try
				{
					eventInfoByContext.Remove(context);
					return;
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
	}

	public void SendThrottledMappedEvent(ULSEvent eventId, object context, int timeToNextSend, params object[] data)
	{
		if (context == null)
		{
			context = this;
		}
		EventInfo eventInfoByContextAndEventId = GetEventInfoByContextAndEventId(context, eventId);
		lock (eventInfoByContextAndEventId)
		{
			long ticks = DateTime.Now.Ticks;
			if ((double)ticks > (double)eventInfoByContextAndEventId.lastSentTimestamp + (double)eventInfoByContextAndEventId.durationBetweenSends * 10000000.0)
			{
				eventInfoByContextAndEventId.lastSentTimestamp = ticks;
				if (timeToNextSend > 0)
				{
					eventInfoByContextAndEventId.durationBetweenSends = timeToNextSend;
				}
				ULS.SendMappedEventTag(0u, eventId, data);
			}
		}
	}

	public void SendThrottledMappedEvent(ULSEvent eventId, object context, params object[] data)
	{
		SendThrottledMappedEvent(eventId, context, 0, data);
	}

	private EventInfo GetEventInfoByContextAndEventId(object context, ULSEvent eventId)
	{
		rwLock.AcquireReaderLock(10000);
		try
		{
			IDictionary<ULSEvent, EventInfo> value = null;
			if (!eventInfoByContext.TryGetValue(context, out value))
			{
				value = new Dictionary<ULSEvent, EventInfo>();
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(10000);
				try
				{
					eventInfoByContext[context] = value;
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
			EventInfo value2 = null;
			if (!value.TryGetValue(eventId, out value2))
			{
				value2 = new EventInfo();
				LockCookie lockCookie2 = rwLock.UpgradeToWriterLock(10000);
				try
				{
					value[eventId] = value2;
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie2);
				}
			}
			return value2;
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
	}
}
