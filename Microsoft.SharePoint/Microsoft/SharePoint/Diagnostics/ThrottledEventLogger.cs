using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200362C RID: 13868
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ThrottledEventLogger
	{
		// Token: 0x0602037D RID: 131965 RVA: 0x00B2A368 File Offset: 0x00B28568
		private ThrottledEventLogger()
		{
		}

		// Token: 0x1700A4F8 RID: 42232
		// (get) Token: 0x0602037E RID: 131966 RVA: 0x00B2A388 File Offset: 0x00B28588
		public static ThrottledEventLogger Instance
		{
			get
			{
				return ThrottledEventLogger.instance;
			}
		}

		// Token: 0x0602037F RID: 131967 RVA: 0x00B2A390 File Offset: 0x00B28590
		internal void ResetContextualEventSendInterval(ULSEvent eventId, object context, int sendIntervalInSeconds)
		{
			if (context == null)
			{
				context = this;
			}
			ThrottledEventLogger.EventInfo eventInfoByContextAndEventId = this.GetEventInfoByContextAndEventId(context, eventId);
			lock (eventInfoByContextAndEventId)
			{
				eventInfoByContextAndEventId.durationBetweenSends = sendIntervalInSeconds;
				eventInfoByContextAndEventId.lastSentTimestamp = 0L;
			}
		}

		// Token: 0x06020380 RID: 131968 RVA: 0x00B2A3E4 File Offset: 0x00B285E4
		public void DeleteContext(object context)
		{
			if (context == null)
			{
				context = this;
			}
			this.rwLock.AcquireReaderLock(10000);
			try
			{
				if (this.eventInfoByContext.ContainsKey(context))
				{
					LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(10000);
					try
					{
						this.eventInfoByContext.Remove(context);
					}
					finally
					{
						this.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
		}

		// Token: 0x06020381 RID: 131969 RVA: 0x00B2A470 File Offset: 0x00B28670
		internal void SendThrottledMappedEvent(ULSEvent eventId, object context, int timeToNextSend, params object[] data)
		{
			if (context == null)
			{
				context = this;
			}
			ThrottledEventLogger.EventInfo eventInfoByContextAndEventId = this.GetEventInfoByContextAndEventId(context, eventId);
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
					ULS.SendMappedEventTag(0U, eventId, data);
				}
			}
		}

		// Token: 0x06020382 RID: 131970 RVA: 0x00B2A4FC File Offset: 0x00B286FC
		internal void SendThrottledMappedEvent(ULSEvent eventId, object context, params object[] data)
		{
			this.SendThrottledMappedEvent(eventId, context, 30, data);
		}

		// Token: 0x06020383 RID: 131971 RVA: 0x00B2A509 File Offset: 0x00B28709
		internal void SendMappedEvent(ULSEvent eventId, params object[] data)
		{
			ULS.SendMappedEventTag(1714647909U, eventId, data);
		}

		// Token: 0x06020384 RID: 131972 RVA: 0x00B2A518 File Offset: 0x00B28718
		private ThrottledEventLogger.EventInfo GetEventInfoByContextAndEventId(object context, ULSEvent eventId)
		{
			this.rwLock.AcquireReaderLock(10000);
			ThrottledEventLogger.EventInfo eventInfo2;
			try
			{
				IDictionary<ULSEvent, ThrottledEventLogger.EventInfo> dictionary = null;
				if (!this.eventInfoByContext.TryGetValue(context, out dictionary))
				{
					dictionary = new Dictionary<ULSEvent, ThrottledEventLogger.EventInfo>();
					LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(10000);
					try
					{
						this.eventInfoByContext[context] = dictionary;
					}
					finally
					{
						this.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
				ThrottledEventLogger.EventInfo eventInfo = null;
				if (!dictionary.TryGetValue(eventId, out eventInfo))
				{
					eventInfo = new ThrottledEventLogger.EventInfo();
					LockCookie lockCookie2 = this.rwLock.UpgradeToWriterLock(10000);
					try
					{
						dictionary[eventId] = eventInfo;
					}
					finally
					{
						this.rwLock.DowngradeFromWriterLock(ref lockCookie2);
					}
				}
				eventInfo2 = eventInfo;
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return eventInfo2;
		}

		// Token: 0x0401A546 RID: 107846
		private const int threadLockTimeout = 10000;

		// Token: 0x0401A547 RID: 107847
		private static ThrottledEventLogger instance = new ThrottledEventLogger();

		// Token: 0x0401A548 RID: 107848
		private ReaderWriterLock rwLock = new ReaderWriterLock();

		// Token: 0x0401A549 RID: 107849
		private IDictionary<object, IDictionary<ULSEvent, ThrottledEventLogger.EventInfo>> eventInfoByContext = new Dictionary<object, IDictionary<ULSEvent, ThrottledEventLogger.EventInfo>>(100);

		// Token: 0x0200362D RID: 13869
		internal class EventInfo
		{
			// Token: 0x0401A54A RID: 107850
			internal int durationBetweenSends = 30;

			// Token: 0x0401A54B RID: 107851
			internal long lastSentTimestamp;
		}
	}
}
