using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Administration.Diagnostics;

namespace Microsoft.SharePoint;

internal static class SPLoadBalancerRefreshTimer
{
	private static TimeSpan RefreshInterval = new TimeSpan(0, 0, 30);

	private static Timer s_RefreshTimer = new Timer(RaiseLoadBalancerRefreshEvent, null, RefreshInterval, RefreshInterval);

	private static Dictionary<Guid, WeakReference> s_RegisteredCallbacks = new Dictionary<Guid, WeakReference>();

	private static object s_WriterLock = new object();

	internal static void EnsureLoadBalancerCallbackRegistered(SPServiceLoadBalancer loadBalancer)
	{
		if (loadBalancer == null)
		{
			throw new ArgumentNullException("loadBalancer");
		}
		lock (s_WriterLock)
		{
			s_RegisteredCallbacks[loadBalancer.Id] = new WeakReference(loadBalancer);
		}
	}

	internal static void RaiseLoadBalancerRefreshEvent(object state)
	{
		List<WeakReference> list = new List<WeakReference>();
		lock (s_WriterLock)
		{
			foreach (WeakReference value in s_RegisteredCallbacks.Values)
			{
				list.Add(value);
			}
		}
		foreach (WeakReference item in list)
		{
			try
			{
				if (item != null && item.IsAlive && item.Target is SPServiceLoadBalancer sPServiceLoadBalancer)
				{
					sPServiceLoadBalancer.LoadBalancerRefreshTimerCallback();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963605347u, (ULSCat)4, (ULSTraceLevel)10, "An unexpected exception was thrown when calling the LoadBalancerRefreshTimerCallback: {0}", new object[1] { ex.ToString() });
			}
		}
	}
}
