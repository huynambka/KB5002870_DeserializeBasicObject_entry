using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D1D RID: 3357
	internal class RemoteWebSiteEnabledStatusCache
	{
		// Token: 0x17002AF1 RID: 10993
		// (get) Token: 0x06008F5D RID: 36701 RVA: 0x003E3DCA File Offset: 0x003E1FCA
		public static RemoteWebSiteEnabledStatusCache Value
		{
			get
			{
				return RemoteWebSiteEnabledStatusCache.instance;
			}
		}

		// Token: 0x06008F5E RID: 36702 RVA: 0x003E3DD4 File Offset: 0x003E1FD4
		public bool? IsRemoteWebSiteEnabledForWeb(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.ExpireCacheIfNeeded();
			Guid guid = ((web.Site.SiteSubscription == null) ? Guid.Empty : web.Site.SiteSubscription.Id.Id);
			int num = Math.Abs(guid.GetHashCode()) % 10000;
			Tuple<Guid, bool?> tuple = null;
			lock (RemoteWebSiteEnabledStatusCache.syncLock)
			{
				tuple = this.subscriptionIdsAndStatus[num];
			}
			if (tuple == null || !tuple.Item1.Equals(guid))
			{
				bool? flag2 = this.IsRemoteWebSiteEnabledForWebInternal(web);
				tuple = new Tuple<Guid, bool?>(guid, flag2);
				lock (RemoteWebSiteEnabledStatusCache.syncLock)
				{
					this.subscriptionIdsAndStatus[num] = tuple;
				}
				ULS.SendTraceTag(2479383U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Caching enabled state {0} for SubscriptionId {1}.", new object[] { tuple.Item1, tuple.Item2 });
			}
			ULS.SendTraceTag(2479385U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Returning enabled state {0} for SubscriptionId {1}.", new object[] { tuple.Item1, tuple.Item2 });
			return tuple.Item2;
		}

		// Token: 0x06008F5F RID: 36703 RVA: 0x003E3F68 File Offset: 0x003E2168
		private bool? IsRemoteWebSiteEnabledForWebInternal(SPWeb web)
		{
			bool? flag = null;
			SPServiceContext context = SPServiceContext.GetContext(web.Site);
			RemoteWebSiteAccount remoteWebSiteAccount = new RemoteWebSiteAccount(context);
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					remoteWebSiteAccount.Initialize();
				});
				flag = new bool?(remoteWebSiteAccount.IsEnabled);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2479386U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Got an error trying to check RemoteWebHost status for SubscriptionId {0}. The error was: {1}", new object[]
				{
					(web.Site.SiteSubscription == null) ? Guid.Empty : web.Site.SiteSubscription.Id.Id,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x06008F60 RID: 36704 RVA: 0x003E403C File Offset: 0x003E223C
		private void ExpireCacheIfNeeded()
		{
			if (DateTime.UtcNow.Subtract(this.cacheCreationTime) > this.cacheTimeToLive)
			{
				lock (RemoteWebSiteEnabledStatusCache.syncLock)
				{
					if (DateTime.UtcNow.Subtract(this.cacheCreationTime) > this.cacheTimeToLive)
					{
						ULS.SendTraceTag(2479387U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Clearing RemoteWebSiteEnabledStatusCache.");
						this.subscriptionIdsAndStatus = new Tuple<Guid, bool?>[10000];
						this.cacheCreationTime = DateTime.UtcNow;
					}
				}
			}
		}

		// Token: 0x0400501E RID: 20510
		private const int numCacheEntries = 10000;

		// Token: 0x0400501F RID: 20511
		private static RemoteWebSiteEnabledStatusCache instance = new RemoteWebSiteEnabledStatusCache();

		// Token: 0x04005020 RID: 20512
		private Tuple<Guid, bool?>[] subscriptionIdsAndStatus = new Tuple<Guid, bool?>[10000];

		// Token: 0x04005021 RID: 20513
		private DateTime cacheCreationTime = DateTime.UtcNow;

		// Token: 0x04005022 RID: 20514
		private TimeSpan cacheTimeToLive = new TimeSpan(0, 10, 0);

		// Token: 0x04005023 RID: 20515
		private static object syncLock = new object();
	}
}
