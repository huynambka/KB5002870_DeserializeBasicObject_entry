using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal class RemoteWebSiteEnabledStatusCache
{
	private const int numCacheEntries = 10000;

	private static RemoteWebSiteEnabledStatusCache instance = new RemoteWebSiteEnabledStatusCache();

	private Tuple<Guid, bool?>[] subscriptionIdsAndStatus = new Tuple<Guid, bool?>[10000];

	private DateTime cacheCreationTime = DateTime.UtcNow;

	private TimeSpan cacheTimeToLive = new TimeSpan(0, 10, 0);

	private static object syncLock = new object();

	public static RemoteWebSiteEnabledStatusCache Value => instance;

	public bool? IsRemoteWebSiteEnabledForWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		ExpireCacheIfNeeded();
		Guid guid = ((web.Site.SiteSubscription == null) ? Guid.Empty : web.Site.SiteSubscription.Id.Id);
		int num = Math.Abs(guid.GetHashCode()) % 10000;
		Tuple<Guid, bool?> tuple = null;
		lock (syncLock)
		{
			tuple = subscriptionIdsAndStatus[num];
		}
		if (tuple == null || !tuple.Item1.Equals(guid))
		{
			bool? item = IsRemoteWebSiteEnabledForWebInternal(web);
			tuple = new Tuple<Guid, bool?>(guid, item);
			lock (syncLock)
			{
				subscriptionIdsAndStatus[num] = tuple;
			}
			ULS.SendTraceTag(2479383u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Caching enabled state {0} for SubscriptionId {1}.", tuple.Item1, tuple.Item2);
		}
		ULS.SendTraceTag(2479385u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Returning enabled state {0} for SubscriptionId {1}.", tuple.Item1, tuple.Item2);
		return tuple.Item2;
	}

	private bool? IsRemoteWebSiteEnabledForWebInternal(SPWeb web)
	{
		bool? result = null;
		SPServiceContext context = SPServiceContext.GetContext(web.Site);
		RemoteWebSiteAccount remoteWebSiteAccount = new RemoteWebSiteAccount(context);
		try
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				remoteWebSiteAccount.Initialize();
			});
			result = remoteWebSiteAccount.IsEnabled;
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2479386u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Got an error trying to check RemoteWebHost status for SubscriptionId {0}. The error was: {1}", (web.Site.SiteSubscription == null) ? Guid.Empty : web.Site.SiteSubscription.Id.Id, ex.ToString());
		}
		return result;
	}

	private void ExpireCacheIfNeeded()
	{
		if (!(DateTime.UtcNow.Subtract(cacheCreationTime) > cacheTimeToLive))
		{
			return;
		}
		lock (syncLock)
		{
			if (DateTime.UtcNow.Subtract(cacheCreationTime) > cacheTimeToLive)
			{
				ULS.SendTraceTag(2479387u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Clearing RemoteWebSiteEnabledStatusCache.");
				subscriptionIdsAndStatus = new Tuple<Guid, bool?>[10000];
				cacheCreationTime = DateTime.UtcNow;
			}
		}
	}
}
