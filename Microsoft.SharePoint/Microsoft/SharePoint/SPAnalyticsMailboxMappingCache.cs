using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200125C RID: 4700
	internal class SPAnalyticsMailboxMappingCache : SPDistributedCache
	{
		// Token: 0x0600BA5B RID: 47707 RVA: 0x004BABBF File Offset: 0x004B8DBF
		public SPAnalyticsMailboxMappingCache()
			: base("SPAnalyticsMailboxMappingCache", SPAnalyticsMailboxMappingCache.Expiration, SPDistributedCacheContainerType.DistributedDefaultCache, false)
		{
		}

		// Token: 0x170037AF RID: 14255
		// (get) Token: 0x0600BA5C RID: 47708 RVA: 0x004BABD3 File Offset: 0x004B8DD3
		internal override Type ClassType
		{
			get
			{
				return base.GetType();
			}
		}

		// Token: 0x170037B0 RID: 14256
		// (get) Token: 0x0600BA5D RID: 47709 RVA: 0x004BABDB File Offset: 0x004B8DDB
		public static SPAnalyticsMailboxMappingCache Current
		{
			get
			{
				if (SPAnalyticsMailboxMappingCache._current == null)
				{
					SPAnalyticsMailboxMappingCache.Init(null);
				}
				return SPAnalyticsMailboxMappingCache._current;
			}
		}

		// Token: 0x0600BA5E RID: 47710 RVA: 0x004BABF0 File Offset: 0x004B8DF0
		private static void Init(object state)
		{
			try
			{
				if (!SPAnalyticsMailboxMappingCache.IsInitialized)
				{
					lock (SPAnalyticsMailboxMappingCache._lock)
					{
						if (!SPAnalyticsMailboxMappingCache.IsInitialized)
						{
							if (SPAnalyticsMailboxMappingCache._current == null)
							{
								ULS.SendTraceTag(36541195U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "Trying to initialize SPAnalyticsMailboxMappingCache.");
								SPAnalyticsMailboxMappingCache._current = new SPAnalyticsMailboxMappingCache();
								ULS.SendTraceTag(36541196U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "Successfully initialized SPAnalyticsMailboxMappingCache.");
							}
							SPAnalyticsMailboxMappingCache.IsInitialized = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPAnalyticsMailboxMappingCache.IsInitialized = false;
				SPAnalyticsMailboxMappingCache.t.Change(30000, -1);
				ULS.SendTraceTag(36541197U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Unexpected, "SPAnalyticsMailboxMappingCache: Failed to initialize SPAnalyticsMailboxMappingCache Exception: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x04006DDB RID: 28123
		internal static TimeSpan Expiration = TimeSpan.FromHours(24.0);

		// Token: 0x04006DDC RID: 28124
		private static SPAnalyticsMailboxMappingCache _current;

		// Token: 0x04006DDD RID: 28125
		internal static bool IsInitialized = false;

		// Token: 0x04006DDE RID: 28126
		private static object _lock = new object();

		// Token: 0x04006DDF RID: 28127
		internal static Timer t = new Timer(new TimerCallback(SPAnalyticsMailboxMappingCache.Init), null, 0, -1);
	}
}
