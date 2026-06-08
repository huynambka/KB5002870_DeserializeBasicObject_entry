using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint;

internal class SPResourceTallyDistributedCacheWrapper
{
	private class SPResourceTallyDistributedCacheCore : SPDistributedCache
	{
		internal override Type ClassType => GetType();

		private string KeyName => Environment.GetEnvironmentVariable("COMPUTERNAME");

		internal SPResourceTallyDistributedCacheCore()
			: base("SPResourceTallyDistributedCache", TimeSpan.FromMinutes(5.0), SPDistributedCacheContainerType.DistributedResourceTallyCache, encryptData: false)
		{
		}

		private void EnsureRegion(string regionName)
		{
			try
			{
				CreateRegion(regionName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5904075u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTallyDistributedCacheCore.EnsureRegion Error: {0}", ex);
			}
		}

		internal void PostLocalTally(string regionName, int value, TimeSpan timeToLive)
		{
			try
			{
				EnsureRegion(regionName);
				string keyName = KeyName;
				Put(keyName, value, timeToLive, regionName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5904076u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTallyDistributedCacheCore.PostLocalTally Error: {0}", ex);
			}
		}

		internal int FetchNonLocalTally(string regionName)
		{
			int num = 0;
			try
			{
				IEnumerable<KeyValuePair<string, int>> objectsInRegion = GetObjectsInRegion<int>(regionName);
				string keyName = KeyName;
				foreach (KeyValuePair<string, int> item in objectsInRegion)
				{
					if (!item.Key.Equals(keyName, StringComparison.Ordinal))
					{
						num += item.Value;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5904077u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTallyDistributedCacheCore.FetchNonLocalTally Error: {0}", ex);
			}
			return num;
		}
	}

	private readonly TimeSpan m_timeToLive;

	private static SPResourceTallyDistributedCacheCore m_distributedCacheCore;

	private static Timer m_initCoreTimer = new Timer(InitCore, null, 0, -1);

	private SPResourceTallyDistributedCacheCore DistributedCacheCore => m_distributedCacheCore;

	internal SPResourceTallyDistributedCacheWrapper(TimeSpan timeToLive)
	{
		m_timeToLive = timeToLive;
	}

	private static void InitCore(object state)
	{
		try
		{
			if (m_distributedCacheCore == null)
			{
				ULS.SendTraceTag(5904078u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPResourceTallyDistributedCacheWrapper.InitCore Start");
				SPResourceTallyDistributedCacheCore distributedCacheCore = new SPResourceTallyDistributedCacheCore();
				m_distributedCacheCore = distributedCacheCore;
				ULS.SendTraceTag(5904079u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPResourceTallyDistributedCacheWrapper.InitCore End");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5904080u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTallyDistributedCacheWrapper.InitCore Error: {0}", ex);
			m_initCoreTimer.Change(15000, -1);
		}
	}

	internal void PostLocalTally(string regionName, int value)
	{
		DistributedCacheCore?.PostLocalTally(regionName, value, m_timeToLive);
	}

	internal int FetchNonLocalTally(string regionName)
	{
		int result = 0;
		SPResourceTallyDistributedCacheCore distributedCacheCore = DistributedCacheCore;
		if (distributedCacheCore != null)
		{
			result = distributedCacheCore.FetchNonLocalTally(regionName);
		}
		return result;
	}
}
