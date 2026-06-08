using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Administration.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B51 RID: 2897
	internal static class SPLoadBalancerRefreshTimer
	{
		// Token: 0x06007BDA RID: 31706 RVA: 0x0038E208 File Offset: 0x0038C408
		internal static void EnsureLoadBalancerCallbackRegistered(SPServiceLoadBalancer loadBalancer)
		{
			if (loadBalancer == null)
			{
				throw new ArgumentNullException("loadBalancer");
			}
			lock (SPLoadBalancerRefreshTimer.s_WriterLock)
			{
				SPLoadBalancerRefreshTimer.s_RegisteredCallbacks[loadBalancer.Id] = new WeakReference(loadBalancer);
			}
		}

		// Token: 0x06007BDB RID: 31707 RVA: 0x0038E268 File Offset: 0x0038C468
		internal static void RaiseLoadBalancerRefreshEvent(object state)
		{
			List<WeakReference> list = new List<WeakReference>();
			lock (SPLoadBalancerRefreshTimer.s_WriterLock)
			{
				foreach (WeakReference weakReference in SPLoadBalancerRefreshTimer.s_RegisteredCallbacks.Values)
				{
					list.Add(weakReference);
				}
			}
			foreach (WeakReference weakReference2 in list)
			{
				try
				{
					if (weakReference2 != null && weakReference2.IsAlive)
					{
						SPServiceLoadBalancer spserviceLoadBalancer = weakReference2.Target as SPServiceLoadBalancer;
						if (spserviceLoadBalancer != null)
						{
							spserviceLoadBalancer.LoadBalancerRefreshTimerCallback();
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(963605347U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "An unexpected exception was thrown when calling the LoadBalancerRefreshTimerCallback: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x040045CD RID: 17869
		private static TimeSpan RefreshInterval = new TimeSpan(0, 0, 30);

		// Token: 0x040045CE RID: 17870
		private static Timer s_RefreshTimer = new Timer(new TimerCallback(SPLoadBalancerRefreshTimer.RaiseLoadBalancerRefreshEvent), null, SPLoadBalancerRefreshTimer.RefreshInterval, SPLoadBalancerRefreshTimer.RefreshInterval);

		// Token: 0x040045CF RID: 17871
		private static Dictionary<Guid, WeakReference> s_RegisteredCallbacks = new Dictionary<Guid, WeakReference>();

		// Token: 0x040045D0 RID: 17872
		private static object s_WriterLock = new object();
	}
}
