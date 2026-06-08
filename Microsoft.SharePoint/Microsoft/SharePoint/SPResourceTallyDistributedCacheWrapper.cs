using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF5 RID: 7669
	internal class SPResourceTallyDistributedCacheWrapper
	{
		// Token: 0x06012EFA RID: 77562 RVA: 0x00748E5A File Offset: 0x0074705A
		internal SPResourceTallyDistributedCacheWrapper(TimeSpan timeToLive)
		{
			this.m_timeToLive = timeToLive;
		}

		// Token: 0x06012EFB RID: 77563 RVA: 0x00748E6C File Offset: 0x0074706C
		private static void InitCore(object state)
		{
			try
			{
				if (SPResourceTallyDistributedCacheWrapper.m_distributedCacheCore == null)
				{
					ULS.SendTraceTag(5904078U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPResourceTallyDistributedCacheWrapper.InitCore Start");
					SPResourceTallyDistributedCacheWrapper.SPResourceTallyDistributedCacheCore spresourceTallyDistributedCacheCore = new SPResourceTallyDistributedCacheWrapper.SPResourceTallyDistributedCacheCore();
					SPResourceTallyDistributedCacheWrapper.m_distributedCacheCore = spresourceTallyDistributedCacheCore;
					ULS.SendTraceTag(5904079U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPResourceTallyDistributedCacheWrapper.InitCore End");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5904080U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTallyDistributedCacheWrapper.InitCore Error: {0}", new object[] { ex });
				SPResourceTallyDistributedCacheWrapper.m_initCoreTimer.Change(15000, -1);
			}
		}

		// Token: 0x17005B53 RID: 23379
		// (get) Token: 0x06012EFC RID: 77564 RVA: 0x00748F04 File Offset: 0x00747104
		private SPResourceTallyDistributedCacheWrapper.SPResourceTallyDistributedCacheCore DistributedCacheCore
		{
			get
			{
				return SPResourceTallyDistributedCacheWrapper.m_distributedCacheCore;
			}
		}

		// Token: 0x06012EFD RID: 77565 RVA: 0x00748F0C File Offset: 0x0074710C
		internal void PostLocalTally(string regionName, int value)
		{
			SPResourceTallyDistributedCacheWrapper.SPResourceTallyDistributedCacheCore distributedCacheCore = this.DistributedCacheCore;
			if (distributedCacheCore != null)
			{
				distributedCacheCore.PostLocalTally(regionName, value, this.m_timeToLive);
			}
		}

		// Token: 0x06012EFE RID: 77566 RVA: 0x00748F34 File Offset: 0x00747134
		internal int FetchNonLocalTally(string regionName)
		{
			int num = 0;
			SPResourceTallyDistributedCacheWrapper.SPResourceTallyDistributedCacheCore distributedCacheCore = this.DistributedCacheCore;
			if (distributedCacheCore != null)
			{
				num = distributedCacheCore.FetchNonLocalTally(regionName);
			}
			return num;
		}

		// Token: 0x0400C66B RID: 50795
		private readonly TimeSpan m_timeToLive;

		// Token: 0x0400C66C RID: 50796
		private static SPResourceTallyDistributedCacheWrapper.SPResourceTallyDistributedCacheCore m_distributedCacheCore;

		// Token: 0x0400C66D RID: 50797
		private static Timer m_initCoreTimer = new Timer(new TimerCallback(SPResourceTallyDistributedCacheWrapper.InitCore), null, 0, -1);

		// Token: 0x02001DF6 RID: 7670
		private class SPResourceTallyDistributedCacheCore : SPDistributedCache
		{
			// Token: 0x06012F00 RID: 77568 RVA: 0x00748F71 File Offset: 0x00747171
			internal SPResourceTallyDistributedCacheCore()
				: base("SPResourceTallyDistributedCache", TimeSpan.FromMinutes(5.0), SPDistributedCacheContainerType.DistributedResourceTallyCache, false)
			{
			}

			// Token: 0x17005B54 RID: 23380
			// (get) Token: 0x06012F01 RID: 77569 RVA: 0x00748F8F File Offset: 0x0074718F
			internal override Type ClassType
			{
				get
				{
					return base.GetType();
				}
			}

			// Token: 0x17005B55 RID: 23381
			// (get) Token: 0x06012F02 RID: 77570 RVA: 0x00748F97 File Offset: 0x00747197
			private string KeyName
			{
				get
				{
					return Environment.GetEnvironmentVariable("COMPUTERNAME");
				}
			}

			// Token: 0x06012F03 RID: 77571 RVA: 0x00748FA4 File Offset: 0x007471A4
			private void EnsureRegion(string regionName)
			{
				try
				{
					this.CreateRegion(regionName);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5904075U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTallyDistributedCacheCore.EnsureRegion Error: {0}", new object[] { ex });
				}
			}

			// Token: 0x06012F04 RID: 77572 RVA: 0x00748FF0 File Offset: 0x007471F0
			internal void PostLocalTally(string regionName, int value, TimeSpan timeToLive)
			{
				try
				{
					this.EnsureRegion(regionName);
					string keyName = this.KeyName;
					this.Put(keyName, value, timeToLive, regionName);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5904076U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTallyDistributedCacheCore.PostLocalTally Error: {0}", new object[] { ex });
				}
			}

			// Token: 0x06012F05 RID: 77573 RVA: 0x00749054 File Offset: 0x00747254
			internal int FetchNonLocalTally(string regionName)
			{
				int num = 0;
				try
				{
					IEnumerable<KeyValuePair<string, int>> objectsInRegion = this.GetObjectsInRegion<int>(regionName);
					string keyName = this.KeyName;
					foreach (KeyValuePair<string, int> keyValuePair in objectsInRegion)
					{
						if (!keyValuePair.Key.Equals(keyName, StringComparison.Ordinal))
						{
							num += keyValuePair.Value;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5904077U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTallyDistributedCacheCore.FetchNonLocalTally Error: {0}", new object[] { ex });
				}
				return num;
			}
		}
	}
}
